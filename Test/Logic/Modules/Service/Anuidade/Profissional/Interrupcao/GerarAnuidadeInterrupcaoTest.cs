namespace Test.Logic.Modules.Service.Anuidade.Profissional.Interrupcao
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Financeiro;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Factories.Financeiro;
    using global::Domain.Logic.Interfaces.Factories.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade.Profissional;
    using global::Domain.Logic.Services.Anuidade.Profissional;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    [TestFixture]
    public partial class GerarAnuidadeInterrupcaoTest : AnuidadeTestBase
    {
        private readonly IGeraAnuidadeProfissionalServiceTest _gerarAnuidadeService;
        private readonly ICriterioCobrancaFactory _criterioCobrancaFactory;

        public GerarAnuidadeInterrupcaoTest()
        {
            var renegociacaoService = new Mock<IRenegociacaoAnuidadeService>();
            var profissionalRepository = new Mock<IProfissionalSistemaRepository>();
            _criterioCobrancaFactory = new CriterioCobrancaFactory();

            _gerarAnuidadeService = new GeraAnuidadeProfissionalService(RepositorioTituloFinanceiro.Object, RepositorioCriterio.Object, RepositorioFeriado.Object, AnuidadeProfissionalService,
                renegociacaoService.Object, profissionalRepository.Object, configuracaoModuloRepository.Object);

            ConfigurarMok();
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Superior_Solicita_Interrupcao_Em_Janeiro_E_Tem_Debito_De_Anuidade_Gera_Anuidade_Sem_Boleto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioCorrente - 1, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = _gerarAnuidadeService.GerarAnuidadeInterrupcao(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(x => x.Boleto == null));
            Assert.True(titulo.AnuidadesProfissionalAtivas.Any(a=>a.ParcelasValidas.All(x=>x.Boleto == null && x.Guias.Any())));

        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Superior_Solicita_Interrupcao_Em_Janeiro_E_Ja_Possui_Anuidade_Paga_Não_Gera()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = _gerarAnuidadeService.GerarAnuidadeInterrupcao(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.ContemMensagensDoTipo(ETipoMensagem.INFORMATIVO));
        }

        [Test]
        public void Um_Profissional_Superior_Solicita_Interrupcao_Em_Janeiro_Com_Somente_Anuidade_Do_Exercicio_Renegociada_Em_Pagamento_Gera()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .AdicionarAnuidade(AnuidadeProfissionalBuilder
                    .CriarUmaNovaAnuidadeProfissional()
                    .ComSituacao(ESituacaoAnuidade.ATIVA)
                    .ComPagamentoIniciadoEmAberto(DateTime.Today)
                    .ComAno(ExercicioCorrente)
                    .DeRenegociacaoNivelSuperiorComDuasAnuidadesRenegociadas(ExercicioCorrente, ValorAnuidadeSuperior)
                    .Criar())
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = _gerarAnuidadeService.GerarAnuidadeInterrupcao(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Um_Profissional_Superior_Solicita_Interrupcao_Em_Dezembro_Com_Somente_Anuidade_Do_Exercicio_Parcelada_Nao_Gera()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .AdicionarAnuidade(AnuidadeProfissionalBuilder
                    .CriarUmaNovaAnuidadeProfissional()
                    .SendoDeParcelamento()
                    .ComSituacao(ESituacaoAnuidade.ATIVA)
                    .ComPagamentoIniciadoEmAberto(DateTime.Today)
                    .ComAno(ExercicioCorrente)                     
                    .Criar())
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = _gerarAnuidadeService.GerarAnuidadeInterrupcao(profissional, ExercicioCorrente, EMes.DEZEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.ContemMensagensDoTipo(ETipoMensagem.INFORMATIVO));
        }

        [Test]
        public void Um_Profissional_Superior_Solicita_Interrupcao_Em_Janeiro_Com_Somente_Anuidade_Do_Exercicio_Renegociada_Em_Pagamento_Gera_Sem_Boleto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .AdicionarAnuidade(AnuidadeProfissionalBuilder
                    .CriarUmaNovaAnuidadeProfissional()
                    .ComSituacao(ESituacaoAnuidade.ATIVA)
                    .ComPagamentoIniciadoEmAberto(DateTime.Today)
                    .ComAno(ExercicioCorrente)
                    .DeRenegociacaoNivelSuperiorComDuasAnuidadesRenegociadas(ExercicioCorrente, ValorAnuidadeSuperior)
                    .Criar())
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = _gerarAnuidadeService.GerarAnuidadeInterrupcao(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(x => x.Boleto == null));
            Assert.True(titulo.AnuidadesProfissionalAtivas.Any(a => a.ParcelasValidas.All(x => x.Boleto == null && x.Guias.Any())));
        }


        [Test]
        public void Um_Profissional_Superior_Solicita_Interrupcao_Em_Janeiro_Com_Duas_Anuidades_Renegociadas_Em_Pagamento_Não_Gera()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .AdicionarAnuidade(AnuidadeProfissionalBuilder
                    .CriarUmaNovaAnuidadeProfissional()
                    .ComSituacao(ESituacaoAnuidade.ATIVA)
                    .ComPagamentoIniciadoEmAberto(DateTime.Today)
                    .ComAno(ExercicioCorrente)
                    .DeRenegociacaoNivelSuperiorComDuasAnuidadesRenegociadas(ExercicioCorrente, ValorAnuidadeSuperior)
                    .Criar())
                .AdicionarAnuidade(AnuidadeProfissionalBuilder
                    .CriarUmaNovaAnuidadeProfissional()
                    .ComSituacao(ESituacaoAnuidade.ATIVA)
                    .ComPagamentoIniciadoEmAberto(DateTime.Today)
                    .ComAno(ExercicioCorrente -1)
                    .DeRenegociacaoNivelSuperiorComDuasAnuidadesRenegociadas(ExercicioCorrente, ValorAnuidadeSuperior)
                    .Criar())
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = _gerarAnuidadeService.GerarAnuidadeInterrupcao(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.ContemMensagensDoTipo(ETipoMensagem.INFORMATIVO));
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Superior_Solicita_Interrupcao_Em_Agosto_E_Tem_Anuidade_Parcelada_Gera_Anuidade_Valor_Diferenca_Do_Que_Foi_Pago()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPagamentoIniciadoEmAberto(ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var metadeAnuidade = decimal.Round(ValorAnuidadeSuperior / 2, 2);
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta), 8) - metadeAnuidade;
            var guia1 = GuiaBuilder
                .CriarUmaGuia()
                .ComValor(metadeAnuidade)
                .ComDataVencimento(DateTime.Today)
                .ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(ExercicioCorrente).Criar())
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComNumeroDeParcela(1)
                .ComPagamento(metadeAnuidade)
                .ComExercicio(ExercicioCorrente)
                .Criar();
            var guia2 = GuiaBuilder
                .CriarUmaGuia()
                .ComValor(metadeAnuidade)
                .ComDataVencimento(DateTime.Today)
                .ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(ExercicioCorrente).Criar())
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComNumeroDeParcela(2)
                .ComExercicio(ExercicioCorrente)
                .Criar();
            var tituloParcelamento = TituloBuilder
                .CriarUmTitulo()
                .ComPessoa(profissional)
                .ComTotalDeParcelas(2)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComValor(ValorAnuidadeSuperior)
                .ComSaldo(metadeAnuidade)
                .ComPagamento(metadeAnuidade)
                .AdicionarGuia(guia1)
                .AdicionarGuia(guia2)
                .Criar();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>())).Returns(tituloParcelamento);

            var titulo = _gerarAnuidadeService.GerarAnuidadeInterrupcao(profissional, ExercicioCorrente, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.Saldo, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAnuidade.Proporcional_de_Interrupção, titulo.AnuidadesProfissionalAtivas.First().TipoAnuidadeValorID);
            Assert.AreEqual(ETipoAnuidade.Complementar, tituloParcelamento.AnuidadesProfissionalAtivas.First().TipoAnuidadeValorID);
            Assert.AreEqual(0, tituloParcelamento.Saldo);
        }

        [Test]
        public void Dada_Geração_De_Interrupção_Realizada_O_Campo_Exercício_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Exercício_Corrente()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>()));

            var titulo = _gerarAnuidadeService.GerarAnuidadeInterrupcao(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => g.Exercicio == ExercicioCorrente));
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Superior_Solicita_Interrupcao_Em_Janeiro_Anuidade_Valor_1_Duodecimo()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 1);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>()));

            var titulo = _gerarAnuidadeService.GerarAnuidadeInterrupcao(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Superior_Solicita_Interrupcao_Em_Fevereiro_Gera_Anuidade_Valor_2_Duodecimos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 2);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>()));

            var titulo = _gerarAnuidadeService.GerarAnuidadeInterrupcao(profissional, ExercicioCorrente, EMes.FEVEREIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Superior_Solicita_Interrupcao_Em_Marco_Gera_Anuidade_Valor_3_Duodecimos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 3);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>()));

            var titulo = _gerarAnuidadeService.GerarAnuidadeInterrupcao(profissional, ExercicioCorrente, EMes.MARÇO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Superior_Solicita_Interrupcao_Em_Abril_Gera_Anuidade_Valor_4_Duodecimos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta), 4);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>()));

            var titulo = _gerarAnuidadeService.GerarAnuidadeInterrupcao(profissional, ExercicioCorrente, EMes.ABRIL, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Superior_Solicita_Interrupcao_Em_Maio_Gera_Anuidade_Valor_5_Duodecimos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta), 5);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>()));

            var titulo = _gerarAnuidadeService.GerarAnuidadeInterrupcao(profissional, ExercicioCorrente, EMes.MAIO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Superior_Solicita_Interrupcao_Em_Junho_Gera_Anuidade_Valor_6_Duodecimos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta), 6);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>()));

            var titulo = _gerarAnuidadeService.GerarAnuidadeInterrupcao(profissional, ExercicioCorrente, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Superior_Solicita_Interrupcao_Em_Julho_Gera_Anuidade_Valor_7_Duodecimos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta), 7);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>()));

            var titulo = _gerarAnuidadeService.GerarAnuidadeInterrupcao(profissional, ExercicioCorrente, EMes.JULHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Superior_Solicita_Interrupcao_Em_Agosto_Gera_Anuidade_Valor_8_Duodecimos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta), 8);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>()));

            var titulo = _gerarAnuidadeService.GerarAnuidadeInterrupcao(profissional, ExercicioCorrente, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Superior_Solicita_Interrupcao_Em_Setembro_Gera_Anuidade_Valor_9_Duodecimos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta), 9);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>()));

            var titulo = _gerarAnuidadeService.GerarAnuidadeInterrupcao(profissional, ExercicioCorrente, EMes.SETEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Superior_Solicita_Interrupcao_Em_Outubro_Gera_Anuidade_Valor_10_Duodecimos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta), 10);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>()));

            var titulo = _gerarAnuidadeService.GerarAnuidadeInterrupcao(profissional, ExercicioCorrente, EMes.OUTUBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Superior_Solicita_Interrupcao_Em_Novembro_Gera_Anuidade_Valor_11_Duodecimos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta), 11);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>()));

            var titulo = _gerarAnuidadeService.GerarAnuidadeInterrupcao(profissional, ExercicioCorrente, EMes.NOVEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Superior_Solicita_Interrupcao_Em_Dezembro_Gera_Anuidade_Valor_12_Duodecimos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta), 12);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>()));

            var titulo = _gerarAnuidadeService.GerarAnuidadeInterrupcao(profissional, ExercicioCorrente, EMes.DEZEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Que_Possua_Dívida_Integral_Gerada_Para_O_Exercício_A_Dívida_Do_Exercício_Deve_Ser_Cancelada()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            profissional.AnuidadesProfissionalValidas.Last(a => a.Ano == ExercicioCorrente).Parcelas.ToList().ForEach(p => p.Boleto = null);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>()));

            var titulo = _gerarAnuidadeService.GerarAnuidadeInterrupcao(profissional, ExercicioCorrente, EMes.DEZEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.False(profissional.AnuidadesProfissionalValidas.Any(a => a.Ano == ExercicioCorrente && a.TipoAnuidadeValorID == ETipoAnuidade.Integral));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_O_Campo_AcrescimoDecrescimoID_Das_Guias_De_Multa_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Multa()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            profissional.AnuidadesProfissionalValidas.Last(a => a.Ano == ExercicioCorrente).Parcelas.ToList().ForEach(p => p.Boleto = null);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>()));
            var acrescimoMulta = CriterioCobrancaFactory.CriterioCobrancaEmpresa(ExercicioGeracaoAnuidade, ValorAnuidadeFaixa1, ValorAnuidadeFaixa2, ValorAnuidadeFaixa3, ValorAnuidadeFaixa4, ValorAnuidadeFaixa5, ValorAnuidadeFaixa6, ValorAnuidadeFaixa7).ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa);

            var titulo = _gerarAnuidadeService.GerarAnuidadeInterrupcao(profissional, ExercicioCorrente, EMes.DEZEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.Any(g => g.AcrescimoDecrescimoID.HasValue && g.AcrescimoDecrescimoID == acrescimoMulta.AcrescimoDecrescimoID));
        }

        private void ConfigurarMok()
        {
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));
        }
    }
}