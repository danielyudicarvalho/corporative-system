namespace Test.Logic.Modules.Service.Reuniao.Votacao
{
    using Builders.Reuniao.Votacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Reuniao.Votacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    public partial class ReuniaoServiceTest
    {
        [Test]
        public void Dado_Cancelar_Reuinão_Em_Que_A_Mesma_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));

            var reuniao = _service.Cancelar(Guid.NewGuid(), _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Reuinão_Em_Que_A_Mesma_Não_Esteja_Com_A_Situação_Iniciada_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaCancelmento();
            reuniao.SituacaoValorID = ESituacaoReuniao.CANCELADA;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.Cancelar(reuniao.Codigo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Reuinão_Em_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaCancelmento());

            var reuniao = _service.Cancelar(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Reuinão_Realizada_A_Situação_Da_Mesma_Deve_Ser_Cancelada()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaCancelmento());

            var reuniao = _service.Cancelar(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniao.CANCELADA, reuniao.SituacaoValorID);
            Assert.True(reuniao.Situacoes.Any(s => s.SituacaoValorID == ESituacaoReuniao.CANCELADA));
        }

        [Test]
        public void Dado_Cancelar_Reuinão_Realizada_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaCancelmento());

            var reuniao = _service.Cancelar(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.DataAtualizacao.HasValue);
            Assert.True(reuniao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, reuniao.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reuniao.UsuarioAtualizacaoID);
        }

        private Reuniao ReuniaoValidaParaCancelmento()
        {
            return ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.INICIADA)
                .Criar();
        }
    }
}