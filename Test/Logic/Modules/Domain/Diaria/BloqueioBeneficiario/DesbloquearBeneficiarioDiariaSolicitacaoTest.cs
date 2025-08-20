namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
{
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class DiariaSolicitacaoTest
    {
        [Test]
        public void Dado_Desbloquear_Beneficiário_Solicitação_De_Diária_Em_Que_A_Solicitação_De_Diária_Não_Possua_Bloqueio_Ativo_De_Devolução_De_Valores_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaDesbloquearBeneficiario();
            solicitacao.Bloqueios.Clear();

            solicitacao.DesbloquearBeneficiarioPorDevolucaoValor(_usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Desbloquear_Beneficiário_Solicitação_De_Diária_Realizada_A_Solicitação_De_Diária_Deve_Possuir_Bloqueio_Cancelado_Por_Não_Realizar_Devolução_De_Valores()
        {
            var solicitacao = DiariaSolicitacaoValidaParaDesbloquearBeneficiario();

            solicitacao.DesbloquearBeneficiarioPorDevolucaoValor(_usuarioLogado.UsuarioID);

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