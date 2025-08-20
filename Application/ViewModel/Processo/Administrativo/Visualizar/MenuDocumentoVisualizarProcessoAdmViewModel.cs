namespace Application.ViewModel.Processo.Administrativo.Visualizar
{
    using System;
    using Base;
    using System.Collections.Generic;
    public class MenuDocumentoVisualizarProcessoAdmViewModel : BaseViewModel
    {
        public int ProcessoAdministrativoID { get; set; }
        public Guid Id { get; set; }
        public IList<VisualizarProcessoAdmDocumentoViewModel> MenuDocumentosAtivos { get; set; } = new List<VisualizarProcessoAdmDocumentoViewModel>();
    }
}
