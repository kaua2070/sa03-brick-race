using System;

namespace BrickCarRace
{
    // ===================================================
    // Pessoa 5: Pontuação, níveis, velocidade e recorde
    // ===================================================
    internal class Hud
    {
        public int Score { get; private set; }
        public double TickMs { get; private set; }
        public double SpawnEveryTicks { get; private set; }

        public void Reset()
        {
            Score = 0;
            TickMs = 140;
            SpawnEveryTicks = 6;
        }

        public void AddPoint()
        {
            Score++;
            UpdateDifficulty();
        }

        // Aumenta a dificuldade a cada 5 pontos: ticks mais rápidos
        // e tijolos nascendo com mais frequência.
        private void UpdateDifficulty()
        {
            if (Score > 0 && Score % 5 == 0 && TickMs > 60)
            {
                TickMs = Math.Max(60, 140 - Score * 2);
                SpawnEveryTicks = Math.Max(3, 6 - Score / 10.0);
            }
        }

        public void DrawTopBar(int leftMargin, int trackWidth, int lives)
        {
            Console.SetCursorPosition(leftMargin - 2, 0);
            Console.Write(new string(' ', trackWidth + 6));
            Console.SetCursorPosition(leftMargin - 2, 0);
            Console.Write($"Pontos: {Score}   Vidas: {new string('♥', Math.Max(lives, 0))}   Velocidade: {(int)(1000 / TickMs)}");
        }

        public void ShowGameOver(int topMargin, int trackHeight, int highScore)
        {
            Console.CursorVisible = true;
            Console.SetCursorPosition(0, topMargin + trackHeight + 4);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("=========================================");
            Console.WriteLine("               FIM DE JOGO               ");
            Console.WriteLine($"           Pontuação final: {Score}");
            Console.WriteLine($"           Recorde: {highScore}");
            Console.WriteLine("=========================================");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
            Console.CursorVisible = false;
            Console.ReadKey(true);
        }
    }
}
