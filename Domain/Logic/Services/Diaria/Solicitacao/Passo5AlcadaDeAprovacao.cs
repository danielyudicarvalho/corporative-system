namespace Domain.Logic.Services.Diaria.Solicitacao
{
    using Entities.Autenticacao;
    using Entities.Diaria.Solicitacao;

    public partial class DiariaSolicitacaoService
    {
        public DiariaSolicitacao InformarAlcadaDeAprovacao(DiariaSolicitacao solicitacao, UsuarioLogado usuarioLogado)
        {
            var solicitacaoDb = ObterPorID(solicitacao.DiariaSolicitacaoID);
            if (!solicitacaoDb.EhValido) return solicitacaoDb;

            solicitacao.AlcadaAprovacao = solicitacao.DiariaAlcadaAprovacaoID.HasValue ? _alcadaAprovacaoRepository.ObterPorID(solicitacao.DiariaAlcadaAprovacaoID.Value) : null;
            solicitacaoDb.InformarAlcadaDeAprovacao(solicitacao, usuarioLogado.UsuarioID);
            if (!solicitacaoDb.EhValido) return solicitacaoDb;

            AtualizarPasso(solicitacaoDb);
            return solicitacaoDb;
        }
    }
}