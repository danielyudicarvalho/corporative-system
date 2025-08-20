namespace Domain.Logic.Services.GestaoDocumento
{
    using Entities.Autenticacao;
    using Entities.GestaoDocumento;
    using System;

    public partial class GeDocService
    {
        public GeDoc AdicionarAcessoRapido(Guid codigo, UsuarioLogado usuarioLogado)
        {
            var documento = ObterPorCodigo(codigo);
            if (!documento.EhValido) return documento;

            documento.AdicionarAcessoRapido(usuarioLogado);
            if (!documento.EhValido) return documento;

            if (_repository.Atualizar(documento))
                documento.AdicionarMensagemDeSucesso("Acesso rápido adicionado com sucesso!");
            else
                documento.AdicionarQuebraDeRegra("Não foi possível adicionar o acesso rápido!");

            return documento;
        }

        public GeDoc CancelarAcessoRapido(Guid codigo, UsuarioLogado usuarioLogado)
        {
            var documento = ObterPorCodigo(codigo);
            if (!documento.EhValido) return documento;

            documento.CancelarAcessoRapido(usuarioLogado);
            if (!documento.EhValido) return documento;

            if (_repository.Atualizar(documento))
                documento.AdicionarMensagemDeSucesso("Cancelamento do acesso rápido realizada com sucesso!");
            else
                documento.AdicionarQuebraDeRegra("Não foi possível cancelar o acesso rápido!");

            return documento;
        }
    }
}