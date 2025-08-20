namespace Test.Logic.Modules.Service.RecuperacaoCredito.Passo2
{
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Financeiro;
    using Builders.Financeiro.Anuidade.Empresa;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Builders.Financeiro.Boleto;
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaRecuperacaoCreditoServiceTest
    {
        [Test]
        public void Dado_Salvar_Dados_Passo_2_De_Uma_Recuperação_De_Crédito_De_Anuidade_Em_Que_O_Critério_De_Cobrança_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Salvar_Dados_Passo_2()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeProfissionalValidaParaSalvarPasso2();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()));

            recuperacaoCredito = _service.SalvarDadosPasso2(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_De_Uma_Recuperação_De_Crédito_De_Anuidade_Profissional_Em_Que_O_Profissional_Não_Tenha_Pago_Nenhum_Valor_O_Valor_Devido_Da_Anuidade_Deve_Ser_O_Valor_Da_Anuidade_Do_Exercício()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeProfissionalValidaParaSalvarPasso2();
            var criterioCobranca = CriterioCobrancaAnuidadeProfissional();
            var valorDevido = criterioCobranca.Valor ?? 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            recuperacaoCredito = _service.SalvarDadosPasso2(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorDevido.HasValue && a.ValorDevido > 0));
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorDevido == valorDevido));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_De_Uma_Recuperação_De_Crédito_De_Anuidade_Profissional_Em_Que_O_Profissional_Não_Tenha_Pago_Nenhum_Valor_E_O_Mesmo_Possua_Desconto_90_Porcento_Posterior_Ao_Exercício_Cobrado_O_Valor_Devido_Da_Anuidade_Deve_Ser_O_Valor_Da_Anuidade_Do_Exercício()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeProfissionalValidaParaSalvarPasso2();
            ((ProfissionalSistema)recuperacaoCredito.Pessoa).DataInicioDesconto = Today;
            var criterioCobranca = CriterioCobrancaAnuidadeProfissional();
            var valorDevido = criterioCobranca.Valor ?? 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            recuperacaoCredito = _service.SalvarDadosPasso2(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorDevido.HasValue && a.ValorDevido > 0));
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorDevido == valorDevido));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_De_Uma_Recuperação_De_Crédito_De_Anuidade_Profissional_Em_Que_O_Profissional_Não_Tenha_Pago_Nenhum_Valor_E_O_Mesmo_Possua_Desconto_90_Porcento_Para_O_Exercício_Cobrado_O_Valor_Devido_Da_Anuidade_Deve_Ser_O_Valor_Da_Anuidade_Do_Exercício_Com_90_Porcento_De_Desconto()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeProfissionalValidaParaSalvarPasso2();
            ((ProfissionalSistema)recuperacaoCredito.Pessoa).DataInicioDesconto = new DateTime(recuperacaoCredito.Anuidades.First().ObterAno() - 1, Today.Month, 1);
            var criterioCobranca = CriterioCobrancaAnuidadeProfissional();
            var valorDevido = criterioCobranca.Valor ?? 0;
            valorDevido = decimal.Round(valorDevido - valorDevido * 90 / 100, 2);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            recuperacaoCredito = _service.SalvarDadosPasso2(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorDevido.HasValue && a.ValorDevido > 0));
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorDevido == valorDevido));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_De_Uma_Recuperação_De_Crédito_De_Anuidade_Profissional_O_Valor_da_Multa_Da_Anuidade_Deve_Ser_20_Porcento_Do_Valor_Devido()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeProfissionalValidaParaSalvarPasso2();
            var criterioCobranca = CriterioCobrancaAnuidadeProfissional();
            var valorDevido = criterioCobranca.Valor ?? 0;
            var valorMulta = CalcularValorMulta20PorCento(valorDevido);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            recuperacaoCredito = _service.SalvarDadosPasso2(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorMulta.HasValue && a.ValorMulta > 0));
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorMulta == valorMulta));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_De_Uma_Recuperação_De_Crédito_De_Anuidade_Profissional_Em_Que_O_Profissional_Não_Tenha_Pago_Nenhum_Valor_O_Valor_Total_Devido_Da_Anuidade_Deve_Ser_O_Valor_Devido_Somado_Com_O_Valor_Da_Multa()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeProfissionalValidaParaSalvarPasso2();
            var criterioCobranca = CriterioCobrancaAnuidadeProfissional();
            var valorDevido = criterioCobranca.Valor ?? 0;
            var valorMulta = CalcularValorMulta20PorCento(valorDevido);
            var valorTotalDevido = decimal.Round(valorDevido + valorMulta, 2);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            recuperacaoCredito = _service.SalvarDadosPasso2(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorTotalDevido.HasValue && a.ValorTotalDevido > 0));
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorTotalDevido == valorTotalDevido));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_De_Uma_Recuperação_De_Crédito_De_Anuidade_Profissional_Em_Que_O_Profissional_Tenha_Pago_Nenhum_Valor_O_Valor_Total_Devido_Da_Anuidade_Deve_Ser_O_Valor_Devido_Somado_Com_O_Valor_Da_Multa_Menos_O_Valor_Pago()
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

            recuperacaoCredito = _service.SalvarDadosPasso2(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorTotalDevido.HasValue && a.ValorTotalDevido > 0));
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorTotalDevido == valorTotalDevido));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_De_Uma_Recuperação_De_Crédito_De_Anuidade_Empresa_Em_Que_A_Empresa_Não_Tenha_Pago_Nenhum_Valor_O_Valor_Devido_Da_Anuidade_Deve_Ser_O_Valor_Da_Anuidade_Do_Exercício()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeEmpresaValidaParaSalvarPasso2();
            var criterioCobranca = CriterioCobrancaAnuidadeEmpresa();
            var valorDevido = criterioCobranca.ObterValorPelaFaixa(((EmpresaSistema)recuperacaoCredito.Pessoa).CapitalSocialAnuidade);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            recuperacaoCredito = _service.SalvarDadosPasso2(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorDevido.HasValue && a.ValorDevido > 0));
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorDevido == valorDevido));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_De_Uma_Recuperação_De_Crédito_De_Anuidade_Empresa_Em_Que_A_Empresa_Não_Tenha_Pago_Nenhum_Valor_E_A_Mesma_Possua_Desconto_50_Porcento_O_Valor_Devido_Da_Anuidade_Deve_Ser_O_Valor_Da_Anuidade_Do_Exercício_Com_50_Porcento_De_Desconto()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeEmpresaValidaParaSalvarPasso2();
            ((EmpresaSistema)recuperacaoCredito.Pessoa).EhMatriz = true;
            ((EmpresaSistema)recuperacaoCredito.Pessoa).UnidadeFederativaCartorioJuntaID = EUF.AL;
            var criterioCobranca = CriterioCobrancaAnuidadeEmpresa();
            var valorDevido = decimal.Round(criterioCobranca.ObterValorPelaFaixa(((EmpresaSistema)recuperacaoCredito.Pessoa).CapitalSocialAnuidade) / 2, 2);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            recuperacaoCredito = _service.SalvarDadosPasso2(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorDevido.HasValue && a.ValorDevido > 0));
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorDevido == valorDevido));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_De_Uma_Recuperação_De_Crédito_De_Anuidade_Empresa_O_Valor_da_Multa_Da_Anuidade_Deve_Ser_20_Porcento_Do_Valor_Devido()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeEmpresaValidaParaSalvarPasso2();
            var criterioCobranca = CriterioCobrancaAnuidadeEmpresa();
            var valorDevido = criterioCobranca.ObterValorPelaFaixa(((EmpresaSistema)recuperacaoCredito.Pessoa).CapitalSocialAnuidade);
            var valorMulta = CalcularValorMulta20PorCento(valorDevido);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            recuperacaoCredito = _service.SalvarDadosPasso2(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorMulta.HasValue && a.ValorMulta > 0));
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorMulta == valorMulta));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_De_Uma_Recuperação_De_Crédito_De_Anuidade_Empresa_Em_Que_A_Empresa_Não_Tenha_Pago_Nenhum_Valor_O_Valor_Total_Devido_Da_Anuidade_Deve_Ser_O_Valor_Devido_Somado_Com_O_Valor_Da_Multa()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeEmpresaValidaParaSalvarPasso2();
            var criterioCobranca = CriterioCobrancaAnuidadeEmpresa();
            var valorDevido = criterioCobranca.ObterValorPelaFaixa(((EmpresaSistema)recuperacaoCredito.Pessoa).CapitalSocialAnuidade);
            var valorMulta = CalcularValorMulta20PorCento(valorDevido);
            var valorTotalDevido = decimal.Round(valorDevido + valorMulta, 2);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            recuperacaoCredito = _service.SalvarDadosPasso2(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorTotalDevido.HasValue && a.ValorTotalDevido > 0));
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorTotalDevido == valorTotalDevido));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_De_Uma_Recuperação_De_Crédito_De_Anuidade_Empresa_Em_Que_A_Empresa_Tenha_Pago_Nenhum_Valor_O_Valor_Total_Devido_Da_Anuidade_Deve_Ser_O_Valor_Devido_Somado_Com_O_Valor_Da_Multa_Menos_O_Valor_Pago()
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

            recuperacaoCredito = _service.SalvarDadosPasso2(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorTotalDevido.HasValue && a.ValorTotalDevido > 0));
            Assert.True(recuperacaoCredito.AnuidadesAtivas.All(a => a.ValorTotalDevido == valorTotalDevido));
        }

        private RecuperacaoCredito RecuperacaoCreditoAnuidadeProfissionalValidaParaSalvarPasso2()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("99999999999")
                .ComNome("Devedor Teste")
                .ComPessoaID(Guid.NewGuid().GetHashCode())
                .ComEnderecoDeCorrespondecia()
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .ComUsuario()
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(pessoaFisica)
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(_dataLimiteDebito.Year)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(Guid.NewGuid().GetHashCode())
                .ComDataVencimento(_dataLimiteDebito.AddDays(-10))
                .ComValor(500)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pessoa)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(Guid.NewGuid().GetHashCode())
                .ComNumeroDeParcela(1)
                .ComBoleto(boleto)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComValor(boleto.Valor)
                .ComDataVencimento(boleto.DataVencimento)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boleto.DataVencimento)
                .ComValor(boleto.Valor)
                .ComSaldo(boleto.Valor)
                .ComPessoa(pessoa)
                .AdicionarGuia(guia)
                .Criar();
            var anuidadeProfissional = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAno(_dataLimiteDebito.Year)
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTitulo(titulo)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            titulo.AnuidadesProfissional.Add(anuidadeProfissional);
            var anuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComRecuperacaoCreditoAnuidadeID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComAnuidadeProfissional(anuidadeProfissional)
                .Criar();
            var recuperacaoCredito = RecuperacaoCreditoValida();
            recuperacaoCredito.Pessoa = profissionalSistema;
            recuperacaoCredito.PessoaID = profissionalSistema.PessoaID;
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;
            recuperacaoCredito.Anuidades.Add(anuidade);
            return recuperacaoCredito;
        }
        private RecuperacaoCredito RecuperacaoCreditoAnuidadeEmpresaValidaParaSalvarPasso2()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComCnpj("99999999999999")
                .ComNome("Devedor Teste")
                .ComPessoaID(Guid.NewGuid().GetHashCode())
                .ComEnderecoDeCorrespondencia()
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(_dataLimiteDebito.Year)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(Guid.NewGuid().GetHashCode())
                .ComDataVencimento(_dataLimiteDebito.AddDays(-10))
                .ComValor(500)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(empresaSistema)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(Guid.NewGuid().GetHashCode())
                .ComNumeroDeParcela(1)
                .ComBoleto(boleto)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComValor(boleto.Valor)
                .ComDataVencimento(boleto.DataVencimento)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boleto.DataVencimento)
                .ComValor(boleto.Valor)
                .ComSaldo(boleto.Valor)
                .ComPessoa(empresaSistema)
                .AdicionarGuia(guia)
                .Criar();
            var anuidadeEmpresa = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAno(_dataLimiteDebito.Year)
                .ComAnuidadeEmpresaID(Guid.NewGuid().GetHashCode())
                .ComTitulo(titulo)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            titulo.AnuidadesEmpresa.Add(anuidadeEmpresa);
            var anuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComRecuperacaoCreditoAnuidadeID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComAnuidadeEmpresa(anuidadeEmpresa)
                .Criar();
            var recuperacaoCredito = RecuperacaoCreditoValida();
            recuperacaoCredito.Pessoa = empresaSistema;
            recuperacaoCredito.PessoaID = empresaSistema.PessoaID;
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;
            recuperacaoCredito.Anuidades.Add(anuidade);
            return recuperacaoCredito;
        }
        private CriterioCobranca CriterioCobrancaAnuidadeProfissional()
        {
            var valorAnuidade = 600;
            return CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComAnoReferencia(Today.Year)
                .ComSituacao(ESituacao.ATIVO)
                .ComValor(valorAnuidade)
                .AnuidadeProfissionalSistema(Today.Year, valorAnuidade,1)
                .Criar();
        }
        private CriterioCobranca CriterioCobrancaAnuidadeEmpresa()
        {
            return CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComAnoReferencia(Today.Year)
                .ComSituacao(ESituacao.ATIVO)
                .AnuidadeEmpresaSistema(Today.Year, new decimal(509.91), new decimal(1019.83), new decimal(1529.75), new decimal(2039.65), new decimal(2549.58), new decimal(3059.48), new decimal(4079.29))
                .Criar();
        }
        private Titulo AtribuirPagamentoTituloAnuidade(Titulo titulo)
        {
            var tituloMovimentoGuiaParc1 = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComValor(titulo.ObterGuiasAtivasPorParcela(1).First().Boleto.Valor / 2)
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .ComTitulo(titulo)
                .ComGuia(titulo.ObterGuiasAtivasPorParcela(1).First())
                .Criar();
            titulo.ObterGuiasAtivasPorParcela(1).First().Movimentos.Add(tituloMovimentoGuiaParc1);
            titulo.Movimentos.Add(tituloMovimentoGuiaParc1);
            titulo.Saldo -= tituloMovimentoGuiaParc1.Valor;
            return titulo;
        }
        private decimal CalcularValorMulta20PorCento(decimal valorDevido)
        {
            return decimal.Round(valorDevido / 100 * 20, 2);
        }
    }
}