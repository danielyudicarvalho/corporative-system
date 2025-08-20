namespace Application.ViewModel.DividaAtiva.TermoConfissao.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaDividaAtivaTermoConfissaoViewModel : BaseViewModel
    {
        [Display(Name = "Número do Processo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Número do Termo:")]
        public string NumeroTermo { get; set; }

        [Display(Name = "Tipo de Processo:")]
        public ETipoProcessoDividaAtiva? TipoProcessoValorID { get; set; }

        [Display(Name = "CPF/CNPJ Interessado:")]
        public string CpfCnpjInteressado { get; set; }

        [Display(Name = "Nome Interessado:")]
        public string NomeInteressado { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDividaAtivaTermoConfissao? SituacaoValorID { get; set; }

        [Display(Name = "Tipo:")]
        public ETipoTermo? TipoTermo { get; set; }


        [Display(Name = "Situação do Pagamento:")]
        public ESituacaoPagamentoDividaAtivaCobrancaTermoConfissao? SituacaoPagamentoValorID { get; set; }

        [Display(Name = "Exercício:")]
        public int? Exercicio { get; set; }

        [Display(Name = "Fase:")]
        public EFaseDividaAtiva? FaseValorID { get; set; }

        public List<ResultadoConsultaDividaAtivaTermoConfissaoViewModel> Termos { get; set; } = new List<ResultadoConsultaDividaAtivaTermoConfissaoViewModel>();
    }

    public enum ETipoTermo
    {
        Termo_de_Confissão,
        Recuperação_de_Crédito
    }

   
}