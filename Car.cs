using System;

namespace BrickCarRace
{
    // ===================================================
    // Pessoa 3: Controles, movimentação, colisão e vidas
    // ===================================================
    internal class Car
    {
        public int Lane { get; private set; }
        public int Lives { get; private set; }
        public bool IsAlive => Lives > 0;

        public Car()
        {
            Lane = 0;
            Lives = 3;
        }

        public void MoveLeft()
        {
            if (Lane > 0) Lane--;
        }

        public void MoveRight(int laneCount)
        {
            if (Lane < laneCount - 1) Lane++;
        }

        // Verifica se um tijolo que chegou na linha do carro colidiu.
        // Se colidiu, tira uma vida e retorna true.
        public bool CheckCollision(Brick brick)
        {
            if (brick.Lane == Lane)
            {
                Lives--;
                return true;
            }
            return false;
        }

        public void Draw(int carX, int carRow)
        {
            Console.SetCursorPosition(carX, carRow - 1);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("A^A");
            Console.SetCursorPosition(carX, carRow);
            Console.Write("|_|");
            Console.ResetColor();
        }
    }
}
