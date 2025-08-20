namespace Test.Logic.Modules.Service.Diaria.AlcadaAprovacao
{
    using global::Domain.Logic.ConstantTypes;
    using Moq;
    using NUnit.Framework;

    public partial class DiariaAlcadaAprovacaoServiceTest
    {
        [Test]
        public void Dado_Ativar_Alçada_De_Aprovação_Em_Que_A_Alçada_De_Aprovação_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var alcadaAprovacao = _service.Ativar(1, _usuarioLogado);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Ativar_Alçada_De_Aprovação_Realizado_A_Situação_Deve_Ser_Ativa()
        {
            var alcadaAprovacao = AlcadaAprovacaoValidaParaEdicao();
            alcadaAprovacao.SituacaoValorID = ESituacaoDiariaAlcadaAprovacao.CANCELADA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(alcadaAprovacao);

            alcadaAprovacao = _service.Ativar(alcadaAprovacao.DiariaAlcadaAprovacaoID, _usuarioLogado);

            Assert.True(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaAlcadaAprovacao.ATIVA, alcadaAprovacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Cancelar_De_Aprovação_Em_Que_A_Alçada_De_Aprovação_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var alcadaAprovacao = _service.Cancelar(1, _usuarioLogado);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Alçada_De_Aprovação_Realizado_A_Situação_Deve_Ser_Cancelada()
        {
            var alcadaAprovacao = AlcadaAprovacaoValidaParaEdicao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(alcadaAprovacao);

            alcadaAprovacao = _service.Cancelar(alcadaAprovacao.DiariaAlcadaAprovacaoID, _usuarioLogado);

            Assert.True(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaAlcadaAprovacao.CANCELADA, alcadaAprovacao.SituacaoValorID);
        }
    }
}