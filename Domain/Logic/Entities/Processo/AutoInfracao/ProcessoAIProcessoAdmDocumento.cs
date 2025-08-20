namespace Domain.Logic.Entities.Processo.AutoInfracao
{
    using Architecture;
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo.Documento;
    using System;
    using static System.DateTime;

    public class ProcessoAIProcessoAdmDocumento : BaseEntity
    {
        public ProcessoAIProcessoAdmDocumento() { }

        public ProcessoAIProcessoAdmDocumento(ProcessoAdmDocumento processoAdmDocumento, int usuarioID)
        {
            ProcessoAdmDocumento = processoAdmDocumento;
            ProcessoAdmDocumentoID = processoAdmDocumento.ProcessoAdmDocumentoID;
            SituacaoValorID = ESituacaoProcessoAdmDocumento.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public int ProcessoAIProcessoAdmDocumentoID { get; set; }
        public int ProcessoAutoInfracaoID { get; set; }
        public int ProcessoAdmDocumentoID { get; set; }
        public ESituacaoProcessoAdmDocumento SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ProcessoAutoInfracao ProcessoAutoInfracao { get; set; }
        public virtual ProcessoAdmDocumento ProcessoAdmDocumento { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if (ProcessoAdmDocumentoID == 0)
            {
                AdicionarQuebraDeRegra("Informe o Documento!");
                return false;
            }

            if (SituacaoValorID <= 0)
            {
                AdicionarQuebraDeRegra("Informe a Situação!");
                return false;
            }

            if (DataCadastro == MinValue)
            {
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");
                return false;
            }

            return true;
        }
    }
}