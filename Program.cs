
using jogoXadrez.Exceptions;
using jogoXadrez.Tabuleiro;
using jogoXadrez.Tela;
using jogoXadrez.Xadrez;

namespace jogoXadrez;

class Program
{
    static void Main(string[] args)
    {
        if (args.Contains("--testar"))
        {
            Testes.Executar();
            return;
        }
        var part = new PartidaXadrez();
        while (!part.Terminada)
        {
            try
            {
                Console.Clear();
                tela.ImprimirPartida(part);
                Console.Write("Origem: ");
                Posicao origem = tela.LerPosicaoXadrez().ToPosicao();
                part.ValidarPosOrigem(origem);
                Console.Clear();
                tela.PrintTab(part.tab, part.tab.peca(origem).MovimentosPossiveis());
                Console.Write("Destino: ");
                Posicao destino = tela.LerPosicaoXadrez().ToPosicao();
                part.ValidarPosDestino(destino, origem);
                part.RealizaJogada(origem, destino);
            }
            catch (tabsException ex)
            {
                Console.WriteLine(ex.Message + " Pressione Enter.");
                if (Console.ReadLine() == null) return;
            }
            catch (System.IO.EndOfStreamException) { return; }
        }
        Console.Clear();
        tela.ImprimirPartida(part);
        Console.ReadLine();
    }
}