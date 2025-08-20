namespace Application.ViewModel.DividaAtiva.Executiva.Peticionamento
{
    using Base;
    using Cadastro.Arquivo.Anexo;
    using Cadastro.Pessoa;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;

    public class GerarPeticionamentoDividaAtivaExecutivaViewModel : BaseViewModel
    {
        public int DividaAtivaCobrancaExecucaoFiscalID { get; set; }
        public PessoaViewModel Executado { get; set; }
        public NovoAnexoViewModel Anexo { get; set; }

        [Display(Name = "Foro:"), Required(ErrorMessage = "Obrigatório informar o Foro!")]
        public int? OrgaoJulgadorID { get; set; }
        public List<SelectListItem> Orgaos { get; set; } = new List<SelectListItem>();

        public List<ColaboradorGerarPeticionamentoDividaAtivaExecutivaViewModel> Colaboradores { get; set; } = new List<ColaboradorGerarPeticionamentoDividaAtivaExecutivaViewModel>();

        public string StyleDivVisualizarPdfPeticionamento => OrgaoJulgadorID.HasValue && Colaboradores.Any(c => c.Selecionado) ? string.Empty : "style=display:none";

        public void AdicionarRelatorio(byte[] relatorio)
        {
            Anexo = new NovoAnexoViewModel
            {
                Arquivo = relatorio,
                NomeArquivo = "Peticionamento.pdf"
            };
        }
    }
}