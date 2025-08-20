namespace Test.Logic.Modules.Domain.GestaoDocumento
{
    using Builders.GestaoDocumento;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.GestaoDocumento;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class GeDocTest
    {
        [Test]
        public void Dado_Adicionar_Acesso_Rápido_Em_Que_A_Situação_Do_Documento_Não_Seja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAcessoRapido();
            documento.SituacaoValorID = ESituacaoGeDoc.EM_ANÁLISE;

            documento.AdicionarAcessoRapido(_usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Acesso_Rápido_Em_Que_O_Documento_Possua_Acesso_Rápido_Ativo_Para_O_Usuário_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAcessoRapido();
            var acessoRapido = GeDocAcessoRapidoBuilder
                .CriarUmNovoGeDocAcessoRapido()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacaoGeDocAcessoRapido.ATIVO)
                .Criar();
            documento.AcessosRapidos.Add(acessoRapido);

            documento.AdicionarAcessoRapido(_usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Acesso_Rápido_Em_Que_Usuário_Logado_Não_Possua_Acesso_Ao_Documento_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAcessoRapido();
            documento.Niveis.First().SituacaoValorID = ESituacaoGeDocNivelAcesso.CANCELADO;

            documento.AdicionarAcessoRapido(_usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Acesso_Rápido_Realizado_O_Documento_Deve_Possuir_Acesso_Rápido_Para_O_Usuário()
        {
            var documento = DocumentoValidoParaAcessoRapido();

            documento.AdicionarAcessoRapido(_usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.AcessosRapidosAtivos.Any(a => a.UsuarioID == _usuarioLogado.UsuarioID));
        }

        [Test]
        public void Dado_Cancelar_Acesso_Rápido_Em_Que_A_Situação_Do_Documento_Não_Seja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAcessoRapido();
            var acessoRapido = GeDocAcessoRapidoBuilder
                .CriarUmNovoGeDocAcessoRapido()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacaoGeDocAcessoRapido.ATIVO)
                .Criar();
            documento.AcessosRapidos.Add(acessoRapido);
            documento.SituacaoValorID = ESituacaoGeDoc.EM_ANÁLISE;

            documento.CancelarAcessoRapido(_usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Acesso_Rápido_Em_Que_Usuário_Logado_Não_Possua_Acesso_Ao_Documento_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAcessoRapido();
            var acessoRapido = GeDocAcessoRapidoBuilder
                .CriarUmNovoGeDocAcessoRapido()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacaoGeDocAcessoRapido.ATIVO)
                .Criar();
            documento.AcessosRapidos.Add(acessoRapido);
            documento.Niveis.First().SituacaoValorID = ESituacaoGeDocNivelAcesso.CANCELADO;

            documento.CancelarAcessoRapido(_usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Acesso_Rápido_Em_Que_O_Acesso_Rápido_Para_O_Usuário_Não_Exista_Como_Ativo_No_Documento_E_O_Documento_Não_Esteja_Visível_No_Acesso_Rápido_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAcessoRapido();
            var acessoRapido = GeDocAcessoRapidoBuilder
                .CriarUmNovoGeDocAcessoRapido()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacaoGeDocAcessoRapido.CANCELADO)
                .Criar();
            documento.AcessosRapidos.Add(acessoRapido);

            documento.CancelarAcessoRapido(_usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Acesso_Rápido_Realizado_O_Documento_Não_Deve_Possuir_Acesso_Rápido_Para_O_Usuário()
        {
            var documento = DocumentoValidoParaAcessoRapido();
            var acessoRapido = GeDocAcessoRapidoBuilder
                .CriarUmNovoGeDocAcessoRapido()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacaoGeDocAcessoRapido.ATIVO)
                .Criar();
            documento.AcessosRapidos.Add(acessoRapido);

            documento.CancelarAcessoRapido(_usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.False(documento.AcessosRapidosAtivos.Any(a => a.UsuarioID == _usuarioLogado.UsuarioID));
        }

        [Test]
        public void Dado_Cancelar_Acesso_Rápido_De_Documento_Marcado_Para_Exibir_No_Acesso_Rápido_Realizado_O_Documento_Deve_Possuir_Acesso_Rápido_Cancelado_Para_O_Usuário()
        {
            var documento = DocumentoValidoParaAcessoRapido();
            documento.ExibirNoAcessoRapido = true;

            documento.CancelarAcessoRapido(_usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.AcessosRapidos.Any(a => a.SituacaoValorID == ESituacaoGeDocAcessoRapido.CANCELADO && a.UsuarioID == _usuarioLogado.UsuarioID));
        }

        private GeDoc DocumentoValidoParaAcessoRapido()
        {
            var nivelAcesso = GeDocNivelAcessoBuilder
                .CriarUmNovoGeDocNivelAcesso()
                .ComGrupoPerfil(_usuarioLogado.GrupoPerfilID)
                .ComSituacao(ESituacaoGeDocNivelAcesso.ATIVO)
                .Criar();
            return GeDocBuilder
                .CriarUmNovoGeDoc()
                .AdicionarNivelAcesso(nivelAcesso)
                .ComSituacao(ESituacaoGeDoc.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
        }
    }
}