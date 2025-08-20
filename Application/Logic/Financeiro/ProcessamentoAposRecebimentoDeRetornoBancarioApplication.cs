namespace Application.Logic.Financeiro
{
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Service.Modules.Art;
    using Domain.Logic.Interfaces.Service.Modules.Atendimento.Solicitacao;
    using Interfaces.Modules.Financeiro;
    using System.Collections.Generic;
    public class ProcessamentoAposRecebimentoDeRetornoBancarioApplication : IProcessamentoAposRecebimentoDeRetornoBancarioApplication
    {
        private readonly IAlterarSituacaoArtService alterarSituacaoArtService;
        private readonly IAlterarSituacaoSolicitacaoService alterarSituacaoSolicitacaoService;

        public ProcessamentoAposRecebimentoDeRetornoBancarioApplication(IAlterarSituacaoArtService alterarSituacaoArtService, IAlterarSituacaoSolicitacaoService alterarSituacaoSolicitacaoService)
        {
            this.alterarSituacaoArtService = alterarSituacaoArtService;
            this.alterarSituacaoSolicitacaoService = alterarSituacaoSolicitacaoService;
        }

        public List<Mensagem> Processar(UsuarioLogado usuarioLogado)
        {
            var mensagens = alterarSituacaoArtService.AlterarSituacaoAposPagamento(usuarioLogado);

            mensagens.AddRange(alterarSituacaoSolicitacaoService.AlterarSituacaoAposPagamento(usuarioLogado));

            return mensagens;
        }
    }
}