using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe2
{
    internal class Program
    {

        class TicTacToe
        {
            public static char[,] board = {
                                    {' ',' ',' '},
                                    {' ',' ',' '},
                                    {' ',' ', ' '} };
            public char[,] Board { get; set; }

            public void PrintBoard()
            {
                Console.Clear();
                Console.WriteLine("-------");
                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine("|{0}|{1}|{2}|", board[i, 0], board[i, 1], board[i, 2]);
                    Console.WriteLine("-------");
                }
            }

            public void ShowInstuctions()
            {
                Console.WriteLine("\nChoose a cell numbered from 1 to 9 as below and play\n\n");

                Console.WriteLine("\t\t\t 1 | 2 | 3 \n");
                Console.WriteLine("\t\t\t-----------\n");
                Console.WriteLine("\t\t\t 4 | 5 | 6 \n");
                Console.WriteLine("\t\t\t-----------\n");
                Console.WriteLine("\t\t\t 7 | 8 | 9 \n\n");
            }

            static char player = 'X';
            static char comp = 'O';

            public char Player { get; set; }

            static bool Remi()
            {
                foreach (char c in board)
                    if (c != player && c != comp) return false;
                return true;
            }

            static bool isWinner(char c)
            {
                for (int i = 0; i < 3; i++)
                {
                    if ((board[i, 0] == c && board[i, 1] == c && board[i, 2] == c) || (board[0, i] == c &&
                        board[1, i] == c && board[2, i] == c)) return true;
                }
                if ((board[0, 0] == c && board[1, 1] == c && board[2, 2] == c)
                    || (board[0, 2] == c && board[1, 1] == c && board[2, 0] == c)) return true;
                return false; 
            }

            static bool isTerminal()
            {
                return isWinner(player) || isWinner(comp) || Remi();
            }

            static int FindBest()
            {
                int bestScore = int.MaxValue;
                int x = 0, y = 0;

                for(int i=0;i<3;i++)
                    for(int j=0;j<3;j++)
                        if (board[i,j]!='X' && board[i,j]!='O')
                        {
                            char temp = board[i,j];
                            board[i, j] = comp;
                            int move = Minimax(true);
                            board[i,j] = temp;

                            if(move<bestScore)
                            {
                                bestScore = move;
                                x = i;
                                y = j;
                            }
                        }

                return x*3+y;
            }

            public void Play(int turn)
            {
                int x = -1, y = -1; 

                PrintBoard();
                ShowInstuctions();

                while(!isTerminal())
                {
                    int n;
                    int move;
                    if(turn == 0) 
                    {
                        n = FindBest();
                        x = n / 3;
                        y = n % 3;

                        board[x,y] = comp;
                        PrintBoard();
                        ShowInstuctions();
                        turn = 1;
                    }
                    else if(turn ==1) 
                    {
                        Console.WriteLine("uneti polje od 1 do 9:\n");
                        if(int.TryParse(Console.ReadLine(), out move) && move>=1 && move<=9)
                        {
                            x = (move-1)/3;
                            y = (move-1) % 3;

                            if (board[x, y] == ' ')
                            {
                                board[x, y] = player;
                                turn = 0;
                            }
                            else
                                Console.WriteLine("polje je vec popunjeno.");
                        }
                        else if(move<1 || move>9)
                            Console.WriteLine("nevalidan potez.");
                    }
                }
                PrintBoard();
          
                if (isTerminal() && isWinner(player))
                    Console.WriteLine("pobeda!");
                else if (isTerminal() && isWinner(comp))
                    Console.WriteLine("izgubili ste.");
                else if(isTerminal() && Remi())
                    Console.WriteLine("nereseno.");

            }

            static int Minimax(bool isMax)
            {
                if (Remi()) return 0;

                if (isWinner(player)) return +10;
                if (isWinner(comp)) return -10;


                if(!isMax)
                {
                    int best = int.MaxValue;

                    for(int i=0;i<3;i++)
                        for(int j=0;j<3;j++)
                            if (board[i,j]==' ')
                            {
                                char temp = board[i,j];
                                board[i,j] = comp;
                                best = Math.Min(best, Minimax(true));
                                board[i,j] = temp;
                            }
                    return best;
                }
                else
                {
                    int best = int.MinValue;

                    for (int i = 0; i < 3; i++)
                        for (int j = 0; j < 3; j++)
                            if (board[i, j] == ' ')
                            {
                                char temp = board[i, j];
                                board[i, j] = player;
                                best = Math.Max(best, Minimax(false));
                                board[i, j] = temp;
                            }
                    return best;
                }
            }

        }



        static void Main(string[] args)
        {
            TicTacToe xo = new TicTacToe();
            xo.PrintBoard();
            xo.ShowInstuctions();
            xo.Play(1);
        }
    }
}

