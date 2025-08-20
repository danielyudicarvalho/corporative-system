namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Diaria.DevolucaoValor;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {
        [Test]
        public void Dado_Bloquear_Beneficiário_Solicitação_De_Diária_Em_Que_Nenhuma_Solicitação_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = _service.BloquearBeneficiarioPorDevolucaoValor(new List<Guid>(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Bloquear_Beneficiário_Solicitação_De_Diária_Em_Que_A_Solicitação_Tenha_Sido_Informada_Com_Id_Invalido_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = _service.BloquearBeneficiarioPorDevolucaoValor(new List<Guid> { Guid.Empty }, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Bloquear_Beneficiário_Solicitação_De_Diária_Em_Que_A_Solicitação_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));

            var solicitacao = _service.BloquearBeneficiarioPorDevolucaoValor(new List<Guid> { Guid.NewGuid() }, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Bloquear_Beneficiário_Solicitação_De_Diária_Realizada_A_Solicitação_De_Diária_Deve_Possuir_Bloqueio_Ativo_Por_Não_Realizar_Devolução_De_Valores()
        {
            var solicitacao = DiariaSolicitacaoValidaParaBloqueioDeBeneficiario();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            _service.BloquearBeneficiarioPorDevolucaoValor(new List<Guid> { Guid.NewGuid() }, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.BloqueiosAtivos.Any(b => b.MotivoBloqueioValorID == EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_devolução_de_valores));
        }

        private DiariaSolicitacao DiariaSolicitacaoValidaParaBloqueioDeBeneficiario()
        {
            var devolucaoValor = DiariaDevolucaoValorBuilder
                .CriarUmaNovaDiariaDevolucaoSolicitacao()
                .ComSituacao(ESituacaoDiariaDevolucaoValor.PENDENTE)
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_APROVAÇÃO)
                .ComDevolucaoValorValida(devolucaoValor)
                .AdicionarDevolucaoValor(devolucaoValor)
                .Criar();
        }
    }
}