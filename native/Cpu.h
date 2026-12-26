#pragma once
#include <cstdint>
#include <cstring>
#include <stdexcept>
#include <vector>
#include "third_party/lz4/lz4.h"

// Fixed mixed-compressibility corpus. No user data or file-system access.
class CpuWork {
    static constexpr int bytes = 1 << 20;
    std::vector<char> input, packed, restored;
    int used = 0;
public:
    CpuWork() : input(bytes), packed(LZ4_compressBound(bytes)), restored(bytes) {
        uint32_t seed = 42;
        for (int i = 0; i < bytes; ++i) {
            seed = seed * 1664525u + 1013904223u;
            input[i] = (i % 4096 < 2048) ? static_cast<char>(seed >> 24) : input[i - 2048];
        }
    }
    void step() {
        used = LZ4_compress_default(input.data(), packed.data(), bytes, static_cast<int>(packed.size()));
        if (used <= 0 || LZ4_decompress_safe(packed.data(), restored.data(), used, bytes) != bytes)
            throw std::runtime_error("LZ4 round trip failed");
    }
    void validate() const {
        if (!used || input != restored) throw std::runtime_error("LZ4 data mismatch");
    }
};
