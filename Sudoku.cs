using System;

public class SudokuGame
{
    private int[,] board;
    private int[,] solutionBoard;
    private Random random = new Random();
    private const int GridSize = 9;
    private const int BlockSize = 3;

    public SudokuGame()
    {
        board = new int[GridSize, GridSize];
        solutionBoard = new int[GridSize, GridSize];
        GenerateBoard();
    }

    private void GenerateBoard()
    {
        SolveBoard(0, 0);
        
        Array.Copy(board, solutionBoard, board.Length);

        RemoveNumbers(50); 
    }

    private bool SolveBoard(int row, int col)
    {
        if (row == GridSize - 1 && col == GridSize)
        {
            return true;
        }

        if (col == GridSize)
        {
            row++;
            col = 0;
        }

        if (board[row, col] != 0)
        {
            return SolveBoard(row, col + 1);
        }

        int[] numbers = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        Shuffle(numbers);

        foreach (int num in numbers)
        {
            if (IsValid(row, col, num))
            {
                board[row, col] = num;

                if (SolveBoard(row, col + 1))
                {
                    return true;
                }
            }
        }

        board[row, col] = 0;
        return false;
    }

    private bool IsValid(int row, int col, int num)
    {
        for (int i = 0; i < GridSize; i++)
        {
            if (board[row, i] == num) return false;
        }

        for (int i = 0; i < GridSize; i++)
        {
            if (board[i, col] == num) return false;
        }

        int startRow = row - row % BlockSize;
        int startCol = col - col % BlockSize;
        for (int i = 0; i < BlockSize; i++)
        {
            for (int j = 0; j < BlockSize; j++)
            {
                if (board[i + startRow, j + startCol] == num) return false;
            }
        }

        return true;
    }

    private void RemoveNumbers(int count)
    {
        int cellsToRemove = count;
        while (cellsToRemove > 0)
        {
            int row = random.Next(GridSize);
            int col = random.Next(GridSize);

            if (board[row, col] != 0)
            {
                board[row, col] = 0;
                cellsToRemove--;
            }
        }
    }

    public void PrintBoard()
    {
        Console.WriteLine("-------------------------");
        for (int i = 0; i < GridSize; i++)
        {
            Console.Write("| ");
            for (int j = 0; j < GridSize; j++)
            {
                if (solutionBoard[i, j] == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write(board[i, j] == 0 ? " " : board[i, j].ToString());
                    Console.ResetColor();
                }
                else
                {
                    Console.Write(board[i, j] == 0 ? " " : board[i, j].ToString());
                }
                Console.Write((j + 1) % BlockSize == 0 ? " | " : " ");
            }
            Console.WriteLine();
            if ((i + 1) % BlockSize == 0 && i < GridSize - 1)
            {
                Console.WriteLine("-------------------------");
            }
        }
        Console.WriteLine("-------------------------");
    }

    public bool IsSolved()
    {
        for (int i = 0; i < GridSize; i++)
        {
            for (int j = 0; j < GridSize; j++)
            {
                if (board[i, j] == 0)
                {
                    return false;
                }
            }
        }
        return true;
    }

    public bool PlaceNumber(int row, int col, int num)
    {
        if (board[row, col] != 0 && solutionBoard[row, col] != 0)
        {
            Console.WriteLine("You cannot change a starting number!");
            return false;
        }
        if (num < 1 || num > 9)
        {
            Console.WriteLine("Invalid number. Please enter a number between 1 and 9.");
            return false;
        }

        if (solutionBoard[row, col] == num)
        {
            board[row, col] = num;
            return true;
        }
        else
        {
            Console.WriteLine("Invalid move! That number is not correct for this position.");
            return false;
        }
    }

    private void Shuffle(int[] array)
    {
        int n = array.Length;
        for (int i = n - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            int temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- Welcome to Console Sudoku! ---");
        Console.WriteLine("The objective is to fill the 9x9 grid with digits so that each column, each row, and each of the nine 3x3 subgrids contains all of the digits from 1 to 9.");

        SudokuGame game = new SudokuGame();

        while (!game.IsSolved())
        {
            game.PrintBoard();

            Console.WriteLine("\nEnter your move (row, column, number). Type 'quit' to exit.");
            Console.Write("Example: 1 2 5\n> ");
            string input = Console.ReadLine();

            if (input.ToLower() == "quit")
            {
                break;
            }

            try
            {
                string[] parts = input.Split(' ');
                if (parts.Length == 3)
                {
                    int row = int.Parse(parts[0]) - 1;
                    int col = int.Parse(parts[1]) - 1;
                    int num = int.Parse(parts[2]);

                    game.PlaceNumber(row, col, num);
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter 3 numbers separated by spaces.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input format. Please enter numbers only.");
            }
        }

        if (game.IsSolved())
        {
            Console.Clear();
            Console.WriteLine("--- Congratulations! You solved the puzzle! ---");
            game.PrintBoard();
            Console.WriteLine("\nThanks for playing!");
        }
    }
}