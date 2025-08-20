namespace Test.Logic.Modules.Service.Anuidade.Profissional.Registro
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GerarAnuidadeRegistroTest
    {
        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Com_Mais_De_Um_Título_Superior_Em_Janeiro_E_A_Menor_Data_De_Colação_De_Grau_Seja_Em_Até_180_Dias_Da_Solicitacao_Gera_Anuidade_Valor_Integral_Com_90_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorEDataColacaoRegistroValido(Today.AddDays(-20), UsuarioLogado.PessoaID)
                .ComTituloSuperiorEDataColacaoRegistroValido(Today.AddDays(-150), UsuarioLogado.PessoaID)
                .ComDataSolicitacaoRegistro(Today.AddDays(-10))
                .TendoDescontoPrimeiroRegistro()
                .Criar();
            var esperado = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Com_Mais_De_Um_Título_Superior_Em_Janeiro_E_A_Menor_Data_De_Colação_De_Grau_Seja_Em_Mais_De_180_Dias_Da_Solicitacao_Gera_Anuidade_Valor_Integral()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorEDataColacaoRegistroValido(Today.AddDays(-20), UsuarioLogado.PessoaID)
                .ComTituloSuperiorEDataColacaoRegistroValido(Today.AddDays(-250), UsuarioLogado.PessoaID)
                .ComDataSolicitacaoRegistro(Today.AddDays(-10))
                .TendoDescontoPrimeiroRegistro()
                .Criar();
            var esperado = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDescontoJaneiro);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Técnico_Solicita_Registro_Com_Mais_De_Um_Título_Técnico_Em_Janeiro_E_A_Menor_Data_De_Colação_De_Grau_Seja_Em_Até_180_Dias_Da_Solicitacao_Gera_Anuidade_Valor_Integral_Com_90_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoEDataColacaoRegistroValido(Today.AddDays(-20), UsuarioLogado.PessoaID)
                .ComTituloTecnicoEDataColacaoRegistroValido(Today.AddDays(-150), UsuarioLogado.PessoaID)
                .ComDataSolicitacaoRegistro(Today.AddDays(-10))
                .TendoDescontoPrimeiroRegistro()
                .Criar();
            var esperado = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeTecnico, PorcentagemDesconto90PorCento);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioCorrente, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Técnico_Solicita_Registro_Com_Mais_De_Um_Título_Técnico_Em_Janeiro_E_A_Menor_Data_De_Colação_De_Grau_Seja_Em_Mais_De_180_Dias_Da_Solicitacao_Gera_Anuidade_Valor_Integral()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoEDataColacaoRegistroValido(Today.AddDays(-20), UsuarioLogado.PessoaID)
                .ComTituloTecnicoEDataColacaoRegistroValido(Today.AddDays(-250), UsuarioLogado.PessoaID)
                .ComDataSolicitacaoRegistro(Today.AddDays(-10))
                .TendoDescontoPrimeiroRegistro()
                .Criar();
            var esperado = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeTecnico, PorcentagemDescontoJaneiro);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioCorrente, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Janeiro_E_Colou_Grau_Em_Até_180_Dias_Da_Solicitacao_Gera_Anuidade_Valor_Integral_Com_90_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorEDataColacaoRegistroValido(Today.AddDays(-20), UsuarioLogado.PessoaID)
                .ComDataSolicitacaoRegistro(Today.AddDays(-10))
                .TendoDescontoPrimeiroRegistro()
                .Criar();
            var esperado = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Janeiro_E_Colou_Grau_Á_Mais_De_180_Dias_Da_Solicitacao_Gera_Anuidade_Valor_Integral_Com_15_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorEDataColacaoRegistroValido(Today.AddDays(-362), UsuarioLogado.PessoaID)
                .ComDataSolicitacaoRegistro(Today.AddDays(-181))
                .Criar();
            var esperado = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDescontoJaneiro);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Que_Colou_Grau_Em_Até_180_Dias_Da_Solicitação_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Tempo_De_Contribuição()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorEDataColacaoRegistroValido(Today.AddDays(-360), UsuarioLogado.PessoaID)
                .ComDataSolicitacaoRegistro(Today.AddDays(-181))
                .TendoDescontoPrimeiroRegistro()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.Any(g => g.AcrescimoDecrescimoID.HasValue));
            Assert.True(titulo.Guias.Any(g => g.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_recém___formado && g.Descricao == EAcrescimoDecrescimo.Desconto_recém___formado.Descricao()));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Que_Colou_Grau_Á_Mais_De_180_Dias_Da_Solicitação_O_Campo_AcrescimoDecrescimoID_Da_Guia_Não_Deve_Estar_Preenchido()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorEDataColacaoRegistroValido(Today.AddDays(-365), UsuarioLogado.PessoaID)
                .ComDataSolicitacaoRegistro(Today.AddDays(-181))
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).All(g => g.AcrescimoDecrescimo?.AcrescimoDecrescimoValorID != EAcrescimoDecrescimo.Desconto_recém___formado));
        }
    }
}