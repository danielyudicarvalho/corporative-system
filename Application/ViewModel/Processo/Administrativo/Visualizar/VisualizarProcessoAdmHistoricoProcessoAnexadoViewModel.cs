namespace Application.ViewModel.Processo.Administrativo.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using System;
    using System.Collections.Generic;

    public class VisualizarProcessoAdmHistoricoProcessoAnexadoViewModel
    {
        public string NumeroProtocoloFormatado { get; set; }
        public string AreaAtual { get; set; }
        public string Assunto { get; set; }
        public int ProcessoAdmHistoricoID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public EAcaoProcessoAdministrativo AcaoValorID { get; set; }
        public int UsuarioAcaoID { get; set; }
        public DateTime DataAcao { get; set; }
        public ESituacaoProcessoAdministrativo? SituacaoValorID { get; set; }
        public string UsuarioAcao { get; set; }
        public int? ProcessoAdministrativoAnexadoID { get; set; }

        public IList<VisualizarProcessoAdmHistoricoDocumentoViewModel> HistoricoDocumentos { get; set; } = new List<VisualizarProcessoAdmHistoricoDocumentoViewModel>();
    }
}