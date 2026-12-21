using jogoXadrez.Tabuleiro;
using jogoXadrez.Tela;
using jogoXadrez.Exceptions;
namespace jogoXadrez.Xadrez
{
    public class PartidaXadrez
    {
        public tabuleiro tab {get; private set;}
        public int Turno {get; private set;}
        public Cor JogadorAtual {get; private set;}
        public bool Terminada {get; private set;}
        public PartidaXadrez()
        {
            tab = new  tabuleiro(8, 8);
            Turno = 1;
            JogadorAtual = Cor.Branco;
            Terminada = false;
            ColocarPecas();
        }

        public void execMovimento(Posicao origem, Posicao destino)
        {
            Peca p = tab.RetirarPeca(origem);
            tab.RetirarPeca(destino);
            tab.ColocarPeca(p, destino);
        }
        public void ValidarPosOrigem(Posicao pos)
        {
            if(tab.peca(pos) == null)
            {
                throw new tabsException("Origem inválida");
            }
            if(JogadorAtual != tab.peca(pos).cor)
            {
                throw new tabsException("A peça escolida não é sua");
            }
            if (!tab.peca(pos).existeMovimentosPossiveis())
            {
                throw new tabsException("Movimentos inválidos");
            }
        }
        public void ValidarPosDestino(Posicao destino, Posicao origem)
        {
            if (!tab.peca(origem).podeMoverPara(destino))
            {
                throw new tabsException("Movimentos inválidos");
            }
        }

        public void RealizaJogada(Posicao origem, Posicao destino)
        {
            execMovimento(origem, destino);
            Turno++;
            mudaJogador();            
        }
        private void mudaJogador()
        {
            if(JogadorAtual == Cor.Branco)
            {
                JogadorAtual = Cor.Preto;
            }
            else
            {
                JogadorAtual = Cor.Branco;
            }
        }
        private void ColocarPecas()
        {
            //peoes pretos
            /*
            tab.ColocarPeca(new Peao(Cor.Preto, tab) , new posicaoXadrez('a', 7).ToPosicao());
            tab.ColocarPeca(new Peao(Cor.Preto, tab) , new posicaoXadrez('b', 7).ToPosicao());
            tab.ColocarPeca(new Peao(Cor.Preto, tab) , new posicaoXadrez('c', 7).ToPosicao());
            tab.ColocarPeca(new Peao(Cor.Preto, tab) , new posicaoXadrez('d', 7).ToPosicao());
            tab.ColocarPeca(new Peao(Cor.Preto, tab) , new posicaoXadrez('e', 7).ToPosicao());
            tab.ColocarPeca(new Peao(Cor.Preto, tab) , new posicaoXadrez('f', 7).ToPosicao());
            tab.ColocarPeca(new Peao(Cor.Preto, tab) , new posicaoXadrez('g', 7).ToPosicao());
            tab.ColocarPeca(new Peao(Cor.Preto, tab) , new posicaoXadrez('h', 7).ToPosicao());
            */  
            //torres Pretas
            tab.ColocarPeca(new Torre(Cor.Preto, tab) , new posicaoXadrez('a', 8).ToPosicao());
            tab.ColocarPeca(new Torre(Cor.Preto, tab) , new posicaoXadrez('h', 8).ToPosicao());

            //Cavalos Pretos
            /*
            tab.ColocarPeca(new Cavalo(Cor.Preto, tab) , new posicaoXadrez('b', 8).ToPosicao());
            tab.ColocarPeca(new Cavalo(Cor.Preto, tab) , new posicaoXadrez('g', 8).ToPosicao());
            */
            //Bispos Pretos
            tab.ColocarPeca(new Bispo(Cor.Preto, tab) , new posicaoXadrez('c', 8).ToPosicao());
            tab.ColocarPeca(new Bispo(Cor.Preto, tab) , new posicaoXadrez('f', 8).ToPosicao());

            //rainha
            tab.ColocarPeca(new Rainha(Cor.Branco, tab), new posicaoXadrez('d', 1).ToPosicao());
            tab.ColocarPeca(new Rainha(Cor.Preto, tab), new posicaoXadrez('d', 8).ToPosicao());
            
            //rei 
            tab.ColocarPeca(new Rei(Cor.Branco, tab), new posicaoXadrez('e', 1).ToPosicao());
            tab.ColocarPeca(new Rei(Cor.Preto, tab), new posicaoXadrez('e', 8).ToPosicao());

            //Bispos Brancos
            tab.ColocarPeca(new Bispo(Cor.Branco, tab) , new posicaoXadrez('c', 1).ToPosicao());
            tab.ColocarPeca(new Bispo(Cor.Branco, tab) , new posicaoXadrez('f', 1).ToPosicao());

            //Cavalos Brancos
            /*
            tab.ColocarPeca(new Cavalo(Cor.Branco, tab) , new posicaoXadrez('b', 1).ToPosicao());
            tab.ColocarPeca(new Cavalo(Cor.Branco, tab) , new posicaoXadrez('g', 1).ToPosicao());

            //peoes Brancos
            tab.ColocarPeca(new Peao(Cor.Branco, tab) , new posicaoXadrez('a', 2).ToPosicao());
            tab.ColocarPeca(new Peao(Cor.Branco, tab) , new posicaoXadrez('b', 2).ToPosicao());
            tab.ColocarPeca(new Peao(Cor.Branco, tab) , new posicaoXadrez('c', 2).ToPosicao());
            tab.ColocarPeca(new Peao(Cor.Branco, tab) , new posicaoXadrez('d', 2).ToPosicao());
            tab.ColocarPeca(new Peao(Cor.Branco, tab) , new posicaoXadrez('e', 2).ToPosicao());
            tab.ColocarPeca(new Peao(Cor.Branco, tab) , new posicaoXadrez('f', 2).ToPosicao());
            tab.ColocarPeca(new Peao(Cor.Branco, tab) , new posicaoXadrez('g', 2).ToPosicao());
            tab.ColocarPeca(new Peao(Cor.Branco, tab) , new posicaoXadrez('h', 2).ToPosicao());
            */
            //torres brancas
            tab.ColocarPeca(new Torre(Cor.Branco, tab) , new posicaoXadrez('a', 1).ToPosicao());
            tab.ColocarPeca(new Torre(Cor.Branco, tab) , new posicaoXadrez('h', 1).ToPosicao());
        }

    }
}