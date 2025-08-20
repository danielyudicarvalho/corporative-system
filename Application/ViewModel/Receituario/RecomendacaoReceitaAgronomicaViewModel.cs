namespace Application.ViewModel.Receituario
{
    using Base;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using System.Collections.Generic;
    using Visualizar;
    public class RecomendacaoReceitaAgronomicaViewModel : BaseViewModel
    {
        public bool Profissional { get; set; }

        public int ReceitaAgronomicaID { get; set; }

        [Display(Name = "Quantidade de receitas já utilizada:")]
        public int QuantidadeUtilizada { get; set; }

        [Display(Name = "Quantidade de receitas disponíveis para emissão:")]
        public int Saldo { get; set; }

        [Display(Name = "Nome produtor:")]
        public string Nome { get; set; }

        [Display(Name = "CPF/CNPJ produtor:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Cultura:")]
        public string CulturaDescricao { get; set; }
        public int CulturaIDIAGRO { get; set; }

        [Display(Name = "Local de devolução das Embalagens vazias:"), Required(ErrorMessage = "Selecione o local de devolução das embalagens.")]
        public int? LocalDescarteEmbalagemID { get; set; }
        public List<SelectListItem> Locais { get; set; }
        public List<VisualizarReceitaAgronomicaRecomendacaoTecnicaViewModel> RecomendacoesTecnicas { get; set; } = new List<VisualizarReceitaAgronomicaRecomendacaoTecnicaViewModel>();

        private RecomendacaoTecnicaViewModel recomendacaoTecnicaViewModel;
        public RecomendacaoTecnicaViewModel RecomendacaoTecnicaViewModel
        {
            get { return recomendacaoTecnicaViewModel ?? (recomendacaoTecnicaViewModel = new RecomendacaoTecnicaViewModel()); }
            set { recomendacaoTecnicaViewModel = value; }
        }
    }
}