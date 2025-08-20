using System;
using System.Linq;
using Domain.Architecture;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Tarefa;
using Domain.Logic.Entities.Administracao;
using Domain.Logic.Entities.Autenticacao;

namespace Domain.Logic.Entities.Tarefa
{
    public class TarefaAnotacao : BaseEntity
    {
        public TarefaAnotacao() {}

        public TarefaAnotacao(TarefaAnotacao anotacao, int usuarioID)
        {
            Descricao = anotacao.Descricao;
            SituacaoValorID = anotacao.SituacaoValorID;
            AmbienteTesteValorID = anotacao.AmbienteTesteValorID;
            VersaoID = anotacao.VersaoID;
            UsuarioResponsavelID = SituacaoExigeUsuarioAnotacao(SituacaoValorID) ? anotacao.UsuarioResponsavelID : usuarioID;
            DataAnotacao = DateTime.Now;
            UsuarioCadastroID = usuarioID;
        }

        public int TarefaAnotacaoID { get; set; }
        public int TarefaID { get; set; }
        public string Descricao { get; set; }
        public int? VersaoID { get; set; }
        public DateTime DataAnotacao { get; set; }
        public ESituacaoAnotacaoTarefa SituacaoValorID { get; set; }
        public int UsuarioResponsavelID { get; set; }
        public EAmbienteTeste? AmbienteTesteValorID { get; set; }
        public int UsuarioCadastroID { get; set; }

        public virtual Tarefa Tarefa { get; set; }
        public virtual Versao Versao { get; set; }
        public virtual Usuario UsuarioResponsavel { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }


        public override bool EstadoValido()
        {
            if(SituacaoValorID <=0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            switch (SituacaoValorID)
            {
                case ESituacaoAnotacaoTarefa.PUBLICADO when !VersaoID.HasValue || VersaoID <=0:
                    AdicionarQuebraDeRegra("Informe a Versão!");
                    break;
                case ESituacaoAnotacaoTarefa.AGUARDANDO_TESTE when !AmbienteTesteValorID.HasValue || AmbienteTesteValorID <=0:
                    AdicionarQuebraDeRegra("Informe o Ambiente de Teste!");
                    break;
            }

            if (DataAnotacao == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");

            if (UsuarioResponsavelID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Responsável!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");

            return EhValido;
        }

        private bool SituacaoExigeUsuarioAnotacao(ESituacaoAnotacaoTarefa situacao)
        {
            return new[]
            {
                ESituacaoAnotacaoTarefa.AGUARDANDO_TESTE,
                ESituacaoAnotacaoTarefa.AGUARDANDO_CORREÇÃO,
                ESituacaoAnotacaoTarefa.CONSULTA_DE_INFORMAÇÃO,
                ESituacaoAnotacaoTarefa.SCRIPT_DE_CORREÇÃO,
                ESituacaoAnotacaoTarefa.AGENDAR,
                ESituacaoAnotacaoTarefa.SIL________Em_andamento,
                ESituacaoAnotacaoTarefa.SIL________Finalizada,
                ESituacaoAnotacaoTarefa.SIL________Impedimento,
                ESituacaoAnotacaoTarefa.SIL________Não_iniciada
            }.Contains(situacao);
        }
    }
}