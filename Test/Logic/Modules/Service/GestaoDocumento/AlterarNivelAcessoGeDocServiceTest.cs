namespace Test.Logic.Modules.Service.GestaoDocumento
{
    using Builders.GestaoDocumento;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.GestaoDocumento;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using Test.Logic.Builders.Autenticacao;
    using static System.DateTime;

    [TestFixture]
    public partial class GeDocServiceTest
    {
        [Test]
        public void Dado_Alterar_Nível_De_Acesso_Em_Que_O_Documento_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));

            var documento = _service.AlterarNivelAcesso(DocumentoNivelAcesso(), _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Nível_Acesso_Realizado_Em_Que_O_Documento_Possua_Nível_De_Acesso_Pendente_Então_O_Nível_De_Acesso_Deve_Ser_Ativado()
        {
            var documento = DocumentoValidoParaAlteracaoNivelAcesso();
            documento.Niveis.First().SituacaoValorID = ESituacaoGeDocNivelAcesso.PENDENTE;
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.AlterarNivelAcesso(DocumentoNivelAcesso(), _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Niveis.All(n => n.SituacaoValorID == ESituacaoGeDocNivelAcesso.ATIVO));
        }

        [Test]
        public void Dado_Alterar_Nível_Acesso_Realizado_Em_Que_O_Documento_Possua_Nível_De_Acesso_Pendente_Marcado_Para_Ser_Cancelado_Então_O_Nível_De_Acesso_Deve_Ser_Cancelado()
        {
            var documento = DocumentoValidoParaAlteracaoNivelAcesso();
            documento.Niveis.First().SituacaoValorID = ESituacaoGeDocNivelAcesso.PENDENTE;
            documento.Niveis.First().Cancelado = true;
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.AlterarNivelAcesso(DocumentoNivelAcesso(), _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Niveis.Any(n => n.SituacaoValorID == ESituacaoGeDocNivelAcesso.CANCELADO));
        }

        [Test]
        public void Dado_Alterar_Nível_Acesso_Realizado_Em_Que_O_Documento_Possua_Nível_De_Acesso_Ativo_Marcado_Para_Ser_Cancelado_Então_O_Nível_De_Acesso_Deve_Ser_Cancelado()
        {
            var documento = DocumentoValidoParaAlteracaoNivelAcesso();
            documento.Niveis.First().Cancelado = true;
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.AlterarNivelAcesso(DocumentoNivelAcesso(), _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Niveis.Any(n => n.SituacaoValorID == ESituacaoGeDocNivelAcesso.CANCELADO));
        }

        [Test]
        public void Dado_Alterar_Nível_Acesso_Realizado_A_Última_Ação_Do_Documento_Deve_Ser_Alteração_Nível_Acesso()
        {
            var documento = DocumentoValidoParaAlteracaoNivelAcesso();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.AlterarNivelAcesso(DocumentoNivelAcesso(), _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoGeDoc.Alteração_Nível_Acesso, documento.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Alterar_Nível_Acesso_Realizado_O_Campo_Permite_Consulta_Externa_Do_Documento_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var documento = DocumentoValidoParaAlteracaoNivelAcesso();
            var geDocTela = DocumentoNivelAcesso();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.AlterarNivelAcesso(geDocTela, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(geDocTela.PermiteConsultaExterna, documento.PermiteConsultaExterna);
        }

        [Test]
        public void Dado_Alterar_Nível_De_Acesso_Realizado_O_Campo_Exibir_No_Acesso_Rápido_Do_Documento_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var documento = DocumentoValidoParaAlteracaoNivelAcesso();
            var geDocTela = DocumentoNivelAcesso();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.AlterarNivelAcesso(geDocTela, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(geDocTela.ExibirNoAcessoRapido, documento.ExibirNoAcessoRapido);
        }

        [Test]
        public void Dado_Alterar_Nível_Acesso_Realizado_O_Documento_Deve_Possuir_Histórico_Valido()
        {
            var documento = DocumentoValidoParaAlteracaoNivelAcesso();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.AlterarNivelAcesso(DocumentoNivelAcesso(), _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Historicos.Any(h => h.AcaoValorID == EAcaoGeDoc.Alteração_Nível_Acesso && h.PermiteConsultaExterna == documento.PermiteConsultaExterna && h.ExibirNoAcessoRapido == documento.ExibirNoAcessoRapido));
        }

        private GeDoc DocumentoValidoParaAlteracaoNivelAcesso()
        {
            var documento = GeDocBuilder
                .CriarUmNovoGeDoc()
                .ComDataCadastro(Now)
                .ComUltimaAcao(EAcaoGeDoc.Passo_1________Dados_Documento)
                .ComSituacao(ESituacaoGeDoc.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            documento.ExibirNoAcessoRapido = !DocumentoNivelAcesso().ExibirNoAcessoRapido;
            documento.ExibirNoAcessoRapido = !DocumentoNivelAcesso().ExibirNoAcessoRapido;
            documento.SituacaoValorID = ESituacaoGeDoc.ATIVO;
            var perfil = PerfilBuilder
                .CriarUmNovoPerfil()
                .ComNome("Perfil")
                .ComPerfilID((int)EPerfil.ADMINISTRADOR)
                .ComGrupoPerfil(EGrupoPerfil.DTI)
                .ComSituacao(ESituacaoPerfil.ATIVO)
                .Criar();
            var nivelAcesso = GeDocNivelAcessoBuilder
                .CriarUmNovoGeDocNivelAcesso()
                .ComGrupoPerfil(perfil.GrupoPerfilID)
                .ComPerfil(perfil)
                .ComSituacao(ESituacaoGeDocNivelAcesso.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            var perfil2 = PerfilBuilder
                .CriarUmNovoPerfil()
                .ComNome("Perfil")
                .ComPerfilID((int)EPerfil.SUPORTE)
                .ComGrupoPerfil(perfil.GrupoPerfilID)
                .ComSituacao(ESituacaoPerfil.ATIVO)
                .Criar();
            var nivelAcesso2 = GeDocNivelAcessoBuilder
                .CriarUmNovoGeDocNivelAcesso()
                .ComGrupoPerfil(perfil.GrupoPerfilID)
                .ComPerfil(perfil2)
                .ComSituacao(ESituacaoGeDocNivelAcesso.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            documento.Niveis.Add(nivelAcesso);
            documento.Niveis.Add(nivelAcesso2);
            return documento;
        }
    }
}