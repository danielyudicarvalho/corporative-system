namespace Domain.Logic.Services.GestaoDocumento
{
    using Commons.Util;
    using ConstantTypes.Autenticacao;
    using Entities.Autenticacao;
    using Entities.GestaoDocumento;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public partial class GeDocService
    {
        public GeDoc AdicionarNivelAcesso(Guid codigo, EGrupoPerfil grupoPerfilValorID, List<int> perfis, UsuarioLogado usuarioLogado)
        {
            var documento = ObterPorCodigo(codigo);
            if (!documento.EhValido) return documento;

            perfis = perfis ?? new List<int>();
            var listaPerfis = perfis.Select(p => _perfilRepository.ObterPorID(p)).ToList();

            documento.AdicionarNivelAcesso(grupoPerfilValorID, listaPerfis, usuarioLogado.UsuarioID);
            if (!documento.EhValido) return documento;

            if (_repository.Atualizar(documento))
                documento.AdicionarMensagemDeSucesso($"Nível de acesso {grupoPerfilValorID.Descricao()} adicionado com sucesso!");
            else
                documento.AdicionarQuebraDeRegra($"Não foi possível adicionar o nível de acesso {grupoPerfilValorID.Descricao()}!");

            return documento;
        }

        public GeDoc MarcarNivelAcessoParaSerCancelado(Guid codigo, EGrupoPerfil grupoPerfilValorID, int? perfilID, UsuarioLogado usuarioLogado)
        {
            var documento = ObterPorCodigo(codigo);
            if (!documento.EhValido) return documento;

            documento.MarcarNivelAcessoParaSerCancelado(grupoPerfilValorID, perfilID, usuarioLogado.UsuarioID);
            if (!documento.EhValido) return documento;

            if (_repository.Atualizar(documento))
                documento.AdicionarMensagemDeSucesso($"Nível de acesso {grupoPerfilValorID.Descricao()} cancelado com sucesso!");
            else
                documento.AdicionarQuebraDeRegra($"Não foi possível cancelar o nível de acesso {grupoPerfilValorID.Descricao()}!");

            return documento;
        }

        public GeDoc InformarNivelAcesso(GeDoc geDocTela, UsuarioLogado usuarioLogado)
        {
            var documento = ObterPorCodigo(geDocTela.Id);
            if (!documento.EhValido) return documento;

            documento.InformarNivelAcesso(geDocTela, usuarioLogado.UsuarioID);
            if (!documento.EhValido) return documento;

            AtualizarPasso(documento);
            return documento;
        }

        public GeDoc AlterarNivelAcesso(GeDoc geDocTela, UsuarioLogado usuarioLogado)
        {
            var documento = ObterPorCodigo(geDocTela.Id);
            if (!documento.EhValido) return documento;

            documento.AlterarNivelAcesso(geDocTela, usuarioLogado.UsuarioID);
            if (!documento.EhValido) return documento;

            if (_repository.Atualizar(documento))
                documento.AdicionarMensagemDeSucesso("Nível de acesso alterado com sucesso!");
            else
                documento.AdicionarQuebraDeRegra("Não foi possível alterar o nível de acesso!");

            return documento;
        }
    }
}