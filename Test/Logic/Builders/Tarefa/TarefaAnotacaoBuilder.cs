using System;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Tarefa;
using Domain.Logic.Entities.Tarefa;

namespace Test.Logic.Builders.Tarefa
{
    public class TarefaAnotacaoBuilder
    {
        private int tarefaAnotacaoID ;
        private int tarefaID ;
        private string descricao ;
        private int? versaoID ;
        private DateTime dataAnotacao ;
        private ESituacaoAnotacaoTarefa situacaoValorID ;
        private int usuarioResponsavelID ;
        private EAmbienteTeste? ambienteTesteValorID;
        private int usuarioCadastroID;

        internal static TarefaAnotacaoBuilder CriarUmaNovaTarefaAnotacao()
        {
            return new TarefaAnotacaoBuilder();
        }

        internal TarefaAnotacaoBuilder ComTarefaAnotacaoID(int tarefaAnotacaoID)
        {
            this.tarefaAnotacaoID = tarefaAnotacaoID;
            return this;
        }

        internal TarefaAnotacaoBuilder ComTarefaID(int tarefaID)
        {
            this.tarefaID = tarefaID;
            return this;
        }

        internal TarefaAnotacaoBuilder ComDescricao(string descricao)
        {
            this.descricao = descricao;
            return this;
        }

        internal TarefaAnotacaoBuilder ComAmbienteTesteValorID(EAmbienteTeste ambienteTesteValorID)
        {
            this.ambienteTesteValorID = ambienteTesteValorID;
            return this;
        }

        internal TarefaAnotacaoBuilder ComVersaoID(int versaoID)
        {
            this.versaoID = versaoID;
            return this;
        }

        internal TarefaAnotacaoBuilder ComSituacaoValorID(ESituacaoAnotacaoTarefa situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal TarefaAnotacaoBuilder ComDataAnotacao(DateTime dataAnotacao)
        {
            this.dataAnotacao = dataAnotacao;
            return this;
        }

        internal TarefaAnotacaoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal TarefaAnotacaoBuilder ComUsuarioResponsavelID(int usuarioResponsavelID)
        {
            this.usuarioResponsavelID = usuarioResponsavelID;
            return this;
        }

        public TarefaAnotacao Criar()
        {
            return new TarefaAnotacao
            {
                TarefaAnotacaoID =  tarefaAnotacaoID,
                TarefaID = tarefaID,
                Descricao = descricao,
                VersaoID = versaoID,
                DataAnotacao = dataAnotacao,
                SituacaoValorID = situacaoValorID,
                UsuarioResponsavelID = usuarioResponsavelID,
                AmbienteTesteValorID = ambienteTesteValorID,
                UsuarioCadastroID = usuarioCadastroID
            };

        }

    }
}
