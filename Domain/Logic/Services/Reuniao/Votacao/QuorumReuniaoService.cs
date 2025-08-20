namespace Domain.Logic.Services.Reuniao.Votacao
{
    using Entities.Autenticacao;
    using Entities.Reuniao.Votacao;
    using System;

    public partial class ReuniaoService
    {
        public Reuniao IniciarVerificacaoQuorum(Guid codigo, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.IniciarVerificacaoQuorum(usuarioLogado.UsuarioID);
            if (!reuniao.EhValido) return reuniao;

            if (_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso("Verificação de quórum iniciada com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra("Não foi possível iniciar a verificação de quórum!");

            return reuniao;
        }

        public Reuniao EncerrarVerificacaoQuorum(Guid codigo, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.EncerrarVerificacaoQuorum(usuarioLogado.UsuarioID);
            if (!reuniao.EhValido) return reuniao;

            if (_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso("Verificação de quórum encerrada com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra("Não foi possível encerrar a verificação de quórum!");

            return reuniao;
        }
    }
}