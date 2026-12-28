
using System;
using jogoXadrez.Tabuleiro;

namespace jogoXadrez.Xadrez;

public class Bispo : Peca
{
    public Bispo(Cor cor, tabuleiro tab) : base(cor, tab)
    {
    }

    public override string ToString() => "B";

    public override bool[,] MovimentosPossiveis()
    {
        var mat = new bool[tab.Linhas, tab.Colunas];
        int l = posicao.Linha, c = posicao.Coluna;
        for (int i = -1; i <= 1; i++)
        for (int j = -1; j <= 1; j++)
        {
            if (i == 0 && j == 0) continue;
            if (!(Math.Abs(i) == Math.Abs(j))) continue;
            for (int passo = 1; passo <= 7; passo++)
            {
                var alvo = new Posicao(l + i * passo, c + j * passo);
                if (!tab.PosicaoValidada(alvo)) break;
                Peca ocupante = tab.peca(alvo);
                if (ocupante?.cor == cor) break;
                mat[alvo.Linha, alvo.Coluna] = true;
                if (ocupante != null) break;
            }
        }
        return mat;
    }
}
