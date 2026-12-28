
using System;
using jogoXadrez.Tabuleiro;

namespace jogoXadrez.Xadrez;

public class Rei : Peca
{
    private readonly PartidaXadrez partida;

    public Rei(Cor cor, tabuleiro tab, PartidaXadrez partida) : base(cor, tab)
    {
        this.partida = partida;
    }

    public override string ToString() => "R";

    public override bool[,] MovimentosPossiveis()
    {
        var mat = new bool[tab.Linhas, tab.Colunas];
        int l = posicao.Linha, c = posicao.Coluna;
        for (int i = -1; i <= 1; i++)
        for (int j = -1; j <= 1; j++)
        {
            if (i == 0 && j == 0) continue;
            var alvo = new Posicao(l + i, c + j);
            if (tab.PosicaoValidada(alvo) && tab.peca(alvo)?.cor != cor)
                mat[alvo.Linha, alvo.Coluna] = true;
        }
        if (partida.PodeRocar(this, 1)) mat[l, 6] = true;
        if (partida.PodeRocar(this, -1)) mat[l, 2] = true;
        return mat;
    }
}