
using System;
using jogoXadrez.Tabuleiro;

namespace jogoXadrez.Xadrez;

public class Peao : Peca
{
    private readonly PartidaXadrez partida;

    public Peao(Cor cor, tabuleiro tab, PartidaXadrez partida) : base(cor, tab)
    {
        this.partida = partida;
    }

    public override string ToString() => "P";

    public override bool[,] MovimentosPossiveis()
    {
        var mat = new bool[tab.Linhas, tab.Colunas];
        int l = posicao.Linha, c = posicao.Coluna;
        int passo = cor == Cor.Branco ? -1 : 1;
        int frente = l + passo;
        if (frente < 0 || frente >= tab.Linhas) return mat;
        if (tab.p(frente, c) == null)
        {
            mat[frente, c] = true;
            if (QtdeMov == 0 && l == (cor == Cor.Branco ? 6 : 1)
                && tab.p(l + 2 * passo, c) == null)
                mat[l + 2 * passo, c] = true;
        }
        foreach (int lado in new[] { c - 1, c + 1 })
        {
            if (lado < 0 || lado >= tab.Colunas) continue;
            Peca alvo = tab.p(frente, lado);
            if (alvo != null)
                mat[frente, lado] = alvo.cor != cor;
            else if (tab.p(l, lado) is Peao vizinho && vizinho.cor != cor
                     && vizinho == partida.VulneravelEnPassant)
                mat[frente, lado] = true;
        }
        return mat;
    }
}
