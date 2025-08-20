using Domain.Logic.Entities.Receituario;

namespace Application.ViewModel.Receituario.Produto
{
    public class VisualizarProdutoComercialViewModel
    {
        public ProdutoComercial ProdutoComercial {get;set;}

        private ProdutoCulturaDiagnosticoViewModel culturaDiagnosticoViewModel;
        public ProdutoCulturaDiagnosticoViewModel CulturaDiagnosticoViewModel
        {
            get { return culturaDiagnosticoViewModel ?? (culturaDiagnosticoViewModel = new ProdutoCulturaDiagnosticoViewModel()); }
            set { culturaDiagnosticoViewModel = value; }
        }
    }
}
