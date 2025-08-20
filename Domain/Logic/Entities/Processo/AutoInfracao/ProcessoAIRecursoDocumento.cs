namespace Domain.Logic.Entities.Processo.AutoInfracao
{
    using Administrativo.Documento;
    using Architecture;
    using Autenticacao;
    using System;

    public class ProcessoAIRecursoDocumento : BaseEntity
    {
        public int ProcessoAIRecursoDocumentoID { get; set; }
        public int ProcessoAIRecursoID { get; set; }
        public int ProcessoAdmDocumentoID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }

        public virtual ProcessoAIRecurso ProcessoAIRecurso { get; set; }
        public virtual ProcessoAdmDocumento ProcessoAdmDocumento { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}