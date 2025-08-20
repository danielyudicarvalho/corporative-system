namespace Test.Logic.Modules.Domain.Financeiro.Titulo
{
    using Builders.Financeiro;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using NUnit.Framework;
    using static System.DateTime;

    public partial class TituloTest
    {
        //[Test]
        //public void Ao_ObterSaldoDevedorAnuidadePorExercicio_E_O_Titulo_Não_E_De_Anuidade_O_Valor_Retornado_Deve_Ser_Zero()
        //{
        //    var valorTitulo = 500;
        //    var valorPago = 100;
        //    var exercicio = Today.Year;
        //    var titulo = TituloBuilder
        //        .CriarUmTitulo()
        //        .ComValor(valorTitulo)
        //        .ComPagamento(valorPago)
        //        .Criar();

        //    Assert.AreEqual(0, titulo.ObterSaldoDevedorPorExercicioParaCobrancaDeAnuidade(exercicio));
        //}

        //[Test]
        //public void Ao_ObterSaldoDevedorAnuidadePorExercicio_E_O_Titulo_Não_E_De_Renegociacao_O_E_Possui_Pagamento_O_Valor_Retornado_Deve_Ser_A_Diferenca_Do_Valor_Menos_Valor_Pago()
        //{
        //    var valorTitulo = 500;
        //    var valorPago = 100;
        //    var exercicio = Today.Year;
        //    var titulo = TituloBuilder
        //        .CriarUmTitulo()
        //        .ComValor(valorTitulo)
        //        .ComPagamento(valorPago)
        //        .ComAnuidadeProfissionalDoExercicioComUmaParcela(exercicio, valorTitulo)
        //        .Criar();

        //    Assert.AreEqual(valorTitulo - valorPago, titulo.ObterSaldoDevedorPorExercicioParaCobrancaDeAnuidade(exercicio));
        //}

        //[Test]
        //public void Ao_ObterSaldoDevedorAnuidadePorExercicio_E_O_Titulo_Não_E_De_Renegociacao_E_Não_Possui_Pagamento_O_Valor_Retornado_Deve_Ser_O_Valor_Do_Titulo()
        //{
        //    var valorTitulo = 500;
        //    var exercicio = Today.Year;
        //    var titulo = TituloBuilder
        //        .CriarUmTitulo()
        //        .ComValor(valorTitulo)
        //        .ComAnuidadeProfissionalDoExercicioComUmaParcela(exercicio, valorTitulo)
        //        .Criar();

        //    Assert.AreEqual(valorTitulo, titulo.ObterSaldoDevedorPorExercicioParaCobrancaDeAnuidade(exercicio));
        //}

        //[Test]
        //public void Ao_ObterSaldoDevedorAnuidadePorExercicio_E_O_Titulo_E_De_Renegociacao_Possui_Apenas_Um_Exercício_E_Possui_Pagamento_O_Valor_Retornado_Deve_Ser_A_Diferenca_Do_Valor_Menos_Valor_Pago()
        //{
        //    var valorTitulo = 500;
        //    var valorPago = 100;
        //    var exercicio = Today.Year;
        //    var titulo = TituloBuilder
        //        .CriarUmTitulo()
        //        .ComValor(valorTitulo)
        //        .ComDuasAnuidadesRenegociadasDeEmpresa(exercicio, valorTitulo)
        //        .ComTipoCriterioCobrancaID(ETipoCriterioCobranca.Renegociação_Anuidade_PJ)
        //        .ComPagamento(valorPago)
        //        .Criar();

        //    titulo.TitulosOrigem.Remove(titulo.TitulosOrigem.First(x => x.DataVencimento.Value.Year == exercicio - 1));

        //    Assert.AreEqual(valorTitulo - valorPago, titulo.ObterSaldoDevedorPorExercicioParaCobrancaDeAnuidade(exercicio));
        //}

        //[Test]
        //public void Ao_ObterSaldoDevedorAnuidadePorExercicio_E_O_Titulo_E_De_Renegociacao_Possui_Apenas_Um_Exercício_E_Não_Possui_Pagamento_O_Valor_Retornado_Deve_Ser_O_Valor_Do_Titulo()
        //{
        //    var valorTitulo = 500;
        //    var exercicio = Today.Year;
        //    var titulo = TituloBuilder
        //        .CriarUmTitulo()
        //        .ComValor(valorTitulo)
        //        .ComDuasAnuidadesRenegociadasDeEmpresa(exercicio, valorTitulo)
        //        .ComTipoCriterioCobrancaID(ETipoCriterioCobranca.Renegociação_Anuidade_PJ)
        //        .Criar();

        //    titulo.TitulosOrigem.Remove(titulo.TitulosOrigem.First(x => x.DataVencimento.Value.Year == exercicio - 1));

        //    Assert.AreEqual(valorTitulo, titulo.ObterSaldoDevedorPorExercicioParaCobrancaDeAnuidade(exercicio));
        //}

        //[Test]
        //public void Ao_ObterSaldoDevedorAnuidadePorExercicio_E_O_Titulo_E_De_Renegociacao_Possui_Mais_De_Um_Exercício_O_Valor_Retornado_Deve_Ser_O_Do_Titulo_De_Origem_Correspondente_Ao_Exercicio()
        //{
        //    var valorTitulo = 500;
        //    var exercicio = Today.Year;
        //    var titulo = TituloBuilder
        //        .CriarUmTitulo()
        //        .ComValor(valorTitulo)
        //        .ComTipoCriterioCobrancaID(ETipoCriterioCobranca.Renegociação_Anuidade_PJ)
        //        .ComDuasAnuidadesRenegociadasDeEmpresa(exercicio, valorTitulo)
        //        .Criar();

        //    Assert.AreEqual(titulo.TitulosOrigem.First(x => x.DataVencimento.Value.Year == exercicio).Valor, titulo.ObterSaldoDevedorPorExercicioParaCobrancaDeAnuidade(exercicio));
        //}

        [Test]
        public void Ao_ObterSaldoDevedorAnuidadePorExercicio_E_O_Titulo_E_De_Renegociacao_Possui_Mais_De_Um_Exercício_Porem_Não_Possui_O_Exercício_Solicitado_Nos_Titulos_De_Origem_O_Retorno_E_Zero()
        {
            var valorTitulo = 500;
            var exercicio = Today.Year;
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComValor(valorTitulo)
                .ComTipoCriterioCobrancaID(ETipoCriterioCobranca.Renegociação_Anuidade_PJ)
                .ComDuasAnuidadesRenegociadasDeEmpresa(exercicio, valorTitulo)
                .Criar();

            Assert.AreEqual(0, titulo.ObterSaldoDevedorPorExercicioParaCobrancaDeAnuidade(exercicio + 1));
        }

        [Test]
        public void Ao_ObterSaldoDevedorAnuidadePorExercicio_E_O_Titulo_E_De_Renegociacao_Possui_Mais_De_Um_Exercício_E_Possui_Valor_Pago_O_Valor_Retornado_Deve_Ser_Somatorio_Das_Guias_Do_Exercício_Menos_O_Valor_Pago_Para_O_Exercicio()
        {
            var valorTitulo = 1000;
            var exercicio = Today.Year;
            var criterioRenegociacao = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComSituacao(ESituacao.ATIVO)
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.Renegociação_Anuidade_PJ)
                .ComAnoReferencia(exercicio - 1)
                .Criar();
            var criterioAnuidade = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComSituacao(ESituacao.ATIVO)
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.Anuidade_PJ)
                .ComAnoReferencia(exercicio)
                .Criar();
            var guiaAnuidade = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(300)
                .ComCriterioCobranca(criterioAnuidade)
                .ComExercicio(criterioAnuidade.AnoReferencia)
                .Criar();
            var guiaMultaAnuidade = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(200)
                .ComNaturezaFinanceiraID((int)ENaturezaFinanceira.Multas_sobre_a_Anuidades_PJ)
                .ComCriterioCobranca(criterioAnuidade)
                .ComExercicio(criterioAnuidade.AnoReferencia)
                .Criar();
            var guiaRenegociacao = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(300)
                .ComCriterioCobranca(criterioRenegociacao)
                .ComExercicio(criterioRenegociacao.AnoReferencia)
                .Criar();
            var guiaMultaRenegociacao = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(200)
                .ComNaturezaFinanceiraID((int)ENaturezaFinanceira.Multas_sobre_a_Anuidades_PJ)
                .ComCriterioCobranca(criterioRenegociacao)
                .ComExercicio(criterioRenegociacao.AnoReferencia)
                .Criar();
            var tituloMovimentoGuiaAnuidade = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .ComGuia(guiaAnuidade)
                .ComValor(150)
                .Criar();
            var tituloMovimentoGuiaMultaAnuidade = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .ComGuia(guiaMultaAnuidade)
                .ComValor(20)
                .Criar();
            var tituloMovimentoGuiaRenegociacao = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .ComGuia(guiaRenegociacao)
                .ComValor(150)
                .Criar();
            var tituloMovimentoGuiaMultaaRenegociacao = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .ComGuia(guiaMultaRenegociacao)
                .ComValor(20)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComValor(valorTitulo)
                .ComTipoCriterioCobrancaID(ETipoCriterioCobranca.Renegociação_Anuidade_PJ)
                .ComDuasAnuidadesRenegociadasDeEmpresa(exercicio, valorTitulo)
                .AdicionarGuia(guiaRenegociacao)
                .AdicionarGuia(guiaMultaRenegociacao)
                .AdicionarGuia(guiaAnuidade)
                .AdicionarGuia(guiaMultaAnuidade)
                .AdicionarMovimento(tituloMovimentoGuiaRenegociacao)
                .AdicionarMovimento(tituloMovimentoGuiaMultaaRenegociacao)
                .AdicionarMovimento(tituloMovimentoGuiaAnuidade)
                .AdicionarMovimento(tituloMovimentoGuiaMultaAnuidade)
                .Criar();

            var valorEsperado = guiaAnuidade.Valor + guiaMultaAnuidade.Valor - (tituloMovimentoGuiaAnuidade.Valor + tituloMovimentoGuiaMultaAnuidade.Valor);

            Assert.AreEqual(valorEsperado, titulo.ObterSaldoDevedorPorExercicioParaCobrancaDeAnuidade(exercicio));
        }
    }
}