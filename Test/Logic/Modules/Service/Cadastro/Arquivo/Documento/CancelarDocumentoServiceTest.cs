namespace Test.Logic.Modules.Service.Cadastro.Arquivo.Documento
{
    using NUnit.Framework;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using global::Domain.Logic.Services.Cadastro.Arquivo.Documento;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Documento;
    using Moq;
    using Builders.Cadastro.Arquivo.Documento;
    using static System.DateTime;

    [TestFixture]
    public class CancelarDocumentoServiceTest
    {
        private readonly IDocumentoService _service;
        private readonly Mock<IDocumentoRepository> _repositorioDocumento;
        private readonly UsuarioLogado _usuarioLogado;

        public CancelarDocumentoServiceTest()
        {
            _usuarioLogado = new UsuarioLogado { UsuarioID = 1, CPF = "12890151719", Nome = "Usuário Logado", GrupoAcessoID = (int)EGrupoAcesso.CREA };
            _repositorioDocumento = new Mock<IDocumentoRepository>();
            var repositorioServico = new Mock<IServicoRepository>();
            var metadadoRepository = new Mock<IMetadadoRepository>();

            _service = new DocumentoService(_repositorioDocumento.Object, repositorioServico.Object, metadadoRepository.Object);
        }

        [Test]
        public void Dado_Um_Documento_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_O_Cancelamento()
        {
            var documentoID = 1;
            ConfigurarMock(null);

            var retorno = _service.Cancelar(documentoID, _usuarioLogado);

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Documento_Com_A_Situação_Diferente_De_Ativo_Não_Deve_Permitir_O_Cancelamento()
        {
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoDocumento.PENDENTE)
                .Criar();
            ConfigurarMock(documento);

            var retorno = _service.Cancelar(documento.DocumentoID, _usuarioLogado);

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Documento_Com_A_Situação_Igual_A_Ativo_Deve_Permitir_O_Cancelamento()
        {
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .Criar();
            ConfigurarMock(documento);

            var retorno = _service.Cancelar(documento.DocumentoID, _usuarioLogado);

            Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Documento_Válido_Para_Cancelamento_Ao_Final_Da_Operação_O_Documento_Deve_Estar_Com_A_Situação_Cancelado()
        {
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .Criar();
            ConfigurarMock(documento);

            var retorno = _service.Cancelar(documento.DocumentoID, _usuarioLogado);

            Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
            Assert.AreEqual(retorno.SituacaoValorID, ESituacaoDocumento.CANCELADO);
        }

        [Test]
        public void Dado_Um_Documento_Válido_Para_Cancelamento_Ao_Final_Da_Operação_O_Documento_Deve_Estar_Com_O_Campo_UsuarioAtualizacaoID_Preenchido()
        {
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .Criar();
            ConfigurarMock(documento);

            var retorno = _service.Cancelar(documento.DocumentoID, _usuarioLogado);

            Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
            Assert.True(retorno.UsuarioAtualizacaoID.HasValue);
        }

        [Test]
        public void Dado_Um_Documento_Válido_Para_Cancelamento_Ao_Final_Da_Operação_O_Documento_Deve_Estar_Com_O_Campo_UsuarioAtualizacaoID_Igual_Ao_Usuário_Logado()
        {
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .Criar();
            ConfigurarMock(documento);

            var retorno = _service.Cancelar(documento.DocumentoID, _usuarioLogado);

            Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
            Assert.AreEqual(retorno.UsuarioAtualizacaoID, _usuarioLogado.UsuarioID);
        }

        [Test]
        public void Dado_Um_Documento_Válido_Para_Cancelamento_Ao_Final_Da_Operação_O_Documento_Deve_Estar_Com_O_Campo_DataAtualizacao_Preenchido()
        {
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .Criar();
            ConfigurarMock(documento);

            var retorno = _service.Cancelar(documento.DocumentoID, _usuarioLogado);

            Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
            Assert.True(retorno.DataAtualizacao.HasValue);
        }

        [Test]
        public void Dado_Um_Documento_Válido_Para_Cancelamento_Ao_Final_Da_Operação_O_Documento_Deve_Estar_Com_O_Campo_DataAtualizacao_Igual_Ao_Dia_De_Hoje()
        {
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .Criar();
            ConfigurarMock(documento);

            var retorno = _service.Cancelar(documento.DocumentoID, _usuarioLogado);

            Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
            Assert.True(retorno.DataAtualizacao.HasValue);
            Assert.AreEqual(retorno.DataAtualizacao.Value.Date, Today);
        }

        private void ConfigurarMock(Documento documento)
        {
            _repositorioDocumento.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(documento);
            _repositorioDocumento.Setup(_ => _.Atualizar(It.IsAny<Documento>())).Returns(true);
        }
    }
}