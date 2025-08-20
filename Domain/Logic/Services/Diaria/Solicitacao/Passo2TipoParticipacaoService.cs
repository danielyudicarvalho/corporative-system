namespace Domain.Logic.Services.Diaria.Solicitacao
{
    using Entities.Autenticacao;
    using Entities.Diaria.Solicitacao;

    public partial class DiariaSolicitacaoService
    {
        public DiariaSolicitacao InformarTipoParticipacao(DiariaSolicitacao solicitacaoTela, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorID(solicitacaoTela.DiariaSolicitacaoID);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacaoTela.AgendaReuniao = solicitacaoTela.AgendaReuniaoID.HasValue ? _agendaReuniaoRepository.ObterPorID(solicitacaoTela.AgendaReuniaoID) : null;
            solicitacao.InformarTipoParticipacaoPasso2(solicitacaoTela, usuarioLogado.UsuarioID);
            if (!solicitacao.EhValido) return solicitacao;

            AtualizarPasso(solicitacao);
            return solicitacao;
        }
    }
}