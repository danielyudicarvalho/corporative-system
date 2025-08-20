namespace Domain.Logic.Services.Diaria.Solicitacao
{
    using Entities.Autenticacao;
    using Entities.Diaria.Solicitacao;

    public partial class DiariaSolicitacaoService
    {
        public DiariaSolicitacao SubstituirParaCorrigir(int diariaSolicitacaoID, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorID(diariaSolicitacaoID);
            if (!solicitacao.EhValido) return solicitacao;

            var novaSolicitacao = solicitacao.SubstituirParaCorrigir(usuarioLogado.UsuarioID);
            if (novaSolicitacao == null || !novaSolicitacao.EhValido) return novaSolicitacao ?? solicitacao;

            if (_repository.Inserir(novaSolicitacao))
                novaSolicitacao.AdicionarMensagemDeSucesso($"Solicitação de diária {solicitacao.Protocolo.ProtocoloFormatado} substituída com sucesso!");
            else
                novaSolicitacao.AdicionarQuebraDeRegra($"Não foi possível substituir a solicitação de diária {solicitacao.Protocolo.ProtocoloFormatado}!");

            return novaSolicitacao;
        }
    }
}