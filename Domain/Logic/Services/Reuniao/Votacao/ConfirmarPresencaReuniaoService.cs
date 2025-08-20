namespace Domain.Logic.Services.Reuniao.Votacao
{
    using System;
    using Entities.Autenticacao;
    using Entities.Reuniao.Votacao;
    public partial class ReuniaoService
    {
        public Reuniao ConfirmarPresenca(Guid codigo, string senha, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);

            if (!reuniao.EhValido) return reuniao;

            var usuarioParticipante = usuarioService.Autenticar(usuarioLogado.CPF, senha);

            if (!usuarioParticipante.EhValido)
            {
                reuniao.AdicionarQuebrasDeRegra(usuarioParticipante.ObterMensagens());
                return reuniao;
            }

            reuniao.ConfirmarPresenca(usuarioLogado.UsuarioID);

            if (!reuniao.EhValido) return reuniao;

            if(_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso("Presença confirmada com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra("Não foi possível confirmar presença!");

            return reuniao;
        }
    }
}