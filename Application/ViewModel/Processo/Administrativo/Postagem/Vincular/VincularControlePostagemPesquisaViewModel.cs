namespace Application.ViewModel.Processo.Administrativo.Postagem.Vincular
{
    using Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class VincularControlePostagemPesquisaViewModel : BaseViewModel
    {
        public VincularControlePostagemPesquisaViewModel()
        {
            Processos = new List<ResultadoPesquisaVincularControlePostagemViewModel>();
        }

        [Display(Name = "CPF/CNPJ do Interessado:"), StringLength(18, ErrorMessage = "CPF/CNPJ do Interessado deve ter no máximo 18 caracteres!")]
        public string CpfCnpjInteressado { get; set; }

        [Display(Name = "Nome do Interessado:"), StringLength(200, ErrorMessage = "Nome do Interessado deve ter no máximo 200 caracteres!")]
        public string NomeInteressado { get; set; }

        [Display(Name = "Número do Protocolo:"), StringLength(20, ErrorMessage = "Número do Protocolo deve ter no máximo 20 caracteres!")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Serviço:")]
        public int? ServicoID { get; set; }
        public List<SelectListItem> Servicos { get; set; }

        [Display(Name = "Área Atual:")]
        public int? AreaAtualID { get; set; }
        public List<SelectListItem> AreasAtuais { get; set; }

        public List<ResultadoPesquisaVincularControlePostagemViewModel> Processos { get; set; }
    }
}