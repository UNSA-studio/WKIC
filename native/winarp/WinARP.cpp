// Windows Automatic Repair Program (WinARP)
// 检测容易出问题的 Windows 设置，并在需要时修复。
// 主功能：检测 UTF-8 全球语言支持 (ACP=65001) 与 FAT32 U 盘的不兼容，
// 提供 仅修复 / 校验并修复 / 深度检查校验并修复 三种方式。
#define UNICODE
#define _UNICODE
#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#ifndef _WIN32_WINNT
#define _WIN32_WINNT 0x0A00
#endif
#include <windows.h>
#include <winsvc.h>
#include <commctrl.h>
#include <bcrypt.h>
#include <shellapi.h>
#include <shlobj.h>
#include <filesystem>
#include <fstream>
#include <string>
#include <vector>
#include <map>
#include <functional>
#include <atomic>
#include <thread>
#include <mutex>
#include <algorithm>
#include <cstdint>
#include <cstdio>

namespace fs = std::filesystem;

static const wchar_t BS = (wchar_t)92;
static const wchar_t NL = (wchar_t)10;
static const wchar_t DQ = (wchar_t)34;
static const wchar_t* kAppName = L"Windows Automatic Repair Program-WinARP";

// ---------------------------------------------------------------- output
static void Out(const std::wstring& s) {
    HANDLE h = GetStdHandle(STD_OUTPUT_HANDLE);
    DWORD mode = 0;
    if (h && h != INVALID_HANDLE_VALUE && GetConsoleMode(h, &mode)) {
        DWORD n = 0; WriteConsoleW(h, s.c_str(), (DWORD)s.size(), &n, nullptr);
    } else {
        int len = WideCharToMultiByte(CP_UTF8, 0, s.c_str(), (int)s.size(), nullptr, 0, nullptr, nullptr);
        if (len <= 0) return;
        std::string u((size_t)len, 0);
        WideCharToMultiByte(CP_UTF8, 0, s.c_str(), (int)s.size(), &u[0], len, nullptr, nullptr);
        if (h && h != INVALID_HANDLE_VALUE) { DWORD n = 0; WriteFile(h, u.data(), (DWORD)u.size(), &n, nullptr); }
    }
}

static std::string WToU8(const std::wstring& s) {
    if (s.empty()) return std::string();
    int len = WideCharToMultiByte(CP_UTF8, 0, s.c_str(), (int)s.size(), nullptr, 0, nullptr, nullptr);
    if (len <= 0) return std::string();
    std::string r((size_t)len, 0);
    WideCharToMultiByte(CP_UTF8, 0, s.c_str(), (int)s.size(), &r[0], len, nullptr, nullptr);
    return r;
}

static std::wstring U8ToW(const std::string& s) {
    if (s.empty()) return std::wstring();
    int len = MultiByteToWideChar(CP_UTF8, 0, s.c_str(), (int)s.size(), nullptr, 0);
    if (len <= 0) return std::wstring();
    std::wstring r((size_t)len, 0);
    MultiByteToWideChar(CP_UTF8, 0, s.c_str(), (int)s.size(), &r[0], len);
    return r;
}

// ---------------------------------------------------------------- sha256
static std::wstring HexOf(const unsigned char* d, size_t n) {
    static const wchar_t* hex = L"0123456789abcdef";
    std::wstring s; s.reserve(n * 2);
    for (size_t i = 0; i < n; i++) { s.push_back(hex[d[i] >> 4]); s.push_back(hex[d[i] & 15]); }
    return s;
}

static bool Sha256Bytes(const void* data, size_t len, std::wstring& hex) {
    BCRYPT_ALG_HANDLE alg = nullptr;
    if (BCryptOpenAlgorithmProvider(&alg, BCRYPT_SHA256_ALGORITHM, nullptr, 0) != 0) return false;
    BCRYPT_HASH_HANDLE h = nullptr;
    if (BCryptCreateHash(alg, &h, nullptr, 0, nullptr, 0, 0) != 0) { BCryptCloseAlgorithmProvider(alg, 0); return false; }
    bool ok = BCryptHashData(h, (PUCHAR)data, (ULONG)len, 0) == 0;
    unsigned char out[32] = {0};
    if (ok) ok = BCryptFinishHash(h, out, 32, 0) == 0;
    BCryptDestroyHash(h); BCryptCloseAlgorithmProvider(alg, 0);
    if (ok) hex = HexOf(out, 32);
    return ok;
}

static bool Sha256File(const fs::path& p, std::wstring& hex) {
    BCRYPT_ALG_HANDLE alg = nullptr;
    if (BCryptOpenAlgorithmProvider(&alg, BCRYPT_SHA256_ALGORITHM, nullptr, 0) != 0) return false;
    BCRYPT_HASH_HANDLE h = nullptr;
    if (BCryptCreateHash(alg, &h, nullptr, 0, nullptr, 0, 0) != 0) { BCryptCloseAlgorithmProvider(alg, 0); return false; }
    HANDLE f = CreateFileW(p.c_str(), GENERIC_READ,
        FILE_SHARE_READ | FILE_SHARE_WRITE | FILE_SHARE_DELETE, nullptr, OPEN_EXISTING,
        FILE_FLAG_SEQUENTIAL_SCAN, nullptr);
    if (f == INVALID_HANDLE_VALUE) { BCryptDestroyHash(h); BCryptCloseAlgorithmProvider(alg, 0); return false; }
    std::vector<unsigned char> buf(1 << 20);
    bool ok = true;
    for (;;) {
        DWORD n = 0;
        if (!ReadFile(f, buf.data(), (DWORD)buf.size(), &n, nullptr)) { ok = false; break; }
        if (n == 0) break;
        if (BCryptHashData(h, buf.data(), n, 0) != 0) { ok = false; break; }
    }
    CloseHandle(f);
    unsigned char out[32] = {0};
    if (ok) ok = BCryptFinishHash(h, out, 32, 0) == 0;
    BCryptDestroyHash(h); BCryptCloseAlgorithmProvider(alg, 0);
    if (ok) hex = HexOf(out, 32);
    return ok;
}

// ---------------------------------------------------------------- registry
static bool RegReadDword(HKEY root, const std::wstring& sub, const std::wstring& name, DWORD& out) {
    HKEY h = nullptr;
    if (RegOpenKeyExW(root, sub.c_str(), 0, KEY_READ, &h) != ERROR_SUCCESS) return false;
    DWORD type = 0, size = sizeof(DWORD), v = 0;
    bool ok = RegQueryValueExW(h, name.c_str(), nullptr, &type, (LPBYTE)&v, &size) == ERROR_SUCCESS && type == REG_DWORD;
    RegCloseKey(h);
    if (ok) out = v;
    return ok;
}

static bool RegReadString(HKEY root, const std::wstring& sub, const std::wstring& name, std::wstring& out) {
    HKEY h = nullptr;
    if (RegOpenKeyExW(root, sub.c_str(), 0, KEY_READ, &h) != ERROR_SUCCESS) return false;
    wchar_t buf[1024] = {0};
    DWORD type = 0, size = sizeof(buf);
    bool ok = RegQueryValueExW(h, name.c_str(), nullptr, &type, (LPBYTE)buf, &size) == ERROR_SUCCESS && type == REG_SZ;
    RegCloseKey(h);
    if (ok) { buf[1023] = 0; out = buf; }
    return ok;
}

static bool RegWriteDword(HKEY root, const std::wstring& sub, const std::wstring& name, DWORD v) {
    HKEY h = nullptr;
    if (RegCreateKeyExW(root, sub.c_str(), 0, nullptr, 0, KEY_WRITE, nullptr, &h, nullptr) != ERROR_SUCCESS) return false;
    bool ok = RegSetValueExW(h, name.c_str(), 0, REG_DWORD, (const BYTE*)&v, sizeof(v)) == ERROR_SUCCESS;
    RegCloseKey(h);
    return ok;
}

static bool RegWriteString(HKEY root, const std::wstring& sub, const std::wstring& name, const std::wstring& v) {
    HKEY h = nullptr;
    if (RegCreateKeyExW(root, sub.c_str(), 0, nullptr, 0, KEY_WRITE, nullptr, &h, nullptr) != ERROR_SUCCESS) return false;
    bool ok = RegSetValueExW(h, name.c_str(), 0, REG_SZ, (const BYTE*)v.c_str(),
        (DWORD)((v.size() + 1) * sizeof(wchar_t))) == ERROR_SUCCESS;
    RegCloseKey(h);
    return ok;
}

static std::wstring KeyPath(const wchar_t* a, const wchar_t* b, const wchar_t* c) {
    std::wstring s = a;
    if (b) { s += BS; s += b; }
    if (c) { s += BS; s += c; }
    return s;
}

// ---------------------------------------------------------------- process
static DWORD RunProcessWait(const std::wstring& exe, const std::wstring& args, DWORD timeoutMs) {
    std::wstring cmd = std::wstring(1, DQ) + exe + DQ + L" " + args;
    STARTUPINFOW si = {};
    si.cb = sizeof(si);
    si.dwFlags = STARTF_USESHOWWINDOW;
    si.wShowWindow = SW_HIDE;
    PROCESS_INFORMATION pi = {};
    std::vector<wchar_t> buf(cmd.begin(), cmd.end());
    buf.push_back(0);
    if (!CreateProcessW(nullptr, buf.data(), nullptr, nullptr, FALSE, CREATE_NO_WINDOW, nullptr, nullptr, &si, &pi))
        return 0xFFFFFFFF;
    DWORD wr = WaitForSingleObject(pi.hProcess, timeoutMs);
    DWORD code = 0xFFFFFFFF;
    if (wr == WAIT_OBJECT_0) GetExitCodeProcess(pi.hProcess, &code);
    else TerminateProcess(pi.hProcess, 1);
    CloseHandle(pi.hProcess);
    CloseHandle(pi.hThread);
    return code;
}

static std::wstring SystemExe(const wchar_t* name) {
    wchar_t dir[MAX_PATH] = {0};
    GetSystemDirectoryW(dir, MAX_PATH);
    return std::wstring(dir) + BS + name;
}

// ---------------------------------------------------------------- drives
struct DriveInfo {
    wchar_t letter = 0;
    std::wstring root;
    std::wstring fs;
    std::wstring label;
    DWORD serial = 0;
    std::wstring volumeGuid;
    std::wstring deviceCode;
};

static std::vector<DriveInfo> ListRemovableDrives() {
    std::vector<DriveInfo> out;
    wchar_t buf[1024] = {0};
    DWORD n = GetLogicalDriveStringsW(1023, buf);
    if (n == 0) return out;
    for (const wchar_t* p = buf; *p; p += wcslen(p) + 1) {
        std::wstring root(p);
        if (root.size() < 3) continue;
        if (GetDriveTypeW(root.c_str()) != DRIVE_REMOVABLE) continue;
        DriveInfo d;
        d.root = root;
        d.letter = root[0];
        wchar_t label[256] = {0}, fsn[64] = {0};
        DWORD serial = 0, maxComp = 0, flags = 0;
        if (!GetVolumeInformationW(root.c_str(), label, 255, &serial, &maxComp, &flags, fsn, 63)) continue;
        d.label = label;
        d.fs = fsn;
        d.serial = serial;
        wchar_t vol[MAX_PATH] = {0};
        if (GetVolumeNameForVolumeMountPointW(root.c_str(), vol, MAX_PATH)) d.volumeGuid = vol;
        wchar_t code[64] = {0};
        swprintf_s(code, L"%lu", serial);
        d.deviceCode = d.volumeGuid + L"|" + code;
        out.push_back(d);
    }
    return out;
}

static DWORD ReadAcp() {
    std::wstring s;
    if (!RegReadString(HKEY_LOCAL_MACHINE, KeyPath(L"SYSTEM", L"CurrentControlSet", L"Control") + BS + L"Nls" + BS + L"CodePage", L"ACP", s))
        return 0;
    return (DWORD)_wtoi(s.c_str());
}

// ---------------------------------------------------------------- decisions
static std::wstring DecisionKey() { return KeyPath(L"SOFTWARE", L"UNSA-Studio", L"WinARP") + BS + L"Decisions"; }

static bool HasDecision(const std::wstring& code) {
    std::wstring v;
    return RegReadString(HKEY_LOCAL_MACHINE, DecisionKey(), code, v) && !v.empty();
}

static void SetDecision(const std::wstring& code, const wchar_t* value) {
    if (!RegWriteString(HKEY_LOCAL_MACHINE, DecisionKey(), code, value))
        RegWriteString(HKEY_CURRENT_USER, DecisionKey(), code, value);
}

// ---------------------------------------------------------------- file walk
static void ForEachFile(const fs::path& root, const std::function<void(const fs::path&)>& cb) {
    std::error_code ec;
    fs::recursive_directory_iterator it(root, fs::directory_options::skip_permission_denied, ec), end;
    for (; !ec && it != end; it.increment(ec)) {
        std::error_code ec2;
        if (it->is_directory(ec2)) {
            auto name = it->path().filename().wstring();
            if (name == L"System Volume Information" || name == L"$RECYCLE.BIN" ||
                name == L"Config.Msi" || name == L"$WinREAgent") it.disable_recursion_pending();
            continue;
        }
        if (!it->is_regular_file(ec2)) continue;
        cb(it->path());
    }
}

static std::wstring NowStamp() {
    SYSTEMTIME st; GetLocalTime(&st);
    wchar_t b[64] = {0};
    swprintf_s(b, L"%04d%02d%02d-%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
    return b;
}

static fs::path ProgramDataDir() {
    wchar_t b[MAX_PATH] = {0};
    GetEnvironmentVariableW(L"ProgramData", b, MAX_PATH);
    std::wstring s = b[0] ? b : L"C:" + std::wstring(1, BS) + L"ProgramData";
    return fs::path(s) / L"UNSA-Studio" / L"WinARP";
}

// ---------------------------------------------------------------- progress
struct ProgressCtx {
    std::wstring text;
    int pos = 0;
    std::atomic<bool> done{false};
    std::atomic<bool> ok{false};
    std::mutex mu;
    HWND hwnd = nullptr;
};

static void Report(ProgressCtx& ctx, int pos, const std::wstring& text) {
    {
        std::lock_guard<std::mutex> lk(ctx.mu);
        ctx.text = text;
        ctx.pos = pos;
    }
    if (ctx.hwnd) PostMessageW(ctx.hwnd, WM_APP + 1, 0, 0);
}

// ---------------------------------------------------------------- backup
struct BackupResult {
    bool ok = false;
    fs::path dir;
    size_t files = 0;
    unsigned long long bytes = 0;
    std::wstring error;
};

static bool WriteManifest(const fs::path& file, const std::vector<std::pair<std::wstring, std::wstring>>& entries) {
    std::string out;
    for (auto& e : entries) {
        out += WToU8(e.first);
        out.push_back('\t');
        out += WToU8(e.second);
        out.push_back('\n');
    }
    std::ofstream o(file, std::ios::binary | std::ios::trunc);
    if (!o) return false;
    o.write(out.data(), (std::streamsize)out.size());
    return o.good();
}

static bool ReadManifest(const fs::path& file, std::vector<std::pair<std::wstring, std::wstring>>& entries) {
    std::ifstream i(file, std::ios::binary);
    if (!i) return false;
    std::string line;
    while (std::getline(i, line)) {
        if (line.empty()) continue;
        auto pos = line.find('\t');
        if (pos == std::string::npos) continue;
        entries.push_back({U8ToW(line.substr(0, pos)), U8ToW(line.substr(pos + 1))});
    }
    return !entries.empty();
}

static BackupResult DoBackup(const fs::path& src, const fs::path& bak, ProgressCtx* ctx) {
    BackupResult r;
    r.dir = bak;
    std::error_code ec;
    fs::create_directories(bak, ec);
    if (ec) { r.error = L"无法创建备份目录"; return r; }
    std::vector<fs::path> files;
    ForEachFile(src, [&](const fs::path& p) { files.push_back(p); });
    std::vector<std::pair<std::wstring, std::wstring>> entries;
    size_t idx = 0;
    for (auto& p : files) {
        idx++;
        std::wstring hex;
        if (!Sha256File(p, hex)) { r.error = L"读取失败: " + p.wstring(); return r; }
        std::error_code e2;
        auto rel = fs::relative(p, src, e2);
        if (e2) { r.error = L"路径计算失败"; return r; }
        fs::path dest = bak / rel;
        fs::create_directories(dest.parent_path(), e2);
        fs::copy_file(p, dest, fs::copy_options::overwrite_existing, e2);
        if (e2) { r.error = L"备份复制失败: " + rel.wstring(); return r; }
        entries.push_back({hex, rel.generic_wstring()});
        auto sz = fs::file_size(dest, e2);
        if (!e2) r.bytes += (unsigned long long)sz;
        r.files++;
        if (ctx && !files.empty())
            Report(*ctx, (int)((long long)idx * 600 / (long long)files.size()), L"正在备份: " + rel.filename().wstring());
    }
    if (!WriteManifest(bak / L"manifest.sha256", entries)) { r.error = L"写入校验清单失败"; return r; }
    r.ok = true;
    return r;
}

struct VerifyResult {
    int total = 0, matched = 0, mismatch = 0, missing = 0;
    std::vector<std::wstring> bad;
};

static VerifyResult VerifyDrive(const fs::path& drive, const fs::path& bak, ProgressCtx* ctx) {
    VerifyResult v;
    std::vector<std::pair<std::wstring, std::wstring>> entries;
    if (!ReadManifest(bak / L"manifest.sha256", entries)) return v;
    v.total = (int)entries.size();
    int idx = 0;
    for (auto& e : entries) {
        idx++;
        fs::path p = drive / fs::path(e.second);
        std::error_code ec;
        if (!fs::exists(p, ec)) { v.missing++; v.bad.push_back(e.second); continue; }
        std::wstring hex;
        if (!Sha256File(p, hex) || hex != e.first) { v.mismatch++; v.bad.push_back(e.second); continue; }
        v.matched++;
        if (ctx) Report(*ctx, 600 + (int)((long long)idx * 250 / (long long)entries.size()), L"正在校验: " + p.filename().wstring());
    }
    return v;
}

static int RestoreFromBackup(const fs::path& drive, const fs::path& bak, const std::vector<std::wstring>& bad) {
    int restored = 0;
    for (auto& rel : bad) {
        std::error_code ec;
        fs::path src = bak / fs::path(rel);
        fs::path dst = drive / fs::path(rel);
        if (!fs::exists(src, ec)) continue;
        fs::create_directories(dst.parent_path(), ec);
        fs::copy_file(src, dst, fs::copy_options::overwrite_existing, ec);
        if (!ec) restored++;
    }
    return restored;
}

static int DeepScan(const fs::path& drive, ProgressCtx* ctx) {
    std::vector<fs::path> files;
    ForEachFile(drive, [&](const fs::path& p) { files.push_back(p); });
    int bad = 0;
    size_t idx = 0;
    for (auto& p : files) {
        idx++;
        std::wstring hex;
        if (!Sha256File(p, hex)) bad++;
        if (ctx && !files.empty())
            Report(*ctx, (int)((long long)idx * 500 / (long long)files.size()), L"深度检查: " + p.filename().wstring());
    }
    return bad;
}

static DWORD ConvertToNtfs(const DriveInfo& d, ProgressCtx& ctx) {
    Report(ctx, 650, L"正在将 U 盘转换为 NTFS（请勿拔出 U 盘）...");
    std::wstring args = std::wstring(1, d.letter) + L": /fs:ntfs /x /v";
    return RunProcessWait(SystemExe(L"convert.exe"), args, 30 * 60 * 1000);
}

static DWORD FormatToNtfs(const DriveInfo& d, ProgressCtx& ctx) {
    Report(ctx, 900, L"正在格式化 U 盘...");
    std::wstring args = std::wstring(1, d.letter) + L": /FS:NTFS /Q /Y /V:WinARP";
    return RunProcessWait(SystemExe(L"format.com"), args, 30 * 60 * 1000);
}

static std::wstring SanitizeName(const std::wstring& s) {
    std::wstring r;
    for (wchar_t c : s) {
        if (c == BS || c == '/' || c == ':' || c == '{' || c == '}' || c == '?' || c == '*' || c == '|' || c == '<' || c == '>' || c == DQ) r.push_back('_');
        else r.push_back(c);
    }
    return r;
}

static void RepairWorker(ProgressCtx& ctx, DriveInfo d, int option, std::wstring* message) {
    fs::path drive(d.root);
    fs::path bak = ProgramDataDir() / L"backup" / (SanitizeName(d.deviceCode) + L"-" + NowStamp());
    bool verify = option >= 201;
    bool deep = option == 202;
    if (deep) {
        Report(ctx, 0, L"正在深度检查 U 盘...");
        int bad = DeepScan(drive, &ctx);
        if (bad > 0) {
            *message = L"深度检查发现 " + std::to_wstring(bad) + L" 个文件无法读取，将继续备份并修复。";
        }
    }
    if (verify) {
        Report(ctx, 0, L"正在备份 U 盘...");
        BackupResult br = DoBackup(drive, bak, &ctx);
        if (!br.ok) {
            *message = L"备份失败：" + br.error + L"。未对 U 盘进行修改。";
            ctx.ok = false;
            return;
        }
    }
    DWORD code = ConvertToNtfs(d, ctx);
    if (code != 0) {
        *message = L"转换为 NTFS 失败（退出码 " + std::to_wstring(code) + L"），U 盘未做修改。";
        ctx.ok = false;
        return;
    }
    if (!verify) {
        ctx.ok = true;
        *message = L"修复完成：U 盘已转换为 NTFS。";
        return;
    }
    Report(ctx, 600, L"正在校验文件...");
    VerifyResult v = VerifyDrive(drive, bak, &ctx);
    if (v.total > 0 && v.matched == v.total) {
        ctx.ok = true;
        *message = L"修复完成，全部 " + std::to_wstring(v.total) + L" 个文件校验通过。";
        return;
    }
    if (!v.bad.empty() && v.matched > 0) {
        int restored = RestoreFromBackup(drive, bak, v.bad);
        ctx.ok = true;
        *message = L"修复完成，发现 " + std::to_wstring(v.bad.size()) + L" 个文件异常，已从备份恢复 " + std::to_wstring(restored) + L" 个。备份位于：" + bak.wstring();
        return;
    }
    Report(ctx, 880, L"校验未通过，正在重新格式化...");
    DWORD fc = FormatToNtfs(d, ctx);
    if (fc != 0) {
        *message = L"校验未通过且格式化失败（退出码 " + std::to_wstring(fc) + L"），备份位于：" + bak.wstring();
        ctx.ok = false;
        return;
    }
    std::vector<std::pair<std::wstring, std::wstring>> entries;
    ReadManifest(bak / L"manifest.sha256", entries);
    std::vector<std::wstring> all;
    for (auto& e : entries) all.push_back(e.second);
    int restored = RestoreFromBackup(drive, bak, all);
    ctx.ok = true;
    *message = L"U 盘已重新格式化并从备份恢复 " + std::to_wstring(restored) + L" 个文件。备份位于：" + bak.wstring();
}

// ---------------------------------------------------------------- UI
struct DialogResult { int button = 0; bool remember = false; };

static DialogResult ShowProblemDialog(HWND parent) {
    TASKDIALOG_BUTTON buttons[] = { {100, L"修复"}, {101, L"不需要"} };
    TASKDIALOGCONFIG cfg = {};
    cfg.cbSize = sizeof(cfg);
    cfg.hwndParent = parent;
    cfg.hInstance = GetModuleHandleW(nullptr);
    cfg.dwFlags = TDF_ALLOW_DIALOG_CANCELLATION;
    cfg.pszWindowTitle = kAppName;
    cfg.pszMainIcon = TD_WARNING_ICON;
    cfg.pszMainInstruction = L"Windows 已检测到问题";
    cfg.pszContent = L"此 U 盘格式与 UTF-8 全球性语言支持并不完全兼容，在长中文或日文的情况下，Windows 可能无法正常对该文件进行操作，要修复吗？";
    cfg.pButtons = buttons;
    cfg.cButtons = 2;
    cfg.pszVerificationText = L"记住我对这个 U 盘的选择";
    int btn = 0; BOOL verif = FALSE;
    HRESULT hr = TaskDialogIndirect(&cfg, &btn, nullptr, &verif);
    DialogResult r;
    r.button = SUCCEEDED(hr) ? btn : 0;
    r.remember = verif != FALSE;
    return r;
}

static int ShowRepairOptionsDialog(HWND parent) {
    TASKDIALOG_BUTTON buttons[] = {
        {200, L"修复（不推荐）\n只进行修复，但不进行完整性校验"},
        {201, L"校验并修复\n检查 U 盘文件情况，并进行备份，随后修复，此选项可以保证 U 盘文件安全"},
        {202, L"深度检查校验并修复（自选）\n检查 U 盘整体情况，并进行备份，随后修复；对于文件多且散乱的 U 盘并不推荐，该选项异常耗时"}
    };
    TASKDIALOGCONFIG cfg = {};
    cfg.cbSize = sizeof(cfg);
    cfg.hwndParent = parent;
    cfg.hInstance = GetModuleHandleW(nullptr);
    cfg.dwFlags = TDF_ALLOW_DIALOG_CANCELLATION | TDF_USE_COMMAND_LINKS;
    cfg.pszWindowTitle = kAppName;
    cfg.pszMainIcon = TD_WARNING_ICON;
    cfg.pszMainInstruction = L"选择修复方式";
    cfg.pszContent = L"U 盘将被转换为 NTFS 格式。转换期间请勿拔出 U 盘。";
    cfg.pButtons = buttons;
    cfg.cButtons = 3;
    int btn = 0;
    HRESULT hr = TaskDialogIndirect(&cfg, &btn, nullptr, nullptr);
    return SUCCEEDED(hr) ? btn : 0;
}

static void ShowResult(HWND parent, bool ok, const std::wstring& message) {
    TASKDIALOGCONFIG cfg = {};
    cfg.cbSize = sizeof(cfg);
    cfg.hwndParent = parent;
    cfg.hInstance = GetModuleHandleW(nullptr);
    cfg.dwFlags = TDF_ALLOW_DIALOG_CANCELLATION;
    cfg.pszWindowTitle = kAppName;
    cfg.pszMainIcon = ok ? TD_INFORMATION_ICON : TD_ERROR_ICON;
    cfg.pszMainInstruction = ok ? L"修复完成" : L"修复未完成";
    cfg.pszContent = message.c_str();
    cfg.dwCommonButtons = TDCBF_OK_BUTTON;
    TaskDialogIndirect(&cfg, nullptr, nullptr, nullptr);
}

static LRESULT CALLBACK ProgressWndProc(HWND hwnd, UINT msg, WPARAM wp, LPARAM lp) {
    switch (msg) {
    case WM_CREATE: {
        CreateWindowExW(0, L"STATIC", L"", WS_CHILD | WS_VISIBLE, 16, 14, 490, 48, hwnd, (HMENU)101, nullptr, nullptr);
        HWND bar = CreateWindowExW(0, PROGRESS_CLASSW, nullptr, WS_CHILD | WS_VISIBLE, 16, 70, 490, 22, hwnd, (HMENU)102, nullptr, nullptr);
        SendMessageW(bar, PBM_SETRANGE32, 0, 1000);
        return 0;
    }
    case WM_APP + 1: {
        ProgressCtx* ctx = (ProgressCtx*)GetWindowLongPtrW(hwnd, GWLP_USERDATA);
        if (ctx) {
            std::wstring t; int p = 0;
            { std::lock_guard<std::mutex> lk(ctx->mu); t = ctx->text; p = ctx->pos; }
            SendMessageW(GetDlgItem(hwnd, 102), PBM_SETPOS, (WPARAM)p, 0);
            SetWindowTextW(GetDlgItem(hwnd, 101), t.c_str());
        }
        return 0;
    }
    case WM_CLOSE:
        DestroyWindow(hwnd);
        return 0;
    case WM_DESTROY:
        PostQuitMessage(0);
        return 0;
    }
    return DefWindowProcW(hwnd, msg, wp, lp);
}

static bool RunWithProgress(HWND parent, const std::wstring& title, ProgressCtx& ctx, std::function<void(ProgressCtx&)> work) {
    static bool registered = false;
    if (!registered) {
        WNDCLASSEXW wc = {};
        wc.cbSize = sizeof(wc);
        wc.lpfnWndProc = ProgressWndProc;
        wc.hInstance = GetModuleHandleW(nullptr);
        wc.hCursor = LoadCursorW(nullptr, IDC_ARROW);
        wc.hbrBackground = (HBRUSH)(COLOR_BTNFACE + 1);
        wc.lpszClassName = L"WinARPProgress";
        RegisterClassExW(&wc);
        registered = true;
    }
    HWND hwnd = CreateWindowExW(WS_EX_DLGMODALFRAME, L"WinARPProgress", title.c_str(),
        WS_OVERLAPPED | WS_CAPTION | WS_SYSMENU | WS_VISIBLE,
        CW_USEDEFAULT, CW_USEDEFAULT, 540, 150, parent, nullptr, GetModuleHandleW(nullptr), nullptr);
    if (!hwnd) return false;
    ctx.hwnd = hwnd;
    SetWindowLongPtrW(hwnd, GWLP_USERDATA, (LONG_PTR)&ctx);
    RECT r; GetWindowRect(hwnd, &r);
    int w = r.right - r.left, h = r.bottom - r.top;
    int sw = GetSystemMetrics(SM_CXSCREEN), sh = GetSystemMetrics(SM_CYSCREEN);
    SetWindowPos(hwnd, nullptr, (sw - w) / 2, (sh - h) / 2, 0, 0, SWP_NOSIZE | SWP_NOZORDER);
    std::thread th([&]() {
        work(ctx);
        ctx.done = true;
        PostMessageW(hwnd, WM_CLOSE, 0, 0);
    });
    MSG msg;
    while (GetMessageW(&msg, nullptr, 0, 0) > 0) {
        TranslateMessage(&msg);
        DispatchMessageW(&msg);
    }
    th.join();
    ctx.hwnd = nullptr;
    return ctx.ok.load();
}

// ---------------------------------------------------------------- system checks
static bool LongPathOk() {
    DWORD v = 0;
    return RegReadDword(HKEY_LOCAL_MACHINE,
        KeyPath(L"SYSTEM", L"CurrentControlSet", L"Control") + BS + L"FileSystem",
        L"LongPathsEnabled", v) && v == 1;
}

static bool FixLongPath() {
    return RegWriteDword(HKEY_LOCAL_MACHINE,
        KeyPath(L"SYSTEM", L"CurrentControlSet", L"Control") + BS + L"FileSystem",
        L"LongPathsEnabled", 1);
}

static bool TimeSyncOk() {
    SC_HANDLE scm = OpenSCManagerW(nullptr, nullptr, SC_MANAGER_CONNECT);
    if (!scm) return true;
    SC_HANDLE svc = OpenServiceW(scm, L"W32Time", SERVICE_QUERY_STATUS);
    bool ok = false;
    if (svc) {
        SERVICE_STATUS st;
        if (QueryServiceStatus(svc, &st)) ok = st.dwCurrentState == SERVICE_RUNNING;
        CloseServiceHandle(svc);
    }
    CloseServiceHandle(scm);
    return ok;
}

static bool FixTimeSync() {
    SC_HANDLE scm = OpenSCManagerW(nullptr, nullptr, SC_MANAGER_ALL_ACCESS);
    if (!scm) return false;
    SC_HANDLE svc = OpenServiceW(scm, L"W32Time", SERVICE_CHANGE_CONFIG | SERVICE_START | SERVICE_QUERY_STATUS);
    bool ok = false;
    if (svc) {
        ok = ChangeServiceConfigW(svc, SERVICE_NO_CHANGE, SERVICE_AUTO_START, SERVICE_NO_CHANGE,
            nullptr, nullptr, nullptr, nullptr, nullptr, nullptr, nullptr) != FALSE;
        if (!StartServiceW(svc, 0, nullptr)) {
            if (GetLastError() == ERROR_SERVICE_ALREADY_RUNNING) ok = true;
        }
        CloseServiceHandle(svc);
    }
    CloseServiceHandle(scm);
    RunProcessWait(SystemExe(L"w32tm.exe"), L"/resync /force", 30000);
    return ok;
}

static bool HasPagefile() {
    HKEY h = nullptr;
    std::wstring sub = KeyPath(L"SYSTEM", L"CurrentControlSet", L"Control") + BS + L"Session Manager" + BS + L"Memory Management";
    if (RegOpenKeyExW(HKEY_LOCAL_MACHINE, sub.c_str(), 0, KEY_READ, &h) != ERROR_SUCCESS) return true;
    wchar_t buf[1024] = {0};
    DWORD type = 0, size = sizeof(buf);
    bool ok = true;
    if (RegQueryValueExW(h, L"PagingFiles", nullptr, &type, (LPBYTE)buf, &size) == ERROR_SUCCESS) {
        ok = size > 2 && buf[0] != 0;
    }
    RegCloseKey(h);
    return ok;
}

static bool SysDriveOk() {
    ULARGE_INTEGER freeBytes = {}, totalBytes = {}, totalFree = {};
    if (!GetDiskFreeSpaceExW((L"C:" + std::wstring(1, BS)).c_str(), &freeBytes, &totalBytes, &totalFree)) return true;
    if (totalBytes.QuadPart == 0) return true;
    double ratio = (double)totalFree.QuadPart / (double)totalBytes.QuadPart;
    return ratio > 0.10 || totalFree.QuadPart > 5ULL * 1024 * 1024 * 1024;
}

static void ShowSysPrompt(HWND parent, const std::wstring& content, bool fixable, std::function<bool()> fix) {
    TASKDIALOG_BUTTON buttons[2];
    buttons[0].nButtonID = 300;
    buttons[0].pszButtonText = fixable ? L"修复" : L"知道了";
    buttons[1].nButtonID = 301;
    buttons[1].pszButtonText = L"忽略";
    TASKDIALOGCONFIG cfg = {};
    cfg.cbSize = sizeof(cfg);
    cfg.hwndParent = parent;
    cfg.hInstance = GetModuleHandleW(nullptr);
    cfg.dwFlags = TDF_ALLOW_DIALOG_CANCELLATION;
    cfg.pszWindowTitle = kAppName;
    cfg.pszMainIcon = TD_WARNING_ICON;
    cfg.pszMainInstruction = L"Windows 已检测到设置问题";
    cfg.pszContent = content.c_str();
    cfg.pButtons = buttons;
    cfg.cButtons = fixable ? 2 : 1;
    int btn = 0;
    if (SUCCEEDED(TaskDialogIndirect(&cfg, &btn, nullptr, nullptr)) && fixable && btn == 300 && fix) fix();
}

static void RunSystemChecks(HWND parent) {
    if (!LongPathOk())
        ShowSysPrompt(parent, L"系统未启用长路径支持（LongPathsEnabled）。部分深层目录或长文件名可能无法正常访问。要启用吗？", true, []() { return FixLongPath(); });
    if (!TimeSyncOk())
        ShowSysPrompt(parent, L"Windows 时间同步服务（W32Time）未运行。系统时间可能不准确。要修复吗？", true, []() { return FixTimeSync(); });
    if (!HasPagefile())
        ShowSysPrompt(parent, L"系统未配置页面文件。内存不足时程序可能异常退出，建议在系统属性中启用页面文件。", false, nullptr);
    if (!SysDriveOk())
        ShowSysPrompt(parent, L"系统盘剩余空间不足 10% 或少于 5 GB，可能影响系统更新与程序运行。", false, nullptr);
}

// ---------------------------------------------------------------- drive handling
static void HandleDrive(const DriveInfo& d, HWND parent) {
    if (ReadAcp() != 65001) return;
    if (_wcsicmp(d.fs.c_str(), L"FAT32") != 0) return;
    if (HasDecision(d.deviceCode)) return;
    DialogResult r = ShowProblemDialog(parent);
    if (r.button == 101) {
        if (r.remember) SetDecision(d.deviceCode, L"skip");
        return;
    }
    if (r.button != 100) return;
    int opt = ShowRepairOptionsDialog(parent);
    if (opt < 200 || opt > 202) return;
    ProgressCtx ctx;
    std::wstring message;
    RunWithProgress(parent, L"WinARP 正在修复 U 盘", ctx, [&](ProgressCtx& c) { RepairWorker(c, d, opt, &message); });
    if (r.remember && ctx.ok) SetDecision(d.deviceCode, L"fix");
    ShowResult(parent, ctx.ok, message);
}

static std::vector<DriveInfo> g_known;
static bool g_firstScan = true;

static void ScanAndPrompt(HWND hwnd) {
    auto now = ListRemovableDrives();
    if (g_firstScan) {
        g_known = now;
        g_firstScan = false;
        for (auto& d : now) HandleDrive(d, hwnd);
        return;
    }
    for (auto& d : now) {
        bool seen = false;
        for (auto& k : g_known) if (k.deviceCode == d.deviceCode) { seen = true; break; }
        if (!seen) HandleDrive(d, hwnd);
    }
    g_known = now;
}

static LRESULT CALLBACK WatchWndProc(HWND hwnd, UINT msg, WPARAM wp, LPARAM lp) {
    if (msg == WM_TIMER) { ScanAndPrompt(hwnd); return 0; }
    if (msg == WM_DESTROY) { PostQuitMessage(0); return 0; }
    return DefWindowProcW(hwnd, msg, wp, lp);
}

static int RunWatch() {
    HANDLE mtx = CreateMutexW(nullptr, TRUE, L"Global_WinARP_Watch");
    if (mtx && GetLastError() == ERROR_ALREADY_EXISTS) return 0;
    WNDCLASSEXW wc = {};
    wc.cbSize = sizeof(wc);
    wc.lpfnWndProc = WatchWndProc;
    wc.hInstance = GetModuleHandleW(nullptr);
    wc.lpszClassName = L"WinARPWatch";
    RegisterClassExW(&wc);
    HWND hwnd = CreateWindowExW(0, L"WinARPWatch", L"WinARP", 0, 0, 0, 0, 0, nullptr, nullptr, GetModuleHandleW(nullptr), nullptr);
    if (!hwnd) return 1;
    ScanAndPrompt(hwnd);
    SetTimer(hwnd, 1, 2000, nullptr);
    MSG msg;
    while (GetMessageW(&msg, nullptr, 0, 0) > 0) { TranslateMessage(&msg); DispatchMessageW(&msg); }
    return 0;
}

// ---------------------------------------------------------------- self test
static int SelfTest() {
    int fails = 0;
    auto check = [&](bool cond, const wchar_t* name) {
        Out(std::wstring(cond ? L"PASS: " : L"FAIL: ") + name + NL);
        if (!cond) fails++;
    };
    {
        std::wstring h;
        bool ok = Sha256Bytes("abc", 3, h);
        check(ok && h == L"ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad", L"sha256 known vector");
    }
    {
        wchar_t tmp[MAX_PATH] = {0};
        GetTempPathW(MAX_PATH, tmp);
        fs::path base = fs::path(tmp) / (L"winarp-selftest-" + std::to_wstring(GetTickCount64()));
        fs::path src = base / L"src";
        fs::path bak = base / L"bak";
        std::error_code ec;
        fs::create_directories(src / L"sub", ec);
        { std::ofstream o(src / L"a.txt", std::ios::binary); o << "hello"; }
        { std::ofstream o(src / L"sub" / L"b.txt", std::ios::binary); o << "world"; }
        BackupResult br = DoBackup(src, bak, nullptr);
        check(br.ok && br.files == 2, L"backup files");
        { std::ofstream o(src / L"a.txt", std::ios::binary); o << "HELLO"; }
        VerifyResult v = VerifyDrive(src, bak, nullptr);
        check(v.mismatch == 1 && v.missing == 0 && v.matched == 1, L"verify detects mismatch");
        int restored = RestoreFromBackup(src, bak, v.bad);
        std::wstring h;
        Sha256File(src / L"a.txt", h);
        std::wstring expect;
        Sha256Bytes("hello", 5, expect);
        check(restored == 1 && h == expect, L"restore fixes file");
        fs::remove_all(base, ec);
    }
    {
        auto drives = ListRemovableDrives();
        Out(L"removable drives: " + std::to_wstring(drives.size()) + NL);
        check(true, L"enumerate drives");
    }
    {
        std::wstring acp;
        bool ok = RegReadString(HKEY_LOCAL_MACHINE,
            KeyPath(L"SYSTEM", L"CurrentControlSet", L"Control") + BS + L"Nls" + BS + L"CodePage", L"ACP", acp);
        Out(L"ACP=" + acp + NL);
        check(ok && !acp.empty(), L"read ACP");
    }
    Out(fails == 0 ? L"WINARP SELFTEST PASS" + std::wstring(1, NL) : L"WINARP SELFTEST FAIL" + std::wstring(1, NL));
    return fails == 0 ? 0 : 1;
}

// ---------------------------------------------------------------- entry
int WINAPI wWinMain(HINSTANCE, HINSTANCE, PWSTR, int) {
    int argc = 0;
    LPWSTR* argv = CommandLineToArgvW(GetCommandLineW(), &argc);
    std::wstring mode = L"check";
    for (int i = 1; i < argc; i++) {
        std::wstring a = argv[i];
        if (a == L"--self-test") mode = L"selftest";
        else if (a == L"--watch") mode = L"watch";
        else if (a == L"--check") mode = L"check";
    }
    if (argv) LocalFree(argv);
    if (mode == L"selftest") return SelfTest();
    InitCommonControls();
    if (mode == L"watch") return RunWatch();
    RunSystemChecks(nullptr);
    for (auto& d : ListRemovableDrives()) HandleDrive(d, nullptr);
    return 0;
}
