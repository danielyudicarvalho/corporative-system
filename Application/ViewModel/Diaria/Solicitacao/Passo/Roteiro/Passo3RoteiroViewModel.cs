namespace Application.ViewModel.Diaria.Solicitacao.Passo.Roteiro
{
    using System.Collections.Generic;

    public class Passo3RoteiroViewModel : PassoSolicitacaoDiariaViewModel
    {
        public List<AdicionarDiariaSolicitacaoRoteiroViewModel> Roteiros { get; set; } = new List<AdicionarDiariaSolicitacaoRoteiroViewModel>();
    }
}