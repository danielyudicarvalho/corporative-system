namespace Domain.Logic.Interfaces.Service.Modules.GestaoDocumento
{
    using Architecture;
    using ConstantTypes.Autenticacao;
    using Entities.Autenticacao;
    using Entities.GestaoDocumento;
    using System;
    using System.Collections.Generic;

    public interface IGeDocService : IBaseService<GeDoc>
    {
        GeDoc ObterParaAlterar(Guid codigo);
        GeDoc InformarDadosDocumento(GeDoc dadosDocumento, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        GeDoc AdicionarNivelAcesso(Guid codigo, EGrupoPerfil grupoPerfilValorID, List<int> perfis, UsuarioLogado usuarioLogado);
        GeDoc MarcarNivelAcessoParaSerCancelado(Guid codigo, EGrupoPerfil grupoPerfilValorID, int? perfilID, UsuarioLogado usuarioLogado);
        GeDoc InformarNivelAcesso(GeDoc geDocTela, UsuarioLogado usuarioLogado);
        GeDoc AdicionarPalavraChave(Guid codigo, int geDocPalavraChaveID, UsuarioLogado usuarioLogado);
        GeDoc MarcarPalavraChaveParaSerCancelada(Guid codigo, int geDocPalavraChaveID, UsuarioLogado usuarioLogado);
        GeDoc InformarPalavraChave(Guid codigo, UsuarioLogado usuarioLogado);
        GeDoc ObterParaRevisar(Guid codigo);
        GeDoc Revisar(GeDoc revisaoDocumento, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        GeDoc ObterParaAtualizar(Guid codigo);
        GeDoc Atualizar(GeDoc atualizacaoDocumento, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        GeDoc ObterParaAlterarNivelAcessoOuAlterarPalavraChave(Guid codigo);
        GeDoc AlterarNivelAcesso(GeDoc geDocTela, UsuarioLogado usuarioLogado);
        GeDoc AlterarPalavraChave(Guid codigo, UsuarioLogado usuarioLogado);
        GeDoc AdicionarAcessoRapido(Guid codigo, UsuarioLogado usuarioLogado);
        GeDoc CancelarAcessoRapido(Guid codigo, UsuarioLogado usuarioLogado);
    }
}