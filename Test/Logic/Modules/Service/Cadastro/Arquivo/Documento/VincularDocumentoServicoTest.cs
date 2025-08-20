namespace Test.Logic.Modules.Service.Cadastro.Arquivo.Documento
{
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using global::Domain.Logic.Services.Cadastro.Arquivo.Documento;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Documento;
    using Moq;
    using NUnit.Framework;
    using Builders.Cadastro.Arquivo.Documento;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class VincularDocumentoServicoTest
    {
        private readonly IDocumentoService _service;
        private readonly Mock<IDocumentoRepository> _repositorioDocumento;
        private readonly Mock<IServicoRepository> _repositorioServico;
        private readonly UsuarioLogado _usuarioLogado;

        public VincularDocumentoServicoTest()
        {
            _repositorioDocumento = new Mock<IDocumentoRepository>();
            _repositorioServico = new Mock<IServicoRepository>();
            var metadadoRepository = new Mock<IMetadadoRepository>();

            _usuarioLogado = new UsuarioLogado { UsuarioID = 1, CPF = "12890151719", Nome = "Usuário Logado", GrupoAcessoID = (int)EGrupoAcesso.CREA };
            _service = new DocumentoService(_repositorioDocumento.Object, _repositorioServico.Object,metadadoRepository.Object);
        }

        [Test]
        public void Dado_Um_Documento_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Vincular_Serviço()
        {
            var servico = DocumentoServicoBuilder
                .CriarUmNovoMetadado()
                .Criar();
            ConfigurarMock(null);

            var documento = _service.VincularServico(servico, _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Documento_Que_Esteja_Com_A_Situação_Cancelado_Não_Deve_Permitir_Vincular_Serviço()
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

            documento = _service.VincularServico(servico, _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Documento_Que_Esteja_Com_A_Situação_Diferente_De_Cancelado_Deve_Permitir_Vincular_Serviço()
        {
            var servico = DocumentoServicoBuilder
                .CriarUmNovoMetadado()
                .ComDocumentoID(1)
                .ComServicoID(1)
                .Criar();
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .Criar();
            ConfigurarMock(documento);

            documento = _service.VincularServico(servico, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Serviço_Que_Esteja_Ativo_No_Documento_Não_Deve_Permitir_Vincular_Serviço()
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

            documento = _service.VincularServico(servico, _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Serviço_Que_Esteja_Cancelado_No_Documento_Deve_Permitir_Vincular_Serviço()
        {
            var servicoCancelado = DocumentoServicoBuilder
                .CriarUmNovoMetadado()
                .ComServicoID(1)
                .ComSituacao(ESituacao.CANCELADO)
                .ComDocumentoID(1)
                .Criar();
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .AdicionarServico(servicoCancelado)
                .Criar();
            ConfigurarMock(documento);
            var servico = DocumentoServicoBuilder
                .CriarUmNovoMetadado()
                .ComServicoID(1)
                .ComDocumentoID(1)
                .Criar();

            documento = _service.VincularServico(servico, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Serviço_Válido_Para_Vincular_Ao_Final_Do_Processo_O_Documento_Deve_Conter_Serviços()
        {
            var servico = DocumentoServicoBuilder
                .CriarUmNovoMetadado()
                .ComServicoID(1)
                .ComDocumentoID(1)
                .Criar();
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .Criar();
            ConfigurarMock(documento);

            documento = _service.VincularServico(servico, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Servicos.Any());
        }

        [Test]
        public void Dado_Um_Serviço_Válido_Para_Vincular_Ao_Final_Do_Processo_O_Serviço_Deve_Estar_Ativo_Na_Lista_De_Serviços_Do_Documento()
        {
            var servico = DocumentoServicoBuilder
                .CriarUmNovoMetadado()
                .ComServicoID(1)
                .ComDocumentoID(1)
                .Criar();
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .Criar();
            ConfigurarMock(documento);

            documento = _service.VincularServico(servico, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(documento.Servicos.Count(s => s.ServicoID == servico.ServicoID && s.SituacaoValorID == ESituacao.ATIVO), 1);
        }

        [Test]
        public void Dado_Um_Serviço_Válido_Para_Vincular_Ao_Final_Do_Processo_O_Serviço_Deve_Estar_Com_Data_De_Cadastro_Igual_Ao_Dia_De_Hoje_Na_Lista_De_Serviços_Do_Documento()
        {
            var servico = DocumentoServicoBuilder
                .CriarUmNovoMetadado()
                .ComServicoID(1)
                .ComDocumentoID(1)
                .Criar();
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .Criar();
            ConfigurarMock(documento);

            documento = _service.VincularServico(servico, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(documento.Servicos.Count(s => s.ServicoID == servico.ServicoID && s.SituacaoValorID == ESituacao.ATIVO && s.DataCadastro.Date == Today), 1);
        }

        [Test]
        public void Dado_Um_Serviço_Válido_Para_Vincular_Ao_Final_Do_Processo_O_Serviço_Deve_Estar_Com_UsuarioCadastroID_Igual_Ao_Usuário_Logado_Na_Lista_De_Serviços_Do_Documento()
        {
            var servico = DocumentoServicoBuilder
                .CriarUmNovoMetadado()
                .ComServicoID(1)
                .ComDocumentoID(1)
                .Criar();
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .Criar();
            ConfigurarMock(documento);

            documento = _service.VincularServico(servico, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(documento.Servicos.Count(s => s.ServicoID == servico.ServicoID && s.SituacaoValorID == ESituacao.ATIVO && s.UsuarioCadastroID == _usuarioLogado.UsuarioID), 1);
        }

        [Test]
        public void Dado_Um_Serviço_Válido_Para_Vincular_Ao_Final_Do_Processo_O_Serviço_Deve_Estar_Com_O_Campo_Serviço_Diferente_De_Vazio_Na_Lista_De_Serviços_Do_Documento()
        {
            var servico = DocumentoServicoBuilder
                .CriarUmNovoMetadado()
                .ComServicoID(1)
                .ComDocumentoID(1)
                .Criar();
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .Criar();
            ConfigurarMock(documento);

            documento = _service.VincularServico(servico, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(documento.Servicos.Count(s => s.ServicoID == servico.ServicoID && s.SituacaoValorID == ESituacao.ATIVO && s.Servico != null), 1);
        }

        private void ConfigurarMock(Documento documento)
        {
            _repositorioDocumento.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(documento);
            _repositorioDocumento.Setup(_ => _.Atualizar(It.IsAny<Documento>())).Returns(true);
            _repositorioServico.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(new Servico { ServicoID = 1, Descricao = "Serviço" });
        }
    }
}