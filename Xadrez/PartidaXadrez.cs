
using System;
using System.Collections.Generic;
using jogoXadrez.Tabuleiro;
using jogoXadrez.Exceptions;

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

        public Peca VulneravelEnPassant { get; private set; }

        private readonly Stack<(Posicao casa, Peca anterior, Peca original)> historico = new();

        private void moverTorre(int linha, int de, int para, bool desfazer)
        {
            Peca torre = tab.RetirarPeca(new Posicao(linha, de));
            if (desfazer) torre.DecrementaMov();
            else torre.IncrementaQTDEMov();
            tab.ColocarPeca(torre, new Posicao(linha, para));
        }

        public Peca execMovimento(Posicao origem, Posicao destino)
        {
            Peca p = tab.peca(origem);
            Posicao casa = destino;
            if (p is Peao && origem.Coluna != destino.Coluna && tab.peca(destino) == null)
                casa = new Posicao(origem.Linha, destino.Coluna);

            historico.Push((casa, VulneravelEnPassant, p));
            tab.RetirarPeca(origem);
            Peca capturada = tab.RetirarPeca(casa);
            if (capturada != null) Capturadas.Add(capturada);
            p.IncrementaQTDEMov();
            int deslocamento = destino.Coluna - origem.Coluna;
            if (p is Rei && Math.Abs(deslocamento) == 2)
                moverTorre(origem.Linha, deslocamento > 0 ? 7 : 0, deslocamento > 0 ? 5 : 3, false);

            VulneravelEnPassant = p is Peao && Math.Abs(destino.Linha - origem.Linha) == 2 ? p : null;
            if (p is Peao && (destino.Linha == 0 || destino.Linha == 7))
            {
                Pecas.Remove(p);
                p = new Rainha(p.cor, tab);
                Pecas.Add(p);
            }
            tab.ColocarPeca(p, destino);
            return capturada;
        }

        public void desfazMoviento(Posicao origem, Posicao destino, Peca pCap)
        {
            var estado = historico.Pop();
            VulneravelEnPassant = estado.anterior;
            Peca p = tab.RetirarPeca(destino);
            if (p != estado.original)
            {
                Pecas.Remove(p);
                p = estado.original;
                Pecas.Add(p);
            }
            int deslocamento = destino.Coluna - origem.Coluna;
            if (p is Rei && Math.Abs(deslocamento) == 2)
                moverTorre(origem.Linha, deslocamento > 0 ? 5 : 3, deslocamento > 0 ? 7 : 0, true);
            p.DecrementaMov();
            tab.ColocarPeca(p, origem);
            if (pCap != null)
            {
                tab.ColocarPeca(pCap, estado.casa);
                Capturadas.Remove(pCap);
            }
        }

        public void ValidarPosOrigem(Posicao pos)
        {
            if(tab.peca(pos) == null)
            {
                throw new tabsException("Origem inválida");
            }
            if(JogadorAtual != tab.peca(pos).cor)
            {
                throw new tabsException("A peça escolhida não é sua");
            }
            if (!tab.peca(pos).existeMovimentosPossiveis())
            {
                throw new tabsException("Movimentos inválidos");
            }
        }
        public void ValidarPosDestino(Posicao destino, Posicao origem)
        {
            if (tab.peca(destino) is Rei || !tab.peca(origem).podeMoverPara(destino))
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
            historico.Pop(); // Movimento confirmado
            Xeque = EstaEmXeque(adversaria(JogadorAtual));
            if (Xeque && TesteXequeMate(adversaria(JogadorAtual)))
            {
                Terminada = true;
            }
            else
            {
                Turno++;
                mudaJogador();
            }
            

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
        // Ataques do rei e do peão são independentes de roque e avanço.
        private bool Atacada(int l, int c, Cor defesa)
        {
            foreach (Peca p in pecasAtivas(adversaria(defesa)))
            {
                int dl = l - p.posicao.Linha;
                int dc = Math.Abs(c - p.posicao.Coluna);
                if (p is Rei)
                {
                    if (Math.Max(Math.Abs(dl), dc) == 1) return true;
                }
                else if (p is Peao)
                {
                    if (dc == 1 && dl == (p.cor == Cor.Branco ? -1 : 1)) return true;
                }
                else if (p.MovimentosPossiveis()[l, c]) return true;
            }
            return false;
        }

        public bool PodeRocar(Rei r, int lado)
        {
            int l = r.cor == Cor.Branco ? 7 : 0;
            if (r.QtdeMov != 0 || r.posicao.Linha != l || r.posicao.Coluna != 4) return false;
            int canto = lado > 0 ? 7 : 0;
            if (tab.p(l, canto) is not Torre t || t.cor != r.cor || t.QtdeMov != 0) return false;
            for (int c = 4 + lado; c != canto; c += lado)
                if (tab.p(l, c) != null) return false;
            return !Atacada(l, 4, r.cor) && !Atacada(l, 4 + lado, r.cor)
                && !Atacada(l, 4 + 2 * lado, r.cor);
        }

        public bool EstaEmXeque(Cor cor)
        {
            Peca r = rei(cor) ?? throw new tabsException("Rei ausente no tabuleiro.");
            return Atacada(r.posicao.Linha, r.posicao.Coluna, cor);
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
            foreach (Cor cor in new[] { Cor.Branco, Cor.Preto })
            {
                int linha = cor == Cor.Branco ? 1 : 8;
                int peoes = cor == Cor.Branco ? 2 : 7;
                Peca[] fundo = {
                    new Torre(cor, tab), new Cavalo(cor, tab), new Bispo(cor, tab),
                    new Rainha(cor, tab), new Rei(cor, tab, this), new Bispo(cor, tab),
                    new Cavalo(cor, tab), new Torre(cor, tab)
                };
                for (int i = 0; i < 8; i++)
                {
                    char coluna = (char)('a' + i);
                    colocarNovaPeca(coluna, linha, fundo[i]);
                    colocarNovaPeca(coluna, peoes, new Peao(cor, tab, this));
                }
            }
        }
    }
}