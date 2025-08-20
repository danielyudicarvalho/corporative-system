namespace Test.Logic.Modules.Domain.Financeiro.Titulo
{
    using Builders.Financeiro;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Financeiro;
    using NUnit.Framework;
    using System.Globalization;
    using static System.DateTime;

    [TestFixture]
    public partial class TituloTest
    {
        [Test]
        public void Titulo_Validar_Campos_Obrigatorios()
        {
            var titulo = new Titulo(ETipoTitulo.À_Receber, ETipoCriterioCobranca.Anuidade_PJ, 1, 1, Now,1);
            titulo.EstadoValido();

            Assert.True(titulo.EhValido);
        }

        [Test]
        public void Titulo_Dado_Titulo_Com_Guias_Quando_O_Valor_Do_Titulo_For_Igual_A_Somatoria_Dos_Valores_Das_Guias_O_Titulo_Deve_Ser_Valido()
        {
            var titulo = TituloBuilder.CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComValor(150)
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(Today.Year).Criar()).ComExercicio(Today.Year).ComValor(50).ComSituacao(ESituacaoGuia.ATIVO).Criar())
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(Today.Year).Criar()).ComExercicio(Today.Year).ComValor(100).ComSituacao(ESituacaoGuia.ATIVO).Criar())
                .Criar();

            titulo.VerificaSeOValorDoTituloEIgualASomaDosValoresDasGuiasAtivas();

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Titulo_Dado_Titulo_Com_Guias_Quando_O_Valor_Do_Titulo_For_Diferente_Da_Somatoria_Dos_Valores_Das_Guias_O_Titulo_Deve_Ser_Invalido()
        {
            var titulo = TituloBuilder.CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComValor(100)
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(Today.Year).Criar()).ComExercicio(Today.Year).ComValor(50).ComSituacao(ESituacaoGuia.ATIVO).Criar())
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(Today.Year).Criar()).ComExercicio(Today.Year).ComValor(100).ComSituacao(ESituacaoGuia.ATIVO).Criar())
                .Criar();

            titulo.VerificaSeOValorDoTituloEIgualASomaDosValoresDasGuiasAtivas();

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }        
    }
}