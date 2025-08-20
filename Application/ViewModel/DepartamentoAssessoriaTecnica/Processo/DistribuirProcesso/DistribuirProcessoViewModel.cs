using System;
using System.Collections.Generic;

namespace Application.ViewModel.DepartamentoAssessoriaTecnica.Processo.DistribuirProcesso
{
    [Serializable]
    public class DistribuirProcessoViewModel
    {
        public DistribuirProcessoViewModel()
        {
            Relatores = new List<RelatorAreaViewModel>();
        }

        public int ProcessoID { get; set; }
        public List<RelatorAreaViewModel> Relatores { get; set; }
    }
}