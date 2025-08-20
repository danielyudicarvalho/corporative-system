using System;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Tarefa;
using Domain.Logic.Entities.Tarefa;

namespace Test.Logic.Builders.Tarefa
{
    public class TarefaClassificacaoBuilder
    {
        private int tarefaClassificacaoID;
        private int tarefaID;
        private ETipoClassificacaoTarefa tarefaTipoValorID;
        private int sprint;
        private ESituacaoClassificacaoTarefa situacaoValorID;
        private DateTime dataCadastro;
        private int usuarioCadastroID;
        private int usuarioResponsavelID;

        internal static TarefaClassificacaoBuilder CriarUmaNovaTarefaClassificacao()
        {
            return new TarefaClassificacaoBuilder();
        }

        internal TarefaClassificacaoBuilder ComTarefaClassificacaoID(int tarefaClassificacaoID)
        {
            this.tarefaClassificacaoID = tarefaClassificacaoID;
            return this;
        }

        internal TarefaClassificacaoBuilder ComTarefaID(int tarefaID)
        {
            this.tarefaID = tarefaID;
            return this;
        }

        internal TarefaClassificacaoBuilder ComTarefaTipoValorID(ETipoClassificacaoTarefa tarefaTipoValorID)
        {
            this.tarefaTipoValorID = tarefaTipoValorID;
            return this;
        }

        internal TarefaClassificacaoBuilder ComSprint(int sprint)
        {
            this.sprint = sprint;
            return this;
        }

        internal TarefaClassificacaoBuilder ComSituacaoValorID(ESituacaoClassificacaoTarefa situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal TarefaClassificacaoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        internal TarefaClassificacaoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal TarefaClassificacaoBuilder ComUsuarioResponsavelID(int usuarioResponsavelID)
        {
            this.usuarioResponsavelID = usuarioResponsavelID;
            return this;
        }

        internal TarefaClassificacao Criar()
        {
            return new TarefaClassificacao
            {
                TarefaClassificacaoID = tarefaClassificacaoID,
                TarefaID = tarefaID,
                TarefaTipoValorID = tarefaTipoValorID,
                Sprint = sprint,
                SituacaoValorID = situacaoValorID,
                DataCadastro = dataCadastro,
                UsuarioCadastroID = usuarioCadastroID,
                UsuarioResponsavelID = usuarioResponsavelID
            };
        }
    }
}
