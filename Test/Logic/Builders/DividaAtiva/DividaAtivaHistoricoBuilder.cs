namespace Test.Logic.Builders.DividaAtiva
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.Entities.DividaAtiva;

    public class DividaAtivaHistoricoBuilder
    {

        private int dividaAtivaHistoricoID;
        private int dividaAtivaID;
        private EAcaoDividaAtiva acaoValorID;
        private EFaseDividaAtiva? faseValorID;
        private ESituacaoDividaAtiva? situacaoValorID;
        private ESituacaoPagamentoDividaAtivaCobranca? situacaoPagamentoValorID;
        private int? dividaAtivaCobrancaControlePagamentoID;
        private int? processoMotivoID;
        private string descricao;
        private DateTime? dataAnteriorTermoInicial;
        private DateTime? dataTermoInicial;
        private decimal? valorAnteriorOriginal;
        private decimal? valorAnteriorDevido;
        private ESituacaoPenalidadeDividaAtiva? situacaoAnteriorPenalidadeValorID;
        private decimal? valorOriginal;
        private decimal? valorDevido;
        private ESituacaoPenalidadeDividaAtiva? situacaoPenalidadeValorID;


        public static DividaAtivaHistoricoBuilder CriarUmNovoHistorico()
        {
            return new DividaAtivaHistoricoBuilder();
        }

        public DividaAtivaHistoricoBuilder ComDividaAtivaHistoricoID(int dividaAtivaHistoricoID)
        {
            this.dividaAtivaHistoricoID = dividaAtivaHistoricoID;
            return this;
        }

        public DividaAtivaHistoricoBuilder ComDividaAtivaID(int dividaAtivaID)
        {
            this.dividaAtivaID = dividaAtivaID;
            return this;
        }

        public DividaAtivaHistoricoBuilder ComAcaoValorID(EAcaoDividaAtiva acaoValorID)
        {
            this.acaoValorID = acaoValorID;
            return this;
        }

        public DividaAtivaHistoricoBuilder ComSituacaoValorID(ESituacaoDividaAtiva situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        public DividaAtivaHistorico Criar()
        {
            return new DividaAtivaHistorico
            {
                DividaAtivaID = dividaAtivaID,
                DividaAtivaHistoricoID = dividaAtivaHistoricoID,
                SituacaoValorID = situacaoValorID,
                AcaoValorID = acaoValorID
            };
        }
    }
}
