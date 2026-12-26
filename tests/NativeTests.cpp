#include "../native/Cpu.h"
#include "../native/Bunny.h"
#include <cassert>
#include <iostream>
int main() {
    CpuWork cpu;
    bool emptyRejected = false;
    try { cpu.validate(); } catch (const std::runtime_error&) { emptyRejected = true; }
    assert(emptyRejected);
    for (int i = 0; i < 8; ++i) { cpu.step(); cpu.validate(); }
    Bunny sprites[] = {{{946, 523}, {3, 6}}, {{-11, -11}, {-2, -2}}, {{30, 50}, {1, 1}}};
    moveSprites(sprites, 3, 960, 540);
    assert(sprites[0].speed.x == -3 && sprites[0].speed.y == -6);
    assert(sprites[1].speed.x == 2 && sprites[1].speed.y == 2);
    assert(sprites[2].position.x == 31 && sprites[2].position.y == 51);
    std::cout << "PASS LZ4 " << LZ4_versionString() << " round trips, empty result rejection and sprite motion\n";
}