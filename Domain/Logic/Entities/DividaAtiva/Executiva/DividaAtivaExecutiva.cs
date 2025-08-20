namespace Domain.Logic.Entities.DividaAtiva
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using System.Linq;

    public partial class DividaAtiva
    {
        internal void EnviarParaExecucaoFiscal(int usuarioID)
        {
            VerificaSePodeEnviarParaExecucaoFiscal();
            if (!EhValido) return;

            FaseValorID = EFaseDividaAtiva.Executiva;
            SituacaoValorID = ESituacaoDividaAtiva.EXECUÇÃO_FISCAL;

            AtribuirUsuarioEDataDeAtualizacao(usuarioID);
            AdicionarHistorico(EAcaoDividaAtiva.Execução_Fiscal, usuarioID);
        }

        internal void VerificaSePodeEnviarParaExecucaoFiscal()
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtiva.CDA_GERADA);
            ValidarInteressado();

            if (ObtemUltimaCDAAtiva() == null)
                AdicionarQuebraDeRegra("Divida não possui CDA ativa!");
            else if (DividaAtivaCobrancaValida.SituacaoPagamentoValorID.HasValue)
            {
                if (DividaAtivaCobrancaValida.SituacaoPagamentoValorID != ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO)
                {
                    AdicionarQuebraDeRegra($"Não é permitido enviar processo com a situação de pagamento {DividaAtivaCobrancaValida.SituacaoPagamentoValorID.Descricao()}!");
                    return;
                }

                if (ObtemUltimaCDAAtiva().PossuiPagamentoAtivo() && !ObtemUltimaCDAAtiva().ControlePagamentoValido.Pagamento.PossuiPagamentoEmAtraso())
                    AdicionarQuebraDeRegra($"A situação do pagamento é {DividaAtivaCobrancaValida.SituacaoPagamentoValorID.Descricao()} e o boleto não está vencido!");
            }
        }

        public DividaAtivaCobranca ObtemUltimaCDAAtiva()
        {
            return CobrancasAtivas.LastOrDefault(x => x.DividaAtivaCertidaoID.HasValue && x.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.CDA || x.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.CDA_Residual);
        }
    }
}