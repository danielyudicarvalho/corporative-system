using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Documento;
using Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
using Domain.Logic.Services.Cadastro.Arquivo.Documento;
using Moq;
using NUnit.Framework;
using Test.Logic.Builders.Cadastro.Arquivo.Documento;

namespace Test.Logic.Modules.Service.Cadastro.Arquivo.Documento
{
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;

    [TestFixture]
    public class InserirDocumentoServiceTest
    {
        private readonly UsuarioLogado usuarioLogado = new UsuarioLogado { CPF = "74243246599", UsuarioID = 99, Nome = "Teste" };
        private readonly Mock<IDocumentoRepository> documentoRepository = new Mock<IDocumentoRepository>();
        private readonly Mock<IMetadadoRepository> metadadoRepository = new Mock<IMetadadoRepository>();
        private readonly IDocumentoService documentoService;

        public InserirDocumentoServiceTest()
        {
            var repositorioServico = new Mock<IServicoRepository>();

            documentoService = new DocumentoService(documentoRepository.Object, repositorioServico.Object,metadadoRepository.Object);
        }
        [Test]
        public void Novo_Documento_Sem_Informar_A_Desecricao_Retornar_Quebra_De_Regra()
        {
            var documentoNovo = DocumentoBuilder.CriarUmNovoDocumento().Criar();

            var documento = documentoService.Inserir(documentoNovo, usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Novo_Documento_Sem_Informar_Metadados_Retornar_Quebra_De_Regra()
        {
            var documentoNovo = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDescricao("Teste")
                .Criar();

            var documento = documentoService.Inserir(documentoNovo, usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Novo_Documento_Com_Metadados_Sem_Descricao_Retornar_Quebra_De_Regra()
        {

            var metadado = MetadadoBuilder
                .CriarUmNovoMetadado()
                .Criar();

            var documentoNovo = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDescricao("Teste")
                .AdicionarMetadadao(metadado)
                .Criar();

            var documento = documentoService.Inserir(documentoNovo, usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Novo_Documento_Com_Metadados_Sem_Tipo_Metadado_Retornar_Quebra_De_Regra()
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

            var documento = documentoService.Inserir(documentoNovo, usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Novo_Documento_Com_Metadados_Duplicados_Retornar_Quebra_De_Regra()
        {

            var metadado = MetadadoBuilder
                .CriarUmNovoMetadado()
                .ComDescricao("Teste")
                .ComTipoMetaDado(ETipoMetadado.Texto)
                .Criar();

            var documentoNovo = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDescricao("Teste")
                .AdicionarMetadadao(metadado)
                .AdicionarMetadadao(metadado)
                .Criar();

            var documento = documentoService.Inserir(documentoNovo, usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Novo_Documento_Que_Nao_Eh_Automatico_E_Nao_Informar_Ao_Menos_Um_Metadado_Obrigatorio_Retornar_Quebra_De_Regra()
        {

            var metadado = MetadadoBuilder
                .CriarUmNovoMetadado()
                .ComDescricao("Teste")
                .ComTipoMetaDado(ETipoMetadado.Texto)
                .Criar();

            var documentoNovo = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDescricao("Teste")
                .AdicionarMetadadao(metadado)
                .Criar();

            documentoRepository.Setup(d => d.Inserir(It.IsAny<global::Domain.Logic.Entities.Cadastro.Arquivo.Documento>())).Returns(true);

            var documento = documentoService.Inserir(documentoNovo, usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }


        [Test]
        public void Novo_Documento_Com_Os_Campos_Obrigatorios_Preenchidos_Retornar_Sucesso()
        {

            var metadado = MetadadoBuilder
                .CriarUmNovoMetadado()
                .ComDescricao("Teste")
                .ComTipoMetaDado(ETipoMetadado.Texto)
                .EhObrigatorio()
                .Criar();

            var documentoNovo = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDescricao("Teste")
                .AdicionarMetadadao(metadado)
                .Criar();

            documentoRepository.Setup(d => d.Inserir(It.IsAny<global::Domain.Logic.Entities.Cadastro.Arquivo.Documento>())).Returns(true);

            var documento = documentoService.Inserir(documentoNovo, usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
        }


        [Test]
        public void Novo_Documento_Automático_Com_Metadado_Preenchido_Retornar_Quebra_Regra()
        {

            var metadado = MetadadoBuilder
                .CriarUmNovoMetadado()
                .ComDescricao("Teste")
                .ComTipoMetaDado(ETipoMetadado.Texto)
                .Criar();

            var documentoNovo = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDescricao("Teste")
                .Automatico()
                .AdicionarMetadadao(metadado)
                .Criar();

            var documento = documentoService.Inserir(documentoNovo, usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Novo_Documento_Automático_Sem_Metadado_Preenchido_Os_Campos_Obrigatorios_Preenchidos_Retornar_Sucesso()
        {
            var documentoNovo = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDescricao("Teste")
                .Automatico()
                .Criar();

            documentoRepository.Setup(d => d.Inserir(It.IsAny<global::Domain.Logic.Entities.Cadastro.Arquivo.Documento>())).Returns(true);

            var documento = documentoService.Inserir(documentoNovo, usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

    }
}
