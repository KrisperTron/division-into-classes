namespace LabWork5
{
    /// <summary>
    /// класс, содержащий методы для игры сапёр
    /// Из публичных методов содержит StartGame() и PlayMinesweeper()
    /// </summary>
    public class Minesweeper
    {
        const int Mine = 5;
        const int Rows = 5;
        const int Columns = 5;

        static bool[,] mines;
        static bool[,] revealed;
        static bool[,] flagget;


        /// <summary>
        /// начало игры, распределение мин, пустых клеток и флаги по полю
        /// </summary>
        public static void StartGame()
        {
            mines = new bool[Rows, Columns];
            revealed = new bool[Rows, Columns];
            flagget = new bool[Rows, Columns];

            Random rnd = new Random();
            int placed = 0;
            while (placed < Mine)
            {
                int r = rnd.Next(Rows); int g = rnd.Next(Columns);
                if (!mines[r, g])
                {
                    mines[r, g] = true;
                    placed++;
                }
            }
        }


        /// <summary>
        /// Сама игра, проверка флага (поставить и убрать), проверка победы или поражения
        /// Проверка на правильную введеную координату и открытие пустых клеток
        /// </summary>
        public static void PlayMinesweeper()
        {
            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                DrawBoard(false);
                if (CheckWin())
                {
                    Console.WriteLine("Вы победили, гооооол!");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine("Введите следующий ход");
                string movement = Console.ReadLine().Replace(" ", "").ToUpper();

                bool flag = movement.StartsWith("F");
                if (flag)
                {
                    movement = movement.Substring(1);
                }

                if (!ParseCoord(movement, out int r, out int c))
                {
                    Console.WriteLine("Неверный ввод");
                    Console.ReadKey();
                    continue;
                }

                if (flag)
                {
                    flagget[r, c] = !flagget[r, c];
                    continue;
                }

                if (mines[r, c])
                {
                    Console.Clear();
                    RevealMines();
                    DrawBoard(true);

                    Console.WriteLine("Взрыв! Вы проиграли!");
                    Console.ReadKey();
                    return;
                }
                else
                {
                    RevealEmpty(r, c);
                }
            }
        }


        private static void DrawBoard(bool showMines)
        {
            Console.Write("   ");
            for (int i = 0; i < Columns; i++)
            {
                Console.Write($"{(char)('A' + i)} ");
            }
            Console.WriteLine();
            Console.Write("  ------------\n");


            for (int i = 0; i < Rows; i++)
            {
                Console.Write($"{i + 1} ");
                Console.Write('|');
                for (int j = 0; j < Columns; j++)
                {
                    if (showMines && mines[i, j])
                        Console.Write("* ");
                    else if (flagget[i, j])
                        Console.Write("F ");
                    else if (revealed[i, j])
                    {
                        int cnt = CountMines(i, j);
                        Console.Write(cnt == 0 ? "  " : cnt + " ");
                    }
                    else
                        Console.Write("# ");
                }
                Console.Write('|');
                Console.WriteLine();
            }
            Console.WriteLine("  ------------");
        }

        private static int CountMines(int i, int j)
        {
            int count = 0;
            for (int k = -1; k <= 1; k++)
                for (int l = -1; l <= 1; l++)
                {
                    if (k == 0 && l == 0) continue;
                    int kn = k + i, ln = l + j;
                    if (kn >= 0 && kn < Rows && ln >= 0 && ln < Columns)
                    {
                        if (mines[kn, ln])
                            count++;
                    }
                }
            return count;
        }

        private static bool ParseCoord(string movement, out int r, out int c)
        {
            r = c = -1;
            if (movement.Length < 2)
                return false;
            char ch = movement[0];
            if (ch < 'A' || ch > 'E')
                return false;
            c = ch - 'A';
            if (!int.TryParse(movement.Substring(1), out r))
                return false;
            if (r < 1 || r > 5)
                return false;
            r--;
            return true;
        }

        private static bool CheckWin()
        {
            int open = 0;
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    if (revealed[i, j] && !mines[i, j])
                        open++;
                }
            }
            return open == Rows * Columns - Mine;
        }

        private static void RevealMines()
        {
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    if (mines[i, j])
                        revealed[i, j] = true;
                }
            }
        }

        private static void RevealEmpty(int r, int c)
        {
            if (r < 0 || r >= Rows || c < 0 || c >= Columns) return;
            if (revealed[r, c] || mines[r, c]) return;

            revealed[r, c] = true;

            if (CountMines(r, c) == 0)
            {
                for (int i = -1; i <= 1; i++)
                    for (int j = -1; j <= 1; j++)
                        if (i != 0 || j != 0)
                            RevealEmpty(r + i, c + j);
            }
        }
    }
}