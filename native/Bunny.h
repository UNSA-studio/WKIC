/*******************************************************************************************
*
*   raylib [textures] example - Bunnymark
*
*   Example originally created with raylib 1.6, last time updated with raylib 2.5
*
*   Example licensed under an unmodified zlib/libpng license, which is an OSI-certified,
*   BSD-like license that allows static linking with closed source software
*
*   Copyright (c) 2014-2024 Ramon Santamaria (@raysan5)
*
********************************************************************************************/

// ALTERED by WinTP: isolated motion from textures_bunnymark.c. No raylib runtime or artwork.
// Fixed offscreen bounds, no title bar, radius 12. License: LICENSES/raylib.txt (Zlib).
#pragma once
#include <cstddef>
struct Point2 { float x, y; };
struct Bunny { Point2 position, speed; };
inline void moveSprites(Bunny* bunnies, std::size_t bunniesCount, float width, float height)
{
    // Update bunnies
    for (std::size_t i = 0; i < bunniesCount; i++)
    {
        bunnies[i].position.x += bunnies[i].speed.x;
        bunnies[i].position.y += bunnies[i].speed.y;

        if (((bunnies[i].position.x + 12) > width) ||
        ((bunnies[i].position.x + 12) < 0)) bunnies[i].speed.x *= -1;
        if (((bunnies[i].position.y + 12) > height) ||
        ((bunnies[i].position.y + 12) < 0)) bunnies[i].speed.y *= -1;
    }
}
