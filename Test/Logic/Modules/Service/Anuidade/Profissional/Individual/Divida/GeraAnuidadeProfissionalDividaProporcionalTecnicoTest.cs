namespace Test.Logic.Modules.Service.Anuidade.Profissional.Individual
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GeraAnuidadeProfissionalTest
    {
        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Em_Janeiro_O_Valor_Da_Anuidade_Deve_Ser_O_Valor_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorAnuidadeTecnico, titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Em_Fevereiro_O_Valor_Da_Anuidade_Deve_Ser_11_Duodécimos_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.FEVEREIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 11), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Em_Março_O_Valor_Da_Anuidade_Deve_Ser_10_Duodécimos_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.MARÇO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 10), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Em_Abril_O_Valor_Da_Anuidade_Deve_Ser_9_Duodécimos_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.ABRIL, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 9), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Em_Maio_O_Valor_Da_Anuidade_Deve_Ser_8_Duodécimos_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.MAIO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 8), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Em_Junho_O_Valor_Da_Anuidade_Deve_Ser_7_Duodécimos_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 7), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Em_Julho_O_Valor_Da_Anuidade_Deve_Ser_6_Duodécimos_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JULHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 6), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Em_Agosto_O_Valor_Da_Anuidade_Deve_Ser_5_Duodécimos_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 5), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Em_Setembro_O_Valor_Da_Anuidade_Deve_Ser_4_Duodécimos_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.SETEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 4), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Em_Outubro_O_Valor_Da_Anuidade_Deve_Ser_3_Duodécimos_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.OUTUBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 3), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Em_Novembro_O_Valor_Da_Anuidade_Deve_Ser_2_Duodécimos_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.NOVEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 2), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Em_Dezembro_O_Valor_Da_Anuidade_Deve_Ser_1_Duodécimo_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.DEZEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 1), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Que_Possua_Desconto_Recém_Formado_Em_Janeiro_O_Valor_Da_Anuidade_Deve_Ser_O_Valor_Do_Critério_De_Nível_Técnico_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .ComDataSolicitacaoRegistro(Today.AddYears(-1))
                .Criar();
            profissional.TitulosAtivos.ToList().ForEach(tituloProfissional => tituloProfissional.DataColacaoConclusaoCurso = profissional.DataSolicitacaoRegistro?.AddMonths(-5) ?? MinValue);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeTecnico, PorcentagemDesconto90PorCento), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Que_Possua_Desconto_Recém_Formado_Em_Fevereiro_O_Valor_Da_Anuidade_Deve_Ser_11_Duodécimos_Do_Critério_De_Nível_Técnico_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .ComDataSolicitacaoRegistro(Today.AddYears(-1))
                .Criar();
            profissional.TitulosAtivos.ToList().ForEach(tituloProfissional => tituloProfissional.DataColacaoConclusaoCurso = profissional.DataSolicitacaoRegistro?.AddMonths(-5) ?? MinValue);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.FEVEREIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 11), PorcentagemDesconto90PorCento), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Que_Possua_Desconto_Recém_Formado_Em_Março_O_Valor_Da_Anuidade_Deve_Ser_10_Duodécimos_Do_Critério_De_Nível_Técnico_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .ComDataSolicitacaoRegistro(Today.AddYears(-1))
                .Criar();
            profissional.TitulosAtivos.ToList().ForEach(tituloProfissional => tituloProfissional.DataColacaoConclusaoCurso = profissional.DataSolicitacaoRegistro?.AddMonths(-5) ?? MinValue);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.MARÇO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 10), PorcentagemDesconto90PorCento), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Que_Possua_Desconto_Recém_Formado_Em_Abril_O_Valor_Da_Anuidade_Deve_Ser_9_Duodécimos_Do_Critério_De_Nível_Técnico_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .ComDataSolicitacaoRegistro(Today.AddYears(-1))
                .Criar();
            profissional.TitulosAtivos.ToList().ForEach(tituloProfissional => tituloProfissional.DataColacaoConclusaoCurso = profissional.DataSolicitacaoRegistro?.AddMonths(-5) ?? MinValue);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.ABRIL, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeTecnico, PorcentagemDesconto90PorCento), 9), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Que_Possua_Desconto_Recém_Formado_Em_Maio_O_Valor_Da_Anuidade_Deve_Ser_8_Duodécimos_Do_Critério_De_Nível_Técnico_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .ComDataSolicitacaoRegistro(Today.AddYears(-1))
                .Criar();
            profissional.TitulosAtivos.ToList().ForEach(tituloProfissional => tituloProfissional.DataColacaoConclusaoCurso = profissional.DataSolicitacaoRegistro?.AddMonths(-5) ?? MinValue);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.MAIO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 8), PorcentagemDesconto90PorCento), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Que_Possua_Desconto_Recém_Formado_Em_Junho_O_Valor_Da_Anuidade_Deve_Ser_7_Duodécimos_Do_Critério_De_Nível_Técnico_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .ComDataSolicitacaoRegistro(Today.AddYears(-1))
                .Criar();
            profissional.TitulosAtivos.ToList().ForEach(tituloProfissional => tituloProfissional.DataColacaoConclusaoCurso = profissional.DataSolicitacaoRegistro?.AddMonths(-5) ?? MinValue);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 7), PorcentagemDesconto90PorCento), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Que_Possua_Desconto_Recém_Formado_Em_Julho_O_Valor_Da_Anuidade_Deve_Ser_6_Duodécimos_Do_Critério_De_Nível_Técnico_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .ComDataSolicitacaoRegistro(Today.AddYears(-1))
                .Criar();
            profissional.TitulosAtivos.ToList().ForEach(tituloProfissional => tituloProfissional.DataColacaoConclusaoCurso = profissional.DataSolicitacaoRegistro?.AddMonths(-5) ?? MinValue);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JULHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 6), PorcentagemDesconto90PorCento), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Que_Possua_Desconto_Recém_Formado_Em_Agosto_O_Valor_Da_Anuidade_Deve_Ser_5_Duodécimos_Do_Critério_De_Nível_Técnico_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .ComDataSolicitacaoRegistro(Today.AddYears(-1))
                .Criar();
            profissional.TitulosAtivos.ToList().ForEach(tituloProfissional => tituloProfissional.DataColacaoConclusaoCurso = profissional.DataSolicitacaoRegistro?.AddMonths(-5) ?? MinValue);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 5), PorcentagemDesconto90PorCento), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Que_Possua_Desconto_Recém_Formado_Em_Setembro_O_Valor_Da_Anuidade_Deve_Ser_4_Duodécimos_Do_Critério_De_Nível_Técnico_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .ComDataSolicitacaoRegistro(Today.AddYears(-1))
                .Criar();
            profissional.TitulosAtivos.ToList().ForEach(tituloProfissional => tituloProfissional.DataColacaoConclusaoCurso = profissional.DataSolicitacaoRegistro?.AddMonths(-5) ?? MinValue);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.SETEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeTecnico, PorcentagemDesconto90PorCento), 4), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Que_Possua_Desconto_Recém_Formado_Em_Outubro_O_Valor_Da_Anuidade_Deve_Ser_3_Duodécimos_Do_Critério_De_Nível_Técnico_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .ComDataSolicitacaoRegistro(Today.AddYears(-1))
                .Criar();
            profissional.TitulosAtivos.ToList().ForEach(tituloProfissional => tituloProfissional.DataColacaoConclusaoCurso = profissional.DataSolicitacaoRegistro?.AddMonths(-5) ?? MinValue);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.OUTUBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 3), PorcentagemDesconto90PorCento), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Que_Possua_Desconto_Recém_Formado_Em_Novembro_O_Valor_Da_Anuidade_Deve_Ser_2_Duodécimos_Do_Critério_De_Nível_Técnico_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .ComDataSolicitacaoRegistro(Today.AddYears(-1))
                .Criar();
            profissional.TitulosAtivos.ToList().ForEach(tituloProfissional => tituloProfissional.DataColacaoConclusaoCurso = profissional.DataSolicitacaoRegistro?.AddMonths(-5) ?? MinValue);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.NOVEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 2), PorcentagemDesconto90PorCento), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_Que_Possua_Desconto_Recém_Formado_Em_Dezembro_O_Valor_Da_Anuidade_Deve_Ser_1_Duodécimo_Do_Critério_De_Nível_Técnico_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .ComDataSolicitacaoRegistro(Today.AddYears(-1))
                .Criar();
            profissional.TitulosAtivos.ToList().ForEach(tituloProfissional => tituloProfissional.DataColacaoConclusaoCurso = profissional.DataSolicitacaoRegistro?.AddMonths(-5) ?? MinValue);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.DEZEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 1), PorcentagemDesconto90PorCento), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_O_Tipo_De_Critério_Da_Anuidade_Deve_Ser_Anuidade_PF_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico, titulo.AnuidadesProfissional.Last().TipoCriterioCobrancaID);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_De_Um_Profissional_Nível_Técnico_O_Tipo_De_Critério_Do_Título_Deve_Ser_Primeira_Anuidade_PF_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual((int)ETipoCriterioCobrancaAnuidade.Primeira_Anuidade_PF________Nível_Técnico, titulo.TipoCriterioCobrancaID);
        }
    }
}