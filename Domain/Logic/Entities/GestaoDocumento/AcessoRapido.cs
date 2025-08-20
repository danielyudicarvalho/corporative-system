namespace Domain.Logic.Entities.GestaoDocumento
{
    using Autenticacao;
    using ConstantTypes;
    using System.Linq;

    public partial class GeDoc
    {
        public void AdicionarAcessoRapido(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeAdicionarOuCancelarAcessoRapido(usuarioLogado);
            if (!EhValido) return;

            AdicionarAcessoRapido(new GeDocAcessoRapido(usuarioLogado, ESituacaoGeDocAcessoRapido.ATIVO), usuarioLogado);
        }

        public void CancelarAcessoRapido(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeAdicionarOuCancelarAcessoRapido(usuarioLogado);
            if (!EhValido) return;

            var acessoRapido = AcessosRapidosAtivos.FirstOrDefault(n => n.UsuarioID == usuarioLogado.UsuarioID);
            if (acessoRapido == null)
            {
                if (!ExibirNoAcessoRapido)
                {
                    AdicionarQuebraDeRegra($"Não existe acesso rápido ativo para o usuário {usuarioLogado.Nome}!");
                    return;
                }

                //adiciona um acesso rápido, para que o documento não seja exibido mais para o usuário quando ele não optou pela visualização do mesmo
                AdicionarAcessoRapido(new GeDocAcessoRapido(usuarioLogado, ESituacaoGeDocAcessoRapido.CANCELADO), usuarioLogado);
                return;
            }

            acessoRapido.Cancelar(usuarioLogado.UsuarioID);
            if (acessoRapido.EhValido) return;

            AdicionarQuebrasDeRegra(acessoRapido.ObterMensagens());
        }

        private void VerificaSePodeAdicionarOuCancelarAcessoRapido(UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoGeDoc.ATIVO);
            if (!EhValido) return;

            if (NiveisAtivos.Any(n => n.PerfilID == usuarioLogado.PerfilID && n.GrupoPerfilValorID == usuarioLogado.GrupoPerfilID) || NiveisAtivos.Any(n => !n.PerfilID.HasValue && n.GrupoPerfilValorID == usuarioLogado.GrupoPerfilID)) return;

            AdicionarQuebraDeRegra($"O usuário {usuarioLogado.Nome} não pode acessar o documento!");
        }
        private void AdicionarAcessoRapido(GeDocAcessoRapido acessoRapido, UsuarioLogado usuarioLogado)
        {
            acessoRapido.EstadoValido();
            if (acessoRapido.EhValido)
            {
                VerificaSePossuiAcessoRapido(usuarioLogado);
                if (!EhValido) return;

                AcessosRapidos.Add(acessoRapido);
                return;
            }

            AdicionarQuebrasDeRegra(acessoRapido.ObterMensagens());
        }
        private void VerificaSePossuiAcessoRapido(UsuarioLogado usuarioLogado)
        {
            if (AcessosRapidosAtivos.All(a => a.UsuarioID != usuarioLogado.UsuarioID)) return;

            AdicionarQuebraDeRegra($"O acesso rápido para o usuário {usuarioLogado.Nome} já foi adicionado!");
        }
    }
}