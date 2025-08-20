namespace Application.ViewModel.Processo.AutoInfracao.Manutencao
{
    using System;
    using System.Collections.Generic;
    using ViewModel.Processo.Administrativo;

    public class ResultadoConsultaProcessoAutoInfracaoAguardandoGeracaoDividaAtivaViewModel
    {
        public int ProcessoAutoInfracaoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public List<ProcessoAdmInteressadoViewModel> Interessados { get; set; } = new List<ProcessoAdmInteressadoViewModel>();
    }
}