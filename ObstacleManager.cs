using System;
using System.Collections.Generic;

namespace BrickCarRace
{
    internal class Brick
    {
        public int Lane;
        public int Row; // posição vertical
    }

    // ===================================================
    // Pessoa 4: Obstáculos, geração, descida e lógica
    // para evitar bloqueios impossíveis
    // ===================================================
    internal class ObstacleManager
    {
        private readonly Random rng = new();
        private readonly List<Brick> bricks = new();
        private double spawnCounter;

        public IReadOnlyList<Brick> Bricks => bricks;

        public void Reset()
        {
            bricks.Clear();
            spawnCounter = 0;
        }

        public void Spawn(int laneCount, double spawnEveryTicks)
        {
            spawnCounter++;
            if (spawnCounter >= spawnEveryTicks)
            {
                spawnCounter = 0;
                int lane = ChooseLane(laneCount);
                bricks.Add(new Brick { Lane = lane, Row = 0 });
            }
        }

                private int ChooseLane(int laneCount)
        {
            return rng.Next(laneCount);
        }

                public int Advance(int trackHeight, Func<Brick, bool> onReachedCarRow)
        {
            int scored = 0;
            for (int i = bricks.Count - 1; i >= 0; i--)
            {
                bricks[i].Row++;

                if (bricks[i].Row == trackHeight - 1)
                {
                    bool collided = onReachedCarRow(bricks[i]);
                    if (collided)
                    {
                        bricks.RemoveAt(i);
                    }
                }
                else if (bricks[i].Row >= trackHeight)
                {
                    scored++;
                    bricks.RemoveAt(i);
                }
            }
            return scored;
        }

        public void Draw(int leftMargin, int topMargin, int laneWidth)
        {
            foreach (var b in bricks)
            {
                if (b.Row < 0) continue;
                int x = leftMargin + b.Lane * laneWidth + laneWidth / 2 - 1;
                Console.SetCursorPosition(x, topMargin + b.Row);
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.Write("[#]");
                Console.ResetColor();
            }
        }
    }
}
