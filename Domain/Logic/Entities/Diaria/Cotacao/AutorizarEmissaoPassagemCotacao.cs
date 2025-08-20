namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using Autenticacao;
    using Cotacao;
    using System.Linq;

    public partial class DiariaSolicitacao
    {
        public void AutorizarEmissaoPassagem(DiariaAutorizador autorizador, UsuarioLogado usuarioLogado)
        {
            VerificaSePossuiCotacaoValida();
            if (!EhValido) return;

            VerificaSeUsuarioLogadoPodeAutorizarOuRejeitarEmissaoPassagem(autorizador, usuarioLogado);
            if (!EhValido) return;

            DiariaCotacaoValida.AutorizarEmissaoPassagem(usuarioLogado.UsuarioID);
            if (DiariaCotacaoValida.EhValido) return;

            AdicionarQuebrasDeRegra(DiariaCotacaoValida.ObterMensagens());
        }

        public void RejeitarEmissaoPassagem(DiariaCotacao rejeicao, DiariaAutorizador autorizador, UsuarioLogado usuarioLogado)
        {
            VerificaSePossuiCotacaoValida();
            if (!EhValido) return;

            VerificaSeUsuarioLogadoPodeAutorizarOuRejeitarEmissaoPassagem(autorizador, usuarioLogado);
            if (!EhValido) return;

            DiariaCotacaoValida.RejeitarEmissaoPassagem(rejeicao, usuarioLogado.UsuarioID);
            if (DiariaCotacaoValida.EhValido) return;

            AdicionarQuebrasDeRegra(DiariaCotacaoValida.ObterMensagens());
        }

        private void VerificaSeUsuarioLogadoPodeAutorizarOuRejeitarEmissaoPassagem(DiariaAutorizador autorizador, UsuarioLogado usuarioLogado)
        {
            if (autorizador == null)
            {
                AdicionarQuebraDeRegra("Não existe autorizador ativo!");
                return;
            }

            if (usuarioLogado.PessoaAreas.Any(p => p.CargoID == autorizador.CargoID)) return;

            AdicionarQuebraDeRegra($"O usuário {usuarioLogado.Nome} não pode autorizar/rejeitar emissão de passagens!");
        }
    }
}