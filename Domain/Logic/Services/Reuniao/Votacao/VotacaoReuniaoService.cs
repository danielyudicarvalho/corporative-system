namespace Domain.Logic.Services.Reuniao.Votacao
{
    using ConstantTypes.Reuniao;
    using Entities.Autenticacao;
    using Entities.Reuniao.Votacao;
    using System;
    public partial class ReuniaoService
    {
        public Reuniao IniciarVotacao(Guid codigo, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.IniciarVotacao(usuarioLogado.UsuarioID);
            if (!reuniao.EhValido) return reuniao;

            if (_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso("Votação iniciada com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra("Não foi possível iniciar a votação!");

            return reuniao;
        }

        public Reuniao ObterParaVotar(Guid codigo, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.VerificaSePodeVotar(usuarioLogado.UsuarioID);
            return reuniao;
        }

        public Reuniao Votar(Guid codigo, ETipoOpcaoVotoReuniao? votoValorID, int? reuniaoVotacaoOpcaoID, string senha, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.Votar(votoValorID,reuniaoVotacaoOpcaoID, senha, usuarioLogado.UsuarioID);
            if (!reuniao.EhValido) return reuniao;

            if (_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso("Votação realizada com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra("Não foi possível realizar a votação!");

            return reuniao;
        }

        public Reuniao ObterParaPresidenteVotar(Guid codigo, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.VerificaSePresidentePodeVotar(usuarioLogado.UsuarioID);
            return reuniao;
        }

        public Reuniao VotarPresidente(Guid codigo, ETipoOpcaoVotoReuniao? votoValorID, int? reuniaoVotacaoOpcaoID, string senha, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            var usuario = usuarioService.Autenticar(usuarioLogado.CPF, senha);

            if (!usuario.EhValido)
            {
                reuniao.AdicionarQuebrasDeRegra(usuario.ObterMensagens());
                return reuniao;
            }

            reuniao.VotarPresidente(votoValorID,reuniaoVotacaoOpcaoID, senha, usuarioLogado.UsuarioID);
            if (!reuniao.EhValido) return reuniao;

            if (_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso("Votação realizada com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra("Não foi possível realizar a votação!");

            return reuniao;
        }
    }
}