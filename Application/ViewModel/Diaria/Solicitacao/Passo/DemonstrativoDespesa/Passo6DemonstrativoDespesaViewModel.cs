namespace Application.ViewModel.Diaria.Solicitacao.Passo.DemonstrativoDespesa
{
    using System.Collections.Generic;

    public class Passo6DemonstrativoDespesaViewModel : PassoSolicitacaoDiariaViewModel
    {
        public List<Passo6DemonstrativoDespesaRoteiroViewModel> Roteiros { get; set; } = new List<Passo6DemonstrativoDespesaRoteiroViewModel>();
    }
}