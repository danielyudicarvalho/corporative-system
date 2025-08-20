namespace Application.ViewModel.Diaria.PrestacaoConta.Manutencao
{
    using Base;
    using System.Collections.Generic;

    public class ConsultaDiariaPrestacaoContaViewModel : BaseViewModel
    {
        public List<ResultadoConsultaDiariaPrestacaoContaViewModel> Solicitacoes { get; set; } = new List<ResultadoConsultaDiariaPrestacaoContaViewModel>();
    }
}