namespace Test.Logic.Modules.Domain.Cadastro.PF.ProfSistema
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Builders.Financeiro.Boleto;
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class EstaComAnuidadeEmDiaAnuidadeProfissionalTest
    {
        [Test]
        public void Dado_Um_Profissional_Com_Restrição_De_Anuidade_E_Invocar_O_Método_EstaComAnuidadeEmDia_Retornar_Sucesso()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComRestricaoValida(ETipoRestricao.Decisão_Judicial________Impede_cobrança_Anuidade)
                .Criar();

            profissional.EstaEmDiaComAnuidade(Today);

            Assert.True(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Profissional_Sem_Anuidade_Gerada_E_Invocar_O_Método_EstaComAnuidadeEmDia_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .Criar();

            profissional.EstaEmDiaComAnuidade(Today);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Profissional_Com_Primeira_Anuidade_Em_Aberto_E_Invocar_O_Método_EstaComAnuidadeEmDia_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPrimeiraAnuidadeEmAberto(500, Today.Year, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            profissional.EstaEmDiaComAnuidade(Today);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Profissional_Com_Primeira_Anuidade_Parcelada_Sem_Nenhum_Pagamento_Em_Aberto_E_Invocar_O_Método_EstaComAnuidadeEmDia_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .AdicionarAnuidade(AnuidadeProfissionalBuilder
                    .CriarUmaNovaAnuidadeProfissional()
                    .ComAno(Today.Year)
                    .ComSituacao(ESituacaoAnuidade.ATIVA)
                    .ComTotalDeParcelas(2)
                    .SendoDeParcelamento()
                    .ComTipoAnuidade(ETipoAnuidade.Primeira_Anuidade)
                    .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                    .Criar())
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .Criar();

            profissional.EstaEmDiaComAnuidade(Today);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }


        [Test]
        public void Dado_Um_Profissional_Com_Anuidade_Do_Exercício_Anterior_Paga_E_Não_Tiver_Do_Exercício_Gerada_Ate_31_Março_E_Invocar_O_Método_EstaComAnuidadeEmDia_Retornar_Sucesso()
        {
            var dataAtual = new DateTime(Today.Year, 3, 31);
            var exercicioAnterior = dataAtual.AddYears(-1).Year;
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioQuitada(exercicioAnterior, 500, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            profissional.EstaEmDiaComAnuidade(dataAtual);

            Assert.True(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Profissional_Com_Anuidade_Do_Exercício_Anterior_Paga_E_Do_Exercício_Em_Aberto_Ate_31_Março_E_Invocar_O_Método_EstaComAnuidadeEmDia_Retornar_Sucesso()
        {
            var dataAtual = new DateTime(Today.Year, 3, 31);
            var exercicioAnterior = dataAtual.AddYears(-1).Year;
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioQuitada(exercicioAnterior, 500, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComAnuidadeDoExercicioEmAberto(500, dataAtual.Year, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            profissional.EstaEmDiaComAnuidade(dataAtual);

            Assert.True(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Profissional_Com_Anuidade_Do_Exercício_Anterior_Paga_E_Não_Tiver_Do_Exercício_Gerada_Apos_31_Março_E_Invocar_O_Método_EstaComAnuidadeEmDia_Retornar_Quebra_De_Regra()
        {
            var dataAtual = new DateTime(Today.Year, 4, 1);
            var exercicioAnterior = dataAtual.AddYears(-1).Year;
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioQuitada(exercicioAnterior, 500, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            profissional.EstaEmDiaComAnuidade(dataAtual);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Profissional_Com_Anuidade_Do_Exercício_Anterior_Paga_E_Do_Exercício_Em_Aberto_Apos_31_Março_E_Invocar_O_Método_EstaComAnuidadeEmDia_Retornar_Quebra_De_Regra()
        {
            var dataAtual = new DateTime(Today.Year, 4, 1);
            var exercicioAnterior = dataAtual.AddYears(-1).Year;
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioQuitada(exercicioAnterior, 500, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComAnuidadeDoExercicioEmAberto(500, dataAtual.Year, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            profissional.EstaEmDiaComAnuidade(dataAtual);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Profissional_Com_Anuidade_Do_Exercício_Parcelada_E_Em_Dia_Ate_31_Março_E_Invocar_O_Método_EstaComAnuidadeEmDia_Retornar_Sucesso()
        {
            var dataAtual = new DateTime(Today.Year, 3, 31);
            var anuidadeProfissional = AnuidadeProfissionalBuilder
               .CriarUmaNovaAnuidadeProfissional()
               .ComAno(dataAtual.Year)
               .ComSituacao(ESituacaoAnuidade.ATIVA)
               .ComPagamentoIniciadoEmAberto(dataAtual)
               .ComTotalDeParcelas(2)
               .SendoDeParcelamento()
               .ComTipoAnuidade(ETipoAnuidade.Integral)
               .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
               .Criar();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarAnuidade(anuidadeProfissional)
                .Criar();

            profissional.EstaEmDiaComAnuidade(dataAtual);

            Assert.True(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Profissional_Com_Anuidade_Do_Exercício_Parcelada_E_Em_Atraso_Ate_31_Março_E_Invocar_O_Método_EstaComAnuidadeEmDia_Retornar_Quebra_De_Regra()
        {
            var dataAtual = new DateTime(Today.Year, 3, 31);
            var anuidadeProfissional = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAno(dataAtual.Year)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComPagamentoIniciadoEmAberto(dataAtual)
                .ComTotalDeParcelas(2)
                .SendoDeParcelamento()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            anuidadeProfissional.ParcelasValidas.ToList().ForEach(parcela => parcela.DataVencimento = dataAtual.AddDays(-1));
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarAnuidade(anuidadeProfissional)
                .Criar();

            profissional.EstaEmDiaComAnuidade(dataAtual);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Profissional_Com_Anuidade_Do_Exercício_Do_Exercício_Renegociada_Sem_Pagamento_De_Nenhuma_Parcela_Apos_31_Março_E_Invocar_O_Método_EstaComAnuidadeEmDia_Retornar_Quebra_De_Regra()
        {
            var dataAtual = new DateTime(Today.Year, 4, 1);
            var boletoParcela1 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComValor(10)
                .ComBoletoID(10)
                .Criar();
            var parcela1 = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComDataVencimento(dataAtual.AddDays(10))
                .ComNumeroParcela(1)
                .ComBoleto(boletoParcela1)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            var boletoParcela2 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComValor(10)
                .ComBoletoID(20)
                .Criar();
            var parcela2 = AnuidadeProfissionalParcelaBuilder
                 .CriarUmaNovaAnuidadeProfissionalParcela()
                 .ComDataVencimento(dataAtual.AddDays(10))
                 .ComNumeroParcela(2)
                 .ComAnuidadeProfissionalID(2)
                 .ComAnuidadeProfissionalParcelaID(2)
                 .ComBoleto(boletoParcela2)
                 .ComSituacao(ESituacaoAnuidade.ATIVA)
                 .Criar();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComRenegociacaoEmAberto(dataAtual.Year, 500, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            profissional.AnuidadesProfissionalValidas.ToList().ForEach(anuidade =>
            {
                anuidade.TotalParcelas = 2;
                anuidade.AdicionarParcela(parcela1);
                anuidade.AdicionarParcela(parcela2);
            });

            profissional.EstaEmDiaComAnuidade(dataAtual);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Profissional_Com_Anuidade_Do_Exercício_Do_Exercício_Renegociada_Com_Uma_Parcela_Paga_E_Outra_Atrasada_Apos_31_Março_E_Invocar_O_Método_EstaComAnuidadeEmDia_Retornar_Quebra_De_Regra()
        {
            var dataAtual = new DateTime(Today.Year, 4, 1);
            var parcela1 = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComDataVencimento(dataAtual.AddDays(10))
                .ComNumeroParcela(1)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComDataPagamento(Today)
                .ComValorPago(10)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            parcela1.Boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComValor(10)
                .Criar();
            var parcela2 = AnuidadeProfissionalParcelaBuilder
                 .CriarUmaNovaAnuidadeProfissionalParcela()
                 .ComDataVencimento(dataAtual.AddDays(-1))
                 .ComNumeroParcela(2)
                 .ComAnuidadeProfissionalID(2)
                 .ComAnuidadeProfissionalParcelaID(2)
                 .ComSituacao(ESituacaoAnuidade.ATIVA)
                 .Criar();
            parcela2.Boleto = BoletoBuilder.CriarUmNovoBoleto()
                .ComValor(10)
                .Criar();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComRenegociacaoEmAberto(dataAtual.Year, 500, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            foreach (var anuidade in profissional.AnuidadesProfissionalValidas)
            {
                anuidade.TotalParcelas = 2;
                anuidade.AdicionarParcela(parcela1);
                anuidade.AdicionarParcela(parcela2);
            }

            profissional.EstaEmDiaComAnuidade(dataAtual);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Profissional_Com_Anuidade_Do_Exercício_Do_Exercício_Renegociada_Com_As_Parcelas_Pagas_Retornar_Sucesso()
        {
            var dataAtual = new DateTime(Today.Year, 4, 1);
            var parcela1 = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComDataVencimento(dataAtual.AddDays(10))
                .ComNumeroParcela(1)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComDataPagamento(Today)
                .ComValorPago(10)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            parcela1.Boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComValor(10)
                .Criar();
            var parcela2 = AnuidadeProfissionalParcelaBuilder
                 .CriarUmaNovaAnuidadeProfissionalParcela()
                 .ComDataVencimento(dataAtual.AddDays(-1))
                 .ComNumeroParcela(2)
                 .ComAnuidadeProfissionalID(2)
                 .ComAnuidadeProfissionalParcelaID(2)
                 .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComDataPagamento(Today)
                .ComValorPago(10)
                 .Criar();
            parcela2.Boleto = BoletoBuilder.CriarUmNovoBoleto()
                .ComValor(10)
                .Criar();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComRenegociacaoEmAberto(dataAtual.Year, 500, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            foreach (var anuidade in profissional.AnuidadesProfissionalValidas)
            {
                anuidade.TotalParcelas = 2;
                anuidade.AdicionarParcela(parcela1);
                anuidade.AdicionarParcela(parcela2);
                if (anuidade.ParcelasValidas.Any(x => !x.ParcelaEstaPaga))
                    foreach (var parcela in anuidade.ParcelasValidas.Where(x => !x.ParcelaEstaPaga))
                    {
                        parcela.DataPagamento = dataAtual;
                        parcela.ValorPago = 10;
                    }
            }

            profissional.EstaEmDiaComAnuidade(dataAtual);

            Assert.True(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Com_Exercício_Pago_E_Com_Recuperação_Crédito_De_Anuidade_Ativa_Sem_Pagamento_De_Nenhuma_Parcela_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(2)
                .ComAnuidadeDoExercicioQuitada(Today.Year, 222, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddDays(15))
                .ComNumeroParcela(1)
                .ComRecuperacaoCreditoParcelaID(1)
                .ComValor(150)
                .Criar();
            var recuperacaoParcela2 = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddDays(15))
                .ComNumeroParcela(2)
                .ComRecuperacaoCreditoParcelaID(2)
                .ComValor(150)
                .Criar();
            var recuperacao = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Anuidade)
                .ComTotalParcelas(2)
                .ComValorDevido(300)
                .AdicionarParcela(recuperacaoParcela)
                .AdicionarParcela(recuperacaoParcela2)
                .Criar();
            profissional.RecuperacoesCredito.Add(recuperacao);

            profissional.EstaEmDiaComAnuidade(Today);


            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Com_Exercício_Pago_E_Com_Recuperação_Crédito_De_Anuidade_Ativa_Com_Parcela_Em_Atraso_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(2)
                .ComAnuidadeDoExercicioQuitada(Today.Year, 222, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(-2))
                .ComNumeroParcela(1)
                .ComDataPagamento(Today)
                .ComValorPago(150)
                .ComRecuperacaoCreditoParcelaID(1)
                .ComValor(150)
                .Criar();
            var recuperacaoParcela2 = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(-1))
                .ComNumeroParcela(2)
                .ComRecuperacaoCreditoParcelaID(2)
                .ComValor(150)
                .Criar();
            var recuperacao = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Anuidade)
                .ComTotalParcelas(2)
                .ComValorDevido(300)
                .AdicionarParcela(recuperacaoParcela)
                .AdicionarParcela(recuperacaoParcela2)
                .Criar();
            profissional.RecuperacoesCredito.Add(recuperacao);

            profissional.EstaEmDiaComAnuidade(Today);


            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Com_Exercício_Pago_E_Com_Recuperação_Crédito_De_Anuidade_Ativa_Com_Parcela_Em_Dia_Retornar_Valido()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(2)
                .ComAnuidadeDoExercicioQuitada(Today.Year, 222, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(-2))
                .ComNumeroParcela(1)
                .ComDataPagamento(Today)
                .ComValorPago(150)
                .ComRecuperacaoCreditoParcelaID(1)
                .ComValor(150)
                .Criar();
            var recuperacaoParcela2 = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(1))
                .ComNumeroParcela(2)
                .ComRecuperacaoCreditoParcelaID(2)
                .ComValor(150)
                .Criar();
            var recuperacao = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Anuidade)
                .ComTotalParcelas(2)
                .ComValorDevido(300)
                .AdicionarParcela(recuperacaoParcela)
                .AdicionarParcela(recuperacaoParcela2)
                .Criar();
            profissional.RecuperacoesCredito.Add(recuperacao);

            profissional.EstaEmDiaComAnuidade(Today);


            Assert.True(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Com_Exercício_Pago_E_Com_Recuperação_Crédito_De_Anuidade_Quite_Retornar_Valido()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(2)
                .ComAnuidadeDoExercicioQuitada(Today.Year, 222, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(-2))
                .ComNumeroParcela(1)
                .ComDataPagamento(Today)
                .ComValorPago(150)
                .ComRecuperacaoCreditoParcelaID(1)
                .ComValor(150)
                .Criar();
            var recuperacaoParcela2 = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(-1))
                .ComNumeroParcela(2)
                .ComDataPagamento(Today)
                .ComValorPago(150)
                .ComRecuperacaoCreditoParcelaID(2)
                .ComValor(150)
                .Criar();
            var recuperacao = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Anuidade)
                .ComTotalParcelas(2)
                .ComValorDevido(300)
                .AdicionarParcela(recuperacaoParcela)
                .AdicionarParcela(recuperacaoParcela2)
                .Criar();
            profissional.RecuperacoesCredito.Add(recuperacao);

            profissional.EstaEmDiaComAnuidade(Today);


            Assert.True(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Com_Exercício_Pago_E_Com_Recuperação_Crédito_De_Dívida_Ativa_Com_Parcela_Retornar_Valido()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(2)
                .ComAnuidadeDoExercicioQuitada(Today.Year, 222, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(-2))
                .ComNumeroParcela(1)
                .ComDataPagamento(Today)
                .ComValorPago(150)
                .ComRecuperacaoCreditoParcelaID(1)
                .ComValor(150)
                .Criar();
            var recuperacaoParcela2 = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(-1))
                .ComNumeroParcela(2)
                .ComRecuperacaoCreditoParcelaID(2)
                .ComValor(150)
                .Criar();
            var recuperacao = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Dívida_Ativa)
                .ComTotalParcelas(2)
                .ComValorDevido(300)
                .AdicionarParcela(recuperacaoParcela)
                .AdicionarParcela(recuperacaoParcela2)
                .Criar();
            profissional.RecuperacoesCredito.Add(recuperacao);

            profissional.EstaEmDiaComAnuidade(Today);

            Assert.True(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }
    }
}