namespace Application.ViewModel.Reuniao.Votacao.ConsultaItemVotacao
{
    using Application.ViewModel.Base;
    using System;
    using System.Collections.Generic;
    public class ConsultaItemVotacaoViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }

        public int ReuniaoVotacaoID { get; set; }

        public List<ResultadoConsultaItemVotacaoViewModel> Itens { get; set; } = new List<ResultadoConsultaItemVotacaoViewModel>();
    }
}
