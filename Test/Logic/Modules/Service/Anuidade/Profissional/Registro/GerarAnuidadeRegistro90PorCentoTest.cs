namespace Test.Logic.Modules.Service.Anuidade.Profissional.Registro
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GerarAnuidadeRegistroTest
    {
        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Janeiro_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_Integral_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Fevereiro_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_De_11_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento);
            esperado = decimal.Round((esperado / 12) * 11, 2);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.FEVEREIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Marco_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_De_10_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 10);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.MARÇO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Abril_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_De_9_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 9);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.ABRIL, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Maio_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_De_8_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 8);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.MAIO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Junho_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_De_7_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 7);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Julho_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_De_6_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 6);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.JULHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Agosto_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_De_5_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 5);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Setembro_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_De_4_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 4);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.SETEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Outubro_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_De_3_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 3);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.OUTUBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Novembro_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_De_2_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 2);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.NOVEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Dezembro_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_De_1_Duodecimo()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 1);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.DEZEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Com_Direito_90_Porcento_Por_Idade_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Idade()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_IDADE)
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimoID.HasValue));
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave && g.Descricao == ETipoDataDeDescontoProfissional.POR_IDADE.Descricao()));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Com_Direito_90_Porcento_Por_Doença_Grave_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Doença_Grave()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.PORTADOR_DE_DOENÇA_GRAVE)
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimoID.HasValue));
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave && g.Descricao == ETipoDataDeDescontoProfissional.PORTADOR_DE_DOENÇA_GRAVE.Descricao()));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Com_Direito_90_Porcento_Por_Tempo_De_Contribuição_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Tempo_De_Contribuição()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimoID.HasValue));
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave && g.Descricao == ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO.Descricao()));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Sem_Direito_90_Porcento_Por_Idade_O_Campo_AcrescimoDecrescimoID_Das_Guias_Não_Devem_Estar_Preenchidos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => !g.AcrescimoDecrescimoID.HasValue));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Sem_Direito_90_Porcento_Por_Doença_Grave_O_Campo_AcrescimoDecrescimoID_Das_Guias_Não_Devem_Estar_Preenchidos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => !g.AcrescimoDecrescimoID.HasValue));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Sem_Direito_90_Porcento_Por_Tempo_De_Contribuição_O_Campo_AcrescimoDecrescimoID_Das_Guias_Não_Devem_Estar_Preenchidos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => !g.AcrescimoDecrescimoID.HasValue));
        }
    }
}