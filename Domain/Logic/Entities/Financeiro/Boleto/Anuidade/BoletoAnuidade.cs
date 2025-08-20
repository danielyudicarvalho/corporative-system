namespace Domain.Logic.Entities.Financeiro.Boleto
{
    using ConstantTypes;
    using System.Linq;
    using static System.DateTime;

    public partial class Boleto
    {
        public bool EhDeAnuidade()
        {
            return Guias.FirstOrDefault()?.Titulo?.TituloEhDeAnuidade() ?? false;
        }

        public bool PodeGerarBoletoResidualAnuidade()
        {
            var pode = GuiasComSituacao(ESituacaoGuia.ATIVO).Any(x => x.SaldoGuia > 0 && x.Titulo.SituacaoValorID == ESituacaoTitulo.ATIVO)
                    && SituacaoValorID == ESituacaoBoleto.PENDENTE
                    && GuiasComSituacao(ESituacaoGuia.ATIVO).Any(g => g.Movimentos.Any(tm => tm.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO))
                    && EhValido;

            if (!pode) return false;

            CopiarMensagensEstadoDoObjeto();

            if (!EhDeAnuidade()) return true;

            VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaOuDividaAtivaValida();
            if (EhValido) return true;

            ReverterMensagensEstadoDoObjeto();

            return false;
        }

        public bool PermiteImpressaoBoletoAnuidade()
        {
            if (DataVencimento < Now.Date || !EhValido) return false;

            if (SituacaoValorID != ESituacaoBoleto.PENDENTE) return false;

            if (Guias.Any(g => g.SituacaoValorID == ESituacaoGuia.CANCELADO || g.SituacaoValorID == ESituacaoGuia.SUBSTITUIDO)) return false;

            if (Guias.Any(g => g.Titulo.SituacaoValorID == ESituacaoTitulo.CANCELADO || g.Titulo.SituacaoValorID == ESituacaoTitulo.SUBSTITUÍDO)) return false;

            CopiarMensagensEstadoDoObjeto();
            VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaOuDividaAtivaValida();
            if (EhValido) return true;

            ReverterMensagensEstadoDoObjeto();
            return false;
        }
    }
}