namespace Domain.Logic.Services.GestaoDocumento
{
    using Entities.Autenticacao;
    using Entities.GestaoDocumento;
    using System;
    using System.Linq;

    public partial class GeDocService
    {
        public GeDoc AdicionarPalavraChave(Guid codigo, int geDocPalavraChaveID, UsuarioLogado usuarioLogado)
        {
            var documento = ObterPorCodigo(codigo);
            if (!documento.EhValido) return documento;

            var palavra = _palavraChaveRepository.ObterPorID(geDocPalavraChaveID);
            documento.AdicionarPalavraChave(palavra, usuarioLogado.UsuarioID);
            if (!documento.EhValido) return documento;

            if (_repository.Atualizar(documento))
                documento.AdicionarMensagemDeSucesso($"Palavra {palavra} adicionada com sucesso!");
            else
                documento.AdicionarQuebraDeRegra($"Não foi possível adicionar a palavra {palavra}!");

            return documento;
        }

        public GeDoc MarcarPalavraChaveParaSerCancelada(Guid codigo, int geDocPalavraChaveID, UsuarioLogado usuarioLogado)
        {
            var documento = ObterPorCodigo(codigo);
            if (!documento.EhValido) return documento;

            documento.MarcarPalavraChaveParaSerCancelada(geDocPalavraChaveID, usuarioLogado.UsuarioID);
            if (!documento.EhValido) return documento;

            var palavra = documento.Palavras.LastOrDefault(p => p.GeDocPalavraChaveID == geDocPalavraChaveID);
            if (_repository.Atualizar(documento))
                documento.AdicionarMensagemDeSucesso($"Palavra {palavra} cancelada com sucesso!");
            else
                documento.AdicionarQuebraDeRegra($"Não foi possível cancelar a palavra {palavra}!");

            return documento;
        }

        public GeDoc InformarPalavraChave(Guid codigo, UsuarioLogado usuarioLogado)
        {
            var documento = ObterPorCodigo(codigo);
            if (!documento.EhValido) return documento;

            documento.InformarPalavraChave(usuarioLogado.UsuarioID);
            if (!documento.EhValido) return documento;

            AtualizarPasso(documento);
            return documento;
        }

        public GeDoc AlterarPalavraChave(Guid codigo, UsuarioLogado usuarioLogado)
        {
            var documento = ObterPorCodigo(codigo);
            if (!documento.EhValido) return documento;

            documento.AlterarPalavraChave(usuarioLogado.UsuarioID);
            if (!documento.EhValido) return documento;

            if (_repository.Atualizar(documento))
                documento.AdicionarMensagemDeSucesso("Palavra chave alterada com sucesso!");
            else
                documento.AdicionarQuebraDeRegra("Não foi possível alterar a palavra chave!");

            return documento;
        }
    }
}