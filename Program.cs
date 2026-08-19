using System;
using System.Threading;

namespace BrickCarRace
{
    // ===================================================
    // Pessoa 2: Loop do jogo, atualização contínua e
    // organização geral (chama as classes das outras pessoas)
    // ===================================================
    internal class Program
    {
        // config da pista
        private const int TrackWidth = 21;
        private const int LaneCount = 2;
        private const int TrackHeight = 20;
        private const int LeftMargin = 4;
        private const int TopMargin = 3;

        private static int highScore = 0;

        private static Car car;
        private static ObstacleManager obstacles;
        private static Hud hud;
        private static bool roundOver;

        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.CursorVisible = false;
            Console.Title = "Brick Car Race";

            var menu = new MenuNavigator();

            bool exit = false;
            while (!exit)
            {
                var choice = menu.ShowMenu(highScore);
                switch (choice)
                {
                    case MenuOption.Jogar:
                        PlayRound();
                        break;
                    case MenuOption.Instrucoes:
                        InfoScreens.ShowInstructions();
                        break;
                    case MenuOption.Sair:
                        exit = true;
                        break;
                }
            }

            Console.Clear();
            Console.CursorVisible = true;
            InfoScreens.ShowFarewell();
        }

        private static void PlayRound()
        {
            car = new Car();
            obstacles = new ObstacleManager();
            obstacles.Reset();
            hud = new Hud();
            hud.Reset();
            roundOver = false;

            var inputThread = new Thread(ReadInput) { IsBackground = true };
            inputThread.Start();

            Console.Clear();
            DrawStaticFrame();

            while (!roundOver)
            {
                UpdateGame();
                Render();
                Thread.Sleep((int)hud.TickMs);
            }

            if (hud.Score > highScore)
            {
                highScore = hud.Score;
            }

            hud.ShowGameOver(TopMargin, TrackHeight, highScore);
        }

        // A leitura de teclado dispara nos métodos da Pessoa 3 (Car),
        // mas o loop de escuta em si é organização geral (Pessoa 2).
        private static void ReadInput()
        {
            while (!roundOver)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true).Key;
                    switch (key)
                    {
                        case ConsoleKey.LeftArrow:
                        case ConsoleKey.A:
                            car.MoveLeft();
                            break;
                        case ConsoleKey.RightArrow:
                        case ConsoleKey.D:
                            car.MoveRight(LaneCount);
                            break;
                        case ConsoleKey.Escape:
                            roundOver = true;
                            break;
                    }
                }
                else
                {
                    Thread.Sleep(10);
                }
            }
        }

        private static void UpdateGame()
        {
            obstacles.Spawn(LaneCount, hud.SpawnEveryTicks);

            int scored = obstacles.Advance(TrackHeight, brick =>
            {
                bool collided = car.CheckCollision(brick);
                if (!car.IsAlive)
                {
                    roundOver = true;
                }
                return collided;
            });

            for (int i = 0; i < scored; i++)
            {
                hud.AddPoint();
            }
        }

        private static void DrawStaticFrame()
        {
            for (int row = 0; row < TrackHeight; row++)
            {
                Console.SetCursorPosition(LeftMargin - 2, TopMargin + row);
                Console.Write("#");
                Console.SetCursorPosition(LeftMargin + TrackWidth + 1, TopMargin + row);
                Console.Write("#");
            }

            Console.SetCursorPosition(LeftMargin - 2, TopMargin + TrackHeight);
            Console.Write(new string('#', TrackWidth + 4));

            Console.SetCursorPosition(0, TopMargin + TrackHeight + 2);
            Console.WriteLine("Setas ou A/D para mudar de faixa | ESC para voltar ao menu");
        }

        private static void Render()
        {
            int laneWidth = TrackWidth / LaneCount;

            hud.DrawTopBar(LeftMargin, TrackWidth, car.Lives);

            for (int row = 0; row < TrackHeight; row++)
            {
                Console.SetCursorPosition(LeftMargin, TopMargin + row);
                Console.Write(new string(' ', TrackWidth));
            }

            for (int row = 0; row < TrackHeight; row++)
            {
                for (int lane = 1; lane < LaneCount; lane++)
                {
                    int x = LeftMargin + lane * laneWidth;
                    Console.SetCursorPosition(x, TopMargin + row);
                    Console.Write(((row + (int)(Environment.TickCount / 100)) % 4 == 0) ? "|" : " ");
                }
            }

            obstacles.Draw(LeftMargin, TopMargin, laneWidth);

            int carX = LeftMargin + car.Lane * laneWidth + laneWidth / 2 - 1;
            int carRow = TopMargin + TrackHeight - 1;
            car.Draw(carX, carRow);
        }
    }
}

