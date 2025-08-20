namespace Application.ViewModel.Processo.Administrativo.Visualizar
{
    using System;
    using Domain.Logic.ConstantTypes;
    public class VisualizarProcessoAdmDocumentoViewModel
    {
        public int ProcessoAdmDocumentoID { get; set; }
        public Guid? SumarioAnexoArquivoID { get; set; }
        public int? SumarioAnexoID { get; set; }
        public DateTime? DataVisto { get; set; }
        public bool EhAnexo { get; set; }
        public string IdentificacaoVisualizacao { get; protected set; }
        public int? ProcessoAdmDocumentoOrigemID { get; set; }
        public EIcone? Icone { get; protected set; }
        public bool JaFoiAssinado { get; protected set; }
        public bool PossuiSolicitacaoAssinaturaAtiva { get; protected set; }
        public bool PossuiSolicitacaoCienciaAtiva { get; protected set; }
        public string CodigoVerificador { get; set; }
    }
}
