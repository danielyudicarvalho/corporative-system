using System;
using Domain.Architecture;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Tarefa;
using Domain.Logic.Entities.Autenticacao;

namespace Domain.Logic.Entities.Tarefa
{
    public class TarefaClassificacao : BaseEntity
    {
        public TarefaClassificacao() {}

        public TarefaClassificacao(TarefaClassificacao classificacao, int usuarioID)
        {
            Sprint = classificacao.Sprint;
            SituacaoValorID = classificacao.SituacaoValorID;
            TarefaTipoValorID = classificacao.TarefaTipoValorID;
            UsuarioResponsavelID = classificacao.UsuarioResponsavelID;

            DataCadastro = DateTime.Now;
            UsuarioCadastroID = usuarioID;
        }

        public int TarefaClassificacaoID { get; set; }
        public int TarefaID { get; set; }
        public ETipoClassificacaoTarefa TarefaTipoValorID { get; set; }
        public int Sprint { get; set; }
        public ESituacaoClassificacaoTarefa SituacaoValorID { get; set; }
        public int UsuarioResponsavelID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }

        public virtual Tarefa Tarefa { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioResponsavel { get; set; }

        public override bool EstadoValido()
        {
            if(TarefaTipoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Classificação!");

            if(Sprint <= 0)
                AdicionarQuebraDeRegra("Informe o Sprint!");

            if(SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            if(DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");

            if(UsuarioResponsavelID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário Responsável!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");


            return EhValido;
        }
    }
}
