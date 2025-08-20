using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Administracao;
using Domain.Logic.Entities.Autenticacao;

namespace Domain.Logic.Entities.Tarefa
{
    public partial class Tarefa
    {
        public void AlterarServico(Servico servico, Usuario usuarioCadastro, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeAlterarServico(usuarioLogado);
            if (!EhValido) return;

            var servicoAnterior = Servico;
            Servico = servico;
            ServicoID = servico?.ServicoID ?? 0;

            EstadoValidoAlterarServico(servicoAnterior.ServicoID);
            if (!EhValido) return;

            var apontamento = new Apontamento(servicoAnterior, servico, UltimoApontamento, usuarioCadastro);
            UltimoApontamento.SituacaoValorApontamentoID = ESituacao.ENCERRADA;

            AdicionarApontamento(apontamento);
        }

        public void VerificaSePodeAlterarServico(UsuarioLogado usuarioLogado)
        {
            UltimoApontamento.VerificaSePodeInteragir(usuarioLogado);
            if (UltimoApontamento.EhValido) return;

            EhValido = false;
            AdicionarMensagens(UltimoApontamento.ObterMensagens());
        }

        private void EstadoValidoAlterarServico(int servicoAnteriorID)
        {
            if (Servico == null)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o serviço!");
                return;
            }

            if (Servico.ServicoID != servicoAnteriorID) return;

            AdicionarQuebraDeRegra("Obrigatório informar um serviço diferente do atual!");
        }
    }
}