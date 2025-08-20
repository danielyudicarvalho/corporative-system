namespace Test.Logic.Modules.Domain.Processo.AutoInfracao.Distribuir
{
    using NUnit.Framework;
    using System.Linq;
    using Test.Logic.Builders.Processo.AutoInfracao;

    [TestFixture]
    public partial class ProcessoAIDistribuicaoLoteTest
    {
        [Test]
        public void Ao_Adicionar_Um_Processo_AI_Que_Ja_Foi_Adiciondo_Retornar_Quebra_De_Regra()
        {
            var distribuicao = ObterDistribuicaoLoteValida();

            var processo = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(distribuicao.ProcessosAtivos.First().ProcessoAutoInfracaoID)
                .Criar();

            distribuicao.AdicionarProcesso(processo,1);
            Assert.False(distribuicao.EhValido, distribuicao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Um_Processo_AI_Que_Esta_Bloqueado_Para_Distribuicao_Retornar_Quebra_De_Regra()
        {
            var distribuicao = ObterDistribuicaoLoteValida();

            var processo = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(56565)
                .ComUsuarioBloqueioDistribuicaoID(5)
                .Criar();

            distribuicao.AdicionarProcesso(processo, 1);
            Assert.False(distribuicao.EhValido, distribuicao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Um_Processo_AI_Que_Satisfaca_Todas_Regras_Do_Negocio()
        {
            var distribuicao = ObterDistribuicaoLoteValida();

            var processo = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1516)
                .Criar();

            distribuicao.AdicionarProcesso(processo, 1);
            Assert.True(distribuicao.EhValido, distribuicao.ObterMensagensPorExtenso());
        }

    }
}
