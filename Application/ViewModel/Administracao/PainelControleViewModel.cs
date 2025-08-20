namespace Application.ViewModel.Administracao
{
    using System.Collections.Generic;

    public class PainelControleViewModel
    {
        public PainelControleViewModel()
        {
            Wbs = new List<PainelControleWbsViewModel>();
        }

        public string EnderecoWbs { get; set; }
        public string UrlWsIagroAgrotoxicoCulturasCULTURAS { get; set; }
        public string UrlWsIagroAgrotoxicoCulturasPRAGASDIAGNOSTICOS { get; set; }
        public string UrlWsIagroAgrotoxicoCulturasPRODUTOS { get; set; }

        public List<PainelControleWbsViewModel> Wbs { get; set; }
    }
}