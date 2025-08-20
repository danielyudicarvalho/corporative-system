namespace Test.Logic.Modules.Service.RecuperacaoCredito.Passo2
{
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using Builders.Financeiro;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaRecuperacaoCreditoServiceTest
    {
        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Em_Que_A_Recuperação_De_Crédito_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Salvar_Dados_Passo_2_Termo_Confissão()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            var recuperacaoCredito = _service.SalvarDadosPasso2TermoConfissao(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_De_Uma_Recuperação_De_Crédito_De_Processo_AI_Em_Que_O_Processo_Já_Esteja_Sendo_Utilizado_Por_Outra_RC_Ativa_Não_Deve_Permitir_Salvar_Dados_Passo_2_Termo_Confissão()
        {
            var receuperacaoCredito = RecuperacaoCreditoValida();
            receuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(receuperacaoCredito);
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(true);
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(_dataLimiteDebito, Today));

            var recuperacaoCredito = _service.SalvarDadosPasso2TermoConfissao(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_De_Uma_Recuperação_De_Crédito_De_Anuidade_Profissional_Em_Que_O_Profissional_Não_Tenha_Pago_Nenhum_Valor_O_Valor_Devido_Da_Anuidade_Deve_Ser_O_Valor_Da_Anuidade_Do_Exercício()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeProfissionalValidaParaSalvarPasso2();
            var criterioCobranca = CriterioCobrancaAnuidadeProfissional();
            var valorDevido = criterioCobranca.Valor ?? 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(_dataLimiteDebito, Today));

            recuperacaoCredito = _service.SalvarDadosPasso2TermoConfissao(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorDevido.HasValue && a.ValorDevido > 0));
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorDevido == valorDevido));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_De_Uma_Recuperação_De_Crédito_De_Anuidade_Profissional_O_Valor_da_Multa_Da_Anuidade_Deve_Ser_20_Porcento_Do_Valor_Devido()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeProfissionalValidaParaSalvarPasso2();
            var criterioCobranca = CriterioCobrancaAnuidadeProfissional();
            var valorDevido = criterioCobranca.Valor ?? 0;
            var valorMulta = CalcularValorMulta20PorCento(valorDevido);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(_dataLimiteDebito, Today));

            recuperacaoCredito = _service.SalvarDadosPasso2TermoConfissao(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorMulta.HasValue && a.ValorMulta > 0));
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorMulta == valorMulta));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_De_Uma_Recuperação_De_Crédito_De_Anuidade_Profissional_Em_Que_O_Profissional_Não_Tenha_Pago_Nenhum_Valor_O_Valor_Total_Devido_Da_Anuidade_Deve_Ser_O_Valor_Devido_Somado_Com_O_Valor_Da_Multa()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeProfissionalValidaParaSalvarPasso2();
            var criterioCobranca = CriterioCobrancaAnuidadeProfissional();
            var valorDevido = criterioCobranca.Valor ?? 0;
            var valorMulta = CalcularValorMulta20PorCento(valorDevido);
            var valorTotalDevido = decimal.Round(valorDevido + valorMulta, 2);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(_dataLimiteDebito, Today));

            recuperacaoCredito = _service.SalvarDadosPasso2TermoConfissao(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorTotalDevido.HasValue && a.ValorTotalDevido > 0));
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorTotalDevido == valorTotalDevido));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_De_Uma_Recuperação_De_Crédito_De_Anuidade_Profissional_Em_Que_O_Profissional_Tenha_Pago_Nenhum_Valor_O_Valor_Total_Devido_Da_Anuidade_Deve_Ser_O_Valor_Devido_Somado_Com_O_Valor_Da_Multa_Menos_O_Valor_Pago()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeProfissionalValidaParaSalvarPasso2();
            recuperacaoCredito.AnuidadesAtivas.Last().AnuidadeProfissional.Titulo = AtribuirPagamentoTituloAnuidade(recuperacaoCredito.AnuidadesAtivas.Last().AnuidadeProfissional.Titulo);
            var criterioCobranca = CriterioCobrancaAnuidadeProfissional();
            var valorDevido = criterioCobranca.Valor ?? 0;
            var valorMulta = CalcularValorMulta20PorCento(valorDevido);
            var valorTotalDevido = decimal.Round(valorDevido + valorMulta - recuperacaoCredito.AnuidadesAtivas.Last().ObterValorPago(), 2);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(_dataLimiteDebito, Today));

            recuperacaoCredito = _service.SalvarDadosPasso2TermoConfissao(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorTotalDevido.HasValue && a.ValorTotalDevido > 0));
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorTotalDevido == valorTotalDevido));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_De_Uma_Recuperação_De_Crédito_De_Anuidade_Empresa_Em_Que_A_Empresa_Não_Tenha_Pago_Nenhum_Valor_O_Valor_Devido_Da_Anuidade_Deve_Ser_O_Valor_Da_Anuidade_Do_Exercício()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeEmpresaValidaParaSalvarPasso2();
            var criterioCobranca = CriterioCobrancaAnuidadeEmpresa();
            var valorDevido = criterioCobranca.ObterValorPelaFaixa(((EmpresaSistema)recuperacaoCredito.Pessoa).CapitalSocialAnuidade);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(_dataLimiteDebito, Today));

            recuperacaoCredito = _service.SalvarDadosPasso2TermoConfissao(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorDevido.HasValue && a.ValorDevido > 0));
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorDevido == valorDevido));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_De_Uma_Recuperação_De_Crédito_De_Anuidade_Empresa_O_Valor_da_Multa_Da_Anuidade_Deve_Ser_20_Porcento_Do_Valor_Devido()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeEmpresaValidaParaSalvarPasso2();
            var criterioCobranca = CriterioCobrancaAnuidadeEmpresa();
            var valorDevido = criterioCobranca.ObterValorPelaFaixa(((EmpresaSistema)recuperacaoCredito.Pessoa).CapitalSocialAnuidade);
            var valorMulta = CalcularValorMulta20PorCento(valorDevido);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(_dataLimiteDebito, Today));

            recuperacaoCredito = _service.SalvarDadosPasso2TermoConfissao(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorMulta.HasValue && a.ValorMulta > 0));
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorMulta == valorMulta));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_De_Uma_Recuperação_De_Crédito_De_Anuidade_Empresa_Em_Que_A_Empresa_Não_Tenha_Pago_Nenhum_Valor_O_Valor_Total_Devido_Da_Anuidade_Deve_Ser_O_Valor_Devido_Somado_Com_O_Valor_Da_Multa()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeEmpresaValidaParaSalvarPasso2();
            var criterioCobranca = CriterioCobrancaAnuidadeEmpresa();
            var valorDevido = criterioCobranca.ObterValorPelaFaixa(((EmpresaSistema)recuperacaoCredito.Pessoa).CapitalSocialAnuidade);
            var valorMulta = CalcularValorMulta20PorCento(valorDevido);
            var valorTotalDevido = decimal.Round(valorDevido + valorMulta, 2);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(_dataLimiteDebito, Today));

            recuperacaoCredito = _service.SalvarDadosPasso2TermoConfissao(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorTotalDevido.HasValue && a.ValorTotalDevido > 0));
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorTotalDevido == valorTotalDevido));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_De_Uma_Recuperação_De_Crédito_De_Anuidade_Empresa_Em_Que_A_Empresa_Tenha_Pago_Nenhum_Valor_O_Valor_Total_Devido_Da_Anuidade_Deve_Ser_O_Valor_Devido_Somado_Com_O_Valor_Da_Multa_Menos_O_Valor_Pago()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeEmpresaValidaParaSalvarPasso2();
            recuperacaoCredito.AnuidadesAtivas.Last().AnuidadeEmpresa.Titulo = AtribuirPagamentoTituloAnuidade(recuperacaoCredito.AnuidadesAtivas.Last().AnuidadeEmpresa.Titulo);
            var criterioCobranca = CriterioCobrancaAnuidadeEmpresa();
            var valorDevido = criterioCobranca.ObterValorPelaFaixa(((EmpresaSistema)recuperacaoCredito.Pessoa).CapitalSocialAnuidade);
            var valorMulta = CalcularValorMulta20PorCento(valorDevido);
            var valorTotalDevido = decimal.Round(valorDevido + valorMulta - recuperacaoCredito.AnuidadesAtivas.Last().ObterValorPago(), 2);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(_dataLimiteDebito, Today));

            recuperacaoCredito = _service.SalvarDadosPasso2TermoConfissao(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorTotalDevido.HasValue && a.ValorTotalDevido > 0));
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorTotalDevido == valorTotalDevido));
        }
    }
}