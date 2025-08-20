namespace Domain.Logic.Entities.Indicador.DividaAtiva
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;
    using Domain.Logic.ConstantTypes.Financeiro;
    using System;
    public class IndicadorDividaAtivaAdmAReceber : BaseEntity
    {
        public int Id { get; set; }
        public int DividaAtivaID { get; set; }
        public string Tipo { get; set; }
        public string Numero { get; set; }
        public string CDA { get; set; }
        public string Situacao { get; set; }
        public string SituacaoPagamento { get; set; }
        public string MesAno { get; set; }
        public decimal? ValorOriginal { get; set; }
        public decimal? Juros { get; set; }
        public decimal? Inpc { get; set; }
        public decimal? Multa { get; set; }
        public decimal? ValorAtualizado { get; set; }
        public int? TipoCriterioCobrancaID { get; set; }
        public DateTime? DataProcessamento { get; set; }
        public DateTime DataCadastro { get; set; }


        public void InformarValores(Entities.DividaAtiva.DividaAtiva dividaAtiva ,DividaAtivaMemoriaCalculo memoriaCalculo)
        {
            if(dividaAtiva?.DividaAtivaID != DividaAtivaID || !memoriaCalculo.EhValido) return;

            Tipo = dividaAtiva.ObterTipoProcesso();
            Numero = dividaAtiva.ProcessoAdministrativo?.NumeroProtocoloFormatado;
            CDA = dividaAtiva.ObtemUltimaCDAAtiva()?.CertidaoDividaAtiva?.NumeroFormatado;
            Situacao = dividaAtiva.SituacaoValorID.Descricao();
            SituacaoPagamento = dividaAtiva.DividaAtivaCobrancaValida?.SituacaoPagamentoValorID?.Descricao();
            ValorOriginal = memoriaCalculo.ValorOriginal;
            Inpc = memoriaCalculo.ObterValorDoAcrescimoPorTipo(EAcrescimoDecrescimo.Atualização_monetária) + memoriaCalculo.ObterValorDoAcrescimoPorTipo(EAcrescimoDecrescimo.Recalculo_INPC);
            Multa = memoriaCalculo.ObterValorDoAcrescimoPorTipo(EAcrescimoDecrescimo.Multa) + memoriaCalculo.ObterValorDoAcrescimoPorTipo(EAcrescimoDecrescimo.Multa_Moratória_2ª_Via);
            Juros = memoriaCalculo.ObterValorDoAcrescimoPorTipo(EAcrescimoDecrescimo.Juros) + memoriaCalculo.ObterValorDoAcrescimoPorTipo(EAcrescimoDecrescimo.Juros_Mora_2ª_Via);
            ValorAtualizado = memoriaCalculo.ValorAtualizado;
            TipoCriterioCobrancaID = memoriaCalculo.TipoCriterioCobrancaID;
            DataProcessamento = DateTime.Now;
        }

        public override bool EstadoValido()
        {
            if(DividaAtivaID <=0)
                AdicionarQuebraDeRegra("Informe a dívida ativa!");

            if(string.IsNullOrEmpty(MesAno))
                AdicionarQuebraDeRegra("Informe o mes ano!");

            if(DataCadastro ==DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            return EhValido;
        }
    }
}
