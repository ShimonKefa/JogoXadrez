
using System;
using jogoXadrez.Tabuleiro;

namespace jogoXadrez.Xadrez;

public class Cavalo : Peca
{
    public Cavalo(Cor cor, tabuleiro tab) : base(cor, tab)
    {
    }

    public override string ToString() => "C";

    public override bool[,] MovimentosPossiveis()
    {
        var mat = new bool[tab.Linhas, tab.Colunas];
        int l = posicao.Linha, c = posicao.Coluna;
        for (int i = -2; i <= 2; i++)
        for (int j = -2; j <= 2; j++)
        {
            if (i == 0 && j == 0) continue;
            if (!(Math.Abs(i * j) == 2)) continue;
            var alvo = new Posicao(l + i, c + j);
            if (tab.PosicaoValidada(alvo) && tab.peca(alvo)?.cor != cor)
                mat[alvo.Linha, alvo.Coluna] = true;
        }
        return mat;
    }
}
