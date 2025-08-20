namespace Test.Logic.Modules.Service.GestaoDocumento
{
    using Builders.GestaoDocumento;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.GestaoDocumento;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public partial class GeDocServiceTest
    {
        [Test]
        public void Dado_Adicionar_Acesso_Rápido_Em_Que_O_Documento_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));

            var documento = _service.AdicionarAcessoRapido(Guid.NewGuid(), _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Acesso_Rápido_Realizado_O_Documento_Deve_Possuir_Acesso_Rápido_Para_O_Usuário()
        {
            var documento = DocumentoValidoParaAcessoRapido();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.AdicionarAcessoRapido(documento.Id, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.AcessosRapidosAtivos.Any(a => a.UsuarioID == _usuarioLogado.UsuarioID));
        }

        [Test]
        public void Dado_Cancelar_Acesso_Rápido_Em_Que_O_Documento_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));

            var documento = _service.CancelarAcessoRapido(Guid.NewGuid(), _usuarioLogado);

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
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.CancelarAcessoRapido(documento.Id, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.False(documento.AcessosRapidosAtivos.Any(a => a.UsuarioID == _usuarioLogado.UsuarioID));
        }

        [Test]
        public void Dado_Cancelar_Acesso_Rápido_De_Documento_Marcado_Para_Exibir_No_Acesso_Rápido_Realizado_O_Documento_Deve_Possuir_Acesso_Rápido_Cancelado_Para_O_Usuário()
        {
            var documento = DocumentoValidoParaAcessoRapido();
            documento.ExibirNoAcessoRapido = true;
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.CancelarAcessoRapido(documento.Id, _usuarioLogado);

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
                .ComId(Guid.NewGuid())
                .ComSituacao(ESituacaoGeDoc.ATIVO)
                .AdicionarNivelAcesso(nivelAcesso)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
        }
    }
}