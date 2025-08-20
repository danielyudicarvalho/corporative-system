namespace Test.Logic.Modules.Service.Reuniao.Pauta
{
    using Builders.Reuniao.Convocacao;
    using Builders.Reuniao.Votacao;
    using global::Domain.Logic.ConstantTypes;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    public partial class ReuniaoPautaServiceTest
    {
        [Test]
        public void Ao_Cancelar_Pauta_E_Nao_Localizar_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var pauta = _service.Cancelar(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Pauta_E_A_Mesma_Nao_Estiver_Com_Situacao_Ativa_Retornar_Quebra_De_Regra()
        {
            var pautaBD = PautaValidaCancelamento();
            pautaBD.SituacaoValorID = ESituacaoReuniaoPauta.CANCELADA;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);

            var pauta = _service.Cancelar(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Pauta_E_A_Mesma_Possua_Reunião_Valida_Diferente_De_Cancelada_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.INICIADA)
                .ComReuniaoID(10)
                .Criar();
            var pautaBD = PautaValidaCancelamento();
            pautaBD.Reunioes.Add(reuniao);
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);

            var pauta = _service.Cancelar(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Pauta_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaCancelamento());

            var pauta = _service.Cancelar(1, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Pauta_A_Mesma_Deve_Possuir_A_Situacao_Cancelada()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaCancelamento());

            var pauta = _service.Cancelar(1, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoPauta.CANCELADA, pauta.SituacaoValorID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, pauta.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, pauta.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Cancelar_Pauta_Em_Que_A_Mesma_Possua_Convocação_Ativa_A_Convocação_Deve_Ser_Cancelada()
        {
            var pauta = PautaValidaCancelamento();
            var convocacao = ReuniaoConvocacaoBuilder
                .CriarUmaNovaConvocacao()
                .ComSituacao(ESituacaoReuniaoConvocacao.ATIVA)
                .Criar();
            pauta.Convocacoes.Add(convocacao);
            pauta.ConvocacaoValida = convocacao;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pauta);

            pauta = _service.Cancelar(pauta.ReuniaoPautaID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.False(pauta.Convocacoes.Any(c => c.SituacaoValorID == ESituacaoReuniaoConvocacao.ATIVA));
        }
    }
}