namespace Test.Logic.Modules.Service.RecuperacaoCredito.Passo3
{
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public partial class ParcelamentoRecuperacaoCreditoServiceTest
    {
        [Test]
        public void Dado_Salvar_Dados_Passo_3_De_Uma_Recuperação_De_Crédito_De_Dívida_Ativa_Em_Que_O_Critério_De_Cobrança_Não_Possua_Acréscimo_De_Juros_Não_Deve_Permitir_Salvar_Dados_Passo_3()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValida();
            var criterioCobranca = CriterioCobrancaValido();
            criterioCobranca.AcrescimosDecrescimos.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Uma_Recuperação_De_Crédito_De_Dívida_Ativa_Em_Que_A_Recuperação_De_Crédito_Possua_Somente_Uma_Dívida_Ativa_O_Campo_Exercício_Das_Guias_Devem_Corresponder_Ao_Ano_Da_Dívida_Ativa()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).All(g => g.Exercicio == recuperacaoCredito.DividasAtivasValidas.First().Ano));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Uma_Recuperação_De_Crédito_De_Dívida_Ativa_Em_Que_A_Recuperação_De_Crédito_Possua_Mais_De_Uma_Dívida_Ativa_E_Todas_Sejam_Do_Mesmo_Exercício_O_Campo_Exercício_Das_Guias_Devem_Corresponder_Ao_Ano_Da_Dívida_Ativa()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValida();
            var dividaAtiva = RecuperacaoCreditoDividaAtivaBuilder
                .CriarUmaNovaRecuperacaoCreditoDividaAtiva()
                .ComFaseDividaAtiva(EFaseDividaAtiva.Administrativa)
                .ComTipoCobrancaDividaAtiva(ETipoCobrancaDividaAtivaRecuperacaoCredito.Carta_de_Cobrança)
                .ComTipoProcessoDividaAtiva(ETipoProcessoDividaAtiva.Anuidade)
                .ComNumeroProcesso($"{_dataLimiteDebito.Year}{Guid.NewGuid().GetHashCode()}")
                .ComSituacao(ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA)
                .ComValorInicialDevido(100)
                .ComValorAtualizado(5000)
                .ComAno(_dataLimiteDebito.Year)
                .ComValorJurosMora(100)
                .ComValorTotalDevido(5000 + 100)
                .Criar();
            recuperacaoCredito.DividasAtivas.Add(dividaAtiva);
            recuperacaoCredito.ValorDevido = recuperacaoCredito.DividasAtivasValidas.Sum(d => d.ValorAtualizado);
            recuperacaoCredito.ValorTotalJuros = recuperacaoCredito.DividasAtivasValidas.Sum(d => d.ValorJurosMora);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).All(g => g.Exercicio == recuperacaoCredito.DividasAtivasValidas.First().Ano));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Uma_Recuperação_De_Crédito_De_Dívida_Ativa_Em_Que_A_Recuperação_De_Crédito_Possua_Mais_De_Uma_Dívida_Ativa_E_Os_Exercícios_Sejam_Diferentes_O_Campo_Exercício_Das_Guias_Devem_Corresponder_Aos_Anos_Das_Dívidas_Ativas()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValida();
            var criterioCobranca = CriterioCobrancaValido();
            var dividaAtiva = RecuperacaoCreditoDividaAtivaBuilder
                .CriarUmaNovaRecuperacaoCreditoDividaAtiva()
                .ComFaseDividaAtiva(EFaseDividaAtiva.Administrativa)
                .ComTipoCobrancaDividaAtiva(ETipoCobrancaDividaAtivaRecuperacaoCredito.Carta_de_Cobrança)
                .ComTipoProcessoDividaAtiva(ETipoProcessoDividaAtiva.Anuidade)
                .ComNumeroProcesso($"{_dataLimiteDebito.Year - 1}{Guid.NewGuid().GetHashCode()}")
                .ComSituacao(ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA)
                .ComValorInicialDevido(100)
                .ComValorAtualizado(5000)
                .ComAno(_dataLimiteDebito.Year - 1)
                .ComValorJurosMora(100)
                .ComValorTotalDevido(5000 + 100)
                .Criar();
            recuperacaoCredito.DividasAtivas.Add(dividaAtiva);
            recuperacaoCredito.ValorDevido = recuperacaoCredito.DividasAtivasValidas.Sum(d => d.ValorAtualizado);
            recuperacaoCredito.ValorTotalJuros = recuperacaoCredito.DividasAtivasValidas.Sum(d => d.ValorJurosMora);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.DividasAtivasValidas.All(d => recuperacaoCredito.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Any(g => g.Exercicio == d.Ano)));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Uma_Recuperação_De_Crédito_De_Dívida_Ativa_Em_Que_A_Recuperação_De_Crédito_Possua_Mais_De_Uma_Dívida_Ativa_E_Esteja_Sendo_Cobrada_Por_Termo_De_Confissão_E_Os_Exercícios_Sejam_Diferentes_O_Campo_Exercício_Das_Guias_Devem_Corresponder_Ao_Ano_Do_Critério_De_Cobrança()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaTermoConfissaoValida();
            var criterioCobranca = CriterioCobrancaValido();
            var dividaAtiva = RecuperacaoCreditoDividaAtivaBuilder
                .CriarUmaNovaRecuperacaoCreditoDividaAtiva()
                .ComFaseDividaAtiva(EFaseDividaAtiva.Administrativa)
                .ComTipoCobrancaDividaAtiva(ETipoCobrancaDividaAtivaRecuperacaoCredito.Carta_de_Cobrança)
                .ComTipoProcessoDividaAtiva(ETipoProcessoDividaAtiva.Anuidade)
                .ComNumeroProcesso($"{_dataLimiteDebito.Year - 1}{Guid.NewGuid().GetHashCode()}")
                .ComSituacao(ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA)
                .ComValorInicialDevido(100)
                .ComValorAtualizado(5000)
                .ComAno(_dataLimiteDebito.Year - 1)
                .ComValorJurosMora(100)
                .ComValorTotalDevido(5000 + 100)
                .Criar();
            recuperacaoCredito.DividasAtivas.Add(dividaAtiva);
            recuperacaoCredito.ValorDevido = recuperacaoCredito.DividasAtivasValidas.Sum(d => d.ValorTotalDevido);
            recuperacaoCredito.ValorTotalJuros = recuperacaoCredito.DividasAtivasValidas.Sum(d => d.ValorJurosMora);
            recuperacaoCredito.ValorTermoCelebrado = recuperacaoCredito.DividasAtivasValidas.Sum(d => d.ValorTotalDevido);
            recuperacaoCredito.ValorTotalJuros += recuperacaoCredito.ValorTotalJurosTermo;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).All(g => g.Exercicio == criterioCobranca.AnoReferencia));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Uma_Recuperação_De_Crédito_De_Dívida_Ativa_A_Somatória_Das_Guias_Que_Não_Tem_O_Campo_AcrescimoDecrescimoID_Preenchido_Deve_Ser_A_Soma_Do_Valor_Total_Atualizado_Das_Dívidas_Ativas()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(recuperacaoCredito.DividasAtivasValidas.Sum(d => d.ValorAtualizado), recuperacaoCredito.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => !g.AcrescimoDecrescimoID.HasValue).Select(x => x.Valor).DefaultIfEmpty(0).Sum());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Uma_Recuperação_De_Crédito_De_Dívida_Ativa_A_Somatória_Das_Guias_Que_Não_Tem_O_Campo_AcrescimoDecrescimoID_Preenchido_Deve_Ser_A_Soma_Do_Valor_Total_De_Juros_De_Mora_Das_Dívidas_Ativas_Com_Desconto()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValida();
            var valorJurosMora = recuperacaoCredito.DividasAtivasValidas.Sum(d => d.ValorJurosMora);
            var valorJurosMoraComDesconto = CalcularValorDescontoJurosMora(valorJurosMora, QuantidadeDeParcelas);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(valorJurosMoraComDesconto, recuperacaoCredito.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => g.AcrescimoDecrescimoID.HasValue).Select(x => x.Valor - (x.ValorDesconto ?? 0)).DefaultIfEmpty(0).Sum());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Uma_Recuperação_De_Crédito_De_Dívida_Ativa_O_Valor_Do_Título_Deve_Ser_A_Soma_Do_Valor_Atualizado_Com_O_Valor_Total_De_Juros_De_Mora_Das_Dívidas_Ativas()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValida();
            var valorTotal = recuperacaoCredito.DividasAtivasValidas.Sum(d => d.ValorTotalDevido);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(valorTotal, recuperacaoCredito.Titulo.Valor);
            Assert.AreEqual(valorTotal, recuperacaoCredito.Titulo.Saldo);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Uma_Recuperação_De_Crédito_De_Dívida_Ativa_Que_Esteja_Sendo_Cobrada_Por_Termo_De_Confissão_A_Somatória_Das_Guias_Que_Não_Tem_O_Campo_AcrescimoDecrescimoID_Preenchido_Deve_Ser_O_Valor_Devido_Da_Recuperação_De_Crédito()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaTermoConfissaoValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(recuperacaoCredito.DividasAtivasValidas.Sum(d => d.ValorAtualizado), recuperacaoCredito.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => !g.AcrescimoDecrescimoID.HasValue).Select(x => x.Valor).DefaultIfEmpty(0).Sum());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Uma_Recuperação_De_Crédito_De_Dívida_Ativa_Que_Esteja_Sendo_Cobrada_Por_Termo_De_Confissão_A_Somatória_Das_Guias_Que_Tem_O_Campo_AcrescimoDecrescimoID_Preenchido_Deve_Ser_O_Valor_Total_De_Juros_Da_Recuperação_De_Crédito_Com_Desconto()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaTermoConfissaoValida();
            var valorJurosMora = recuperacaoCredito.ValorTotalJuros ?? 0;
            var valorJurosMoraComDesconto = CalcularValorDescontoJurosMora(valorJurosMora, QuantidadeDeParcelas);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(valorJurosMoraComDesconto, recuperacaoCredito.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => g.AcrescimoDecrescimoID.HasValue).Select(x => x.Valor - (x.ValorDesconto ?? 0)).DefaultIfEmpty(0).Sum());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Uma_Recuperação_De_Crédito_De_Dívida_Ativa_Que_Esteja_Sendo_Cobrada_Por_Termo_De_Confissão_O_Valor_Do_Título_Deve_Ser_O_Valor_Devido_Somado_Com_O_Valor_Total_de_Juros_Da_Recuperação_De_Crédito()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaTermoConfissaoValida();
            var valorTotal = decimal.Round((recuperacaoCredito.ValorDevido ?? 0) + (recuperacaoCredito.ValorTotalJuros ?? 0), 2);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(valorTotal, recuperacaoCredito.Titulo.Valor);
            Assert.AreEqual(valorTotal, recuperacaoCredito.Titulo.Saldo);
        }

        private RecuperacaoCredito RecuperacaoCreditoDividaAtivaValida()
        {
            var recuperacaoCredito = RecuperacaoCreditoValida();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Dívida_Ativa;
            var dividaAtiva = RecuperacaoCreditoDividaAtivaBuilder
                .CriarUmaNovaRecuperacaoCreditoDividaAtiva()
                .ComFaseDividaAtiva(EFaseDividaAtiva.Administrativa)
                .ComTipoCobrancaDividaAtiva(ETipoCobrancaDividaAtivaRecuperacaoCredito.Carta_de_Cobrança)
                .ComTipoProcessoDividaAtiva(ETipoProcessoDividaAtiva.Anuidade)
                .ComNumeroProcesso($"{_dataLimiteDebito.Year}{Guid.NewGuid().GetHashCode()}")
                .ComSituacao(ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA)
                .ComValorInicialDevido(500)
                .ComValorAtualizado(5000)
                .ComValorJurosMora(100)
                .ComValorTotalDevido(5000 + 100)
                .ComAno(_dataLimiteDebito.Year)
                .Criar();
            recuperacaoCredito.DividasAtivas.Add(dividaAtiva);
            recuperacaoCredito.ValorDevido = recuperacaoCredito.DividasAtivasValidas.Sum(d => d.ValorAtualizado);
            recuperacaoCredito.ValorTotalJuros = recuperacaoCredito.DividasAtivasValidas.Sum(d => d.ValorJurosMora);
            return recuperacaoCredito;
        }
        private RecuperacaoCredito RecuperacaoCreditoDividaAtivaTermoConfissaoValida()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValida();
            recuperacaoCredito.ValorTermoCelebrado = recuperacaoCredito.DividasAtivasValidas.Sum(d => d.ValorTotalDevido);
            recuperacaoCredito.ValorTotalJurosTermo = 3;
            recuperacaoCredito.ValorTotalJuros += recuperacaoCredito.ValorTotalJurosTermo;
            return recuperacaoCredito;
        }
    }
}