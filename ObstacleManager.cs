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

        // ATENÇÃO: hoje a faixa é 100% aleatória (Rng.Next).
        // Este é o lugar certo para implementar a regra de
        // "evitar bloqueios impossíveis" combinada com o time
        // (ex.: não deixar duas faixas diferentes bloqueadas ao
        // mesmo tempo quando o carro não teria tempo de desviar).
        private int ChooseLane(int laneCount)
        {
            return rng.Next(laneCount);
        }

        // Move todos os tijolos uma linha para baixo.
        // onReachedCarRow é chamado para cada tijolo que chega na
        // linha do carro (quem decide se colidiu é a classe Car).
        // Retorna quantos tijolos passaram sem bater (pontos ganhos).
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
