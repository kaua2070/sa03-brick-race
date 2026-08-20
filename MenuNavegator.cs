using System;

namespace BrickCarRace
{
    internal enum MenuOption
    {
        Jogar,
        Instrucoes,
        Sair
    }

    // ===================================================
    // Pessoa 1a: Menu e navegação
    // (título, seleção de opções, teclas de navegação)
    // ===================================================
    internal class MenuNavigator
    {
        public MenuOption ShowMenu(int highScore)
        {
            var options = Enum.GetValues<MenuOption>();
            int selected = 0;

            while (true)
            {
                Console.Clear();
                DrawTitle();
                InfoScreens.DrawHighScore(highScore);
                DrawOptions(options, selected);

                Console.WriteLine();
                Console.WriteLine("   Use ↑ / ↓ para navegar e ENTER para escolher.");

                var key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.UpArrow:
                    case ConsoleKey.W:
                        selected = (selected - 1 + options.Length) % options.Length;
                        break;
                    case ConsoleKey.DownArrow:
                    case ConsoleKey.S:
                        selected = (selected + 1) % options.Length;
                        break;
                    case ConsoleKey.Enter:
                        return options[selected];
                    case ConsoleKey.Escape:
                        return MenuOption.Sair;
                }
            }
        }

        private void DrawTitle()
        {
            Console.WriteLine();
            Console.WriteLine("####  ####  #####  ###  #   #      ###   ###  ####      ####   ###   ###  ##### ");
            Console.WriteLine("#   # #   #   #   #   # #  #      #   # #   # #   #     #   # #   # #   # #     ");
            Console.WriteLine("####  ####    #   #     ###       #     #   # ####      ####  #   # #     ####  ");
            Console.WriteLine("#   # #  #    #   #     #  #      #     ##### #  #      #  #  ##### #     #     ");
            Console.WriteLine("#   # #   #   #   #   # #  #      #   # #   # #   #     #   # #   # #   # #     ");
            Console.WriteLine("####  #   # #####  ###  #   #      ###  #   # #   #     #   # #   #  ###  ##### ");
            Console.WriteLine();
        }

        private void DrawOptions(MenuOption[] options, int selected)
        {
            for (int i = 0; i < options.Length; i++)
            {
                string label = options[i] switch
                {
                    MenuOption.Jogar => "Jogar",
                    MenuOption.Instrucoes => "Instruções",
                    MenuOption.Sair => "Sair",
                    _ => options[i].ToString()
                };

                if (i == selected)
                {
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.BackgroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"   > {label,-15}");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"     {label,-15}");
                }
            }
        }
    }
}
