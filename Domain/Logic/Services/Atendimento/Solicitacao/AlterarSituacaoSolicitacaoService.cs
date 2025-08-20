namespace Domain.Logic.Services.Atendimento.Solicitacao
{
    using Architecture;
    using Commons.Util;
    using Entities.Atendimento;
    using Entities.Autenticacao;
    using Interfaces.Repository.Modules.Atendimento.Solicitacao;
    using Interfaces.Service.Modules.Atendimento.Solicitacao;
    using System.Collections.Generic;
    using System.Linq;

    public class AlterarSituacaoSolicitacaoService : BaseService<Solicitacao>, IAlterarSituacaoSolicitacaoService
    {
        private readonly ISolicitacaoRepository repository;

        public AlterarSituacaoSolicitacaoService(ISolicitacaoRepository repository) : base(repository)
        {
            this.repository = repository;
        }

        public List<Mensagem> AlterarSituacaoAposPagamento(UsuarioLogado usuarioLogado)
        {
            var mensagem = new List<Mensagem>();
            var solicitacoes = repository.ObterSolicitacoesComPagamentoQueNaoExecutouRotina().ToList();

            if (!solicitacoes.Any())
            {
                mensagem.Add(new Mensagem("Não foi encontrada Solicitação com pagamento para atualizar!", ETipoMensagem.AVISO));
                return mensagem;
            }

            foreach (var solicitacao in solicitacoes)
            {
                solicitacao.ExecutarRotinaAposRecebimentoPorBaixaAutomaticaOuRetornoOnline(usuarioLogado.UsuarioID);
                if (!solicitacao.EhValido)
                {
                    mensagem.AddRange(solicitacao.ObterMensagens());
                    continue;
                }

                solicitacao.EhValido = repository.Atualizar(solicitacao);
                if (solicitacao.EhValido) continue;

                solicitacao.AdicionarQuebraDeRegra($"Não foi possível atualizar a solicitação {solicitacao.Protocolo.ProtocoloFormatado}!");
            }

            if (solicitacoes.Any(x => x.EhValido))
                mensagem.Add(new Mensagem($"De um total {solicitacoes.Count} solicitações, {solicitacoes.Count(t => t.EhValido)} foram atualizadas com sucesso!", ETipoMensagem.INFORMATIVO));

            return mensagem;
        }
    }
}