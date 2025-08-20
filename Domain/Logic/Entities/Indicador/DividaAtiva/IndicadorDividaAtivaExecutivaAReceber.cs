namespace Domain.Logic.Entities.Indicador.DividaAtiva
{
    using System;
    using System.Linq;
    using Commons.Util;
    using Architecture;
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using Domain.Logic.ConstantTypes.Financeiro;
    public class IndicadorDividaAtivaExecutivaAReceber : BaseEntity
    {
        public int Id { get; set; }
        public int DividaAtivaCobrancaExecucaoFiscalID { get; set; }
        public string Tipo { get; set; }
        public string NumeroProcesso { get; set; }
        public DateTime? DataDistribuicao { get; set; }
        public int? QtdCDAs { get; set; }
        public string Situacao { get; set; }
        public string Foro { get; set; }
        public string MesAno { get; set; }
        public decimal? ValorOriginal { get; set; }
        public decimal? Juros { get; set; }
        public decimal? Inpc { get; set; }
        public decimal? Multa { get; set; }
        public decimal? ValorAtualizado { get; set; }
        public decimal? ValorHonorarioSucumbencia { get; set; }
        public int? PercentualHonorarioSucumbencia { get; set; }
        public decimal? ValorDesconto { get; set; }
        public DateTime? DataProcessamento { get; set; }
        public DateTime DataCadastro { get; set; }


        public void InformarValores(DividaAtivaCobrancaExecucaoFiscal execucao, DividaAtivaCobrancaExecFiscMemoriaPag memoriaPagamento)
        {
            if(memoriaPagamento== null || !memoriaPagamento.EhValido) return;

            NumeroProcesso = execucao.NumeroProcessoJudicial;
            DataDistribuicao = execucao.DataDistribuicao;
            Situacao = execucao.SituacaoValorID.Descricao();
            Tipo = execucao.DividaAtivaCobranca.Dividas.First().ObterTipoProcesso();
            Foro = execucao.OrgaoJulgador?.Descricao;
            ValorOriginal = memoriaPagamento.MemoriaCalculoFinal.ValorOriginal;
            Inpc = memoriaPagamento.MemoriaCalculoFinal.ObterValorDoAcrescimoPorTipo(EAcrescimoDecrescimo.Atualização_monetária) + memoriaPagamento.MemoriaCalculoFinal.ObterValorDoAcrescimoPorTipo(EAcrescimoDecrescimo.Recalculo_INPC);
            Multa = memoriaPagamento.MemoriaCalculoFinal.ObterValorDoAcrescimoPorTipo(EAcrescimoDecrescimo.Multa) + memoriaPagamento.MemoriaCalculoFinal.ObterValorDoAcrescimoPorTipo(EAcrescimoDecrescimo.Multa_Moratória_2ª_Via);
            Juros = memoriaPagamento.MemoriaCalculoFinal.ObterValorDoAcrescimoPorTipo(EAcrescimoDecrescimo.Juros) + memoriaPagamento.MemoriaCalculoFinal.ObterValorDoAcrescimoPorTipo(EAcrescimoDecrescimo.Juros_Mora_2ª_Via);
            ValorAtualizado = memoriaPagamento.MemoriaCalculoFinal.ValorAtualizado;
            PercentualHonorarioSucumbencia = memoriaPagamento.PercentualHonorarioSucumbencia;
            ValorHonorarioSucumbencia = memoriaPagamento.ValorHonorarioSucumbencia;
            ValorDesconto = memoriaPagamento.ValorDesconto;
            QtdCDAs = execucao.CertidoesDividaAtiva.Count;
            DataProcessamento = DateTime.Now;
        }

        public override bool EstadoValido()
        {
            if (DividaAtivaCobrancaExecucaoFiscalID <= 0)
                AdicionarQuebraDeRegra("Informe a dívida ativa!");

            if (string.IsNullOrEmpty(MesAno))
                AdicionarQuebraDeRegra("Informe o mes ano!");

            if (DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            return EhValido;
        }
    }
}
