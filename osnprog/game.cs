using System;
using System.Collections.Generic;

namespace lab3
{
    public class BattleShip
    {
        public static void Start()
        {

            Board playerBoard = new Board(5);
            Board enemyBoard = new Board(5);

            Console.WriteLine("=== РАССТАНОВКА ТВОИХ КОРАБЛЕЙ ===");
            playerBoard.SetupShipsManually();
            enemyBoard.SetupShipsRandomly();

            while (true)
            {
                bool playerTurnActive = true;
                while (playerTurnActive)
                {
                    Console.Clear();
                    Console.WriteLine("=== ХОД ИГРОКА ===");
                    Console.WriteLine("Поле противника:");
                    enemyBoard.Print(true);

                    Console.WriteLine("\nТвое поле:");
                    playerBoard.Print(false);

                    string result = playerBoard.ExecutePlayerTurn(enemyBoard);

                    if (result == "Win")
                    {
                        Console.Clear();
                        Console.WriteLine("ПОБЕДА! Ты потопил все корабли противника!");
                        enemyBoard.Print(false);
                        Console.WriteLine("\nНажми Enter, чтобы вернуться в главное меню...");
                        Console.ReadLine();
                        return;
                    }

                    if (result == "Hit")
                    {
                        Console.WriteLine("Попадание! Стреляй еще раз! Нажми Enter.");
                        Console.ReadLine();
                    }
                    else if (result == "Miss")
                    {
                        Console.WriteLine("Мимо! Переход хода к компьютеру. Нажми Enter.");
                        Console.ReadLine();
                        playerTurnActive = false;
                    }
                }

                bool computerTurnActive = true;
                while (computerTurnActive)
                {
                    if (playerBoard.AllShipsSunk()) break;

                    string compResult = enemyBoard.ExecuteComputerTurn(playerBoard);

                    if (compResult == "Lose")
                    {
                        Console.Clear();
                        Console.WriteLine("ПОРАЖЕНИЕ! Компьютер уничтожил все твои корабли.");
                        playerBoard.Print(false);
                        Console.WriteLine("\nНажми Enter, чтобы вернуться в главное меню...");
                        Console.ReadLine();
                        return;
                    }

                    if (compResult == "Hit")
                    {
                        System.Threading.Thread.Sleep(1000);
                    }
                    else
                    {
                        computerTurnActive = false;
                    }
                }

                if (playerBoard.AllShipsSunk())
                {
                    Console.Clear();
                    Console.WriteLine("ПОРАЖЕНИЕ! Компьютер уничтожил все твои корабли.");
                    playerBoard.Print(false);
                    Console.WriteLine("\nНажми Enter, чтобы вернуться в главное меню...");
                    Console.ReadLine();
                    return;
                }
            }
        }
    }

    public class Ship
    {
        public int Length { get; }
        public int StartR { get; }
        public int StartC { get; }
        public string Direction { get; }
        public List<(int r, int c)> Cells { get; } = new List<(int, int)>();

        public Ship(int length, int startR, int startC, string dir)
        {
            Length = length;
            StartR = startR;
            StartC = startC;
            Direction = dir?.ToUpper() ?? "H";

            if (Direction != "R" && Direction != "L" && Direction != "D" && Direction != "U")
            {
                throw new ArgumentException("Направление должно быть: R, L, D или U!");
            }

            for (int i = 0; i < Length; i++)
            {
                int r = StartR;
                int c = StartC;

                if (Direction == "R") c = StartC + i;
                else if (Direction == "L") c = StartC - i;
                else if (Direction == "D") r = StartR + i;
                else if (Direction == "U") r = StartR - i;

                Cells.Add((r, c));
            }
        }
    }

    public class Board
    {
        public int Size { get; }
        public int[,] Grid { get; }
        public List<Ship> Ships { get; } = new List<Ship>();

        private readonly char[] rowLetters = { 'А', 'Б', 'В', 'Г', 'Д' };

        public Board(int size)
        {
            Size = size;
            Grid = new int[size, size];
        }

        public bool CanPlace(int startR, int startC, int length, string dir)
        {
            for (int i = 0; i < length; i++)
            {
                int r = startR;
                int c = startC;

                if (dir == "R") c = startC + i;
                else if (dir == "L") c = startC - i;
                else if (dir == "D") r = startR + i;
                else if (dir == "U") r = startR - i;

                if (r < 0 || r >= Size || c < 0 || c >= Size) return false;

                for (int dr = -1; dr <= 1; dr++)
                {
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        int checkR = r + dr;
                        int checkC = c + dc;

                        if (checkR >= 0 && checkR < Size && checkC >= 0 && checkC < Size)
                        {
                            if (Grid[checkR, checkC] == 1) return false;
                        }
                    }
                }
            }
            return true;
        }

        public void AddShip(Ship ship)
        {
            Ships.Add(ship);
            foreach (var cell in ship.Cells)
            {
                Grid[cell.r, cell.c] = 1;
            }
        }

        public void SetupShipsManually()
        {
            int[] shipLengths = { 3, 2, 1 };

            foreach (int length in shipLengths)
            {
                bool placed = false;
                while (!placed)
                {
                    Console.Clear();
                    Console.WriteLine("Ваше текущее поле:");
                    Print();

                    Console.WriteLine($"\nСтавим корабль длиной: {length}");
                    Console.Write("Введите координаты (буква и цифра через пробел, например: А 1): ");

                    string input = Console.ReadLine();
                    if (!TryParseCoordinates(input, out int r, out int c))
                    {
                        Console.WriteLine("Некорректный ввод! Нажмите Enter и попробуйте снова.");
                        Console.ReadLine();
                        continue;
                    }

                    string dir = "R";
                    if (length > 1)
                    {
                        Console.Write("Введите направление (R - вправо, L - влево, D - вниз, U - вверх): ");
                        dir = Console.ReadLine()?.Trim().ToUpper() ?? "R";
                    }

                    try
                    {
                        Ship newShip = new Ship(length, r, c, dir);

                        if (CanPlace(newShip.StartR, newShip.StartC, newShip.Length, newShip.Direction))
                        {
                            AddShip(newShip);
                            placed = true;
                        }
                        else
                        {
                            Console.WriteLine("Сюда нельзя поставить корабль! Нажмите Enter.");
                            Console.ReadLine();
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка: {ex.Message}. Нажмите Enter.");
                        Console.ReadLine();
                    }
                }
            }
        }

        public void SetupShipsRandomly()
        {
            int[] shipLengths = { 3, 2, 1 };
            Random rand = new Random();
            string[] directions = { "R", "L", "D", "U" };

            foreach (int length in shipLengths)
            {
                bool placed = false;

                while (!placed)
                {
                    int r = rand.Next(Size);
                    int c = rand.Next(Size);
                    string dir = directions[rand.Next(directions.Length)];

                    if (CanPlace(r, c, length, dir))
                    {
                        Ship newShip = new Ship(length, r, c, dir);
                        AddShip(newShip);
                        placed = true;
                    }
                }
            }
        }

        public string ExecutePlayerTurn(Board enemyBoard)
        {
            while (true)
            {
                Console.Write("\nВведи координаты для выстрела (буква и цифра, например: А 1): ");
                string input = Console.ReadLine();

                if (!TryParseCoordinates(input, out int r, out int c))
                {
                    Console.WriteLine("Некорректный ввод! Используйте букву и цифру от 1 до 5. Нажми Enter.");
                    Console.ReadLine();
                    continue;
                }

                string result = enemyBoard.ReceiveAttack(r, c);

                if (result == "OutOfBounds")
                {
                    Console.WriteLine("Выстрел за пределы поля! Нажми Enter.");
                    Console.ReadLine();
                    continue;
                }
                if (result == "AlreadyShot")
                {
                    Console.WriteLine("Ты уже стрелял в эту клетку! Нажми Enter.");
                    Console.ReadLine();
                    continue;
                }

                if (enemyBoard.AllShipsSunk())
                {
                    return "Win";
                }

                return result;
            }
        }

        public string ExecuteComputerTurn(Board playerBoard)
        {
            Random rand = new Random();
            while (true)
            {
                int er = rand.Next(Size);
                int ec = rand.Next(Size);

                string result = playerBoard.ReceiveAttack(er, ec);
                if (result != "AlreadyShot" && result != "OutOfBounds")
                {
                    Console.Clear();
                    Console.WriteLine($"Компьютер стрельнул в клетку: {rowLetters[er]} {ec + 1}");

                    if (result == "Hit")
                        Console.WriteLine("Враг попал по твоему кораблю!");
                    else
                        Console.WriteLine("Враг промахнулся.");

                    Console.WriteLine("Нажми Enter, чтобы продолжить.");
                    Console.ReadLine();

                    if (playerBoard.AllShipsSunk())
                    {
                        return "Lose";
                    }

                    return result;
                }
            }
        }

        public string ReceiveAttack(int r, int c)
        {
            if (r < 0 || r >= Size || c < 0 || c >= Size) return "OutOfBounds";
            if (Grid[r, c] == 2 || Grid[r, c] == 3) return "AlreadyShot";

            if (Grid[r, c] == 0)
            {
                Grid[r, c] = 2;
                return "Miss";
            }

            if (Grid[r, c] == 1)
            {
                Grid[r, c] = 3;
                return "Hit";
            }

            return "Miss";
        }

        private bool TryParseCoordinates(string input, out int r, out int c)
        {
            r = 0; c = 0;
            if (string.IsNullOrEmpty(input)) return false;

            string[] parts = input.Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2) return false;

            string rowStr = parts[0].ToUpper();
            r = -1;
            for (int i = 0; i < rowLetters.Length; i++)
            {
                if (rowStr == rowLetters[i].ToString())
                {
                    r = i;
                    break;
                }
            }

            if (!int.TryParse(parts[1], out int colVal)) return false;
            c = colVal - 1;

            return r != -1 && c >= 0 && c < Size;
        }

        public bool AllShipsSunk()
        {
            foreach (var ship in Ships)
            {
                foreach (var cell in ship.Cells)
                {
                    if (Grid[cell.r, cell.c] != 3) return false;
                }
            }
            return true;
        }

        public void Print(bool hideShips = false)
        {
            Console.WriteLine("  1 2 3 4 5");
            for (int i = 0; i < Size; i++)
            {
                Console.Write(rowLetters[i] + " ");

                for (int j = 0; j < Size; j++)
                {
                    int cellState = Grid[i, j];
                    char sym = '~';

                    if (cellState == 1)
                    {
                        sym = hideShips ? '~' : '■';
                    }
                    else if (cellState == 2)
                    {
                        sym = '•';
                    }
                    else if (cellState == 3)
                    {
                        sym = 'X';
                    }

                    if (sym == '~' || sym == '•')
                    {
                        Console.BackgroundColor = ConsoleColor.DarkBlue;
                        Console.ForegroundColor = ConsoleColor.Cyan;
                    }
                    else if (sym == '■')
                    {
                        Console.BackgroundColor = ConsoleColor.Green;
                        Console.ForegroundColor = ConsoleColor.Green;
                    }
                    else if (sym == 'X')
                    {
                        Console.BackgroundColor = ConsoleColor.Black;
                        Console.ForegroundColor = ConsoleColor.Red;
                    }

                    Console.Write(sym + " ");
                    Console.ResetColor();
                }
                Console.WriteLine();
            }
        }
    }
}