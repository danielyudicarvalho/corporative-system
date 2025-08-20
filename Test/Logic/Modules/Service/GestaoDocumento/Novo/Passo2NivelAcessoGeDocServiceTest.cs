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
    using System.Collections.Generic;
    using System.Linq;
    using Test.Logic.Builders.Autenticacao;
    using static System.DateTime;

    [TestFixture]
    public partial class GeDocServiceTest
    {
        [Test]
        public void Dado_Adicionar_Nível_De_Acesso_Em_Que_O_Documento_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));

            var documento = _service.AdicionarNivelAcesso(Guid.NewGuid(), EGrupoPerfil.DTI, new List<int>(), _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Nível_De_Acesso_Realizado_O_Documento_Deve_Possuir_Nível_De_Acesso_Pendente()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(DocumentoValidoParaAlteracao());

            var documento = _service.AdicionarNivelAcesso(Guid.NewGuid(), EGrupoPerfil.DTI, new List<int>(), _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Niveis.Any(n => n.SituacaoValorID == ESituacaoGeDocNivelAcesso.PENDENTE));
        }

        [Test]
        public void Dado_Adicionar_Nível_De_Acesso_Com_Perfil_Realizado_O_Documento_Deve_Possuir_Nível_De_Acesso_Pendente()
        {
            var perfil = PerfilBuilder
                .CriarUmNovoPerfil()
                .ComNome("Perfil")
                .ComPerfilID((int)EPerfil.ADMINISTRADOR)
                .ComGrupoPerfil(EGrupoPerfil.DTI)
                .ComSituacao(ESituacaoPerfil.ATIVO)
                .Criar();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(DocumentoValidoParaAlteracao());
            _perfilRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(perfil);

            var documento = _service.AdicionarNivelAcesso(Guid.NewGuid(), perfil.GrupoPerfilID, new List<int> { perfil.PerfilID }, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Niveis.Any(n => n.SituacaoValorID == ESituacaoGeDocNivelAcesso.PENDENTE));
        }

        [Test]
        public void Dado_Adicionar_Nível_De_Acesso_Com_Perfil_Em_Que_O_Documento_Possua_Nível_De_Acesso_Para_O_Mesmo_Grupo_Sem_Perfil_Realizado_O_Documento_Deve_Possuir_Nível_De_Acesso_Pendente_E_Nível_De_Acesso_Marcado_Para_Ser_Cancelado()
        {
            var documento = DocumentoValidoParaAlteracao();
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
                .ComSituacao(ESituacaoGeDocNivelAcesso.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            documento.Niveis.Add(nivelAcesso);
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _perfilRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(perfil);

            documento = _service.AdicionarNivelAcesso(Guid.NewGuid(), perfil.GrupoPerfilID, new List<int> { perfil.PerfilID }, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Niveis.Any(n => n.SituacaoValorID == ESituacaoGeDocNivelAcesso.PENDENTE));
            Assert.True(documento.Niveis.Any(n => n.Cancelado && n.GrupoPerfilValorID == perfil.GrupoPerfilID));
        }

        [Test]
        public void Dado_Marcar_Nível_De_Acesso_Para_Ser_Cancelado_Em_Que_O_Documento_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));

            var documento = _service.MarcarNivelAcessoParaSerCancelado(Guid.NewGuid(), EGrupoPerfil.DTI, null, _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Marcar_Nível_De_Acesso_Para_Ser_Cancelado_Realizado_O_Documento_Deve_Possuir_Nível_De_Acesso_Marcado_Para_Ser_Cancelado()
        {
            var documento = DocumentoValidoParaAlteracao();
            var nivelAcesso = GeDocNivelAcessoBuilder
                .CriarUmNovoGeDocNivelAcesso()
                .ComGrupoPerfil(EGrupoPerfil.DTI)
                .ComSituacao(ESituacaoGeDocNivelAcesso.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            documento.Niveis.Add(nivelAcesso);
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.MarcarNivelAcessoParaSerCancelado(documento.Id, nivelAcesso.GrupoPerfilValorID, null, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Niveis.Any(n => n.Cancelado));
        }

        [Test]
        public void Dado_Informar_Nível_De_Acesso_Em_Que_O_Documento_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));

            var documento = _service.InformarNivelAcesso(DocumentoNivelAcesso(), _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Nível_Acesso_Realizado_Em_Que_O_Documento_Possua_Nível_De_Acesso_Pendente_Então_O_Nível_De_Acesso_Deve_Ser_Ativado()
        {
            var documento = DocumentoValidoParaAlteracao();
            var nivelAcesso = GeDocNivelAcessoBuilder
                .CriarUmNovoGeDocNivelAcesso()
                .ComGrupoPerfil(EGrupoPerfil.DTI)
                .ComSituacao(ESituacaoGeDocNivelAcesso.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            documento.Niveis.Add(nivelAcesso);
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.InformarNivelAcesso(DocumentoNivelAcesso(), _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Niveis.All(n => n.SituacaoValorID == ESituacaoGeDocNivelAcesso.ATIVO));
        }

        [Test]
        public void Dado_Informar_Nível_Acesso_Realizado_Em_Que_O_Documento_Possua_Nível_De_Acesso_Pendente_Marcado_Para_Ser_Cancelado_Então_O_Nível_De_Acesso_Deve_Ser_Cancelado()
        {
            var documento = DocumentoValidoParaAlteracao();
            var nivelAcesso = GeDocNivelAcessoBuilder
                .CriarUmNovoGeDocNivelAcesso()
                .ComGrupoPerfil(EGrupoPerfil.DTI)
                .ComSituacao(ESituacaoGeDocNivelAcesso.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            var nivelAcessoMarcadoParaSerCancelado = GeDocNivelAcessoBuilder
                .CriarUmNovoGeDocNivelAcesso()
                .ComGrupoPerfil(EGrupoPerfil.ADM)
                .ComSituacao(ESituacaoGeDocNivelAcesso.PENDENTE)
                .EstandoCancelado()
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            documento.Niveis.Add(nivelAcesso);
            documento.Niveis.Add(nivelAcessoMarcadoParaSerCancelado);
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.InformarNivelAcesso(DocumentoNivelAcesso(), _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Niveis.Any(n => n.SituacaoValorID == ESituacaoGeDocNivelAcesso.CANCELADO));
        }

        [Test]
        public void Dado_Informar_Nível_Acesso_Realizado_Em_Que_O_Documento_Possua_Nível_De_Acesso_Ativo_Marcado_Para_Ser_Cancelado_Então_O_Nível_De_Acesso_Deve_Ser_Cancelado()
        {
            var documento = DocumentoValidoParaAlteracao();
            var nivelAcesso = GeDocNivelAcessoBuilder
                .CriarUmNovoGeDocNivelAcesso()
                .ComGrupoPerfil(EGrupoPerfil.DTI)
                .ComSituacao(ESituacaoGeDocNivelAcesso.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            var nivelAcessoMarcadoParaSerCancelado = GeDocNivelAcessoBuilder
                .CriarUmNovoGeDocNivelAcesso()
                .ComGrupoPerfil(EGrupoPerfil.ADM)
                .ComSituacao(ESituacaoGeDocNivelAcesso.ATIVO)
                .EstandoCancelado()
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            documento.Niveis.Add(nivelAcesso);
            documento.Niveis.Add(nivelAcessoMarcadoParaSerCancelado);
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.InformarNivelAcesso(DocumentoNivelAcesso(), _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Niveis.Any(n => n.SituacaoValorID == ESituacaoGeDocNivelAcesso.CANCELADO));
        }

        [Test]
        public void Dado_Informar_Nível_Acesso_Realizado_A_Última_Ação_Do_Documento_Deve_Ser_Passo_2_Nível_De_Acesso()
        {
            var documento = DocumentoValidoParaAlteracao();
            var nivelAcesso = GeDocNivelAcessoBuilder
                .CriarUmNovoGeDocNivelAcesso()
                .ComGrupoPerfil(EGrupoPerfil.DTI)
                .ComSituacao(ESituacaoGeDocNivelAcesso.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            documento.Niveis.Add(nivelAcesso);
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.InformarNivelAcesso(DocumentoNivelAcesso(), _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoGeDoc.Passo_2________Nível_Acesso, documento.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Informar_Nível_Acesso_Realizado_O_Campo_Permite_Consulta_Externa_Do_Documento_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var documento = DocumentoValidoParaAlteracao();
            var nivelAcesso = GeDocNivelAcessoBuilder
                .CriarUmNovoGeDocNivelAcesso()
                .ComGrupoPerfil(EGrupoPerfil.DTI)
                .ComSituacao(ESituacaoGeDocNivelAcesso.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            documento.Niveis.Add(nivelAcesso);
            var geDocTela = DocumentoNivelAcesso();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.InformarNivelAcesso(geDocTela, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(geDocTela.PermiteConsultaExterna, documento.PermiteConsultaExterna);
        }

        [Test]
        public void Dado_Informar_Nível_Acesso_Realizado_O_Campo_Exibir_No_Acesso_Rápido_Do_Documento_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var documento = DocumentoValidoParaAlteracao();
            var nivelAcesso = GeDocNivelAcessoBuilder
                .CriarUmNovoGeDocNivelAcesso()
                .ComGrupoPerfil(EGrupoPerfil.DTI)
                .ComSituacao(ESituacaoGeDocNivelAcesso.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            documento.Niveis.Add(nivelAcesso);
            var geDocTela = DocumentoNivelAcesso();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.InformarNivelAcesso(geDocTela, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(geDocTela.ExibirNoAcessoRapido, documento.ExibirNoAcessoRapido);
        }

        [Test]
        public void Dado_Informar_Nível_Acesso_Realizado_O_Documento_Deve_Possuir_Histórico_Valido()
        {
            var documento = DocumentoValidoParaAlteracao();
            var nivelAcesso = GeDocNivelAcessoBuilder
                .CriarUmNovoGeDocNivelAcesso()
                .ComGrupoPerfil(EGrupoPerfil.DTI)
                .ComSituacao(ESituacaoGeDocNivelAcesso.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            documento.Niveis.Add(nivelAcesso);
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.InformarNivelAcesso(DocumentoNivelAcesso(), _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Historicos.Any(h => h.AcaoValorID == EAcaoGeDoc.Passo_2________Nível_Acesso && h.PermiteConsultaExterna == documento.PermiteConsultaExterna && h.ExibirNoAcessoRapido == documento.ExibirNoAcessoRapido));
        }

        private GeDoc DocumentoNivelAcesso()
        {
            return GeDocBuilder
                .CriarUmNovoGeDoc()
                .PermitindoConsultaExterna()
                .ExibidoNoAcessoRapido()
                .Criar();
        }
        private GeDoc DocumentoValidoParaAlteracao()
        {
            return GeDocBuilder
                .CriarUmNovoGeDoc()
                .ComDataCadastro(Now)
                .ComUltimaAcao(EAcaoGeDoc.Passo_1________Dados_Documento)
                .ComSituacao(ESituacaoGeDoc.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
        }
    }
}