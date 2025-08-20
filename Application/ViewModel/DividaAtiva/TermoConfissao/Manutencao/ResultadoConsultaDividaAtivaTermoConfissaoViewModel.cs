namespace Application.ViewModel.DividaAtiva.TermoConfissao.Manutencao
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Executiva.Manutencao;
    using System.Collections.Generic;

    public class ResultadoConsultaDividaAtivaTermoConfissaoViewModel
    {
        public int DividaAtivaTermoConfissaoID { get; set; }
        public string Numero { get; set; }
        public string CpfCnpjInteressado { get; set; }
        public string NomeInteressado { get; set; }
        public ESituacaoDividaAtivaTermoConfissao SituacaoValorID { get; set; }
        public string CalendarioRecuperacaoCredito { get; set; }
        public string FaseDescricao => ExecucaoFiscal == null ? EFaseDividaAtiva.Administrativa.Descricao() : EFaseDividaAtiva.Executiva.Descricao();

        public ResultadoConsultaCobrancaDividaAtivaExecutivaViewModel ExecucaoFiscal { get; set; }
        public List<ResultadoConsultaDividaAtivaTermoConfissaoProcessoViewModel> Processos { get; set; } = new List<ResultadoConsultaDividaAtivaTermoConfissaoProcessoViewModel>();
    }
}