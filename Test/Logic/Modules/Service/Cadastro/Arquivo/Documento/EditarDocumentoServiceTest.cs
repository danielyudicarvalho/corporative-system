namespace Test.Logic.Modules.Service.Cadastro.Arquivo.Documento
{
    using Builders.Cadastro.Arquivo.Documento;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Documento;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using global::Domain.Logic.Services.Cadastro.Arquivo.Documento;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public class EditarDocumentoServiceTest : BaseServiceTest
    {
        private readonly Mock<IDocumentoRepository> _repository = new Mock<IDocumentoRepository>();
        private readonly Mock<IMetadadoRepository> _metadadoRepository = new Mock<IMetadadoRepository>();
        private readonly IDocumentoService _service;

        public EditarDocumentoServiceTest()
        {
            var repositorioServico = new Mock<IServicoRepository>();

            _service = new DocumentoService(_repository.Object, repositorioServico.Object, _metadadoRepository.Object);
        }

        [Test]
        public void Editar_Documento_Com_DocumentoID_Não_Cadastrado_No_BD_Retornar_Quebra_De_Regra()
        {
            var documentoNovo = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(0)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var documento = _service.Editar(documentoNovo, _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Editar_Documento_Cuja_A_Situação_Não_E_Pendente_Quebra_De_Regra()
        {
            var documentoNovo = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .Criar();
            var documentoBd = ObterDocumento();
            documentoBd.SituacaoValorID = ESituacaoDocumento.ATIVO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(documentoBd);

            var documento = _service.Editar(documentoNovo, _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Editar_Documento_Sem_Informar_A_Desecricao_Retornar_Quebra_De_Regra()
        {
            var metadado = MetadadoBuilder
                .CriarUmNovoMetadado()
                .ComDescricao("Teste")
                .ComTipoMetaDado(ETipoMetadado.Texto)
                .ComMetadadoID(1)
                .Criar();
            var documentoNovo = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .AdicionarMetadadao(metadado)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento);

            var documento = _service.Editar(documentoNovo, _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Editar_Documento_Sem_Informar_Metadados_Retornar_Quebra_De_Regra()
        {
            var documentoNovo = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDescricao("Teste")
                .ComDocumentoID(1)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento);

            var documento = _service.Editar(documentoNovo, _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Editar_Documento_Com_Metadados_Sem_Descricao_Retornar_Quebra_De_Regra()
        {
            var metadado = MetadadoBuilder
                .CriarUmNovoMetadado()
                .Criar();
            var documentoNovo = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDescricao("Teste")
                .AdicionarMetadadao(metadado)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento);

            var documento = _service.Editar(documentoNovo, _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Editar_Documento_Com_Metadados_Sem_Tipo_Metadado_Retornar_Quebra_De_Regra()
        {
            var metadado = MetadadoBuilder
                .CriarUmNovoMetadado()
                .ComDescricao("Teste")
                .Criar();
            var documentoNovo = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDescricao("Teste")
                .AdicionarMetadadao(metadado)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento);

            var documento = _service.Editar(documentoNovo, _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Editar_Documento_Que_Nao_Eh_Automatico_E_Não_Informar_Um_Metadado_Retornar_Quebra_De_Regra()
        {
            var metadado = MetadadoBuilder
                .CriarUmNovoMetadado()
                .ComDescricao("Teste 222")
                .ComTipoMetaDado(ETipoMetadado.Texto)
                .Criar();
            var documentoNovo = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDescricao("Teste")
                .AdicionarMetadadao(metadado)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento);

            var documento = _service.Editar(documentoNovo, _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Editar_Documento_Com_Os_Campos_Obrigatorios_Preenchidos_Retornar_Sucesso()
        {
            var metadado = MetadadoBuilder
                .CriarUmNovoMetadado()
                .ComDescricao("Teste 222")
                .ComTipoMetaDado(ETipoMetadado.Texto)
                .EhObrigatorio()
                .Criar();
            var documentoNovo = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDescricao("Teste")
                .AdicionarMetadadao(metadado)
                .Criar();
            _metadadoRepository.Setup(x => x.Remover(It.IsAny<Metadado>())).Returns(true);
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento);
            _repository.Setup(d => d.Atualizar(It.IsAny<Documento>())).Returns(true);

            var documento = _service.Editar(documentoNovo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Editar_Documento_Automático_Com_Os_Campos_Obrigatorios_Preenchidos_Sem_Metadados_Retornar_Sucesso()
        {
            var documentoNovo = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDescricao("Teste")
                .Automatico()
                .Criar();
            _metadadoRepository.Setup(x => x.Remover(It.IsAny<Metadado>())).Returns(true);
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento);
            _repository.Setup(d => d.Atualizar(It.IsAny<Documento>())).Returns(true);

            var documento = _service.Editar(documentoNovo, _usuarioLogado);

            Assert.That(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        private Documento ObterDocumento()
        {
            var metadado = MetadadoBuilder
                .CriarUmNovoMetadado()
                .ComDescricao("Teste")
                .ComTipoMetaDado(ETipoMetadado.Texto)
                .ComMetadadoID(1)
                .Criar();

            return DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDescricao("Teste")
                .AdicionarMetadadao(metadado)
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoDocumento.PENDENTE)
                .Criar();
        }
    }
}