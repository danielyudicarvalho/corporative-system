namespace Test.Logic.Modules.Service.RecuperacaoCredito.Passo3
{
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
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
        public void Dado_Salvar_Dados_Passo_3_De_Uma_Recuperação_De_Crédito_De_Anuidade_Em_Que_O_Critério_De_Cobrança_Não_Possua_Acréscimo_De_Juros_Não_Deve_Permitir_Salvar_Dados_Passo_3()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeValida();
            var criterioCobranca = CriterioCobrancaValido();
            criterioCobranca.AcrescimosDecrescimos.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Uma_Recuperação_De_Crédito_De_Anuidade_Em_Que_A_Recuperação_De_Crédito_Possua_Somente_Uma_Anuidade_O_Campo_Exercício_Das_Guias_Devem_Corresponder_Ao_Ano_Da_Anuidade()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).All(g => g.Exercicio == recuperacaoCredito.AnuidadesAtivas.First().ObterAno()));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Uma_Recuperação_De_Crédito_De_Anuidade_Em_Que_A_Recuperação_De_Crédito_Possua_Mais_De_Uma_Anuidade_O_Campo_Exercício_Das_Guias_Devem_Corresponder_Aos_Anos_Das_Anuidades()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeValida();
            var criterioCobranca = CriterioCobrancaValido();
            var anuidadeProfissional = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAno(_dataLimiteDebito.Year - 1)
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            const int valorDevido = 5000;
            const int valorMulta = 120;
            const int valorPago = 10;
            var valorTotalDevido = decimal.Round(valorDevido + valorMulta - valorPago, 2);
            var anuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComRecuperacaoCreditoAnuidadeID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComValorDevido(valorDevido)
                .ComValorMulta(valorMulta)
                .ComValorTotalDevido(valorTotalDevido)
                .ComAnuidadeProfissional(anuidadeProfissional)
                .Criar();
            recuperacaoCredito.Anuidades.Add(anuidade);
            recuperacaoCredito.ValorDevido = recuperacaoCredito.AnuidadesAtivas.Sum(a => a.ValorDevido + a.ValorMulta);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(d => recuperacaoCredito.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Any(g => g.Exercicio == d.ObterAno())));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Uma_Recuperação_De_Crédito_De_Anuidade_A_Somatória_Das_Guias_Que_Não_Tem_O_Campo_AcrescimoDecrescimoID_Preenchido_Deve_Ser_A_Soma_Do_Valor_Total_Devido_Menos_O_Valor_Da_Multa_Das_Anuidades()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeValida();
            var valorEsperado = recuperacaoCredito.AnuidadesAtivas.Sum(d => (d.ValorTotalDevido ?? 0) - (d.ValorMulta ?? 0));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(valorEsperado, recuperacaoCredito.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => !g.AcrescimoDecrescimoID.HasValue).Select(x => x.Valor).DefaultIfEmpty(0).Sum());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Uma_Recuperação_De_Crédito_De_Anuidade_A_Somatória_Das_Guias_Que_Não_Tem_O_Campo_AcrescimoDecrescimoID_Preenchido_Deve_Ser_A_Soma_Do_Valor_Da_Multa_Das_Anuidades()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(recuperacaoCredito.AnuidadesAtivas.Sum(d => d.ValorMulta ?? 0), recuperacaoCredito.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => g.AcrescimoDecrescimoID.HasValue).Select(x => x.Valor).DefaultIfEmpty(0).Sum());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Uma_Recuperação_De_Crédito_De_Anuidade_O_Valor_Do_Título_Deve_Ser_A_Soma_Do_Valor_Total_Das_Anuidades()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeValida();
            var valorTotal = recuperacaoCredito.AnuidadesAtivas.Sum(d => d.ValorTotalDevido ?? 0);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(valorTotal, recuperacaoCredito.Titulo.Valor);
            Assert.AreEqual(valorTotal, recuperacaoCredito.Titulo.Saldo);
        }

        private RecuperacaoCredito RecuperacaoCreditoAnuidadeValida()
        {
            var recuperacaoCredito = RecuperacaoCreditoValida();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(Guid.NewGuid().GetHashCode())
                .ComCpfCnpj("99999999999")
                .ComNome("Pessoa")
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .ComUsuario()
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(pessoaFisica)
                .Criar();
            var anuidadeProfissional = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAno(_dataLimiteDebito.Year)
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            const int valorDevido = 5000;
            const int valorMulta = 120;
            const int valorPago = 10;
            var valorTotalDevido = decimal.Round(valorDevido + valorMulta - valorPago, 2);
            var anuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComRecuperacaoCreditoAnuidadeID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComValorDevido(valorDevido)
                .ComValorMulta(valorMulta)
                .ComValorPago(valorPago)
                .ComValorTotalDevido(valorTotalDevido)
                .ComAnuidadeProfissional(anuidadeProfissional)
                .Criar();
            recuperacaoCredito.Pessoa = profissionalSistema;
            anuidade.RecuperacaoCredito = recuperacaoCredito;
            anuidade.RecuperacaoCreditoID = recuperacaoCredito.RecuperacaoCreditoID;
            recuperacaoCredito.Anuidades.Add(anuidade);
            recuperacaoCredito.ValorDevido = recuperacaoCredito.AnuidadesAtivas.Sum(a => a.ValorDevido + a.ValorMulta);
            return recuperacaoCredito;
        }
    }
}