namespace Test.Logic.Modules.Service.Anuidade
{
    using Builders.Anuidade.Cobranca;
    using Builders.Atendimento.Processo;
    using Builders.Atendimento.Solicitacao;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Financeiro;
    using Builders.Financeiro.Anuidade;
    using Builders.Financeiro.Boleto;
    using FluentDateTime;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Atendimento;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade;
    using global::Domain.Logic.Services.Anuidade;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class ParcelarAnuidadeTest : AnuidadeTestBase
    {
        private readonly IParcelarAnuidadeServiceTest _parcelarAnuidadeService;
        private const int QuantidadeDeParcelasEmJaneiro = 6;
        private const int QuantidadeDeParcelasEmFevereiro = 5;

        public ParcelarAnuidadeTest()
        {
            _parcelarAnuidadeService = new ParcelarAnuidadeService(RepositorioTituloFinanceiro.Object, BoletoService, AnuidadeProfissionalService, AnuidadeEmpresaService, InpcService.Object, RepositorioFeriado.Object);
        }

        [Test]
        public void Dado_Parcelar_Anuidade_Em_Que_O_Título_Financeiro_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(0)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, Today, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Anuidade_Cancelada_Não_Deve_Parcelar()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            anuidade.AnuidadesProfissional.First().SituacaoValorID = ESituacaoAnuidade.CANCELADA;
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, Today, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Parcelamento_E_Nao_Informar_A_Quantidade_De_Parcelas()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(0)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, Today, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Parcelamento_E_A_Quantidade_De_Parcelas_Informadas_For_Igual_Ao_Parcelamento_Existente_Retornar_Quebra_De_Regra()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            anuidade.TotalParcelas = QuantidadeDeParcelasEmJaneiro;
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, Today, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Anuidade_Com_Saldo_Menor_Ou_Igual_A_Zero_Não_Deve_Parcelar()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            anuidade.Saldo = 0;
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, Today, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Anuidade_Com_Movimentacao_De_Pagamento_Não_Deve_Parcelar()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            anuidade.Movimentos.Add(new TituloMovimento { Valor = ValorAnuidadeSuperior });
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, Today, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Anuidade_Gerada_Sem_Solicitacao_Apos_Janeiro_Nao_Deve_Parcelar()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            anuidade.ServicoID = 1;
            anuidade.DataCadastro = new DateTime(ExercicioGeracaoAnuidade, (int)EMes.FEVEREIRO, 1);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, Today, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Anuidade_Gerada_Por_Solicitacao_Apos_Janeiro_Deve_Parcelar()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            anuidade.DataCadastro = new DateTime(ExercicioGeracaoAnuidade, (int)EMes.FEVEREIRO, 1);
            var votacao = new VotacaoProcesso
            {
                AreaResponsavelProcesso = new AreaResponsavelProcesso { SituacaoValorID = ESituacaoAreaResponsavelProcessoAtendimento.DEFERIDO },
                ExecutouRotina = true,
                DataExecucao = new DateTime(Today.Year - 1, (int)EMes.FEVEREIRO, 1)
            };
            var processo = ProcessoBuilder
                .CriarUmNovoProcesso()
                .AdicionarVotacao(votacao)
                .Criar();
            var solitacao = SolicitacaoBuilder
                .CriarUmaNovaSolicitacao()
                .ComPessoaID(anuidade.PessoaID)
                .ComProcesso(processo)
                .ComServicoID((int)EServicoAnuidadePessoaFisica.Registro)
                .Criar();
            anuidade.Solicitacoes.Add(solitacao);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, Today, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Anuidade_Gerada_Por_Solicitacao_Que_Não_Sejam_De_Registro_Ou_Reabilitacao_De_Registro_Não_Deve_Parcelar()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            anuidade.ServicoID = (int)EServicoAnuidadePessoaFisica.Interrupção_de_Registro;
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, Today, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Anuidade_E_O_Periodo_For_Apos_Marco_Não_Deve_Parcelar()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            anuidade.DataVencimento = new DateTime(ExercicioGeracaoAnuidade, (int)EMes.MARÇO, 1).LastDayOfMonth();
            anuidade.Guias.ToList().ForEach(guia =>
            {
                var acrescimoDecrescimo = AcrescimoDecrescimoBuilder
                    .CriarUmNovoAcrescimoDecrescimo()
                    .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa)
                    .ComDataInicio(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.ABRIL, 1))
                    .ComDataFim(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.DEZEMBRO, 1).LastDayOfMonth())
                    .Criar();
                guia.CriterioCobranca.AcrescimosDecrescimos.Add(acrescimoDecrescimo);
            });
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Anuidade_De_Renegociação_Que_Não_Tenha_O_Exercício_Atual_Na_Renegociacao_Não_Deve_Parcelar()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComEnderecoDeCorrespondencia()
                .Criar();
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComDescricao("Tipo Critério Cobrança")
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobrancaAnuidade.Anuidade_PF________Nível_Superior)
                .Criar();
            var contaCredito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("123456")
                .ComPlanoContasContabilID(1)
                .ComCodigoResumido("123")
                .ComNomeConta("Conta Crédito")
                .Criar();
            var contaDebito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("12345678")
                .ComPlanoContasContabilID(10)
                .ComCodigoResumido("1234")
                .ComNomeConta("Conta Débito")
                .Criar();
            var grupoParticionamento = GrupoParticionamentoBuilder
                .CriarUmNovoGrupoParticionamento()
                .ComNome("Grupo Particionamento")
                .ComGrupoParticionamentoID(1)
                .Criar();
            var naturezaFinanceira = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComNaturezaFinanceiraID(1)
                .ComCreditoPlanoContasContabil(contaCredito)
                .ComDebitoPlanoContasContabil(contaDebito)
                .ComCreditoPlanoContasContabilOrcamentario(contaCredito)
                .ComDebitoPlanoContasContabilOrcamentario(contaDebito)
                .ComSituacao(ESituacao.ATIVO)
                .ComNaturezaFinanceira(ENaturezaFinanceiraValor.Receita)
                .ComGrupoParticionamento(grupoParticionamento)
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComQuantidadeMaximaParcelamento(QuantidadeDeParcelasEmJaneiro)
                .ComAnoReferencia(ExercicioGeracaoAnuidade)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(1)
                .ComNumeroDeParcela(1)
                .ComCriterioCobranca(criterioCobranca)
                .ComValor(ValorAnuidadeSuperior)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(BoletoBuilder.CriarUmNovoBoleto().ComBoletoID(1).Criar())
                .ComDataVencimento(Today)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComExercicio(ExercicioGeracaoAnuidade)
                .Criar();
            var anuidade = TituloBuilder
                .CriarUmTitulo()
                .ComDataVencimento(new DateTime(ExercicioGeracaoAnuidade, 1, 31))
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComSaldo(ValorAnuidadeSuperior)
                .ComValor(ValorAnuidadeSuperior)
                .ComPessoa(profissional)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComDuasAnuidadesRenegociadasDeProfissional(ExercicioCorrente, ValorAnuidadeSuperior)
                .AdicionarGuia(guia)
                .Criar();
            guia.Titulo = anuidade;
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, Today, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Anuidade_Com_Quantidade_De_Parcelmanto_A_Ser_Feita_Em_1_Vez_Não_Deve_Parcelar()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(1)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, Today, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Anuidade_Profissional_Que_Esteja_Em_Cobrança_Com_A_Situação_Da_Cobrança_Encaminhar_Para_Dívida_Ativa_Não_Deve_Permitir_Parcelar()
        {
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            var anuidadeCobrancaExercicio1 = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComAnuidadeCobrancaExercicioID(159)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .ComExercicio(ExercicioGeracaoAnuidade)
                .Criar();
            var anuidadeCobrancaExercicio2 = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComAnuidadeCobrancaExercicioID(160)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .ComExercicio(ExercicioGeracaoAnuidade - 1)
                .Criar();
            var anuidadeCobranca = AnuidadeCobrancaBuilder
                .CriarUmaNovaAnuidadeCobranca()
                .ComAnuidadeCobrancaID(147)
                .ComSituacaoValorID(ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .AdicionarExercicio(anuidadeCobrancaExercicio1)
                .AdicionarExercicio(anuidadeCobrancaExercicio2)
                .Criar();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComEnderecoDeCorrespondencia()
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .AdicionarAnuidadeCobranca(anuidadeCobranca)
                .Criar();
            anuidade.AnuidadesProfissional.ToList().ForEach(a => a.ProfissionalSistema = profissional);
            anuidade.Pessoa = profissional;
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Anuidade_Empresa_Que_Esteja_Em_Cobrança_Com_A_Situação_Da_Cobrança_Encaminhar_Para_Dívida_Ativa_Não_Deve_Permitir_Parcelar()
        {
            var anuidade = AnuidadeEmpresaValidaParaParcelamento();
            var anuidadeCobrancaExercicio1 = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComAnuidadeCobrancaExercicioID(159)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .ComExercicio(ExercicioGeracaoAnuidade)
                .Criar();
            var anuidadeCobrancaExercicio2 = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComAnuidadeCobrancaExercicioID(160)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .ComExercicio(ExercicioGeracaoAnuidade - 1)
                .Criar();
            var anuidadeCobranca = AnuidadeCobrancaBuilder
                .CriarUmaNovaAnuidadeCobranca()
                .ComAnuidadeCobrancaID(147)
                .ComSituacaoValorID(ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .AdicionarExercicio(anuidadeCobrancaExercicio1)
                .AdicionarExercicio(anuidadeCobrancaExercicio2)
                .Criar();
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComEnderecoDeCorrespondencia()
                .AdicionarAnuidadeCobranca(anuidadeCobranca)
                .ComAnuidadeDoExercicioEmAberto(CapitalSocialFaixa7, ExercicioCorrente)
                .Criar();
            anuidade.Pessoa = empresa;
            anuidade.AnuidadesEmpresa.ToList().ForEach(a => a.EmpresaSistema = empresa);
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmFevereiro)
                .Criar();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        //[Test]
        //public void Ao_Parcelar_Uma_Anuidade_Que_Ja_Esteja_Parcelada_Retornar_Retornar_Quebra_De_Regra()
        //{
        //    var parcelamento = ParcelarAnuidadeBuilder
        //        .CriarUmParcelamento()
        //        .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
        //        .Criar();
        //    var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
        //    anuidade.GuiasAtivas.ToList().ForEach(guia => guia.Boleto = BoletoBuilder.CriarUmNovoBoleto().ComSituacao(ESituacaoBoleto.PENDENTE).Criar());
        //    anuidade.TotalParcelas = 2;
        //    RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

        //    var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, Today, UsuarioLogado);

        //    Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        //}


        [Test]
        public void Ao_Parcelar_Uma_Anuidade_Que_Ja_Esteja_Parcelada_E_A_Mesma_Nao_Possuir_Guias_Substituidas_Vinculadas_As_Guias_Ativas_Retornar_Quebra_De_Regra()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            anuidade.GuiasAtivas.ToList().ForEach(guia => guia.Boleto = BoletoBuilder.CriarUmNovoBoleto().ComSituacao(ESituacaoBoleto.PENDENTE).Criar());
            anuidade.TotalParcelas = 2;
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, Today, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Parcelar_Uma_Anuidade_Que_Ja_Esteja_Parcelada_E_A_Mesma_Possuir_Guias_Substituidas_Vinculadas_As_Guias_Ativas_Retornar_Sucesso()
        {
            const int guiaIDOriginal = 1;
            const int guiaid1 = 10;
            const int guiaid2 = 20;

            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);

            anuidade.Guias.First().SituacaoValorID = ESituacaoGuia.SUBSTITUIDO;
            anuidade.Guias.First().GuiaID = guiaIDOriginal;

            var guia1 = anuidade.Guias.First().Clonar(UsuarioLogado.UsuarioID);
            guia1.GuiaID = guiaid1;
            guia1.NumeroParcela = 1;
            guia1.GuiaSubstituida = anuidade.Guias.First();

            var guia2 = anuidade.Guias.First().Clonar(UsuarioLogado.UsuarioID);
            guia2.GuiaID = guiaid2;
            guia2.NumeroParcela = 2;
            guia2.GuiaSubstituida = anuidade.Guias.First();

            anuidade.Guias.Add(guia1);
            anuidade.Guias.Add(guia2);

            anuidade.TotalParcelas = 2;
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, Today, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Parcelar_Uma_Anuidade_Que_Ja_Esteja_Parcelada_E_As_Guias_Anteriores_Das_Parcelas_Devem_Estar_Canceladas_E_A_Guia_Original_Deve_Estar_Substituida()
        {
            const int guiaIDOriginal = 1;
            const int guiaid1 = 10;
            const int guiaid2 = 20;

            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);

            anuidade.Guias.First().SituacaoValorID = ESituacaoGuia.SUBSTITUIDO;
            anuidade.Guias.First().GuiaID = guiaIDOriginal;

            var guia1 = anuidade.Guias.First().Clonar(UsuarioLogado.UsuarioID);
            guia1.GuiaID = guiaid1;
            guia1.NumeroParcela = 1;
            guia1.GuiaSubstituida = anuidade.Guias.First();

            var guia2 = anuidade.Guias.First().Clonar(UsuarioLogado.UsuarioID);
            guia2.GuiaID = guiaid2;
            guia2.NumeroParcela = 2;
            guia2.GuiaSubstituida = anuidade.Guias.First();

            anuidade.Guias.Add(guia1);
            anuidade.Guias.Add(guia2);

            anuidade.TotalParcelas = 2;
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, Today, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoGuia.SUBSTITUIDO, titulo.Guias.First(x => x.GuiaID == guiaIDOriginal).SituacaoValorID);
            Assert.AreEqual(ESituacaoGuia.CANCELADO, titulo.Guias.First(x => x.GuiaID == guiaid1).SituacaoValorID);
            Assert.AreEqual(ESituacaoGuia.CANCELADO, titulo.Guias.First(x => x.GuiaID == guiaid2).SituacaoValorID);
        }



        [Test]
        public void Dada_Anuidade_Que_Possua_Parcela_Com_Boleto_Gerado_E_Que_Não_Esteja_Pago_Deve_Parcelar()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            anuidade.GuiasAtivas.ToList().ForEach(guia => guia.Boleto = BoletoBuilder.CriarUmNovoBoleto().ComSituacao(ESituacaoBoleto.PENDENTE).Criar());
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, Today, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Parcelamento_Gerado_Devo_Ter_Guias_Com_Situação_Substituida()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(titulo.PossuiGuiasComASituacao(ESituacaoGuia.SUBSTITUIDO), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Parcelamento_Gerado_O_Campo_Exercício_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Exercício_Das_Guias_Anteriores()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasComSituacao(ESituacaoGuia.SUBSTITUIDO).All(g => titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Any(x => x.Exercicio == g.Exercicio)));
        }

        [Test]
        public void Dado_Parcelamento_Gerado_Devo_Ter_Guias_Com_Situação_Ativa()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.PossuiGuiasComASituacao(ESituacaoGuia.ATIVO), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Parcelamento_Gerado_O_Valor_Da_Anuidade_Deve_Ser_A_Somatoria_Das_Guias()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.OValorDoTituloEIgualASomaDosValoresDasGuiasAtivas());
        }

        [Test]
        public void Dado_Parcelamento_Gerado_O_Numero_De_Parcelas_Deve_Ser_Igual_Ao_Numero_De_Parcelas_Informada()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(QuantidadeDeParcelasEmJaneiro, titulo.TotalParcelas, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Parcelamento_Gerado_A_Quantidade_De_Parcelas_Da_Tabela_AnuidadeProfissional_Deve_Se_Igual_Ao_Numero_De_Parcelas_Informada()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(anuidade.AnuidadesProfissional.First().TotalParcelas, titulo.TotalParcelas, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Parcelamento_Gerado_As_Parcelas_Da_AnuidadeProfissional_Devem_Possuir_Guias_Ativas()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(anuidade.AnuidadesProfissional.First().ParcelasValidas.All(p => p.GuiasAtivas.Any()));
        }

        [Test]
        public void Dado_Parcelamento_Gerado_A_Quantidade_De_Parcelas_Da_Tabela_AnuidadeEmpresa_Deve_Se_Igual_Ao_Numero_De_Parcelas_Informada()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeEmpresaValidaParaParcelamento();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(anuidade.AnuidadesEmpresa.First().TotalParcelas, titulo.TotalParcelas, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Parcelamento_Gerado_As_Parcelas_Da_AnuidadeEmpresa_Devem_Possuir_Guias_Ativas()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeEmpresaValidaParaParcelamento();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(anuidade.AnuidadesEmpresa.First().ParcelasAtivas.All(p => p.GuiasAtivas.Any()));
        }

        [Test]
        public void Ao_Gerar_O_Parcelamento_Todas_As_Parcelas_Guias_Ativa_Devem_Possuir_Uma_Guia_Substituidada_Vinculada_A_Mesma()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeEmpresaValidaParaParcelamento();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(anuidade.GuiasAtivas.All(p => p.GuiaSubstituida != null));
            Assert.True(anuidade.GuiasAtivas.All(p => p.GuiaSubstituida.SituacaoValorID == ESituacaoGuia.SUBSTITUIDO));
        }

        [Test]
        public void Dado_Profissional_Diferente_Do_Profissional_Da_Anuida_A_Ser_Parcelada_Não_Deve_Permitir_O_Parcelamento()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            var usuarioLogado = new UsuarioLogado { PessoaID = 1, GrupoAcessoID = (int)EGrupoAcesso.EXTERNO, PerfilID = (int)EPerfil.PROFISSIONAL_DO_SISTEMA };
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, DataUltimoDiaJaneiro, usuarioLogado);

            Assert.False(titulo.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Responsável_Por_Empresa_Ao_Tentar_Realizar_Parcelmaneto_Deve_Permitir()
        {
            var usuarioLogado = new UsuarioLogado { UsuarioID = 77777, PessoaID = 1, PessoaJuridicaID = 100, GrupoAcessoID = (int)EGrupoAcesso.EXTERNO, PerfilID = (int)EPerfil.EMPRESA_DO_SISTEMA };
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            anuidade.PessoaID = usuarioLogado.PessoaJuridicaID.Value;
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.AnuidadesProfissional.First().ProfissionalSistema, DataUltimoDiaJaneiro, usuarioLogado);

            Assert.True(titulo.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Parcelar_Uma_Anuidade_Cujo_Valor_Da_Parcela_For_Menor_Que_Valor_Minimo_Retornar_Quebra_De_Regra()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            anuidade.Guias.ToList().ForEach(guia =>
            {
                var acrescimoDecrescimo = AcrescimoDecrescimoBuilder
                    .CriarUmNovoAcrescimoDecrescimo()
                    .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa)
                    .ComDataInicio(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.ABRIL, 1))
                    .ComDataFim(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.DEZEMBRO, 1).LastDayOfMonth())
                    .Criar();
                guia.CriterioCobranca.AcrescimosDecrescimos.Add(acrescimoDecrescimo);
                guia.CriterioCobranca.ValorMinimoParcela = ValorAnuidadeSuperior / QuantidadeDeParcelasEmJaneiro + 10;
            });
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Parcelar_Uma_Anuidade_Proporcional_de_Interrupção_Retornar_Quebra_De_Regra()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            anuidade.AnuidadesProfissional.ToList().ForEach(a => a.TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Interrupção);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Parcelar_Uma_Anuidade_Complementar_Que_Ultrapasse_O_Exercicio_Retornar_Retornar_Quebra_De_Regra()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioCorrente);
            anuidade.DataVencimento = DataUltimoDiaDezembro;
            anuidade.AnuidadesProfissional.ToList().ForEach(a => a.TipoAnuidadeValorID = ETipoAnuidade.Complementar);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, DataUltimoDiaDezembro, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Parcelar_Uma_Anuidade_Complementar_Retornar_Sucesso()
        {
            var parcelamento = ParcelarAnuidadeBuilder
                .CriarUmParcelamento()
                .ComQuantidadeDeParcelas(QuantidadeDeParcelasEmJaneiro)
                .Criar();
            var anuidade = AnuidadeProfissionalValidaParaParcelamento(ExercicioGeracaoAnuidade);
            anuidade.AnuidadesProfissional.ToList().ForEach(a => a.TipoAnuidadeValorID = ETipoAnuidade.Complementar);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade);

            var titulo = _parcelarAnuidadeService.SalvarParcelamento(parcelamento, anuidade.Pessoa, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        private Titulo AnuidadeProfissionalValidaParaParcelamento(int ano)
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComEnderecoDeCorrespondencia()
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComDescricao("Tipo Critério Cobrança")
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobrancaAnuidade.Anuidade_PF________Nível_Superior)
                .Criar();
            var contaCredito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("123456")
                .ComPlanoContasContabilID(1)
                .ComCodigoResumido("123")
                .ComNomeConta("Conta Crédito")
                .Criar();
            var contaDebito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("12345678")
                .ComPlanoContasContabilID(10)
                .ComCodigoResumido("1234")
                .ComNomeConta("Conta Débito")
                .Criar();
            var grupoParticionamento = GrupoParticionamentoBuilder
                .CriarUmNovoGrupoParticionamento()
                .ComNome("Grupo Particionamento")
                .ComGrupoParticionamentoID(1)
                .Criar();
            var naturezaFinanceira = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComNaturezaFinanceiraID(1)
                .ComCreditoPlanoContasContabil(contaCredito)
                .ComDebitoPlanoContasContabil(contaDebito)
                .ComCreditoPlanoContasContabilOrcamentario(contaCredito)
                .ComDebitoPlanoContasContabilOrcamentario(contaDebito)
                .ComSituacao(ESituacao.ATIVO)
                .ComNaturezaFinanceira(ENaturezaFinanceiraValor.Receita)
                .ComGrupoParticionamento(grupoParticionamento)
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(5)
                .ComQuantidadeMaximaParcelamento(QuantidadeDeParcelasEmJaneiro)
                .ComAnoReferencia(ano)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(1)
                .ComNumeroDeParcela(1)
                .ComCriterioCobranca(criterioCobranca)
                .ComValor(ValorAnuidadeSuperior)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComDataVencimento(Today)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComExercicio(ano)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                .Criar();
            var anuidade = TituloBuilder
                .CriarUmTitulo()
                .ComDataVencimento(new DateTime(ano, (int)EMes.JANEIRO, 1).LastDayOfMonth())
                .ComDataCadastro(new DateTime(ano, (int)EMes.JANEIRO, 1).LastDayOfMonth())
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComSaldo(ValorAnuidadeSuperior)
                .ComValor(ValorAnuidadeSuperior)
                .ComPessoa(profissional)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComAnuidadeProfissionalDoExercicioComUmaParcela(ano, ValorAnuidadeSuperior)
                .AdicionarGuia(guia)
                .Criar();
            anuidade.AnuidadesProfissional.ToList().ForEach(a => a.Parcelas.ToList().ForEach(p => p.Guias.Add(guia)));
            guia.Titulo = anuidade;

            return anuidade;
        }
        private Titulo AnuidadeEmpresaValidaParaParcelamento()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComEnderecoDeCorrespondencia()
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComDescricao("Tipo Critério Cobrança")
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobrancaAnuidade.Anuidade_PJ)
                .Criar();
            var contaCredito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("123456")
                .ComPlanoContasContabilID(1)
                .ComCodigoResumido("123")
                .ComNomeConta("Conta Crédito")
                .Criar();
            var contaDebito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("12345678")
                .ComPlanoContasContabilID(10)
                .ComCodigoResumido("1234")
                .ComNomeConta("Conta Débito")
                .Criar();
            var grupoParticionamento = GrupoParticionamentoBuilder
                .CriarUmNovoGrupoParticionamento()
                .ComNome("Grupo Particionamento")
                .ComGrupoParticionamentoID(1)
                .Criar();
            var naturezaFinanceira = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComNaturezaFinanceiraID(1)
                .ComCreditoPlanoContasContabil(contaCredito)
                .ComDebitoPlanoContasContabil(contaDebito)
                .ComCreditoPlanoContasContabilOrcamentario(contaCredito)
                .ComDebitoPlanoContasContabilOrcamentario(contaDebito)
                .ComSituacao(ESituacao.ATIVO)
                .ComNaturezaFinanceira(ENaturezaFinanceiraValor.Receita)
                .ComGrupoParticionamento(grupoParticionamento)
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(6)
                .ComQuantidadeMaximaParcelamento(QuantidadeDeParcelasEmJaneiro)
                .ComAnoReferencia(ExercicioGeracaoAnuidade)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(1)
                .ComNumeroDeParcela(1)
                .ComCriterioCobranca(criterioCobranca)
                .ComValor(ValorAnuidadeFaixa1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComExercicio(ExercicioGeracaoAnuidade)
                .ComDataVencimento(Today)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .Criar();
            var anuidade = TituloBuilder
                .CriarUmTitulo()
                .ComDataVencimento(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.JANEIRO, 31))
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComSaldo(ValorAnuidadeSuperior)
                .ComValor(ValorAnuidadeSuperior)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComPessoa(empresa)
                .ComAnuidadeEmpresaDoExercicioComUmaParcela(ValorAnuidadeFaixa1, ExercicioGeracaoAnuidade)
                .AdicionarGuia(guia)
                .Criar();
            anuidade.AnuidadesEmpresa.ToList().ForEach(a => a.Parcelas.ToList().ForEach(p => p.Guias.Add(guia)));
            guia.Titulo = anuidade;

            return anuidade;
        }
    }
}