namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
{
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using NUnit.Framework;

    [TestFixture]
    public partial class DiariaSolicitacaoTest
    {
        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_DiariaAlcadaAprovacaoID_Não_Foi_Informada_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.DiariaAlcadaAprovacaoID = null;

            Assert.False(solicitacao.EstadoValido(), solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_AlcadaAprovacao_Não_Foi_Informada_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.AlcadaAprovacao = null;

            Assert.False(solicitacao.EstadoValido(), solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Alçada_De_Aprovação_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.AlcadaAprovacao.SituacaoValorID = ESituacaoDiariaAlcadaAprovacao.CANCELADA;

            solicitacao.EstadoValido();

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_TipoParticipacaoValorID_Da_AlcadaAprovacao_For_Diferente_Da_Solicitacao_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            solicitacao.AlcadaAprovacao.TipoParticipacaoValorID = ETipoParticipacao.Comissões;

            Assert.False(solicitacao.EstadoValido(), solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Da_Alçada_Que_Satisfaça_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var solicitacao = DiariaSolicitacaoValida();

            Assert.True(solicitacao.EstadoValido(), solicitacao.ObterMensagensPorExtenso());
        }
    }
}