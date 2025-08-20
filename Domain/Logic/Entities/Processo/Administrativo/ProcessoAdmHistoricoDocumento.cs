namespace Domain.Logic.Entities.Processo.Administrativo
{
    using Architecture;
    using Documento;
    public class ProcessoAdmHistoricoDocumento : BaseEntity
    {
        public ProcessoAdmHistoricoDocumento() { }

        public ProcessoAdmHistoricoDocumento(int processoAdmDocumentoID, ProcessoAdmDocumento processoAdmDocumentoAnexado)
        {
            ProcessoAdmDocumentoID = processoAdmDocumentoID;
            DocumentoAnexado = processoAdmDocumentoAnexado;
        }
        public int ProcessoAdmHistoricoDocumentoID { get; set; }
        public int ProcessoAdmHistoricoID { get; set; }
        public int ProcessoAdmDocumentoID { get; set; }
        public int ProcessoAdmDocumentoAnexadoID { get; set; }

        public virtual ProcessoAdmHistorico Historico { get; set; }
        public virtual ProcessoAdmDocumento Documento { get; set; }
        public virtual ProcessoAdmDocumento DocumentoAnexado { get; set; }

        public override bool EstadoValido()
        {
            if(ProcessoAdmDocumentoID <=0)
                AdicionarQuebraDeRegra("Documento não foi informado!");

            return EhValido;
        }
    }
}
