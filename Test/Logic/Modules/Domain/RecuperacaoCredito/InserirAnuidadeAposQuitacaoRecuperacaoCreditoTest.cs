namespace Test.Logic.Modules.Domain.RecuperacaoCredito
{
    using System.Linq;
    using static System.DateTime;
    using NUnit.Framework;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Test.Logic.Builders.Financeiro.Boleto;
    using Test.Logic.Builders.RecuperacaoCredito;
    using Test.Logic.Builders.Financeiro;
    using Test.Logic.Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;

    [TestFixture]
    public class InserirAnuidadeAposQuitacaoRecuperacaoCreditoTest
    {
        private const int usuarioId = 5;

        [Test]
        public void Ao_Inserir_Anuidade_E_A_Situação_Do_Pagamento_Não_Estiver_Pago_Retornar_Quebra_De_Regra()
        {
            var recuperacao = ObterRecuperacao();
            recuperacao.SituacaoPagamentoValorID = ESituacaoPagamentoRecuperacaoCredito.EM_PAGAMENTO;
            recuperacao.InserirAnuidadeAposQuitacao(usuarioId);

            Assert.False(recuperacao.EhValido,recuperacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Anuidade_E_O_Tipo_Não_For_Anuidade_Retornar_Quebra_De_Regra()
        {
            var recuperacao = ObterRecuperacao();
            recuperacao.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Dívida_Ativa;
            recuperacao.InserirAnuidadeAposQuitacao(usuarioId);

            Assert.False(recuperacao.EhValido, recuperacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Anuidade_E_Ja_Possuir_Anuidade_Retornar_Quebra_De_Regra()
        {
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();

            var recuperacao = ObterRecuperacao();
            recuperacao.Titulo.AnuidadesProfissional.Add(anuidade);
            recuperacao.InserirAnuidadeAposQuitacao(usuarioId);

            Assert.False(recuperacao.EhValido, recuperacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Anuidade_E_A_Mesma_Não_Estiver_Paga_Retornar_Qubra_De_Regra()
        {
            var recuperacao = ObterRecuperacao();
            recuperacao.ParcelasAtivas.First().Boleto.SituacaoValorID = ESituacaoBoleto.PENDENTE;
            recuperacao.InserirAnuidadeAposQuitacao(usuarioId);
            Assert.False(recuperacao.EhValido, recuperacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Anuidade_E_A_Mesma_Deve_Ser_Gerarda_Para_O_Profissional()
        {
            var recuperacao = ObterRecuperacao();
            recuperacao.InserirAnuidadeAposQuitacao(usuarioId);
            Assert.True(recuperacao.EhValido, recuperacao.ObterMensagensPorExtenso());
            Assert.True(recuperacao.AnuidadesAtivas.Any(x=>x.AnuidadeProfissional.ProfissionalSistema.AnuidadesProfissionalValidas.Count() == 2));
        }

        [Test]
        public void Ao_Inserir_Anuidade_E_A_Mesma_Deve_Deve_Estar_Quitada()
        {
            var recuperacao = ObterRecuperacao();
            recuperacao.InserirAnuidadeAposQuitacao(usuarioId);
            Assert.True(recuperacao.EhValido, recuperacao.ObterMensagensPorExtenso());
            Assert.True(recuperacao.AnuidadesAtivas.Any(x => x.AnuidadeProfissional.ProfissionalSistema.AnuidadesProfissionalValidas.Any(t=>t.QuitouTodasAsParcelas)));
        }

        private RecuperacaoCredito ObterRecuperacao()
        {

            var exercicio = Today.AddYears(-2).Year;

            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(66)
                .ComNome("Profissional")
                .ComCpf("57238121220")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioEmAberto(500,exercicio, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var boleto1 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(5)
                .ComValor(150)
                .BaixadoAutomatico()
                .Criar();

            var boleto2 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(6)
                .ComValor(150)
                .BaixadoAutomatico()
                .Criar();

            boleto2.Guias.First().NumeroParcela = 2;
            boleto2.Guias.First().Boleto = boleto2;
            boleto2.Guias.First().Exercicio = exercicio;
            
            boleto1.Guias.First().Boleto = boleto1;
            boleto1.Guias.First().Exercicio = exercicio;

            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(1)
                .ComValor(300)
                .ComPagamento(300)
                .AdicionarGuia(boleto1.Guias.First())
                .AdicionarGuia(boleto2.Guias.First())
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(Today.AddDays(-1))
                .Criar();

            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(-2))
                .ComNumeroParcela(1)
                .ComDataPagamento(Today)
                .ComValorPago(150)
                .ComRecuperacaoCreditoParcelaID(1)
                .ComBoleto(boleto1)
                .ComValor(150)
                .Criar();

            var recuperacaoParcela2 = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(1))
                .ComNumeroParcela(2)
                .ComRecuperacaoCreditoParcelaID(2)
                .ComBoleto(boleto2)
                .ComValor(150)
                .Criar();

            var recuperacaoCreditoAnuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComAnuidadeProfissional(profissionalSistema.AnuidadesProfissional.First())
                .Criar();

            recuperacaoCreditoAnuidade.AnuidadeProfissional.ProfissionalSistema = profissionalSistema;

            var recuperacao = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Anuidade)
                .ComSituacaoPagamento(ESituacaoPagamentoRecuperacaoCredito.PAGO)
                .ComTotalParcelas(2)
                .ComValorDevido(300)
                .ComTitulo(titulo)
                .AdicionarParcela(recuperacaoParcela)
                .AdicionarParcela(recuperacaoParcela2)
                .AdicionarAnuidade(recuperacaoCreditoAnuidade)
                .Criar();

            recuperacaoCreditoAnuidade.RecuperacaoCredito = recuperacao;
         recuperacaoParcela.RecuperacaoCredito = recuperacao;
         recuperacaoParcela2.RecuperacaoCredito = recuperacao;

         return recuperacao;
        }
    }
}
