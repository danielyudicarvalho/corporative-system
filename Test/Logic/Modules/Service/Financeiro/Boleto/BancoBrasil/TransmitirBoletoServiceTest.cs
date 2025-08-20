namespace Test.Logic.Modules.Service.Financeiro.Boleto.BancoBrasil
{
    using Builders.Financeiro.Boleto;
    using Builders.Financeiro.Boleto.BancoBrasil;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Services.Financeiro.Boleto;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using System.Net;
    using static System.DateTime;

    [TestFixture]
    public class TransmitirBoletoServiceTest
    {
        private readonly ITransmitirBoletoService service;
        private readonly Mock<IBoletoRepository> repositorioBoleto;
        private readonly UsuarioLogado usuarioLogado;

        public TransmitirBoletoServiceTest()
        {
            usuarioLogado = new UsuarioLogado { UsuarioID = 1, Nome = "Usuario Logado", GrupoAcessoID = (int)EGrupoAcesso.CREA };
            repositorioBoleto = new Mock<IBoletoRepository>();
            ConfigurarMock();

            service = new TransmitirBoletoService(repositorioBoleto.Object);
        }

        [Test]
        public void Ao_Nao_Informar_Um_Retorno_De_Registro_Do_BB_Retornar_Quebra_De_Regra()
        {

            repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var boleto = service.Transmitir(RetornoRegistroBoletoBBBuilder.CriarUmNovoRetornoRegistroBoletoBBBuilder().Criar(), usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Um_Retorno_De_Registro_Do_BB_Cujo_Boleto_Nao_For_Encontrado_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            var retorno = RetornoRegistroBoletoBBBuilder
                .CriarUmNovoRetornoRegistroBoletoBBBuilder()
                .ComBoletoID(1)
                .ComStatusCode(HttpStatusCode.BadRequest)
                .ComMensagem("20", "teste")
                .Criar();
            repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var boleto = service.Transmitir(retorno, usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Um_Retorno_De_Registro_Do_BB_Cuja_API_Retornou_Erro_Nao_A_DataTransmissaoCaixa_Deve_Ser_Nula()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = RetornoRegistroBoletoBBBuilder
                .CriarUmNovoRetornoRegistroBoletoBBBuilder()
                .ComBoletoID(1)
                .ComStatusCode(HttpStatusCode.BadRequest)
                .ComMensagem("20", "teste")
                .Criar();
            repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = service.Transmitir(retorno, usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreEqual(null, boleto.DataTransmissaoCaixa);
        }

        [Test]
        public void Ao_Informar_Um_Retorno_De_Registro_Do_BB_Cuja_API_Retornou_Erro_O_Boleto_Deve_Possuir_Log_De_Tranmissão()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = RetornoRegistroBoletoBBBuilder
                .CriarUmNovoRetornoRegistroBoletoBBBuilder()
                .ComBoletoID(1)
                .ComStatusCode(HttpStatusCode.BadRequest)
                .ComMensagem("20", "teste")
                .Criar();
            repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = service.Transmitir(retorno, usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.True(boleto.LogsTransmissao.Any());
        }

        [Test]
        public void Ao_Informar_Um_Retorno_De_Registro_Do_BB_Cuja_API_Retornou_Erro_O_Campo_Mensagem_Do_Último_Log_Do_Boleto_Deve_Estar_Preenchido()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = RetornoRegistroBoletoBBBuilder
                .CriarUmNovoRetornoRegistroBoletoBBBuilder()
                .ComBoletoID(1)
                .ComStatusCode(HttpStatusCode.BadRequest)
                .ComMensagem("20", "teste")
                .Criar();
            repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = service.Transmitir(retorno, usuarioLogado);
            var ultimoLog = boleto.LogsTransmissao.Last();

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(ultimoLog.MensagemRetorno));
        }

        [Test]
        public void Ao_Informar_Um_Retorno_De_Registro_Do_BB_Cuja_API_Retornou_Erro_O_Campo_Mensagem_Do_Último_Log_Do_Boleto_Deve_Corresponder_A_Mensagem_Informada()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = RetornoRegistroBoletoBBBuilder
                .CriarUmNovoRetornoRegistroBoletoBBBuilder()
                .ComBoletoID(1)
                .ComStatusCode(HttpStatusCode.BadRequest)
                .ComMensagem("20", "teste")
                .Criar();
            repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = service.Transmitir(retorno, usuarioLogado);
            var ultimoLog = boleto.LogsTransmissao.Last();

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoLog.MensagemRetorno, $"{retorno.errors.First().code} - {retorno.errors.First().message}");
        }

        [Test]
        public void Ao_Informar_Um_Retorno_De_Registro_Do_BB_Cuja_API_Retornou_Erro_O_Campo_CodigoErroTransmissaoBoletoCaixa_Do_Último_Log_Do_Boleto_Deve_Ser_Diferente_De_Registro_Efetuado()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = RetornoRegistroBoletoBBBuilder
                .CriarUmNovoRetornoRegistroBoletoBBBuilder()
                .ComBoletoID(1)
                .ComStatusCode(HttpStatusCode.BadRequest)
                .ComMensagem("20", "teste")
                .Criar();
            repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = service.Transmitir(retorno, usuarioLogado);
            var ultimoLog = boleto.LogsTransmissao.Last();

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreNotEqual(ultimoLog.CodigoErroTransmissaoBoletoCaixa, (int)HttpStatusCode.OK);
        }

        [Test]
        public void Ao_Informar_Um_Retorno_De_Registro_Do_BB_Cuja_API_Retornou_Erro_O_Campo_CodigoErroTransmissaoBoletoCaixaDo_Último_Log_Do_Boleto_Deve_Corresponder_Ao_CodigoTransmissaoBoletoCaixa_Informado()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = RetornoRegistroBoletoBBBuilder
                .CriarUmNovoRetornoRegistroBoletoBBBuilder()
                .ComBoletoID(1)
                .ComStatusCode(HttpStatusCode.BadRequest)
                .ComMensagem("20", "teste")
                .Criar();
            repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = service.Transmitir(retorno, usuarioLogado);
            var ultimoLog = boleto.LogsTransmissao.Last();

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoLog.CodigoErroTransmissaoBoletoCaixa, (int)retorno.statusCode);
        }

        [Test]
        public void Dado_Um_Retorno_De_Inclusão_Inválido_O_Campo_OperacaoTransmissaoBoletoCaixa_Último_Log_Do_Boleto_Deve_Ser_Diferente_De_Zero()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = RetornoRegistroBoletoBBBuilder
                .CriarUmNovoRetornoRegistroBoletoBBBuilder()
                .ComBoletoID(1)
                .ComStatusCode(HttpStatusCode.BadRequest)
                .ComMensagem("20", "teste")
                .Criar();
            repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = service.Transmitir(retorno, usuarioLogado);
            var ultimoLog = boleto.LogsTransmissao.Last();

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreNotEqual(ultimoLog.OperacaoBoletoCaixaValorID, 0);
        }

        [Test]
        public void Ao_Informar_Um_Retorno_De_Registro_Do_BB_Cuja_API_Retornou_Erro_O_Campo_OperacaoBoletoCaixaValorID_Último_Log_Do_Boleto_Deve_Corresponder_A_OperacaoTransmissaoBoletoCaixa_Informada()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = RetornoRegistroBoletoBBBuilder
                .CriarUmNovoRetornoRegistroBoletoBBBuilder()
                .ComBoletoID(1)
                .ComStatusCode(HttpStatusCode.BadRequest)
                .ComMensagem("20", "teste")
                .Criar();
            repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = service.Transmitir(retorno, usuarioLogado);
            var ultimoLog = boleto.LogsTransmissao.Last();

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoLog.OperacaoBoletoCaixaValorID, EOperacao.INCLUIR);
        }

        [Test]
        public void Ao_Informar_Um_Retorno_De_Registro_Do_BB_Cuja_API_Retornou_Erro_O_Boleto_Deve_Ficar_Disponível_Para_Transmissão()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = RetornoRegistroBoletoBBBuilder
                .CriarUmNovoRetornoRegistroBoletoBBBuilder()
                .ComBoletoID(1)
                .ComStatusCode(HttpStatusCode.BadRequest)
                .ComMensagem("20", "teste")
                .Criar();
            repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = service.Transmitir(retorno, usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.False(boleto.EmTransmissao);
        }

        [Test]
        public void Ao_Informar_Um_Retorno_De_Registro_Do_BB_Cuja_API_O_Boleto_Deve_Ficar_Disponível_Para_Transmissão()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = RetornoRegistroBoletoBBBuilder
                .CriarUmNovoRetornoRegistroBoletoBBBuilder()
                .ComBoletoID(1)
                .ComStatusCode(HttpStatusCode.OK)
                .ComCodigoBarraNumerico("121545")
                .Criar();
            repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = service.Transmitir(retorno, usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.False(boleto.EmTransmissao);
        }

        [Test]
        public void Ao_Informar_Um_Retorno_De_Registro_Do_BB_Cuja_API_O_Campo_DataTransmissaoCaixa_Deve_Estar_Preenchido()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = RetornoRegistroBoletoBBBuilder
                .CriarUmNovoRetornoRegistroBoletoBBBuilder()
                .ComBoletoID(1)
                .ComStatusCode(HttpStatusCode.OK)
                .ComCodigoBarraNumerico("121545")
                .Criar();
            repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = service.Transmitir(retorno, usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.True(boleto.DataTransmissaoCaixa.HasValue);
        }

        [Test]
        public void Ao_Informar_Um_Retorno_De_Registro_Do_BB_Cuja_API_O_Campo_DataTransmissaoCaixa_Deve_Corresponder_Do_Dia_De_Hoje()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = RetornoRegistroBoletoBBBuilder
                .CriarUmNovoRetornoRegistroBoletoBBBuilder()
                .ComBoletoID(1)
                .ComStatusCode(HttpStatusCode.OK)
                .ComCodigoBarraNumerico("121545")
                .Criar();
            repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = service.Transmitir(retorno, usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.True(boleto.DataTransmissaoCaixa.HasValue);
            Assert.AreEqual(boleto.DataTransmissaoCaixa.Value.Date, Today);
        }

        [Test]
        public void Ao_Informar_Um_Retorno_De_Registro_Do_BB_Cuja_API_O_Campo_UsuarioTransmissaoCaixaID_Deve_Estar_Preenchido()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = RetornoRegistroBoletoBBBuilder
                .CriarUmNovoRetornoRegistroBoletoBBBuilder()
                .ComBoletoID(1)
                .ComStatusCode(HttpStatusCode.OK)
                .ComCodigoBarraNumerico("121545")
                .Criar();
            repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = service.Transmitir(retorno, usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.True(boleto.UsuarioTransmissaoCaixaID.HasValue);
        }

        [Test]
        public void Ao_Informar_Um_Retorno_De_Registro_Do_BB_Cuja_API_O_Campo_UsuarioTransmissaoCaixaID_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = RetornoRegistroBoletoBBBuilder
                .CriarUmNovoRetornoRegistroBoletoBBBuilder()
                .ComBoletoID(1)
                .ComStatusCode(HttpStatusCode.OK)
                .ComCodigoBarraNumerico("121545")
                .Criar();
            repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = service.Transmitir(retorno, usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.True(boleto.UsuarioTransmissaoCaixaID.HasValue);
            Assert.AreEqual(boleto.UsuarioTransmissaoCaixaID, usuarioLogado.UsuarioID);
        }

        [Test]
        public void Ao_Informar_Um_Retorno_De_Registro_Do_BB_Cuja_API_Não_Deve_Gerar_Log()
        {
            var dataAtual = Now;
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = RetornoRegistroBoletoBBBuilder
                .CriarUmNovoRetornoRegistroBoletoBBBuilder()
                .ComBoletoID(1)
                .ComStatusCode(HttpStatusCode.OK)
                .ComCodigoBarraNumerico("121545")
                .Criar();
            repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = service.Transmitir(retorno, usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.False(boleto.LogsTransmissao.Any(l => l.Data >= dataAtual));
        }

        private void ConfigurarMock()
        {
            repositorioBoleto.Setup(_ => _.Atualizar(It.IsAny<global::Domain.Logic.Entities.Financeiro.Boleto.Boleto>())).Returns(true);
        }
    }
}