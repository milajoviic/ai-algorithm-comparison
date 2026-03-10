using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tic_tac_toe_a_b
{
    internal class Program
    {
        public class TicTacToe
        {
            private static char[,] board = { { ' ', ' ', ' ' }, { ' ', ' ', ' ' }, { ' ', ' ', ' ' } };
            public static char[,] Board { get; set; }

            private static char player = 'X';
            private static char comp = 'O';

            public char Player { get; set; }
            public char Comp { get; set; }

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

            public void ShowInstructions()
            {
                Console.WriteLine("\nIzaberi polje obelezeno brojevima od 1 do 9:\n\n");

                Console.WriteLine("\t\t\t 1 | 2 | 3 \n");
                Console.WriteLine("\t\t\t-----------\n");
                Console.WriteLine("\t\t\t 4 | 5 | 6 \n");
                Console.WriteLine("\t\t\t-----------\n");
                Console.WriteLine("\t\t\t 7 | 8 | 9 \n\n");
            }

            private static bool isWinner(char c)
            {
                //provera redova i kolona:
                for(int i = 0;i<3;i++)
                {
                    if ((board[0, i] == c && board[1, i] == c && board[2, i] == c) ||
                        (board[i, 0] == c && board[i, 1] == c && board[i, 2] == c))
                        return true;
                }
                //provera dijagonala:
                if ((board[0, 0] == c && board[1, 1] == c && board[2, 2] == c) ||
                    (board[0, 2] == c && board[1, 1] == c && board[2, 0] == c)) return true;
                return false;
            }
            private static bool isRemi()
            { 
                foreach(char c in board)
                    if(c!=player && c!=comp) return false;
                if (!isWinner(player) && !isWinner(comp)) return true;
                return false;
            }

            private static bool isTerminal()
            {
                return isWinner(player) || isWinner(comp) || isRemi();
            }

            static int AlphaBeta(bool isMax, int alpha, int beta)
            {
                if (isRemi()) return 0;

                if (isWinner(player)) return +10;
                else if (isWinner(comp)) return -10;

                if (isMax)
                {
                    int bestVal = int.MinValue;

                    for (int i = 0; i < 3; i++)
                        for (int j = 0; j < 3; j++)
                            if (board[i, j] == ' ')
                            {
                                board[i, j] = player;
                                bestVal = Math.Max(bestVal, AlphaBeta(false, alpha, beta));
                                board[i, j] = ' ';

                                alpha = Math.Max(alpha, bestVal);
                                if (beta <= alpha) return bestVal;
                            }
                    return bestVal;
                }
                else 
                {
                    int bestVal = int.MaxValue;

                    for(int i = 0;i<3;i++)
                        for(int j=0;j<3;j++)
                            if (board[i,j] == ' ')
                            {
                                board[i,j] = comp;
                                bestVal = Math.Min(bestVal, AlphaBeta(true, alpha, beta));
                                board[i, j] = ' ';

                                beta = Math.Min(beta, bestVal);
                                if (beta <= alpha) return bestVal;
                            }
                    return bestVal;
                }
            }

            //funkcija evaluacije i funkcija za igru:
            public static int FindBestMove()
            {
                int x = -1, y = -1;
                int best = int.MaxValue;
               
                for(int i=0;i<3;i++)
                    for(int j=0;j<3;j++)
                        if (board[i,j] != 'X' && board[i,j] != 'O')
                        {
                            char temp = board[i,j];
                            board[i,j] = comp;
                            int move = AlphaBeta(true, int.MinValue, int.MaxValue);
                            board[i,j] = temp;

                            if(move<best)
                            {
                                best = move;
                                x = i;
                                y = j;
                            }

                        }
                return x * 3 + y;
            }
            
            public void Play(int turn)
            {
                int x = -1, y = -1;
                PrintBoard();
                ShowInstructions();

                while(!isTerminal())
                {
                    int n;
                    int move;
                    if(turn == 0)
                    {
                        //ovo znaci da igra kompjuter:
                        n = FindBestMove();
                        x = n / 3;
                        y = n % 3;

                        board[x,y] = comp;
                        PrintBoard();
                        ShowInstructions();
                        turn = 1;
                    }
                    else
                    {
                        //ovo znaci da igra covek/igrac:
                        if (int.TryParse(Console.ReadLine(), out move) && move >= 1 && move <= 9)
                        {
                            x = (move - 1) / 3;
                            y = (move - 1) % 3;

                            if (board[x, y] == ' ')
                            {
                                board[x, y] = player;
                                turn = 0;
                            }
                            else
                            {
                                Console.WriteLine("polje je vec popunjeno, probati drugo: \n");
                                PrintBoard();
                                ShowInstructions();
                            }
                        }
                        else if (move < 1 || move > 9) Console.WriteLine("uneli ste nevalidan potez, probati opet uz uputstva:\n");
                    }

                }
                PrintBoard();
                if (isWinner(player)) Console.WriteLine("pobedili ste!");
                else if (isWinner(comp)) Console.WriteLine("izgubili ste!");
                else if (isRemi()) Console.WriteLine("nereseno je!");

            }

        }
        static void Main(string[] args)
        {
            TicTacToe xo = new TicTacToe();
            xo.ShowInstructions();
            xo.Play(1);
        }
    }
}
