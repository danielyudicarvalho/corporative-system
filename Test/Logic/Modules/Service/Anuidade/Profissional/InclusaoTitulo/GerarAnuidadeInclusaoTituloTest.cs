namespace Test.Logic.Modules.Service.Anuidade.Profissional.InclusaoTitulo
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Financeiro;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Financeiro;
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
    public partial class GerarAnuidadeInclusaoTituloTest : AnuidadeTestBase
    {
        private readonly IGeraAnuidadeProfissionalServiceTest _gerarAnuidadeService;
        private readonly ICriterioCobrancaFactory _criterioCobrancaFactory;

        public GerarAnuidadeInclusaoTituloTest()
        {
            var profissionalRepository = new Mock<IProfissionalSistemaRepository>();
            var renegociacaoService = new Mock<IRenegociacaoAnuidadeService>();
            _criterioCobrancaFactory = new CriterioCobrancaFactory();

            _gerarAnuidadeService = new GeraAnuidadeProfissionalService(RepositorioTituloFinanceiro.Object, RepositorioCriterio.Object, RepositorioFeriado.Object, AnuidadeProfissionalService, renegociacaoService.Object, profissionalRepository.Object, configuracaoModuloRepository.Object);
        }

        [Test]
        public void Dado_Gerar_Anuidade_de_Inclusão_De_Título_Em_Janeiro_De_Um_Profissional_Superior_Que_Já_Tem_Anuidade_Superior_Gerada_Não_Gera_Anuidade()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            ConfigurarMok();

            var titulo = _gerarAnuidadeService.GerarAnuidadeInclusaoDeTitulo(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.ContemMensagensDoTipo(ETipoMensagem.INFORMATIVO), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Anuidade_de_Inclusão_De_Título_Realizada_O_Campo_Exercício_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Exercício_Corrente()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>())).Returns(GeraTituloAnuidadeNivelTecnico());
            ConfigurarMok();

            var titulo = _gerarAnuidadeService.GerarAnuidadeInclusaoDeTitulo(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => g.Exercicio == ExercicioCorrente));
        }

        [Test]
        public void Ao_Gerar_Anuidade_de_Inclusão_De_Título_A_Mesma_Nao_Deve_Possuir_Boleto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>())).Returns(GeraTituloAnuidadeNivelTecnico());
            ConfigurarMok();

            var titulo = _gerarAnuidadeService.GerarAnuidadeInclusaoDeTitulo(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => g.Exercicio == ExercicioCorrente && g.Boleto == null));
        }


        [Test]
        public void Dado_Gerar_Anuidade_de_Inclusão_De_Título_Em_Janeiro_De_Um_Profissional_Superior_Que_Já_Tem_Anuidade_Nível_Médio_Gerada_Gera_Anuidade_Duodécimo_Superior()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>())).Returns(GeraTituloAnuidadeNivelTecnico());
            ConfigurarMok();

            var titulo = _gerarAnuidadeService.GerarAnuidadeInclusaoDeTitulo(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Saldo > 0, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Anuidade_de_Inclusão_De_Título_Em_Janeiro_De_Um_Profissional_Superior_Que_Tem_Anuidade_Nível_Médio_Gerada_Gera_Anuidade_Duodécimo_Superior_Com_Data_De_Solicitação_E_Quantidade_De_Duodécimos_Preenchidos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>())).Returns(GeraTituloAnuidadeNivelTecnico());
            ConfigurarMok();

            var titulo = _gerarAnuidadeService.GerarAnuidadeInclusaoDeTitulo(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.TipoAnuidadeValorID == ETipoAnuidade.Complementar && x.Ano == ExercicioCorrente);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.JANEIRO, 1), anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(12, anuidade.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Gerar_Anuidade_de_Inclusão_De_Título_Em_Janeiro_De_Um_Profissional_Superior_Que_Tem_Anuidade_Nível_Médio_Paga_Em_Outro_Crea_Gera_Anuidade_Duodécimo_Superior()
        {
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .Quite(ValorAnuidadeTecnico, ExercicioGeracaoAnuidade)
                .ComAno(ExercicioCorrente)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComSituacaoEnvioRecebimento(ESituacaoEnvioRecebimento.Recebida)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            profissional.AnuidadesProfissional.Add(anuidade);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>()));//.Returns(null);
            RepositorioCriterio.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior)).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeTecnico));
            var esperado = decimal.Round(ValorAnuidadeSuperior - ValorAnuidadeTecnico, 2);

            var titulo = _gerarAnuidadeService.GerarAnuidadeInclusaoDeTitulo(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.Valor, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Anuidade_de_Inclusão_De_Título_Em_Março_De_Um_Profissional_Superior_Que_Tem_Anuidade_Nível_Médio_Paga_Em_Outro_Crea_Gera_Anuidade_Duodécimo_Superior()
        {
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .Quite(ValorAnuidadeTecnico, ExercicioGeracaoAnuidade)
                .ComAno(ExercicioCorrente)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComSituacaoEnvioRecebimento(ESituacaoEnvioRecebimento.Recebida)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            profissional.AnuidadesProfissional.Add(anuidade);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>()));//.Returns(null);
            RepositorioCriterio.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior)).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeTecnico));
            var esperado = decimal.Round(CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, EMes.MARÇO) - ValorAnuidadeTecnico, 2);

            var titulo = _gerarAnuidadeService.GerarAnuidadeInclusaoDeTitulo(profissional, ExercicioCorrente, EMes.MARÇO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.Valor, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Anuidade_de_Inclusão_De_Título_Em_Março_De_Um_Profissional_Superior_Que_Tem_Anuidade_Nível_Médio_Paga_Em_Outro_Crea_Gera_Anuidade_Duodécimo_Superior_Com_Data_De_Solicitação_E_Quantidade_De_Duodécimos_Preenchidos()
        {
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .Quite(ValorAnuidadeTecnico, ExercicioGeracaoAnuidade)
                .ComAno(ExercicioCorrente)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComSituacaoEnvioRecebimento(ESituacaoEnvioRecebimento.Recebida)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            profissional.AnuidadesProfissional.Add(anuidade);
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>()));//.Returns(null);
            RepositorioCriterio.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior)).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeTecnico));

            var titulo = _gerarAnuidadeService.GerarAnuidadeInclusaoDeTitulo(profissional, ExercicioCorrente, EMes.MARÇO, UsuarioLogado);

            var anuidadeComplementar = titulo.AnuidadesProfissionalAtivas.Last(x => x.TipoAnuidadeValorID == ETipoAnuidade.Complementar && x.Ano == ExercicioCorrente);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.MARÇO, 1), anuidadeComplementar.DataSolicitacao?.Date);
            Assert.AreEqual(10, anuidadeComplementar.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Gerar_Anuidade_de_Inclusão_De_Título_Em_Janeiro_De_Um_Profissional_Superior_Que_Tem_Renegociação_Anuidade_Nível_Médio_Gerada_Gera_Anuidade_Duodécimo_Do_Exercício_Superior()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>())).Returns(GeraTituloRenegociacaoAnuidadeNivelTecnico());
            ConfigurarMok();
            var esperado = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeTecnico, PorcentagemDescontoJaneiro);

            var titulo = _gerarAnuidadeService.GerarAnuidadeInclusaoDeTitulo(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(decimal.Round(esperado, 1), decimal.Round(titulo.ValorMenosDesconto(), 1));
        }

        [Test]
        public void Dado_Gerar_Anuidade_de_Inclusão_De_Título_Em_Junho_De_Um_Profissional_Superior_Que_Tem_Anuidade_Nível_Médio_Gerada_Gera_Anuidade_Duodécimo_Superior()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>())).Returns(GeraTituloAnuidadeNivelTecnico());
            ConfigurarMok();

            var titulo = _gerarAnuidadeService.GerarAnuidadeInclusaoDeTitulo(profissional, ExercicioCorrente, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Saldo > 0, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Anuidade_de_Inclusão_De_Título_Em_Junho_De_Um_Profissional_Superior_Que_Tem_Anuidade_Nível_Médio_Gerada_Gera_Anuidade_Duodécimo_Superior_Com_Data_De_Solicitação_E_Quantidade_De_Duodécimos_Preenchidos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>())).Returns(GeraTituloAnuidadeNivelTecnico());
            ConfigurarMok();

            var titulo = _gerarAnuidadeService.GerarAnuidadeInclusaoDeTitulo(profissional, ExercicioCorrente, EMes.JUNHO, UsuarioLogado);

            var anuidadeComplementar = titulo.AnuidadesProfissionalAtivas.Last(x => x.TipoAnuidadeValorID == ETipoAnuidade.Complementar && x.Ano == ExercicioCorrente);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.JUNHO, 1), anuidadeComplementar.DataSolicitacao?.Date);
            Assert.AreEqual(7, anuidadeComplementar.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Gerar_Anuidade_de_Inclusão_De_Título_Em_Junho_De_Um_Profissional_Superior_Que_Tem_Renegociação_Anuidade_Nível_Médio_Gerada_Gera_Anuidade_Duodécimo_Do_Exercício_Superior()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>())).Returns(GeraTituloRenegociacaoAnuidadeNivelTecnico());
            ConfigurarMok();
            var esperado = decimal.Round(CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, EMes.JUNHO) - ValorAnuidadeTecnico, 2);

            var titulo = _gerarAnuidadeService.GerarAnuidadeInclusaoDeTitulo(profissional, ExercicioCorrente, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.Valor, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Anuidade_de_Inclusão_De_Título_Em_Agosto_De_Um_Profissional_Superior_Que_Tem_Anuidade_Nível_Médio_Gerada_Não_Gera_Anuidade()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>())).Returns(GeraTituloAnuidadeNivelTecnico());
            ConfigurarMok();

            var titulo = _gerarAnuidadeService.GerarAnuidadeInclusaoDeTitulo(profissional, ExercicioCorrente, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.ContemMensagensDoTipo(ETipoMensagem.INFORMATIVO), titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Saldo == 0, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Anuidade_de_Inclusão_De_Título_Em_Agosto_De_Um_Profissional_Superior_Que_Tem_Renegociação_De_Anuidade_Nível_Médio_Gerada_Não_Gera_Anuidade()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IList<ETipoCriterioCobranca>>())).Returns(GeraTituloRenegociacaoAnuidadeNivelTecnico());
            ConfigurarMok();

            var titulo = _gerarAnuidadeService.GerarAnuidadeInclusaoDeTitulo(profissional, ExercicioCorrente, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(titulo.Saldo, 0, titulo.ObterMensagensPorExtenso());
        }

        private void ConfigurarMok()
        {
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

        }
        private Titulo GeraTituloAnuidadeNivelTecnico()
        {
            var criterio = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComAnoReferencia(ExercicioGeracaoAnuidade)
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.Anuidade_PF________Nível_Técnico)
                .Criar();
            var guia1 = GuiaBuilder
                .CriarUmaGuia()
                .ComValor(ValorAnuidadeTecnico)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComNumeroDeParcela(1)
                .ComValorDeDesconto(decimal.Round(CalcularValorDeDescontoOuMulta(ValorAnuidadeTecnico, PorcentagemDescontoJaneiro), 2))
                .ComCriterioCobrancaID(1)
                .ComCriterioCobranca(criterio)
                .ComExercicio(criterio.AnoReferencia)
                .Criar();
            var tituloAnuidade = TituloBuilder
                .CriarUmTitulo()
                .ComTotalDeParcelas(1)
                .ComValor(ValorAnuidadeTecnico)
                .ComSaldo(ValorAnuidadeTecnico)
                .AdicionarGuia(guia1)
                .Criar();
            return tituloAnuidade;
        }
        private Titulo GeraTituloRenegociacaoAnuidadeNivelTecnico()
        {
            var criterio = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComAnoReferencia(ExercicioGeracaoAnuidade)
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.Anuidade_PF________Nível_Técnico)
                .Criar();
            var criterioRenegociacao = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Técnico)
                .ComAnoReferencia(ExercicioGeracaoAnuidade)
                .Criar();
            var guiaCriterioAtual = GuiaBuilder
                .CriarUmaGuia()
                .ComValor(ValorAnuidadeTecnico)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComNumeroDeParcela(1)
                .ComValorDeDesconto(decimal.Round(CalcularValorDeDescontoOuMulta(ValorAnuidadeTecnico, PorcentagemDescontoJaneiro), 2))
                .ComCriterioCobrancaID(1)
                .ComCriterioCobranca(criterio)
                .ComExercicio(criterio.AnoReferencia)
                .Criar();
            var guiaCriterioRenegociacao = GuiaBuilder
                .CriarUmaGuia()
                .ComValor(ValorAnuidadeTecnico)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComNumeroDeParcela(1)
                .ComCriterioCobrancaID(1)
                .ComCriterioCobranca(criterioRenegociacao)
                .ComExercicio(criterioRenegociacao.AnoReferencia)
                .Criar();
            var guiaCriterioRenegociacaoMulta = GuiaBuilder
                .CriarUmaGuia()
                .ComValor(decimal.Round(CalcularValorDeDescontoOuMulta(ValorAnuidadeTecnico, PorcentagemMulta), 2))
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComNumeroDeParcela(1)
                .ComCriterioCobrancaID(1)
                .ComCriterioCobranca(criterioRenegociacao)
                .ComExercicio(criterioRenegociacao.AnoReferencia)
                .Criar();
            var valor = guiaCriterioAtual.Valor + guiaCriterioRenegociacao.Valor + guiaCriterioRenegociacaoMulta.Valor;
            var tituloAnuidade = TituloBuilder
                .CriarUmTitulo()
                .ComTotalDeParcelas(1)
                .ComValor(valor)
                .ComSaldo(valor)
                .ComTipoCriterioCobrancaID(ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Técnico)
                .AdicionarGuia(guiaCriterioAtual)
                .AdicionarGuia(guiaCriterioRenegociacao)
                .AdicionarGuia(guiaCriterioRenegociacaoMulta)
                .Criar();
            return tituloAnuidade;
        }
    }
}