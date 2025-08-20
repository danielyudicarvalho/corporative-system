namespace Application.ViewModel.Cadastro.Arquivo.Documento.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class ConsultaDocumentoViewModel : BaseViewModel
    {
        public int DocumentoID { get; set; }

        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDocumento? SituacaoValorID { get; set; }

        [Display(Name = "Serviço:")]
        public int? ServicoID { get; set; }
        public List<SelectListItem> Servicos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Área:")]
        public int? AreaID { get; set; }
        public List<SelectListItem> Areas { get; set; } = new List<SelectListItem>();

        public IEnumerable<ResultadoConsultaDocumentoViewModel> Documentos { get; set; } = new List<ResultadoConsultaDocumentoViewModel>();
    }
}