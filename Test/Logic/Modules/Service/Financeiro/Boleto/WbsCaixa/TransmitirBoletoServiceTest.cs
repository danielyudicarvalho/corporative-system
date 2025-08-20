namespace Test.Logic.Modules.Service.Financeiro.Boleto.WbsCaixa
{
    using Builders.Financeiro.Boleto;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Financeiro.Poco;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Services.Financeiro.Boleto;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public partial class TransmitirBoletoServiceTest
    {
        private readonly ITransmitirBoletoService _service;
        private readonly Mock<IBoletoRepository> _repositorioBoleto;
        private readonly UsuarioLogado _usuarioLogado;

        public TransmitirBoletoServiceTest()
        {
            _usuarioLogado = new UsuarioLogado { UsuarioID = 1, Nome = "Usuario Logado", GrupoAcessoID = (int)EGrupoAcesso.CREA };
            _repositorioBoleto = new Mock<IBoletoRepository>();
            ConfigurarMock();

            _service = new TransmitirBoletoService(_repositorioBoleto.Object);
        }

        [Test]
        public void Dado_Um_Retorno_Nulo_Não_Deve_Permitir_Alterar_Os_Campos_De_Transmissão_Da_Caixa()
        {
            
            _repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>()));

           var  boleto = _service.Transmitir(new BoletoRetornoCaixa(), _usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Retorno_Válido_Em_Que_O_Boleto_Não_Seja_Localizado_Não_Deve_Permitir_Alterar_Os_Campos_De_Transmissão_Da_Caixa()
        {
            var retorno = BoletoRetornoCaixaBuilder
                .CriarUmNovoBoletoRetornoCaixa()
                .ComBoletoID(1)
                .ComCodigoTransmissaoBoletoCaixa(ECodigoTransmissaoBoletoCaixa.Registro_Efetuado)
                .ComOperacaoTransmissaoBoletoCaixa(EOperacao.INCLUIR)
                .Criar();
            _repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var boleto = _service.Transmitir(retorno, _usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        private void ConfigurarMock()
        {
            _repositorioBoleto.Setup(_ => _.Atualizar(It.IsAny<global::Domain.Logic.Entities.Financeiro.Boleto.Boleto>())).Returns(true);
        }
    }
}