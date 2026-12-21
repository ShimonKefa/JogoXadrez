using jogoXadrez.Exceptions;
using jogoXadrez.Tabuleiro;
using jogoXadrez.Tela;
using jogoXadrez.Xadrez;

namespace jogoXadrez{
    class Program{
        static void Main(){
            try
            {
            PartidaXadrez part = new PartidaXadrez();
                while (!part.Terminada)
                {
                    try
                    {
                        Console.Clear();
                    tela.PrintTab(part.tab);
                    Console.WriteLine($"Turno {part.Turno}");
                    Console.WriteLine($"Aguardando jogada: {part.JogadorAtual}");
                    System.Console.WriteLine();
                    System.Console.Write("origem: ");
                    Posicao origem = tela.LerPosicaoXadrez().ToPosicao();
                    part.ValidarPosOrigem(origem);    
                    
                    bool[,] posicoesPossiveis = part.tab.peca(origem).MovimentosPossiveis();

                    Console.Clear();
                    tela.PrintTab(part.tab, posicoesPossiveis);

                    System.Console.Write("destino: ");
                    Posicao destino = tela.LerPosicaoXadrez().ToPosicao();
                    part.ValidarPosDestino(destino, origem);

                    part.RealizaJogada(origem, destino);
                    
                    }
                    catch(tabsException ex)
                    {
                        System.Console.WriteLine(ex.Message);
                    }
                }
            
            }
            catch (tabsException ex)
            {
                System.Console.WriteLine(ex.Message);
            }            
            Console.ReadLine();
        }
    }
}