namespace Domain.Logic.Entities.Financeiro
{
    using ConstantTypes;
    using System.Linq;
    using System.Collections.Generic;
    public partial class Titulo
    {
        const int primeiraParacela = 1;

        public bool PodeImprimirBoleto()
        {
            return PodeImprimirBoleto(primeiraParacela);
        }
        public bool PodeImprimirBoleto(int numeroParcela)
        {
            if (!PodeGerarSegundaViaOuImprimirBoleto(numeroParcela)) return false;

            return !ObterBoletoPorParcela(numeroParcela).EstaVencido();
        }
        public bool PodeGerarSegundaViaBoleto()
        {
            return PodeGerarSegundaViaBoleto(primeiraParacela);
        }
        public bool PodeGerarSegundaViaBoleto(int numeroParcela)
        {
            return PodeGerarSegundaViaOuImprimirBoleto(numeroParcela) && ObterBoletoPorParcela(numeroParcela).EstaVencido();
        }
        public Boleto.Boleto ObterBoletoPorParcelaComBaixaPorRetornoENaoExecutouRotinaPosBaixa(int numeroParcela)
        {
            return GuiasAtivas.FirstOrDefault(g => g.NumeroParcela == numeroParcela && g.Boleto != null && !g.Boleto.ExecutouRotinaAposBaixa && g.Boleto.EstaBaixadoAutomaticoOuPorRetornoOnline())?.Boleto;
        }

        public Boleto.Boleto ObterBoletoPorId(int boletoID)
        {
            return Guias.FirstOrDefault(g => g.BoletoID == boletoID)?.Boleto;
        }

        public Boleto.Boleto ObterBoletoBoletoDaPrimeiraParcela()
        {
            return GuiasAtivas.FirstOrDefault(g => g.NumeroParcela == primeiraParacela)?.Boleto;
        }

        public Boleto.Boleto ObterBoletoPorParcela(int numeroParcela)
        {
            return GuiasAtivas.FirstOrDefault(g => g.NumeroParcela == numeroParcela)?.Boleto;
        }

        internal void VerificaSePodeObterOuGerarBoletoParaImpressao(int numeroParcela)
        {
            if (GuiasAtivas.All(g => g.NumeroParcela != numeroParcela))
            {
                AdicionarQuebraDeRegra($"Não existe guia(s) com o número {numeroParcela}!");
                return;
            }

            var boleto = ObterBoletoPorParcela(numeroParcela);
            if (boleto == null) return;

            boleto.VerificaSePodeSerImpresso();
            if (!boleto.EhValido)
            {
                AdicionarQuebrasDeRegra(boleto.ObterMensagens());
                return;
            }
            boleto.ValorDoBoletoEhIgualAoValorDasGuias();
            if (boleto.EhValido) return;


            AdicionarQuebrasDeRegra(boleto.ObterMensagens());
        }

        private bool PodeGerarSegundaViaOuImprimirBoleto(int numeroParcela)
        {
            if (!EstaComASituacao(ESituacaoTitulo.ATIVO)) return false;

            return ObterBoletoPorParcela(numeroParcela) != null;
        }

        internal List<Guia> CopiarGuiasParaGerar2Via(int numeroParcela, int usuarioID)
        {
            return ObterGuiasAtivasPorParcela(numeroParcela)
                .Where(g => g.NaoEhSegundaVia())
                .Select(g => g.Clonar(usuarioID)).ToList();
        }
    }
}