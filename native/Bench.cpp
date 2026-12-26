#include <windows.h>
#include <d3d11.h>
#include <d3dcompiler.h>
#include <dxgi.h>
#include <DirectXMath.h>
#include <wrl/client.h>
#include <chrono>
#include <cstdio>
#include <iterator>
#include <thread>
#include "Cpu.h"
#include "Bunny.h"
#include "Samples.h"

namespace {
using Microsoft::WRL::ComPtr;
using Clock = std::chrono::steady_clock;
using Callback = int(__cdecl*)(int);
constexpr UINT width = 960, height = 540, spriteCount = 8192, elements = 1 << 20;
struct Cancelled {};
struct Result {
    double seconds;
    uint64_t iterations;
    wchar_t adapter[128];
    wchar_t error[512];
};
void check(HRESULT hr, const char* operation) {
    if (SUCCEEDED(hr)) return;
    char details[160];
    sprintf_s(details, "%s (HRESULT 0x%08X)", operation, static_cast<unsigned>(hr));
    throw std::runtime_error(details);
}
void poll(Callback callback, int elapsed) {
    if (callback(elapsed)) throw Cancelled{};
}
ComPtr<ID3DBlob> compile(const char* source, const char* entry, const char* profile) {
    ComPtr<ID3DBlob> blob, errors;
    auto hr = D3DCompile(source, std::strlen(source), nullptr, nullptr, nullptr, entry, profile,
        D3DCOMPILE_ENABLE_STRICTNESS | D3DCOMPILE_OPTIMIZATION_LEVEL3, 0, &blob, &errors);
    if (FAILED(hr) && errors) throw std::runtime_error(static_cast<const char*>(errors->GetBufferPointer()));
    check(hr, entry);
    return blob;
}

// Render completely off screen: VSync and window size must not affect the workload.
struct Device {
    ComPtr<ID3D11Device> dev;
    ComPtr<ID3D11DeviceContext> context;
    ComPtr<ID3D11Query> completed;
    Device(bool warp, Result& result) {
        D3D_FEATURE_LEVEL requested = D3D_FEATURE_LEVEL_11_0;
        check(D3D11CreateDevice(nullptr, warp ? D3D_DRIVER_TYPE_WARP : D3D_DRIVER_TYPE_HARDWARE,
            nullptr, 0, &requested, 1, D3D11_SDK_VERSION, &dev, nullptr, &context), "D3D11 feature level 11_0");
        ComPtr<IDXGIDevice> dxgi;
        ComPtr<IDXGIAdapter> adapter;
        ComPtr<IDXGIAdapter1> info;
        check(dev.As(&dxgi), "DXGI device");
        check(dxgi->GetAdapter(&adapter), "DXGI adapter");
        check(adapter.As(&info), "DXGI adapter info");
        DXGI_ADAPTER_DESC1 desc{};
        check(info->GetDesc1(&desc), "DXGI description");
        if (!warp && (desc.Flags & DXGI_ADAPTER_FLAG_SOFTWARE))
            throw std::runtime_error("Software adapter rejected");
        wcsncpy_s(result.adapter, desc.Description, _TRUNCATE);
        D3D11_QUERY_DESC q{ D3D11_QUERY_EVENT, 0 };
        check(dev->CreateQuery(&q, &completed), "D3D11 completion query");
    }
    ComPtr<ID3D11Buffer> buffer(UINT bytes, UINT bind, const void* initial = nullptr, UINT stride = 0) {
        D3D11_BUFFER_DESC desc{};
        desc.ByteWidth = bytes;
        desc.BindFlags = bind;
        desc.StructureByteStride = stride;
        if (stride) desc.MiscFlags = D3D11_RESOURCE_MISC_BUFFER_STRUCTURED;
        if (!bind) { desc.Usage = D3D11_USAGE_STAGING; desc.CPUAccessFlags = D3D11_CPU_ACCESS_READ; }
        D3D11_SUBRESOURCE_DATA data{initial, 0, 0};
        ComPtr<ID3D11Buffer> resource;
        check(dev->CreateBuffer(&desc, initial ? &data : nullptr, &resource), "CreateBuffer");
        return resource;
    }
    // Count only batches whose final draw/dispatch has completed, not queued commands.
    void sync(Callback callback) {
        context->End(completed.Get());
        context->Flush();
        const auto deadline = Clock::now() + std::chrono::seconds(8);
        unsigned tries = 0;
        for (;;) {
            BOOL finished = FALSE;
            HRESULT hr = context->GetData(completed.Get(), &finished, sizeof(finished), D3D11_ASYNC_GETDATA_DONOTFLUSH);
            check(hr, "query completion");
            if (hr == S_OK && finished) return;
            if ((++tries % 64) == 0) {
                poll(callback, -1);
                if (Clock::now() > deadline) throw std::runtime_error("GPU timeout");
                std::this_thread::yield();
            }
        }
    }
};

struct Compute : Device {
    struct Pair { int i; float f; };
    ComPtr<ID3D11Buffer> output;
    Compute(bool warp, Result& result) : Device(warp, result) {
        auto code = compile(samples::add, "CSMain", "cs_5_0");
        ComPtr<ID3D11ComputeShader> shader;
        check(dev->CreateComputeShader(code->GetBufferPointer(), code->GetBufferSize(), nullptr, &shader), "CreateComputeShader");
        context->CSSetShader(shader.Get(), nullptr, 0);
        std::vector<Pair> data(elements);
        for (UINT slot = 0; slot < 2; ++slot) {
            for (UINT i = 0; i < elements; ++i)
                data[i] = { static_cast<int>(i + slot), static_cast<float>(i) * .25f + slot };
            auto input = buffer(elements * sizeof(Pair), D3D11_BIND_SHADER_RESOURCE, data.data(), sizeof(Pair));
            D3D11_SHADER_RESOURCE_VIEW_DESC desc{};
            desc.ViewDimension = D3D11_SRV_DIMENSION_BUFFER;
            desc.Buffer.NumElements = elements;
            ComPtr<ID3D11ShaderResourceView> resource;
            check(dev->CreateShaderResourceView(input.Get(), &desc, &resource), "CreateShaderResourceView");
            context->CSSetShaderResources(slot, 1, resource.GetAddressOf());
        }
        output = buffer(elements * sizeof(Pair), D3D11_BIND_UNORDERED_ACCESS, nullptr, sizeof(Pair));
        D3D11_UNORDERED_ACCESS_VIEW_DESC desc{};
        desc.ViewDimension = D3D11_UAV_DIMENSION_BUFFER;
        desc.Buffer.NumElements = elements;
        ComPtr<ID3D11UnorderedAccessView> view;
        check(dev->CreateUnorderedAccessView(output.Get(), &desc, &view), "CreateUnorderedAccessView");
        context->CSSetUnorderedAccessViews(0, 1, view.GetAddressOf(), nullptr);
    }
    void step() { context->Dispatch(elements / 256, 1, 1); }
    void validate() {
        auto readback = buffer(elements * sizeof(Pair), 0);
        context->CopyResource(readback.Get(), output.Get());
        D3D11_MAPPED_SUBRESOURCE map{};
        check(context->Map(readback.Get(), 0, D3D11_MAP_READ, 0, &map), "Read GPU output");
        auto values = static_cast<const Pair*>(map.pData);
        bool valid = true;
        for (int i = 0; i < static_cast<int>(elements); ++i) {
            if (values[i].i != 2 * i + 1 || values[i].f != i * .5f + 1) { valid = false; break; }
        }
        context->Unmap(readback.Get(), 0);
        if (!valid) throw std::runtime_error("GPU result mismatch");
    }
};

constexpr char spriteShaders[] = R"HLSL(
struct Vertex { float4 pos : SV_Position; float2 uv : TEXCOORD0; float3 color : COLOR; };
Vertex VS(float2 origin : POSITION, uint corner : SV_VertexID, uint index : SV_InstanceID) {
    Vertex v;
    float2 uv = float2(corner & 1, corner >> 1);
    v.pos = float4((origin + uv * 24) * float2(2.0 / 960, -2.0 / 540) + float2(-1, 1), 0, 1);
    v.uv = uv * 2 - 1;
    v.color = lerp(float3(.03,.57,.84), float3(.96,.53,.19), frac(float(index) * .617));
    return v;
}
float4 PS(Vertex v) : SV_Target {
    float d = dot(v.uv, v.uv);
    clip(1 - d);
    return float4(v.color * (1 - d * .5), 1);
}
)HLSL";

struct Graphics : Device {
    bool cubes;
    float angle = 0;
    std::vector<Bunny> bunnies;
    ComPtr<ID3D11Texture2D> image;
    ComPtr<ID3D11RenderTargetView> target;
    ComPtr<ID3D11DepthStencilView> depth;
    ComPtr<ID3D11Buffer> stream, matrices;
    struct Transforms { DirectX::XMFLOAT4X4 world, view, projection; };
    Graphics(bool warp, bool threeD, Result& result) : Device(warp, result), cubes(threeD) {
        D3D11_TEXTURE2D_DESC desc{};
        desc.Width = width; desc.Height = height;
        desc.ArraySize = desc.MipLevels = desc.SampleDesc.Count = 1;
        desc.Format = DXGI_FORMAT_B8G8R8A8_UNORM;
        desc.BindFlags = D3D11_BIND_RENDER_TARGET;
        check(dev->CreateTexture2D(&desc, nullptr, &image), "Offscreen color buffer");
        check(dev->CreateRenderTargetView(image.Get(), nullptr, &target), "Render target");
        const char* source = cubes ? samples::cubes : spriteShaders;
        auto vsCode = compile(source, "VS", "vs_5_0");
        auto psCode = compile(source, "PS", "ps_5_0");
        ComPtr<ID3D11VertexShader> vs;
        ComPtr<ID3D11PixelShader> ps;
        check(dev->CreateVertexShader(vsCode->GetBufferPointer(), vsCode->GetBufferSize(), nullptr, &vs), "Vertex shader");
        check(dev->CreatePixelShader(psCode->GetBufferPointer(), psCode->GetBufferSize(), nullptr, &ps), "Pixel shader");
        context->VSSetShader(vs.Get(), nullptr, 0);
        context->PSSetShader(ps.Get(), nullptr, 0);
        D3D11_INPUT_ELEMENT_DESC mesh[] = {
            {"POSITION",0,DXGI_FORMAT_R32G32B32_FLOAT,0,0,D3D11_INPUT_PER_VERTEX_DATA,0},
            {"COLOR",0,DXGI_FORMAT_R32G32B32A32_FLOAT,0,12,D3D11_INPUT_PER_VERTEX_DATA,0}
        };
        D3D11_INPUT_ELEMENT_DESC sprite = {"POSITION",0,DXGI_FORMAT_R32G32_FLOAT,0,0,D3D11_INPUT_PER_INSTANCE_DATA,1};
        ComPtr<ID3D11InputLayout> layout;
        check(dev->CreateInputLayout(cubes ? mesh : &sprite, cubes ? 2 : 1, vsCode->GetBufferPointer(), vsCode->GetBufferSize(), &layout), "Input layout");
        context->IASetInputLayout(layout.Get());
        if (cubes) {
            desc.Format = DXGI_FORMAT_D24_UNORM_S8_UINT;
            desc.BindFlags = D3D11_BIND_DEPTH_STENCIL;
            ComPtr<ID3D11Texture2D> z;
            check(dev->CreateTexture2D(&desc, nullptr, &z), "Depth buffer");
            check(dev->CreateDepthStencilView(z.Get(), nullptr, &depth), "Depth view");
            stream = buffer(sizeof(samples::vertices), D3D11_BIND_VERTEX_BUFFER, samples::vertices);
            auto indices = buffer(sizeof(samples::indices), D3D11_BIND_INDEX_BUFFER, samples::indices);
            context->IASetIndexBuffer(indices.Get(), DXGI_FORMAT_R16_UINT, 0);
            context->IASetPrimitiveTopology(D3D11_PRIMITIVE_TOPOLOGY_TRIANGLELIST);
            matrices = buffer(sizeof(Transforms), D3D11_BIND_CONSTANT_BUFFER);
            context->VSSetConstantBuffers(0, 1, matrices.GetAddressOf());
        } else {
            uint32_t seed = 137;
            auto random = [&]() { seed = seed * 1664525u + 1013904223u; return float(seed >> 8) / 16777216.f; };
            for (UINT i = 0; i < spriteCount; ++i)
                bunnies.push_back({{random()*width - 12, random()*height - 12}, {random()*8 - 4, random()*8 - 4}});
            stream = buffer(sizeof(Bunny) * spriteCount, D3D11_BIND_VERTEX_BUFFER);
            context->IASetPrimitiveTopology(D3D11_PRIMITIVE_TOPOLOGY_TRIANGLESTRIP);
        }
        UINT stride = cubes ? sizeof(samples::SimpleVertex) : sizeof(Bunny), offset = 0;
        context->IASetVertexBuffers(0, 1, stream.GetAddressOf(), &stride, &offset);
        context->OMSetRenderTargets(1, target.GetAddressOf(), depth.Get());
        D3D11_VIEWPORT viewport{0, 0, float(width), float(height), 0, 1};
        context->RSSetViewports(1, &viewport);
    }
    void step() {
        const float bg[] = {.025f, .055f, .1f, 1.f};
        context->ClearRenderTargetView(target.Get(), bg);
        if (!cubes) {
            moveSprites(bunnies.data(), bunnies.size(), float(width), float(height));
            context->UpdateSubresource(stream.Get(), 0, nullptr, bunnies.data(), 0, 0);
            context->DrawInstanced(4, spriteCount, 0, 0);
            return;
        }
        using namespace DirectX;
        context->ClearDepthStencilView(depth.Get(), D3D11_CLEAR_DEPTH, 1.f, 0);
        angle += .016f;
        Transforms m{};
        XMStoreFloat4x4(&m.world, XMMatrixTranspose(XMMatrixRotationY(angle) * XMMatrixRotationX(.55f)));
        XMStoreFloat4x4(&m.view, XMMatrixTranspose(XMMatrixLookAtLH(XMVectorSet(0, 0, -256, 1), XMVectorZero(), XMVectorSet(0, 1, 0, 0))));
        XMStoreFloat4x4(&m.projection, XMMatrixTranspose(XMMatrixPerspectiveFovLH(.88f, float(width) / height, 1, 512)));
        context->UpdateSubresource(matrices.Get(), 0, nullptr, &m, 0, 0);
        context->DrawIndexedInstanced(static_cast<UINT>(std::size(samples::indices)), 4096, 0, 0, 0);
    }
    void validate(uint8_t* pixels) {
        D3D11_TEXTURE2D_DESC desc{};
        image->GetDesc(&desc);
        desc.Usage = D3D11_USAGE_STAGING; desc.BindFlags = 0; desc.CPUAccessFlags = D3D11_CPU_ACCESS_READ;
        ComPtr<ID3D11Texture2D> copy;
        check(dev->CreateTexture2D(&desc, nullptr, &copy), "Readback texture");
        context->CopyResource(copy.Get(), image.Get());
        D3D11_MAPPED_SUBRESOURCE map{};
        check(context->Map(copy.Get(), 0, D3D11_MAP_READ, 0, &map), "Read final frame");
        for (UINT y = 0; y < height; ++y)
            std::memcpy(pixels + y * width * 4, static_cast<uint8_t*>(map.pData) + y * map.RowPitch, width * 4);
        context->Unmap(copy.Get(), 0);
        unsigned bright = 0;
        for (UINT i = 0; i < width * height * 4; i += 4) if (pixels[i+1] > 40 || pixels[i+2] > 40) ++bright;
        if (bright < 1000) throw std::runtime_error("Empty render target");
    }
};

template<class Work, class Barrier>
void measure(Work& work, Barrier barrier, Callback callback, int milliseconds, int batch, Result& result) {
    work.step();
    barrier(); // warmup and all initialization are outside the interval
    poll(callback, 0);
    const auto start = Clock::now();
    int elapsed = 0;
    do {
        for (int i = 0; i < batch; ++i) work.step();
        barrier();
        result.iterations += batch;
        const auto stop = Clock::now();
        result.seconds = std::chrono::duration<double>(stop - start).count();
        elapsed = static_cast<int>(result.seconds * 1000);
        poll(callback, elapsed);
    } while (elapsed < milliseconds);
}
}

// Return codes: 0 measured + checked; 1 cancelled; 2 unsupported, failed or invalid.
extern "C" __declspec(dllexport) int __cdecl RunBenchmark(int kind, int milliseconds, int smoke,
    Callback callback, Result* result, uint8_t* pixels, int length) noexcept {
    if (!result || !callback) return 2;
    *result = {};
    try {
        if (milliseconds < 50 || milliseconds > 10000) throw std::runtime_error("Invalid time limit");
        poll(callback, -1);
        if (kind == 0) {
            CpuWork work;
            measure(work, [](){}, callback, milliseconds, 1, *result);
            work.validate();
        } else if (kind == 1) {
            Compute work(smoke != 0, *result);
            measure(work, [&](){work.sync(callback);}, callback, milliseconds, 4, *result);
            work.validate();
        } else if (kind == 2 || kind == 3) {
            if (!pixels || length < int(width * height * 4)) throw std::runtime_error("Invalid frame buffer");
            Graphics work(smoke != 0, kind == 3, *result);
            measure(work, [&](){work.sync(callback);}, callback, milliseconds, 4, *result);
            work.validate(pixels);
        } else throw std::runtime_error("Unknown benchmark");
        return 0;
    } catch (const Cancelled&) { return 1; }
    catch (const std::exception& e) { swprintf_s(result->error, L"%.480hs", e.what()); }
    catch (...) { wcscpy_s(result->error, L"Native benchmark error"); }
    return 2;
}
