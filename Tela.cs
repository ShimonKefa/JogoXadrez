
using jogoXadrez.Exceptions;
using jogoXadrez.Tabuleiro;
using jogoXadrez.Xadrez;
using System.Collections.Generic;

namespace jogoXadrez.Tela
{
    public class tela
    {

        public static void PrintTab(tabuleiro tab)
        {
            for (int i = 0; i < tab.Linhas; i++)
            {
                System.Console.Write(8 - i + " ");
                for (int j = 0; j < tab.Colunas; j++)
                {
                    //imprime a peça na linha i e coluna j
                    if (tab.p(i, j) == null)
                    {
                        System.Console.Write("- ");
                    }
                    else
                    {
                        tela.ImprimirPeca(tab.p(i, j));
                    }
                }
                System.Console.WriteLine();
            }
            System.Console.WriteLine("  A B C D E F G H");
        }

         public static void PrintTab(tabuleiro tab, bool[,] posicoesPossiveis)
        {
            ConsoleColor fundoOriginal = Console.BackgroundColor;
            ConsoleColor fundoAlterado = ConsoleColor.DarkMagenta;
            for (int i = 0; i < tab.Linhas; i++)
            {
                System.Console.Write(8 - i + " ");
                for (int j = 0; j < tab.Colunas; j++)
                {
                    //imprime a peça na linha i e coluna j
                    if (posicoesPossiveis[i, j])
                    {
                        Console.BackgroundColor = fundoAlterado;
                    }
                    else
                    {
                        Console.BackgroundColor = fundoOriginal;
                    }
                    tela.ImprimirPeca(tab.p(i, j));
                    Console.BackgroundColor = fundoOriginal;
                }
                System.Console.WriteLine();
            }
            System.Console.WriteLine("  A B C D E F G H");
        }

        public static void ImprimirPeca(Peca peca)
        {
            if (peca == null)
            {
                System.Console.Write("- ");
            }
            else
            {
                if (peca.cor == Cor.Branco)
                {
                    System.Console.Write(peca);
                }
                else
                {
                    ConsoleColor aux = Console.ForegroundColor;
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    System.Console.Write(peca);
                    Console.ForegroundColor = aux;
                }
                System.Console.Write(" ");
            }
        }

        public static void ImprimirPartida(PartidaXadrez part)
        {
                    PrintTab(part.tab);
                    ImprimirPecasCapturadas(part);
                  
            if (!part.Terminada)
            {
                  Console.WriteLine($"Turno {part.Turno}");
                    Console.WriteLine($"Aguardando jogada: {part.JogadorAtual}");
                    if(part.Xeque){
                        System.Console.WriteLine("XEQUE");
                    }
            }
            else
            {
                System.Console.WriteLine("XequeMate");
                Console.WriteLine($"Vencedor: {part.JogadorAtual}");
            }
        }
        public static void ImprimirPecasCapturadas(PartidaXadrez part)
        {
            Console.WriteLine("Pecas Capturadas");
            Console.Write("Branca: ");
            ConsoleColor aux = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.White;
            ImrpimirConjunto(part.pecasCapturadas(Cor.Branco));
            Console.ForegroundColor = aux;
            Console.WriteLine();
            Console.Write("Pretas: ");
             ConsoleColor aux1 = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Yellow;
            ImrpimirConjunto(part.pecasCapturadas(Cor.Preto));
            Console.ForegroundColor = aux1;
            Console.WriteLine();
        }
        public static void ImrpimirConjunto(HashSet<Peca> Conjunto)
        {
            Console.Write("[");
            foreach(Peca x in Conjunto)
            {
                Console.Write(x + " ");
            }
            Console.Write("]");
        }

        public static posicaoXadrez LerPosicaoXadrez()
        {
            string s = Console.ReadLine() ?? throw new System.IO.EndOfStreamException();
            s = s.Trim().ToLowerInvariant();
            if (s.Length != 2 || s[0] < 'a' || s[0] > 'h' || s[1] < '1' || s[1] > '8')
                throw new tabsException("Use uma casa de a1 a h8.");
            return new posicaoXadrez(s[0], s[1] - '0');
        }
    }
}
