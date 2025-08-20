namespace Application.ViewModel.Anuidade.Cobranca.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Anuidade.Cobranca;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class ConsultaAnuidadeCobrancaViewModel : BaseViewModel
    {
        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Número Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Razão Social:")]
        public string RazaoSocial { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoAnuidadeCobrancaFiltro? SituacaoValorID { get; set; }

        [Display(Name = "Situação Postagem:")]
        public ESituacaoPostagem? SituacaoPostagemValorID { get; set; }

        [Display(Name = "Nova Ação:")]
        public ENovaAcaoAnuidadeCobranca? NovaAcaoValorID { get; set; }

        [Display(Name = "Exercício:")]
        public int? Exercicio { get; set; }
        public List<SelectListItem> Exercicios { get; set; } = new List<SelectListItem>();

        [Display(Name = "Situação Notificação/Despacho:")]
        public EFiltroPesquisaDocumentoAnuidadeCobranca? FiltroPesquisaDocumentoAnuidadeCobrancaID { get; set; }

        public IEnumerable<ResultadoConsultaAnuidadeCobrancaViewModel> Cobrancas { get; set; } = new List<ResultadoConsultaAnuidadeCobrancaViewModel>();
    }
}