namespace Application.ViewModel.GestaoDocumento
{
    using System;

    public class ProcedimentoOuManualAcessoRapidoViewModel
    {
        public string Descricao { get; set; }
        public Guid SumarioAnexoVisualizacaoArquivoID { get; set; }
        public bool SumarioAnexoVisualizacaoEhPdf { get; set; }
    }
}