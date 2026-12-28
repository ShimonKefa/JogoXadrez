using jogoXadrez.Tabuleiro;
using jogoXadrez.Tela;
using jogoXadrez.Exceptions;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Data.SqlTypes;
namespace jogoXadrez.Xadrez
{
    public class PartidaXadrez
    {
        public tabuleiro tab {get; private set;}
        public int Turno {get; private set;}
        public Cor JogadorAtual {get; private set;}
        public bool Terminada {get; private set;}
        private HashSet<Peca> Pecas;
        private HashSet<Peca> Capturadas;
        public bool Xeque {get; private set;}
        public PartidaXadrez()
        {
            tab = new  tabuleiro(8, 8);
            Turno = 1;
            JogadorAtual = Cor.Branco;
            Terminada = false;
            Pecas = new HashSet<Peca>();
            Capturadas = new HashSet<Peca>();
            ColocarPecas();
        }

        public Peca execMovimento(Posicao origem, Posicao destino)
        {
            Peca p = tab.RetirarPeca(origem);
            p.IncrementaQTDEMov();
            //tab.RetirarPeca(destino);
            Peca pCap = tab.RetirarPeca(destino);
            tab.ColocarPeca(p, destino);
            if(pCap != null)
            {
                Capturadas.Add(pCap);
            }
            return pCap;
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
            Peca pCap = execMovimento(origem, destino);
            
            if (EstaEmXeque(JogadorAtual))
            {
                desfazMoviento(origem, destino, pCap);  
                throw new tabsException("você se colocou em Xeque");
            }
            if (EstaEmXeque(adversaria(JogadorAtual)))
            {
                Xeque = true;
            }
            else
            {
                Xeque = false;
            }
            if (TesteXequeMate(adversaria(JogadorAtual)))
            {
                Terminada = true;
            }
            else
            {
                Turno++;
                mudaJogador();
            }
            

        }
        public void desfazMoviento(Posicao origem, Posicao destino, Peca pCap)
        {
           Peca p = tab.RetirarPeca(destino);
           p.DecrementaMov();
           if(pCap != null)
            {
                tab.ColocarPeca(pCap, destino);
                Capturadas.Remove(pCap);    
            }
            tab.ColocarPeca(p, origem);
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
        public void colocarNovaPeca(char col, int lin, Peca peca)
        {
            tab.ColocarPeca(peca, new posicaoXadrez(col, lin).ToPosicao());
            Pecas.Add(peca);
        }
        public HashSet<Peca> pecasCapturadas(Cor cor)
        {
            HashSet<Peca> aux = new HashSet<Peca>();
            foreach(Peca x in Capturadas)
            {
                if(x.cor == cor)
                {
                    aux.Add(x);
                }
            }
            return aux;
        }

        public HashSet<Peca> pecasAtivas(Cor cor)
        {
            HashSet<Peca> aux = new HashSet<Peca>();
            foreach(Peca x in Pecas)
            {
                if(x.cor == cor)
                {
                    aux.Add(x);
                }
            }
            aux.ExceptWith(pecasCapturadas(cor));
            return aux;
        }

        private Cor adversaria(Cor cor)
        {
            if(cor == Cor.Branco)
            {
                return Cor.Preto;
            }
            else
            {
                return Cor.Branco;
            }
        }
        private Peca rei(Cor cor)
        {
            foreach(Peca x in pecasAtivas(cor))
            {
                //utiliza-se o IS para avaliar quando uma variável de uma super-classe é uma instância de uma subclasse
                if(x is Rei)
                {
                    return x;
                }
            }
            return null;
        }
        public bool EstaEmXeque(Cor cor )
        {
            Peca r = rei(cor);
            if(r == null)
            {
                 throw new tabsException("Não tem rei da cor " + cor + " no tabuleiro!");
            }
            foreach(Peca x in pecasAtivas(adversaria(cor)))
            {
                bool[,] mat = x.MovimentosPossiveis();
                if(mat[r.posicao.Linha, r.posicao.Coluna])
                {
                    return true;
                }
            }
            return false;
        }
        public bool TesteXequeMate(Cor cor)
        {
            if (!EstaEmXeque(cor))
            {
                return false;
            }
            foreach(Peca x in pecasAtivas(cor))
            {
                bool[,] mat = x.MovimentosPossiveis();
                for(int i = 0; i < tab.Linhas; i++)
                {
                    for(int j = 0; j < tab.Colunas; j++)
                    {
                       if(mat[i,j])
                        {
                            Posicao origem = x.posicao;
                            Posicao destino = new Posicao(i,j);
                            Peca pcap = execMovimento(origem, destino);
                            bool testeXeque = EstaEmXeque(cor);
                            desfazMoviento(origem, destino, pcap);
                            if (!testeXeque)
                            {
                                return false;
                            }
                        }
                    }
                }
            }
            return true;
        }

        private void ColocarPecas()
        {
              // Peças brancas
            colocarNovaPeca('c', 1, new Torre(Cor.Branco, tab));
            colocarNovaPeca('c', 2, new Torre(Cor.Branco, tab));
            colocarNovaPeca('d', 2, new Torre(Cor.Branco, tab));
            colocarNovaPeca('e', 2, new Torre(Cor.Branco, tab));
            colocarNovaPeca('e', 1, new Torre(Cor.Branco, tab));
            colocarNovaPeca('d', 1, new Rei(Cor.Branco, tab));

            // Peças pretas
            colocarNovaPeca('c', 7, new Torre(Cor.Preto, tab));
            colocarNovaPeca('c', 8, new Torre(Cor.Preto, tab));
            colocarNovaPeca('d', 7, new Torre(Cor.Preto, tab));
            colocarNovaPeca('e', 7, new Torre(Cor.Preto, tab));
            colocarNovaPeca('e', 8, new Torre(Cor.Preto, tab));
            colocarNovaPeca('d', 8, new Rei(Cor.Preto, tab));
        }

    }
}