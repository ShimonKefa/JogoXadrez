/*
using jogoXadrez.Tabuleiro;

namespace jogoXadrez.Xadrez
{ 
    public class Peao : Peca
    {
        private PartidaXadrez partida;
        public Peao(Cor cor, tabuleiro tab, PartidaXadrez partida) : base(cor, tab)
        {
            this.partida = partida;
        }
        private bool existeInimigo(Posicao pos)
        {
            Peca p = tab.peca(pos);
            return p != null && p.cor != cor;
        }

        private bool livre(Posicao pos)
        {
            return tab.peca(pos) == null;
        }

        public override bool[,] MovimentosPossiveis()
        {
            bool[,] mat = new bool[tab.Linhas, tab.Colunas];

            Posicao pos = new Posicao(0, 0);
            
            
        }

        public override string ToString()
        {
            return "P";
        }
    }
}
*/