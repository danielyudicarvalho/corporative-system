namespace Test.Logic.Modules.Domain.Diaria.DevolucaoValor
{
    using Builders.Diaria;
    using Builders.Diaria.DevolucaoValor;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Diaria.SolicitacaoDevolucao;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaDevolucaoSolicitacaoTest : BaseDomainTest
    {
        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Valor_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacaoDevolucao = SolicitacaoDevolucaoValida();
            solicitacaoDevolucao.Valor = 0;

            solicitacaoDevolucao.EstadoValido();

            Assert.False(solicitacaoDevolucao.EhValido, solicitacaoDevolucao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Motivo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacaoDevolucao = SolicitacaoDevolucaoValida();
            solicitacaoDevolucao.DiariaMotivoDevolucaoID = 0;

            solicitacaoDevolucao.EstadoValido();

            Assert.False(solicitacaoDevolucao.EhValido, solicitacaoDevolucao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Motivo_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacaoDevolucao = SolicitacaoDevolucaoValida();
            solicitacaoDevolucao.MotivoDevolucao.SituacaoValorID = ESituacaoDiariaMotivo.CANCELADO;

            solicitacaoDevolucao.EstadoValido();

            Assert.False(solicitacaoDevolucao.EhValido, solicitacaoDevolucao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Prazo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacaoDevolucao = SolicitacaoDevolucaoValida();
            solicitacaoDevolucao.PrazoDevolucao = MinValue;

            solicitacaoDevolucao.EstadoValido();

            Assert.False(solicitacaoDevolucao.EhValido, solicitacaoDevolucao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Prazo_Seja_Retroativo_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacaoDevolucao = SolicitacaoDevolucaoValida();
            solicitacaoDevolucao.PrazoDevolucao = Today.AddDays(-1);

            solicitacaoDevolucao.EstadoValido();

            Assert.False(solicitacaoDevolucao.EhValido, solicitacaoDevolucao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Justificativa_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacaoDevolucao = SolicitacaoDevolucaoValida();
            solicitacaoDevolucao.Justificativa = null;

            solicitacaoDevolucao.EstadoValido();

            Assert.False(solicitacaoDevolucao.EhValido, solicitacaoDevolucao.ObterMensagensPorExtenso());
        }

        private DiariaDevolucaoValor SolicitacaoDevolucaoValida()
        {
            var motivo = DiariaMotivoBuilder
                .CriarUmaNovaDiariaMotivo()
                .ComDiariaMotivoID(10)
                .ComSituacao(ESituacaoDiariaMotivo.ATIVO)
                .Criar();
            return DiariaDevolucaoValorBuilder
                .CriarUmaNovaDiariaDevolucaoSolicitacao()
                .ComValor(100)
                .ComMotivoDevolucao(motivo)
                .ComPrazoDevolucao(Today.AddDays(2))
                .ComJustificativa("Justificativa")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
        }
    }
}