using System;

namespace BrickCarRace
{
    // ===================================================
    // Pessoa 1b: Instruções, recorde e mensagens
    // (telas de texto informativo para o jogador)
    // ===================================================
    internal static class InfoScreens
    {
        public static void DrawHighScore(int highScore)
        {
            if (highScore > 0)
            {
                Console.WriteLine($"                       Recorde: {highScore} pontos");
                Console.WriteLine();
            }
        }

        public static void ShowInstructions()
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("  === INSTRUÇÕES ===");
            Console.WriteLine();
            Console.WriteLine("  Seu carro corre em 2 faixas e tijolos caem em sua direção.");
            Console.WriteLine("  Desvie mudando de faixa para não bater!");
            Console.WriteLine();
            Console.WriteLine("  Controles:");
            Console.WriteLine("    ← / A   -> mover para a faixa da esquerda");
            Console.WriteLine("    → / D   -> mover para a faixa da direita");
            Console.WriteLine("    ESC     -> encerrar a partida e voltar ao menu");
            Console.WriteLine();
            Console.WriteLine("  Você tem 3 vidas. Cada tijolo desviado vale 1 ponto.");
            Console.WriteLine("  A velocidade aumenta conforme sua pontuação sobe.");
            Console.WriteLine();
            Console.WriteLine("  Pressione qualquer tecla para voltar ao menu...");
            Console.ReadKey(true);
        }

        public static void ShowFarewell()
        {
            Console.WriteLine();
            Console.WriteLine("  Valeu por jogar Brick Car Race! Até a próxima. 🏁");
            Console.WriteLine();
        }
    }
}
