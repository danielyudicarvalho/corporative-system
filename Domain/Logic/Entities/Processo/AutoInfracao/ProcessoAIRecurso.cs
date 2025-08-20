namespace Domain.Logic.Entities.Processo.AutoInfracao
{
    using Administrativo.Documento;
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using Fiscalizacao.DefesaRecurso;
    using System;
    using System.Collections.Generic;
    using static System.DateTime;

    public class ProcessoAIRecurso : BaseEntity
    {
        public int ProcessoAIRecursoID { get; set; }
        public int ProcessoAutoInfracaoID { get; set; }
        public int ProcessoAIInstanciaJulgadoraID { get; set; }
        public int DefesaRecursoID { get; set; }
        public ESituacaoProcessoAIRecurso SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ProcessoAutoInfracao ProcessoAutoInfracao { get; set; }
        public virtual ProcessoAIInstanciaJulgadora ProcessoAIInstanciaJulgadora { get; set; }
        public virtual DefesaRecurso DefesaRecurso { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<ProcessoAIRecursoDocumento> Documentos { get; set; } = new List<ProcessoAIRecursoDocumento>();

        public override bool EstadoValido()
        {
            if (ProcessoAIInstanciaJulgadoraID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Instância Julgadora!");

            if (DefesaRecursoID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Recurso!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            return EhValido;
        }

        internal void Cancelar(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoProcessoAIRecurso.CANCELADO) return;

            SituacaoValorID = ESituacaoProcessoAIRecurso.CANCELADO;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        internal void AdicionarDocumento(ProcessoAdmDocumento processoAdmDocumento, int usuarioID)
        {
            var documento = new ProcessoAIRecursoDocumento
            {
                ProcessoAdmDocumento = processoAdmDocumento,
                ProcessoAdmDocumentoID = processoAdmDocumento.ProcessoAdmDocumentoID,
                DataCadastro = Now,
                UsuarioCadastroID = usuarioID
            };
            Documentos.Add(documento);
        }

        internal void ConfigurarCamposParaInsercao(int usuarioID)
        {
            SituacaoValorID = ESituacaoProcessoAIRecurso.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }
    }
}