namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {
        [Test]
        public void Dado_Desbloquear_Beneficiário_Solicitação_De_Diária_Em_Que_A_Solicitação_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));

            var solicitacao = _service.DesbloquearBeneficiarioPorDevolucaoValor(Guid.NewGuid(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Desbloquear_Beneficiário_Solicitação_De_Diária_Realizada_A_Solicitação_De_Diária_Deve_Possuir_Bloqueio_Cancelado_Por_Não_Realizar_Devolução_De_Valores()
        {
            var solicitacao = DiariaSolicitacaoValidaParaDesbloquearBeneficiario();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.DesbloquearBeneficiarioPorDevolucaoValor(solicitacao.Id, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Bloqueios.Any(b => b.SituacaoValorID == ESituacaoDiariaSolicitacaoBloqueio.CANCELADO && b.MotivoBloqueioValorID == EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_devolução_de_valores));
        }

        private DiariaSolicitacao DiariaSolicitacaoValidaParaDesbloquearBeneficiario()
        {
            var bloqueio = DiariaSolicitacaoBloqueioBuilder
                .CriarUmaNovaDiariaSolicitacaoBloqueio()
                .ComSituacao(ESituacaoDiariaSolicitacaoBloqueio.ATIVO)
                .ComMotivoBloqueio(EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_devolução_de_valores)
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .AdicionarBloqueio(bloqueio)
                .Criar();
        }
    }
}