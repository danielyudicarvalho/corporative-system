namespace Test.Logic.Modules.Service.Cadastro.Arquivo.Documento
{
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Documento;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using global::Domain.Logic.Services.Cadastro.Arquivo.Documento;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Cadastro.Arquivo.Documento;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class DesvincularDocumentoServicoTest
    {
        private readonly IDocumentoService _service;
        private readonly Mock<IDocumentoRepository> _repositorioDocumento;
        private readonly UsuarioLogado _usuarioLogado;

        public DesvincularDocumentoServicoTest()
        {
            _repositorioDocumento = new Mock<IDocumentoRepository>();
            var repositorioServico = new Mock<IServicoRepository>();
            var metadadoRepository = new Mock<IMetadadoRepository>();

            _usuarioLogado = new UsuarioLogado { UsuarioID = 1, CPF = "12890151719", Nome = "Usuário Logado", GrupoAcessoID = (int)EGrupoAcesso.CREA };
            _service = new DocumentoService(_repositorioDocumento.Object, repositorioServico.Object, metadadoRepository.Object);
        }

        [Test]
        public void Dado_Um_Documento_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_DesDesvincular_Serviço()
        {
            var servico = DocumentoServicoBuilder
                .CriarUmNovoMetadado()
                .Criar();
            ConfigurarMock(null);

            var documento = _service.DesvincularServico(servico, _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Documento_Que_Esteja_Com_A_Situação_Cancelado_Não_Deve_Permitir_Desvincular_Serviço()
        {
            var servico = DocumentoServicoBuilder
                .CriarUmNovoMetadado()
                .Criar();
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoDocumento.CANCELADO)
                .Criar();
            ConfigurarMock(documento);

            documento = _service.DesvincularServico(servico, _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Serviço_Que_Esteja_Ativo_No_Documento_Deve_Permitir_Desvincular_Serviço()
        {
            var servico = DocumentoServicoBuilder
                .CriarUmNovoMetadado()
                .ComServicoID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComDocumentoID(1)
                .Criar();
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .AdicionarServico(servico)
                .Criar();
            ConfigurarMock(documento);

            documento = _service.DesvincularServico(servico, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Serviço_Que_Esteja_Cancelado_No_Documento_Não_Deve_Permitir_Desvincular_Serviço()
        {
            var servico = DocumentoServicoBuilder
                .CriarUmNovoMetadado()
                .ComServicoID(1)
                .ComSituacao(ESituacao.CANCELADO)
                .ComDocumentoID(1)
                .Criar();
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .AdicionarServico(servico)
                .Criar();
            ConfigurarMock(documento);

            documento = _service.DesvincularServico(servico, _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Serviço_Válido_Para_Desvincular_Ao_Final_Do_Processo_O_Serviço_Deve_Estar_Cancelado_Na_Lista_De_Serviços_Do_Documento()
        {
            var servico = DocumentoServicoBuilder
                .CriarUmNovoMetadado()
                .ComServicoID(1)
                .ComDocumentoID(1)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .AdicionarServico(servico)
                .Criar();
            ConfigurarMock(documento);

            documento = _service.DesvincularServico(servico, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Servicos.Where(s => s.ServicoID == servico.ServicoID).All(s => s.SituacaoValorID == ESituacao.CANCELADO));
        }

        [Test]
        public void Dado_Um_Serviço_Válido_Para_Desvincular_Ao_Final_Do_Processo_O_Serviço_Deve_Estar_Com_DataAtualizacao_Preenchida_Na_Lista_De_Serviços_Do_Documento()
        {
            var servico = DocumentoServicoBuilder
                .CriarUmNovoMetadado()
                .ComServicoID(1)
                .ComDocumentoID(1)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .AdicionarServico(servico)
                .Criar();
            ConfigurarMock(documento);

            documento = _service.DesvincularServico(servico, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Servicos.Where(s => s.ServicoID == servico.ServicoID).All(s => s.DataAtualizacao.HasValue));
        }

        [Test]
        public void Dado_Um_Serviço_Válido_Para_Desvincular_Ao_Final_Do_Processo_O_Serviço_Deve_Estar_Com_DataAtualizacao_Igual_Ao_Dia_De_Hoje_Na_Lista_De_Serviços_Do_Documento()
        {
            var servico = DocumentoServicoBuilder
                .CriarUmNovoMetadado()
                .ComServicoID(1)
                .ComDocumentoID(1)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .AdicionarServico(servico)
                .Criar();
            ConfigurarMock(documento);

            documento = _service.DesvincularServico(servico, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Servicos.Where(s => s.ServicoID == servico.ServicoID).All(s => s.DataAtualizacao.HasValue));
            Assert.AreEqual(documento.Servicos.Last(s => s.ServicoID == servico.ServicoID).DataAtualizacao.Value.Date , Today);
        }

        [Test]
        public void Dado_Um_Serviço_Válido_Para_Desvincular_Ao_Final_Do_Processo_O_Serviço_Deve_Estar_Com_UsuarioAtualizacaoID_Preenchido_Na_Lista_De_Serviços_Do_Documento()
        {
            var servico = DocumentoServicoBuilder
                .CriarUmNovoMetadado()
                .ComServicoID(1)
                .ComDocumentoID(1)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .AdicionarServico(servico)
                .Criar();
            ConfigurarMock(documento);

            documento = _service.DesvincularServico(servico, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Servicos.Where(s => s.ServicoID == servico.ServicoID).All(s => s.UsuarioAtualizacaoID.HasValue));
        }

        [Test]
        public void Dado_Um_Serviço_Válido_Para_Desvincular_Ao_Final_Do_Processo_O_Serviço_Deve_Estar_Com_UsuarioAtualizacaoID_Igual_Ao_Usuário_Logado_Na_Lista_De_Serviços_Do_Documento()
        {
            var servico = DocumentoServicoBuilder
                .CriarUmNovoMetadado()
                .ComServicoID(1)
                .ComDocumentoID(1)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .AdicionarServico(servico)
                .Criar();
            ConfigurarMock(documento);

            documento = _service.DesvincularServico(servico, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Servicos.Where(s => s.ServicoID == servico.ServicoID).All(s => s.DataAtualizacao.HasValue));
            Assert.AreEqual(documento.Servicos.Last(s => s.ServicoID == servico.ServicoID).UsuarioAtualizacaoID, _usuarioLogado.UsuarioID);
        }

        private void ConfigurarMock(Documento documento)
        {
            _repositorioDocumento.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(documento);
            _repositorioDocumento.Setup(_ => _.Atualizar(It.IsAny<Documento>())).Returns(true);
        }
    }
}