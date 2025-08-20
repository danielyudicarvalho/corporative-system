namespace Application.ViewModel.Processo.Administrativo.Manutencao.Documento
{
    using Administrativo.Documento;
    using Base;
    using System.Collections.Generic;

    public class ConsultaDocumentoCienciaViewModel : BaseViewModel
    {
        public List<ProcessoAdmDocumentoCienciaViewModel> CienciasJaRealizadas { get; set; } = new List<ProcessoAdmDocumentoCienciaViewModel>();
    }
}