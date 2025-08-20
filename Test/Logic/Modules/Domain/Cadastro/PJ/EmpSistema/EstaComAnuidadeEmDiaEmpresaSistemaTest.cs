namespace Test.Logic.Modules.Domain.Cadastro.PJ.EmpSistema
{
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Financeiro.Anuidade.Empresa;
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
    public class EstaComAnuidadeEmDiaEmpresaSistemaTest
    {
        [Test]
        public void Ao_Invocar_O_Método_EstaEmDiaComAnuidade_E_A_Mesma_Possuir_Restrição_De_Anuidade_E_Retornar_Sucesso()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComNumeroRegistro("12345")
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComRestricaoValida(ETipoRestricao.Decisão_Judicial________Impede_cobrança_Anuidade)
                .Criar();

            empresa.EstaEmDiaComAnuidade(Today);

            Assert.True(empresa.EhValido, empresa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Método_EstaEmDiaComAnuidade_E_A_Mesma_Não_Possuir_Anuidade_Gerada_Retornar_Quebra_De_Regra()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComNumeroRegistro("12345")
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .Criar();

            empresa.EstaEmDiaComAnuidade(Today);

            Assert.False(empresa.EhValido, empresa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Método_EstaEmDiaComAnuidade_Com_Primeira_Anuidade_Em_Aberto_Retornar_Quebra_De_Regra()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComAnuidadePrimeiraAnuidadeEmAberto(500, Today.Year)
                .Criar();
            empresaSistema.EstaEmDiaComAnuidade(Today);

            Assert.False(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Método_EstaEmDiaComAnuidade_Com_Anuidade_Do_Exercício_Anterior_Paga_E_Não_Tiver_Do_Exercício_Gerada_Ate_31_Março_Retornar_Sucesso()
        {
            var dataAtual = new DateTime(Today.Year, 3, 31);

            var exercicioAnterior = dataAtual.AddYears(-1).Year;

            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComAnuidadeDoExercicioQuitada(exercicioAnterior, 100)
                .Criar();

            empresaSistema.EstaEmDiaComAnuidade(dataAtual);

            Assert.True(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Método_EstaEmDiaComAnuidade_Com_Anuidade_Do_Exercício_Anterior_Paga_E_Do_Exercício_Em_Aberto_Ate_31_Março_Retornar_Sucesso()
        {
            var dataAtual = new DateTime(Today.Year, 3, 31);

            var exercicioAnterior = dataAtual.AddYears(-1).Year;

            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComAnuidadeDoExercicioQuitada(exercicioAnterior, 100)
                .ComAnuidadeDoExercicioEmAberto(500, dataAtual.Year)
                .Criar();

            empresaSistema.EstaEmDiaComAnuidade(dataAtual);

            Assert.True(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Método_EstaEmDiaComAnuidade_Com_Anuidade_Do_Exercício_Anterior_Paga_E_Não_Tiver_Do_Exercício_Gerada_Apos_31_Março_Retornar_Quebra_De_Regra()
        {
            var dataAtual = new DateTime(Today.Year, 4, 1);

            var exercicioAnterior = dataAtual.AddYears(-1).Year;

            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComAnuidadeDoExercicioQuitada(exercicioAnterior, 100)
                .Criar();

            empresaSistema.EstaEmDiaComAnuidade(dataAtual);

            Assert.False(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Método_EstaEmDiaComAnuidade_Com_Anuidade_Do_Exercício_Anterior_Paga_E_Do_Exercício_Em_Aberto_Apos_31_Março_Retornar_Quebra_De_Regra()
        {
            var dataAtual = new DateTime(Today.Year, 4, 1);

            var exercicioAnterior = dataAtual.AddYears(-1).Year;

            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComAnuidadeDoExercicioQuitada(exercicioAnterior, 100)
                .ComAnuidadeDoExercicioEmAberto(500, dataAtual.Year)
                .Criar();

            empresaSistema.EstaEmDiaComAnuidade(dataAtual);

            Assert.False(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Método_EstaEmDiaComAnuidade_Com_Anuidade_Do_Exercício_Parcelada_E_Em_Dia_Ate_31_Março_Retornar_Sucesso()
        {
            var dataAtual = new DateTime(Today.Year, 3, 31);

            var anuidadeEmpresa = AnuidadeEmpresaBuilder
               .CriarUmaNovaAnuidadeEmpresa()
               .ComAno(dataAtual.Year)
               .ComSituacao(ESituacaoAnuidade.ATIVA)
               .ComPagamentoIniciadoEmAberto(dataAtual)
               .ComTotalDeParcelas(2)
               .SendoDeParcelamento()
               .ComTipoAnuidade(ETipoAnuidade.Integral)
                .Criar();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .Criar();

            empresaSistema.AnuidadesEmpresa.Add(anuidadeEmpresa);

            empresaSistema.EstaEmDiaComAnuidade(dataAtual);

            Assert.True(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Método_EstaEmDiaComAnuidade_Com_Anuidade_Do_Exercício_Parcelada_E_Em_Atraso_Ate_31_Março_Retornar_Quebra_De_Regra()
        {
            var dataAtual = new DateTime(Today.Year, 3, 31);

            var anuidadeEmpresa = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAno(dataAtual.Year)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComPagamentoIniciadoEmAberto(dataAtual)
                .ComTotalDeParcelas(2)
                .SendoDeParcelamento()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .Criar();

            foreach (var parcela in anuidadeEmpresa.ParcelasAtivas)
            {
                parcela.DataVencimento = dataAtual.AddDays(-1);
            }

            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .Criar();

            empresaSistema.AnuidadesEmpresa.Add(anuidadeEmpresa);

            empresaSistema.EstaEmDiaComAnuidade(dataAtual);

            Assert.False(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Invocar_O_Método_EstaEmDiaComAnuidade_Com_Anuidade_Do_Exercício_Do_Exercício_Renegociada_Sem_Pagamento_De_Nenhuma_Parcela_Apos_31_Março_Retornar_Quebra_De_Regra()
        {
            var dataAtual = new DateTime(Today.Year, 4, 1);

            var parcela1 = AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComDataVencimento(dataAtual.AddDays(10))
                .ComNumeroParcela(1)
                .ComAnuidadeEmpresaID(1)
                .ComAnuidadeEmpresaParcelaID(1)
                //.ComValorPago(10)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            parcela1.Boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComValor(10)
                .Criar();


            var parcela2 = AnuidadeEmpresaParcelaBuilder
                 .CriarUmaNovaAnuidadeEmpresaParcela()
                 .ComDataVencimento(dataAtual.AddDays(10))
                 .ComNumeroParcela(2)
                 .ComAnuidadeEmpresaID(2)
                 .ComAnuidadeEmpresaParcelaID(2)
                 .ComSituacao(ESituacaoAnuidade.ATIVA)
                 .Criar();
            parcela2.Boleto = BoletoBuilder.CriarUmNovoBoleto()
                .ComValor(10)
                .Criar();

            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComAnuidadeRenegociacaoEmAberto(dataAtual.Year, 100)
                .Criar();


            foreach (var anuidade in empresaSistema.AnuidadesEmpresa)
            {
                anuidade.TotalParcelas = 2;
                anuidade.EhParcelamento = true;
                anuidade.Parcelas.Add(parcela1);
                anuidade.Parcelas.Add(parcela2);
            }

            empresaSistema.EstaEmDiaComAnuidade(dataAtual);

            Assert.False(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Método_EstaEmDiaComAnuidade_Anuidade_Do_Exercício_Renegociada_Com_Uma_Parcela_Paga_E_Outra_Atrasada_Apos_31_Março_Retornar_Quebra_De_Regra()
        {
            var dataAtual = new DateTime(Today.Year, 4, 1);

            var parcela1 = AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComDataVencimento(dataAtual.AddDays(10))
                .ComNumeroParcela(1)
                .ComAnuidadeEmpresaID(1)
                .ComAnuidadeEmpresaParcelaID(1)
                .ComDataPagamento(Today)
                .ComValorPago(10)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            parcela1.Boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComValor(10)
                .Criar();


            var parcela2 = AnuidadeEmpresaParcelaBuilder
                 .CriarUmaNovaAnuidadeEmpresaParcela()
                 .ComDataVencimento(dataAtual.AddDays(-1))
                 .ComNumeroParcela(2)
                 .ComAnuidadeEmpresaID(2)
                 .ComAnuidadeEmpresaParcelaID(2)
                 .ComSituacao(ESituacaoAnuidade.ATIVA)
                 .Criar();
            parcela2.Boleto = BoletoBuilder.CriarUmNovoBoleto()
                .ComValor(10)
                .Criar();

            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComAnuidadeRenegociacaoEmAberto(dataAtual.Year, 100)
                .Criar();


            foreach (var anuidade in empresaSistema.AnuidadesEmpresa)
            {
                anuidade.EhParcelamento = true;
                anuidade.TotalParcelas = 2;
                anuidade.Parcelas.Add(parcela1);
                anuidade.Parcelas.Add(parcela2);
            }

            empresaSistema.EstaEmDiaComAnuidade(dataAtual);

            Assert.False(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Método_EstaEmDiaComAnuidade_Com_Anuidade_Do_Exercício_Do_Exercício_Renegociada_Com_As_Parcelas_Pagas_Retornar_Sucesso()
        {
            var dataAtual = new DateTime(Today.Year, 4, 1);

            var parcela1 = AnuidadeEmpresaParcelaBuilder
              .CriarUmaNovaAnuidadeEmpresaParcela()
              .ComDataVencimento(dataAtual.AddDays(10))
              .ComNumeroParcela(1)
              .ComAnuidadeEmpresaID(1)
              .ComAnuidadeEmpresaParcelaID(1)
              .ComDataPagamento(Today)
              .ComValorPago(10)
              .ComSituacao(ESituacaoAnuidade.ATIVA)
              .Criar();
            parcela1.Boleto = BoletoBuilder
              .CriarUmNovoBoleto()
              .ComValor(10)
              .Criar();


            var parcela2 = AnuidadeEmpresaParcelaBuilder
               .CriarUmaNovaAnuidadeEmpresaParcela()
               .ComDataVencimento(dataAtual.AddDays(-1))
               .ComNumeroParcela(2)
               .ComAnuidadeEmpresaID(2)
               .ComAnuidadeEmpresaParcelaID(2)
               .ComSituacao(ESituacaoAnuidade.ATIVA)
              .ComDataPagamento(Today)
              .ComValorPago(10)
               .Criar();
            parcela2.Boleto = BoletoBuilder.CriarUmNovoBoleto()
              .ComValor(10)
              .Criar();

            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComAnuidadeRenegociacaoEmAberto(dataAtual.Year, 100)
                .Criar();


            foreach (var anuidade in empresaSistema.AnuidadesEmpresaValidas)
            {
                anuidade.TotalParcelas = 2;
                anuidade.Parcelas.Add(parcela1);
                anuidade.Parcelas.Add(parcela2);
                if (anuidade.ParcelasAtivas.Any(x => !x.ParcelaEstaPaga))
                    foreach (var parcela in anuidade.ParcelasAtivas.Where(x => !x.ParcelaEstaPaga))
                    {
                        parcela.DataPagamento = dataAtual;
                        parcela.ValorPago = 10;
                    }
            }

            empresaSistema.EstaEmDiaComAnuidade(dataAtual);

            Assert.True(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Método_EstaEmDiaComAnuidade_Com_Exercício_Pago_E_Com_Recuperação_Crédito_De_Anuidade_Ativa_Sem_Pagamento_De_Nenhuma_Parcela_Retornar_Quebra_De_Regra()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComAnuidadeDoExercicioQuitada(Today.Year, 100)
                .Criar();

            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
             .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
             .ComDataVencimento(Today.AddDays(15))
             .ComNumeroParcela(1)
             .ComRecuperacaoCreditoParcelaID(1)
             .ComValor(150)
             .Criar();

            var recuperacaoParcela2 = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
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

            empresaSistema.RecuperacoesCredito.Add(recuperacao);

            empresaSistema.EstaEmDiaComAnuidade(Today);


            Assert.False(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Método_EstaEmDiaComAnuidade_Com_Exercício_Pago_E_Com_Recuperação_Crédito_De_Anuidade_Ativa_Com_Parcela_Em_Atraso_Retornar_Quebra_De_Regra()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComAnuidadeDoExercicioQuitada(Today.Year, 100)
                .Criar();

            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
             .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
             .ComDataVencimento(Today.AddMonths(-2))
             .ComNumeroParcela(1)
             .ComDataPagamento(Today)
             .ComValorPago(150)
             .ComRecuperacaoCreditoParcelaID(1)
             .ComValor(150)
             .Criar();

            var recuperacaoParcela2 = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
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

            empresaSistema.RecuperacoesCredito.Add(recuperacao);
            empresaSistema.EstaEmDiaComAnuidade(Today);

            Assert.False(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Método_EstaEmDiaComAnuidade_Com_Exercício_Pago_E_Com_Recuperação_Crédito_De_Anuidade_Ativa_Com_Parcela_Em_Dia_Retornar_Valido()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComAnuidadeDoExercicioQuitada(Today.Year, 100)
                .Criar();

            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
             .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
             .ComDataVencimento(Today.AddMonths(-2))
             .ComNumeroParcela(1)
             .ComDataPagamento(Today)
             .ComValorPago(150)
             .ComRecuperacaoCreditoParcelaID(1)
             .ComValor(150)
             .Criar();

            var recuperacaoParcela2 = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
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

            empresaSistema.RecuperacoesCredito.Add(recuperacao);
            empresaSistema.EstaEmDiaComAnuidade(Today);

            Assert.True(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Método_EstaEmDiaComAnuidade_Com_Exercício_Pago_E_Com_Recuperação_Crédito_De_Anuidade_Quite_Retornar_Valido()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComAnuidadeDoExercicioQuitada(Today.Year, 100)
                .Criar();

            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
             .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
             .ComDataVencimento(Today.AddMonths(-2))
             .ComNumeroParcela(1)
             .ComDataPagamento(Today)
             .ComValorPago(150)
             .ComRecuperacaoCreditoParcelaID(1)
             .ComValor(150)
             .Criar();

            var recuperacaoParcela2 = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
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

            empresaSistema.RecuperacoesCredito.Add(recuperacao);
            empresaSistema.EstaEmDiaComAnuidade(Today);

            Assert.True(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Método_EstaEmDiaComAnuidade_Com_Exercício_Pago_E_Com_Recuperação_Crédito_De_Dívida_Ativa_Com_Parcela_Retornar_Valido()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComAnuidadeDoExercicioQuitada(Today.Year, 100)
                .Criar();

            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
             .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
             .ComDataVencimento(Today.AddMonths(-2))
             .ComNumeroParcela(1)
             .ComDataPagamento(Today)
             .ComValorPago(150)
             .ComRecuperacaoCreditoParcelaID(1)
             .ComValor(150)
             .Criar();

            var recuperacaoParcela2 = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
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

            empresaSistema.RecuperacoesCredito.Add(recuperacao);
            empresaSistema.EstaEmDiaComAnuidade(Today);

            Assert.True(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }
    }
}