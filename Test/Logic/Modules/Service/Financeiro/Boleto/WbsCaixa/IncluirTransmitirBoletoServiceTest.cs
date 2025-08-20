using Commons.Util;

namespace Test.Logic.Modules.Service.Financeiro.Boleto.WbsCaixa
{
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Financeiro.Poco;
    using NUnit.Framework;
    using Builders.Financeiro.Boleto;
    using Moq;
    using System.Linq;
    using static System.DateTime;

    public partial class TransmitirBoletoServiceTest
    {
        [Test]
        public void Dado_Um_Retorno_De_Inclusão_Inválido_Não_Deve_Permitir_Alterar_Os_Campos_De_Transmissão_Da_Caixa()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = BoletoRetornoCaixaBuilder
                .CriarUmNovoBoletoRetornoCaixa()
                .ComCodigoTransmissaoBoletoCaixa(ECodigoTransmissaoBoletoCaixa.Registro_Não_Efetuado_Informações_Inválidas)
                .ComOperacaoTransmissaoBoletoCaixa(EOperacao.INCLUIR)
                .ComMensagem("Mensagem")
                .Criar();
            _repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = _service.Transmitir(retorno, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.False(boleto.DataTransmissaoCaixa.HasValue);
        }

        [Test]
        public void Dado_Um_Retorno_De_Inclusão_Inválido_O_Boleto_Deve_Possuir_Log_De_Tranmissão()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = BoletoRetornoCaixaBuilder
                .CriarUmNovoBoletoRetornoCaixa()
                .ComCodigoTransmissaoBoletoCaixa(ECodigoTransmissaoBoletoCaixa.Registro_Não_Efetuado_Informações_Inválidas)
                .ComOperacaoTransmissaoBoletoCaixa(EOperacao.INCLUIR)
                .ComMensagem("Mensagem")
                .Criar();
            _repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = _service.Transmitir(retorno, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.True(boleto.LogsTransmissao.Any());
        }

        [Test]
        public void Dado_Um_Retorno_De_Inclusão_Inválido_O_Campo_Mensagem_Do_Último_Log_Do_Boleto_Deve_Estar_Preenchido()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = BoletoRetornoCaixaBuilder
                .CriarUmNovoBoletoRetornoCaixa()
                .ComCodigoTransmissaoBoletoCaixa(ECodigoTransmissaoBoletoCaixa.Registro_Não_Efetuado_Informações_Inválidas)
                .ComOperacaoTransmissaoBoletoCaixa(EOperacao.INCLUIR)
                .ComMensagem("Mensagem")
                .Criar();
            _repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = _service.Transmitir(retorno, _usuarioLogado);
            var ultimoLog = boleto.LogsTransmissao.Last();

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(ultimoLog.MensagemRetorno));
        }

        [Test]
        public void Dado_Um_Retorno_De_Inclusão_Inválido_O_Campo_Mensagem_Do_Último_Log_Do_Boleto_Deve_Corresponder_A_Mensagem_Informada()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = BoletoRetornoCaixaBuilder
                .CriarUmNovoBoletoRetornoCaixa()
                .ComCodigoTransmissaoBoletoCaixa(ECodigoTransmissaoBoletoCaixa.Registro_Não_Efetuado_Informações_Inválidas)
                .ComOperacaoTransmissaoBoletoCaixa(EOperacao.INCLUIR)
                .ComMensagem("Mensagem")
                .Criar();
            _repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = _service.Transmitir(retorno, _usuarioLogado);
            var ultimoLog = boleto.LogsTransmissao.Last();

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoLog.MensagemRetorno, retorno.Mensagem);
        }

        [Test]
        public void Dado_Um_Retorno_De_Inclusão_Inválido_O_Campo_CodigoErroTransmissaoBoletoCaixa_Do_Último_Log_Do_Boleto_Deve_Ser_Diferente_De_Registro_Efetuado()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = BoletoRetornoCaixaBuilder
                .CriarUmNovoBoletoRetornoCaixa()
                .ComCodigoTransmissaoBoletoCaixa(ECodigoTransmissaoBoletoCaixa.Registro_Não_Efetuado_Informações_Inválidas)
                .ComOperacaoTransmissaoBoletoCaixa(EOperacao.INCLUIR)
                .ComMensagem("Mensagem")
                .Criar();
            _repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = _service.Transmitir(retorno, _usuarioLogado);
            var ultimoLog = boleto.LogsTransmissao.Last();

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreNotEqual(ultimoLog.CodigoErroTransmissaoBoletoCaixa, ECodigoTransmissaoBoletoCaixa.Registro_Efetuado);
        }

        [Test]
        public void Dado_Um_Retorno_De_Inclusão_Inválido_O_Campo_CodigoErroTransmissaoBoletoCaixaDo_Último_Log_Do_Boleto_Deve_Corresponder_Ao_CodigoTransmissaoBoletoCaixa_Informado()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = BoletoRetornoCaixaBuilder
                .CriarUmNovoBoletoRetornoCaixa()
                .ComCodigoTransmissaoBoletoCaixa(ECodigoTransmissaoBoletoCaixa.Registro_Não_Efetuado_Informações_Inválidas)
                .ComOperacaoTransmissaoBoletoCaixa(EOperacao.INCLUIR)
                .ComMensagem("Mensagem")
                .Criar();
            _repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = _service.Transmitir(retorno, _usuarioLogado);
            var ultimoLog = boleto.LogsTransmissao.Last();

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoLog.CodigoErroTransmissaoBoletoCaixa, retorno.CodigoTransmissaoBoletoCaixa.ToInt32());
        }

        [Test]
        public void Dado_Um_Retorno_De_Inclusão_Inválido_O_Campo_OperacaoTransmissaoBoletoCaixa_Último_Log_Do_Boleto_Deve_Ser_Diferente_De_Zero()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = BoletoRetornoCaixaBuilder
                .CriarUmNovoBoletoRetornoCaixa()
                .ComCodigoTransmissaoBoletoCaixa(ECodigoTransmissaoBoletoCaixa.Registro_Não_Efetuado_Informações_Inválidas)
                .ComOperacaoTransmissaoBoletoCaixa(EOperacao.INCLUIR)
                .ComMensagem("Mensagem")
                .Criar();
            _repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = _service.Transmitir(retorno, _usuarioLogado);
            var ultimoLog = boleto.LogsTransmissao.Last();

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreNotEqual(ultimoLog.OperacaoBoletoCaixaValorID, 0);
        }

        [Test]
        public void Dado_Um_Retorno_De_Inclusão_Inválido_O_Campo_OperacaoBoletoCaixaValorID_Último_Log_Do_Boleto_Deve_Corresponder_A_OperacaoTransmissaoBoletoCaixa_Informada()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = BoletoRetornoCaixaBuilder
                .CriarUmNovoBoletoRetornoCaixa()
                .ComCodigoTransmissaoBoletoCaixa(ECodigoTransmissaoBoletoCaixa.Registro_Não_Efetuado_Informações_Inválidas)
                .ComOperacaoTransmissaoBoletoCaixa(EOperacao.INCLUIR)
                .ComMensagem("Mensagem")
                .Criar();
            _repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = _service.Transmitir(retorno, _usuarioLogado);
            var ultimoLog = boleto.LogsTransmissao.Last();

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoLog.OperacaoBoletoCaixaValorID, retorno.OperacaoTransmissaoBoletoCaixa);
        }

        [Test]
        public void Dado_Um_Retorno_De_Inclusão_Inválido_O_Boleto_Deve_Ficar_Disponível_Para_Transmissão()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = BoletoRetornoCaixaBuilder
                .CriarUmNovoBoletoRetornoCaixa()
                .ComBoletoID(1)
                .ComCodigoTransmissaoBoletoCaixa(ECodigoTransmissaoBoletoCaixa.Registro_Não_Efetuado_Informações_Inválidas)
                .ComOperacaoTransmissaoBoletoCaixa(EOperacao.INCLUIR)
                .ComMensagem("Mensagem")
                .Criar();
            _repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = _service.Transmitir(retorno, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.False(boleto.EmTransmissao);
        }

        [Test]
        public void Dado_Um_Retorno_De_Inclusão_Válido_O_Boleto_Deve_Ficar_Disponível_Para_Transmissão()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = BoletoRetornoCaixaBuilder
                .CriarUmNovoBoletoRetornoCaixa()
                .ComBoletoID(1)
                .ComCodigoTransmissaoBoletoCaixa(ECodigoTransmissaoBoletoCaixa.Registro_Efetuado)
                .ComOperacaoTransmissaoBoletoCaixa(EOperacao.INCLUIR)
                .ComMensagem("Mensagem")
                .Criar();
            _repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = _service.Transmitir(retorno, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.False(boleto.EmTransmissao);
        }

        [Test]
        public void Dado_Um_Retorno_De_Inclusão_Válido_O_Campo_DataTransmissaoCaixa_Deve_Estar_Preenchido()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = BoletoRetornoCaixaBuilder
                .CriarUmNovoBoletoRetornoCaixa()
                .ComBoletoID(1)
                .ComCodigoTransmissaoBoletoCaixa(ECodigoTransmissaoBoletoCaixa.Registro_Efetuado)
                .ComOperacaoTransmissaoBoletoCaixa(EOperacao.INCLUIR)
                .ComMensagem("Mensagem")
                .Criar();
            _repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = _service.Transmitir(retorno, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.True(boleto.DataTransmissaoCaixa.HasValue);
        }

        [Test]
        public void Dado_Um_Retorno_De_Inclusão_Válido_O_Campo_DataTransmissaoCaixa_Deve_Corresponder_Do_Dia_De_Hoje()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = BoletoRetornoCaixaBuilder
                .CriarUmNovoBoletoRetornoCaixa()
                .ComBoletoID(1)
                .ComCodigoTransmissaoBoletoCaixa(ECodigoTransmissaoBoletoCaixa.Registro_Efetuado)
                .ComOperacaoTransmissaoBoletoCaixa(EOperacao.INCLUIR)
                .ComMensagem("Mensagem")
                .Criar();
            _repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = _service.Transmitir(retorno, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.True(boleto.DataTransmissaoCaixa.HasValue);
            Assert.AreEqual(boleto.DataTransmissaoCaixa.Value.Date, Today);
        }

        [Test]
        public void Dado_Um_Retorno_De_Inclusão_Válido_O_Campo_UsuarioTransmissaoCaixaID_Deve_Estar_Preenchido()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = BoletoRetornoCaixaBuilder
                .CriarUmNovoBoletoRetornoCaixa()
                .ComBoletoID(1)
                .ComCodigoTransmissaoBoletoCaixa(ECodigoTransmissaoBoletoCaixa.Registro_Efetuado)
                .ComOperacaoTransmissaoBoletoCaixa(EOperacao.INCLUIR)
                .ComMensagem("Mensagem")
                .Criar();
            _repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = _service.Transmitir(retorno, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.True(boleto.UsuarioTransmissaoCaixaID.HasValue);
        }

        [Test]
        public void Dado_Um_Retorno_De_Inclusão_Válido_O_Campo_UsuarioTransmissaoCaixaID_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = BoletoRetornoCaixaBuilder
                .CriarUmNovoBoletoRetornoCaixa()
                .ComBoletoID(1)
                .ComCodigoTransmissaoBoletoCaixa(ECodigoTransmissaoBoletoCaixa.Registro_Efetuado)
                .ComOperacaoTransmissaoBoletoCaixa(EOperacao.INCLUIR)
                .ComMensagem("Mensagem")
                .Criar();
            _repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = _service.Transmitir(retorno, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.True(boleto.UsuarioTransmissaoCaixaID.HasValue);
            Assert.AreEqual(boleto.UsuarioTransmissaoCaixaID, _usuarioLogado.UsuarioID);
        }

        [Test]
        public void Dado_Um_Retorno_De_Inclusão_Válido_Não_Deve_Gerar_Log()
        {
            var dataAtual = Now;
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .EmTransmissao()
                .Criar();
            var retorno = BoletoRetornoCaixaBuilder
                .CriarUmNovoBoletoRetornoCaixa()
                .ComBoletoID(1)
                .ComCodigoTransmissaoBoletoCaixa(ECodigoTransmissaoBoletoCaixa.Registro_Efetuado)
                .ComOperacaoTransmissaoBoletoCaixa(EOperacao.INCLUIR)
                .ComMensagem("Mensagem")
                .Criar();
            _repositorioBoleto.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = _service.Transmitir(retorno, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.False(boleto.LogsTransmissao.Any(l => l.Data >= dataAtual));
        }
    }
}