namespace Application.ViewModel.DividaAtiva.Executiva.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaCobrancaDividaAtivaExecutivaViewModel : BaseViewModel
    {
        [Display(Name = "Número do Processo Judicial:")]
        public string NumeroProcessoJudicial { get; set; }

        [Display(Name = "Tipo de Processo:")]
        public ETipoProcessoDividaAtiva? TipoProcessoValorID { get; set; }

        [Display(Name = "CPF/CNPJ Executado:")]
        public string CpfCnpjInteressado { get; set; }

        [Display(Name = "Nome Executado:")]
        public string NomeInteressado { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDividaAtivaExecutiva? SituacaoValorID { get; set; }

        [Display(Name = "Situação do Pagamento:")]
        public ESituacaoPagamentoDividaAtivaExecutiva? SituacaoPagamentoValorID { get; set; }

        [Display(Name = "Dt Início Distribuição:")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Dt Final Distribuição:")]
        public DateTime? DataFim { get; set; }

        public IEnumerable<ResultadoConsultaCobrancaDividaAtivaExecutivaViewModel> Dividas { get; set; }
    }
}
