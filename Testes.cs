
using jogoXadrez.Tabuleiro;
using jogoXadrez.Xadrez;

namespace jogoXadrez;

static class Testes
{
    static Posicao Casa(string s) => new posicaoXadrez(s[0], s[1] - '0').ToPosicao();

    static PartidaXadrez Jogar(string lances)
    {
        var p = new PartidaXadrez();
        foreach (string lance in lances.Split(' '))
        {
            var a = Casa(lance[..2]);
            var b = Casa(lance[2..]);
            p.ValidarPosOrigem(a);
            p.ValidarPosDestino(b, a);
            p.RealizaJogada(a, b);
        }
        return p;
    }

    static void Verificar(bool ok, string nome)
    {
        if (!ok) throw new Exception("Falhou em " + nome);
        Console.WriteLine("OK - " + nome);
    }

    public static void Executar()
    {
        var p = new PartidaXadrez();
        Verificar(p.pecasAtivas(Cor.Branco).Count == 16 && p.pecasAtivas(Cor.Preto).Count == 16, "32 peças");
        p = Jogar("f2f3 e7e5 g2g4 d8h4");
        Verificar(p.Terminada && p.Xeque && p.JogadorAtual == Cor.Preto, "mate do louco");
        p = Jogar("e2e4 d7d5 f1b5");
        Verificar(p.Xeque && !p.Terminada && p.tab.peca(Casa("c7")) is Peao, "xeque com defesa");
        p = Jogar("e2e4 a7a6 e4e5 d7d5 e5d6");
        Verificar(p.tab.peca(Casa("d5")) == null && p.tab.peca(Casa("d6")) is Peao, "en passant");
        p = Jogar("e2e4 e7e5 g1f3 b8c6 f1c4 g8f6 e1g1");
        Verificar(p.tab.peca(Casa("f1")) is Torre && p.tab.peca(Casa("g1")) is Rei, "roque pequeno");
        p = Jogar("d2d4 d7d5 b1c3 b8c6 c1f4 c8f5 d1d2 d8d7 e1c1");
        Verificar(p.tab.peca(Casa("d1")) is Torre && p.tab.peca(Casa("c1")) is Rei, "roque grande");
        p = Jogar("a2a4 h7h5 a4a5 h5h4 a5a6 h4h3 a6b7 h3g2 b7a8");
        Verificar(p.tab.peca(Casa("a8")) is Rainha, "promoção");
    }
}