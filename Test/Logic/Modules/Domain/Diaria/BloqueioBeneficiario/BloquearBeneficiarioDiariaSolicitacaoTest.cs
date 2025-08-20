namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
{
    using Builders.Diaria.DevolucaoValor;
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
        public void Dado_Bloquear_Beneficiário_Solicitação_De_Diária_Em_Que_A_Solicitação_De_Diária_Não_Possua_Devolução_De_Valor_Valida_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaBloqueioDeBeneficiario();
            solicitacao.DevolucaoValorValida = null;

            solicitacao.BloquearBeneficiarioPorDevolucaoValor(_usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Bloquear_Beneficiário_Solicitação_De_Diária_Em_Que_A_Devolução_De_Valor_Valida_Da_Solicitação_De_Diária_Não_Esteja_Pendente_Ou_Rejeitada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaBloqueioDeBeneficiario();
            solicitacao.DevolucaoValorValida.SituacaoValorID = ESituacaoDiariaDevolucaoValor.AGUARDANDO_ANÁLISE_DA_DEVOLUÇÃO_DE_VALORES;

            solicitacao.BloquearBeneficiarioPorDevolucaoValor(_usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Bloquear_Beneficiário_Solicitação_De_Diária_Em_Que_A_Solicitação_De_Diária_Já_Possua_Bloqueio_Ativo_Por_Não_Realizar_Devolução_De_Valores_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaBloqueioDeBeneficiario();
            var bloqueio = DiariaSolicitacaoBloqueioBuilder
                .CriarUmaNovaDiariaSolicitacaoBloqueio()
                .ComMotivoBloqueio(EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_devolução_de_valores)
                .ComSituacao(ESituacaoDiariaSolicitacaoBloqueio.ATIVO)
                .Criar();
            solicitacao.Bloqueios.Add(bloqueio);

            solicitacao.BloquearBeneficiarioPorDevolucaoValor(_usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Bloquear_Beneficiário_Solicitação_De_Diária_Realizada_A_Solicitação_De_Diária_Deve_Possuir_Bloqueio_Ativo_Por_Não_Realizar_Devolução_De_Valores()
        {
            var solicitacao = DiariaSolicitacaoValidaParaBloqueioDeBeneficiario();

            solicitacao.BloquearBeneficiarioPorDevolucaoValor(_usuarioLogado.UsuarioID);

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