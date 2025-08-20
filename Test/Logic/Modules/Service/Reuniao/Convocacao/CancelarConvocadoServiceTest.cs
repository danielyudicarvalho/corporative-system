namespace Test.Logic.Modules.Service.Reuniao.Convocacao
{
    using Builders.Reuniao.Convocacao;
    using Builders.Reuniao.Pauta;
    using Builders.Reuniao.Votacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Reuniao;
    using global::Domain.Logic.Entities.Reuniao.Convocacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ReuniaoConvocacaoServiceTest
    {
        private const int _reuniaoConvocacaoCancelamentoID = 10;
        private readonly Guid _codigoConvocadoCancelamento = Guid.NewGuid();

        [Test]
        public void Dado_Cancelar_Convocado_Em_Que_A_Convocação_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var convocacao = _service.CancelarConvocado(_reuniaoConvocacaoCancelamentoID, _codigoConvocadoCancelamento, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Convocado_Em_Que_A_Convocação_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaCancelarConvocado();
            convocacao.SituacaoValorID = ESituacaoReuniaoConvocacao.CANCELADA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);

            convocacao = _service.CancelarConvocado(_reuniaoConvocacaoCancelamentoID, _codigoConvocadoCancelamento, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Convocado_Em_Que_A_Pauta_Possua_Reunião_Valida_Diferente_De_Cancelada_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.INICIADA)
                .ComReuniaoID(10)
                .Criar();
            var convocacao = ConvocacaoValidaParaCancelarConvocado();
            convocacao.Pauta.ReuniaoValida = reuniao;
            convocacao.Pauta.ReuniaoValidaID = reuniao.ReuniaoID;
            convocacao.Pauta.Reunioes.Add(reuniao);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);

            convocacao = _service.CancelarConvocado(_reuniaoConvocacaoCancelamentoID, _codigoConvocadoCancelamento, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Convocado_Em_Que_O_Mesmo_Não_Exista_Na_Convocação_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaCancelarConvocado();
            convocacao.Convocados.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);

            convocacao = _service.CancelarConvocado(_reuniaoConvocacaoCancelamentoID, _codigoConvocadoCancelamento, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Convocado_Em_Que_O_Mesmo_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaCancelarConvocado();
            convocacao.Convocados.Last(c => c.Id == _codigoConvocadoCancelamento).SituacaoValorID = ESituacaoReuniaoConvocado.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);

            convocacao = _service.CancelarConvocado(_reuniaoConvocacaoCancelamentoID, _codigoConvocadoCancelamento, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Convocado_Em_Que_O_Mesmo_Já_Possua_Data_De_Envio_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaCancelarConvocado();
            convocacao.Convocados.Last(c => c.Id == _codigoConvocadoCancelamento).DataEnvio = Today.AddDays(-10);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);

            convocacao = _service.CancelarConvocado(_reuniaoConvocacaoCancelamentoID, _codigoConvocadoCancelamento, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Convocado_Em_Que_O_Mesmo_Já_Possua_Ausência_Justificada_Ou_Presença_Confirmada_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaCancelarConvocado();
            convocacao.Convocados.Last(c => c.Id == _codigoConvocadoCancelamento).TipoConfirmacaoValorID = ETipoConfirmacaoPresenca.Presença_Confirmada;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);

            convocacao = _service.CancelarConvocado(_reuniaoConvocacaoCancelamentoID, _codigoConvocadoCancelamento, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Convocado_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaCancelarConvocado());

            var convocacao = _service.CancelarConvocado(_reuniaoConvocacaoCancelamentoID, _codigoConvocadoCancelamento, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Convocado_Realizado_A_Situação_Do_Convocado_Deve_Ser_Cancelado()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaCancelarConvocado());

            var convocacao = _service.CancelarConvocado(_reuniaoConvocacaoCancelamentoID, _codigoConvocadoCancelamento, _usuarioLogado);

            var convocadoCancelado = convocacao.Convocados.Last(c => c.Id == _codigoConvocadoCancelamento);
            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoConvocado.CANCELADO, convocadoCancelado.SituacaoValorID);
        }

        [Test]
        public void Dado_Cancelar_Convocado_Realizado_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaCancelarConvocado());

            var convocacao = _service.CancelarConvocado(_reuniaoConvocacaoCancelamentoID, _codigoConvocadoCancelamento, _usuarioLogado);

            var convocadoCancelado = convocacao.Convocados.Last(c => c.Id == _codigoConvocadoCancelamento);
            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.True(convocadoCancelado.DataAtualizacao.HasValue);
            Assert.True(convocadoCancelado.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, convocadoCancelado.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, convocadoCancelado.UsuarioAtualizacaoID);
            Assert.AreEqual(EAcaoReuniaoConvocado.Cancelar,convocadoCancelado.Historicos.Last().AcaoValorID);
        }

        private ReuniaoConvocacao ConvocacaoValidaParaCancelarConvocado()
        {
            var convocado = ReuniaoConvocadoBuilder
                .CriarUmNovoConvocado()
                .ComReuniaoConvocadoID(10)
                .ComId(_codigoConvocadoCancelamento)
                .ComSituacao(ESituacaoReuniaoConvocado.ATIVO)
                .Criar();
            var pauta = ReuniaoPautaBuilder
                .CriarUmaNovaPauta()
                .ComSituacao(ESituacaoReuniaoPauta.ATIVA)
                .Criar();
            return ReuniaoConvocacaoBuilder
                .CriarUmaNovaConvocacao()
                .ComReuniaoConvocacaoID(10)
                .ComPauta(pauta)
                .ComSituacao(ESituacaoReuniaoConvocacao.ATIVA)
                .AdicionarConvocado(convocado)
                .Criar();
        }
    }
}