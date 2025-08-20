namespace Domain.Logic.Services.Diaria.Solicitacao
{
    using Entities.Autenticacao;
    using Entities.Diaria.Solicitacao;

    public partial class DiariaSolicitacaoService
    {
        public DiariaSolicitacao Copiar(int diariaSolicitacaoID, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterEValiarParaCopiarSolicitacao(diariaSolicitacaoID);
            if (!solicitacao.EhValido) return solicitacao;

            var novaSolicitacao = solicitacao.Copiar(usuarioLogado.UsuarioID);
            if (!novaSolicitacao.EhValido) return novaSolicitacao;

            if (_repository.Inserir(novaSolicitacao))
                novaSolicitacao.AdicionarMensagemDeSucesso("Solicitação copiada com sucesso!");
            else
                novaSolicitacao.AdicionarQuebraDeRegra("Não foi possível copiar a solicitação!");

            return novaSolicitacao;
        }

        private DiariaSolicitacao ObterEValiarParaCopiarSolicitacao(int id)
        {
            var solicitacao = _repository.ObterPorID(id);

            if (solicitacao != null)
                solicitacao.VerificaSePodeRealizarCopia();
            else
            {
                solicitacao = new DiariaSolicitacao();
                solicitacao.AdicionarQuebraDeRegra("Solicitação não encontrada!");
            }

            return solicitacao;
        }
    }
}