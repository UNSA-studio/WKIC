// ---------------------------------------------------------------- extra system checks
static bool IsAdminProcess() {
    BOOL isAdmin = FALSE;
    SID_IDENTIFIER_AUTHORITY nt = SECURITY_NT_AUTHORITY;
    PSID group = nullptr;
    if (AllocateAndInitializeSid(&nt, 2, SECURITY_BUILTIN_DOMAIN_RID, DOMAIN_ALIAS_RID_ADMINS, 0, 0, 0, 0, 0, 0, &group)) {
        CheckTokenMembership(nullptr, group, &isAdmin);
        FreeSid(group);
    }
    return isAdmin != FALSE;
}

static std::wstring Bs(const std::wstring& s) {
    std::wstring out;
    for (wchar_t c : s) { if (c == L'/') out.push_back(BS); else out.push_back(c); }
    return out;
}

static bool DefenderDisabled() {
    SC_HANDLE scm = OpenSCManagerW(nullptr, nullptr, SC_MANAGER_CONNECT);
    if (!scm) return false;
    SC_HANDLE svc = OpenServiceW(scm, L"WinDefend", SERVICE_QUERY_CONFIG);
    bool disabled = false;
    if (svc) {
        DWORD need = 0;
        QueryServiceConfigW(svc, nullptr, 0, &need);
        if (need > 0) {
            SERVICE_QUERY_SERVICE_CONFIG* cfg = (SERVICE_QUERY_SERVICE_CONFIG*)malloc(need);
            if (cfg && QueryServiceConfigW(svc, cfg, need, &need)) {
                disabled = cfg->dwStartType == SERVICE_DISABLED;
            }
            free(cfg);
        }
        CloseServiceHandle(svc);
    }
    CloseServiceHandle(scm);
    return disabled;
}

static bool SetServiceStart(const wchar_t* name, DWORD startType) {
    SC_HANDLE scm = OpenSCManagerW(nullptr, nullptr, SC_MANAGER_CONNECT);
    if (!scm) return false;
    SC_HANDLE svc = OpenServiceW(scm, name, SERVICE_CHANGE_CONFIG | SERVICE_START | SERVICE_QUERY_STATUS);
    bool ok = false;
    if (svc) {
        ok = ChangeServiceConfigW(svc, SERVICE_NO_CHANGE, startType, SERVICE_NO_CHANGE,
            nullptr, nullptr, nullptr, nullptr, nullptr, nullptr, nullptr) != FALSE;
        if (!StartServiceW(svc, 0, nullptr)) {
            if (GetLastError() == ERROR_SERVICE_ALREADY_RUNNING) ok = true;
        }
        CloseServiceHandle(svc);
    }
    CloseServiceHandle(scm);
    return ok;
}

static bool ServiceRunning(const wchar_t* name) {
    SC_HANDLE scm = OpenSCManagerW(nullptr, nullptr, SC_MANAGER_CONNECT);
    if (!scm) return true;
    SC_HANDLE svc = OpenServiceW(scm, name, SERVICE_QUERY_STATUS);
    bool running = true;
    if (svc) {
        SERVICE_STATUS st;
        if (QueryServiceStatus(svc, &st)) running = st.dwCurrentState == SERVICE_RUNNING;
        CloseServiceHandle(svc);
    }
    CloseServiceHandle(scm);
    return running;
}

static bool UacEnabled() {
    DWORD v = 1;
    return RegReadDword(HKEY_LOCAL_MACHINE, Bs(L"SOFTWARE/Microsoft/Windows/CurrentVersion/Policies/System"), L"EnableLUA", v) && v == 1;
}

static bool FixUac() {
    return RegWriteDword(HKEY_LOCAL_MACHINE, Bs(L"SOFTWARE/Microsoft/Windows/CurrentVersion/Policies/System"), L"EnableLUA", 1);
}

static bool PagefileTooSmall() {
    HKEY h = nullptr;
    std::wstring sub = KeyPath(L"SYSTEM", L"CurrentControlSet", L"Control") + BS + L"Session Manager" + BS + L"Memory Management";
    if (RegOpenKeyExW(HKEY_LOCAL_MACHINE, sub.c_str(), 0, KEY_READ, &h) != ERROR_SUCCESS) return false;
    wchar_t buf[2048] = {0};
    DWORD type = 0, size = sizeof(buf);
    bool small = false;
    if (RegQueryValueExW(h, L"PagingFiles", nullptr, &type, (LPBYTE)buf, &size) == ERROR_SUCCESS) {
        std::wstring v(buf);
        auto p = v.find(L" ");
        if (p != std::wstring::npos) {
            DWORD mb = (DWORD)_wtoi(v.substr(p + 1).c_str());
            if (mb > 0 && mb < 512) small = true;
        }
    }
    RegCloseKey(h);
    return small;
}


static bool WifiServiceOk() {
    return ServiceRunning(L"WlanSvc");
}

static bool FixWifiService() {
    return SetServiceStart(L"WlanSvc", SERVICE_AUTO_START);
}

static bool BITSDisabled() {
    SC_HANDLE scm = OpenSCManagerW(nullptr, nullptr, SC_MANAGER_CONNECT);
    if (!scm) return false;
    SC_HANDLE svc = OpenServiceW(scm, L"BITS", SERVICE_QUERY_CONFIG);
    bool disabled = false;
    if (svc) {
        DWORD need = 0;
        QueryServiceConfigW(svc, nullptr, 0, &need);
        if (need > 0) {
            SERVICE_QUERY_SERVICE_CONFIG* cfg = (SERVICE_QUERY_SERVICE_CONFIG*)malloc(need);
            if (cfg && QueryServiceConfigW(svc, cfg, need, &need)) disabled = cfg->dwStartType == SERVICE_DISABLED;
            free(cfg);
        }
        CloseServiceHandle(svc);
    }
    CloseServiceHandle(scm);
    return disabled;
}

static bool AudioServiceOk() {
    return ServiceRunning(L"Audiosrv");
}

static bool FixAudioService() {
    return SetServiceStart(L"Audiosrv", SERVICE_AUTO_START);
}

static bool PrintSpoolerOff() {
    return !ServiceRunning(L"Spooler");
}


static void RunSystemChecks(HWND parent) {
    if (!IsAdminProcess()) {
        ShowSysPrompt(parent, L"WinARP 当前未以管理员身份运行，部分系统设置无法读取或修复。请右键“以管理员身份运行”。", false, nullptr);
    }
    if (!LongPathOk())
        ShowSysPrompt(parent, L"系统未启用长路径支持（LongPathsEnabled）。部分深层目录或长文件名可能无法正常访问。要启用吗？", true, []() { return FixLongPath(); });
    if (!TimeSyncOk())
        ShowSysPrompt(parent, L"Windows 时间同步服务（W32Time）未运行。系统时间可能不准确，可能导致网页证书错误、更新失败。要修复吗？", true, []() { return FixTimeSync(); });
    if (!HasPagefile())
        ShowSysPrompt(parent, L"系统未配置页面文件。内存不足时程序可能异常退出。建议在系统属性中启用页面文件。", false, nullptr);
    if (PagefileTooSmall())
        ShowSysPrompt(parent, L"系统页面文件小于 512 MB，运行大型程序时容易内存不足。建议在系统属性中调整为“自动管理”或至少 2048 MB。", false, nullptr);
    if (!SysDriveOk())
        ShowSysPrompt(parent, L"系统盘剩余空间不足 10% 或少于 5 GB，可能影响系统更新与程序运行。建议清理磁盘。", false, nullptr);
    if (DefenderDisabled())
        ShowSysPrompt(parent, L"Microsoft Defender 防病毒服务（WinDefend）被禁用。系统将失去实时防护。要重新启用吗？", true, []() { return SetServiceStart(L"WinDefend", SERVICE_AUTO_START); });
    if (!UacEnabled())
        ShowSysPrompt(parent, L"用户账户控制（UAC）已被关闭。这会降低系统安全性，部分现代应用可能拒绝运行。要重新启用吗？", true, []() { return FixUac(); });
    if (!ServiceRunning(L"MpsSvc"))
        ShowSysPrompt(parent, L"Windows 防火墙服务（MpsSvc）未运行。系统将无法拦截网络攻击。要启动吗？", true, []() { return SetServiceStart(L"MpsSvc", SERVICE_AUTO_START); });
    if (!WifiServiceOk())
        ShowSysPrompt(parent, L"无线网络自动配置服务（WlanSvc）未运行，Wi-Fi 可能无法使用。要修复吗？", true, []() { return FixWifiService(); });
    if (!AudioServiceOk())
        ShowSysPrompt(parent, L"Windows 音频服务（Audiosrv）未运行，系统可能没有声音。要修复吗？", true, []() { return FixAudioService(); });
    if (PrintSpoolerOff())
        ShowSysPrompt(parent, L"打印后台处理服务（Spooler）未运行，连接打印机可能失败。如需使用打印机，请在服务中启动它。", false, nullptr);
    if (BITSDisabled())
        ShowSysPrompt(parent, L"后台智能传输服务（BITS）被禁用，Windows 更新和部分下载可能无法正常工作。要重新启用吗？", true, []() { return SetServiceStart(L"BITS", SERVICE_AUTO_START); });
}
