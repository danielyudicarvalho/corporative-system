namespace Application.ViewModel.Reuniao.Votacao.Manutencao
{
    using Base;
    using System.Collections.Generic;
    public class ReuniaoEmAndamentoViewModel : BaseViewModel
    {
        public IList<ResultadoConsultaReuniaoViewModel> Reunioes { get; set; } = new List<ResultadoConsultaReuniaoViewModel>();
    }
}
