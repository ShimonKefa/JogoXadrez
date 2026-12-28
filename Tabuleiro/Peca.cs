using System.Runtime.InteropServices;

namespace jogoXadrez.Tabuleiro
{
    public abstract class Peca
    {
        public Posicao posicao { get; set;}
        public Cor cor {get; protected set;}
        public int QtdeMov {get; protected set;}
        public tabuleiro tab {get; set;}

        public abstract bool[,] MovimentosPossiveis();

        public Peca()
        {
            
        }
        public bool existeMovimentosPossiveis()
        {
            bool[,] mat = MovimentosPossiveis();
            for(int i = 0; i < tab.Linhas; i++)
            {
                for(int j = 0; j < tab.Colunas; j++)
                {
                    if (mat[i, j])
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        public bool podeMoverPara(Posicao pos)
        {
            return MovimentosPossiveis()[pos.Linha, pos.Coluna];
        }

        public Peca(Cor cor, tabuleiro tab)
        {
            this.posicao = null;
            this.cor = cor;
            this.tab = tab;
            this.QtdeMov = 0;
        }

        public void IncrementaQTDEMov()
        {
            QtdeMov++;
        }
        
        public void DecrementaMov()
        {
            QtdeMov--;
        }

        
    }
}