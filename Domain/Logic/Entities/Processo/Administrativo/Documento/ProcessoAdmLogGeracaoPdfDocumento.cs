namespace Domain.Logic.Entities.Processo.Administrativo.Documento
{
    using Architecture;

    public class ProcessoAdmLogGeracaoPdfDocumento : BaseEntity
    {
        public int ProcessoAdmLogGeracaoPdfDocumentoID { get; set; }
        public int ProcessoAdmLogGeracaoPdfID { get; set; }
        public int ProcessoAdmDocumentoID { get; set; }

        public virtual ProcessoAdmLogGeracaoPdf ProcessoAdmLogGeracaoPdf { get; set; }
        public virtual ProcessoAdmDocumento ProcessoAdmDocumento { get; set; }

        public override bool EstadoValido()
        {
            throw new System.NotImplementedException();
        }
    }
}