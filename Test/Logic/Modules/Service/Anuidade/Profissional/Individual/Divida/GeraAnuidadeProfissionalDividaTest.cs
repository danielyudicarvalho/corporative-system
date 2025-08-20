using Domain.Logic.ConstantTypes.Cadastro;

namespace Test.Logic.Modules.Service.Anuidade.Profissional.Individual
{
    using Builders.Administracao;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Anuidade;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Cadastro.PJ;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GeraAnuidadeProfissionalTest
    {
        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Em_Que_O_Profissional_Não_Possua_Título_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioGeracaoAnuidade, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Gerar_Dívida_De_Anuidade_Em_Que_O_Profissional_Passua_Titulo_Finalizada_E_O_Motivo_Seja_Conselho_Tecnico_Retornar_Sucesso()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO)
                .ComTituloTecnicoDefinitivoValido()
                .ComEnderecoDeCorrespondencia()
                .Criar();

            profissional.Titulos.First().SituacaoValorID = ESituacaoProfissionalTitulo.FINALIZADO;
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioGeracaoAnuidade, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Em_Que_O_Profissional_Seja_Provisório_Vencido_Deve_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorProvisorioVencido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioGeracaoAnuidade, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Em_Que_O_Profissional_Possua_Anuidade_Do_Exercício_Que_Foi_Cancelada_Por_Cobrança_Na_Dívida_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var anuidadeCanceladaPorCobranca = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(ExercicioGeracaoAnuidade)
                .ComSituacao(ESituacaoAnuidade.CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA)
                .Criar();
            profissional.AnuidadesProfissional.Add(anuidadeCanceladaPorCobranca);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioGeracaoAnuidade, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Em_Que_O_Profissional_Possua_Anuidade_Do_Exercício_Que_Esteja_Em_Recuperação_De_Crédito_Deve_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var anuidadeRecuperacaoCredito = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(ExercicioGeracaoAnuidade)
                .ComSituacao(ESituacaoAnuidade.EM_RECUPERAÇÃO_DE_CRÉDITO)
                .Criar();
            profissional.AnuidadesProfissional.Add(anuidadeRecuperacaoCredito);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioGeracaoAnuidade, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Em_Que_O_Profissional_Possua_Anuidade_Ativa_Para_O_Exercício_Da_Dívida_A_Ser_Gerada_Deve_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioCorrente, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Em_Que_A_Dívida_A_Ser_Gerada_Seja_Anterior_Ao_Registro_Do_Profissional_Deve_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComDataDeRegistroEm(Today.AddDays(-1))
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioCorrente - 1, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Em_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioCorrente, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_O_Tipo_Da_Anuidade_Deve_Ser_Integral()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioCorrente, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAnuidade.Integral, titulo.AnuidadesProfissional.Last().TipoAnuidadeValorID);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_De_Um_Profissional_Nível_Superior_O_Valor_Da_Anuidade_Deve_Ser_O_Valor_Do_Critério_De_Cobrança_De_Nível_Superior()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioCorrente, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorAnuidadeSuperior, titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_De_Um_Profissional_Nível_Superior_O_Tipo_De_Critério_Da_Anuidade_Deve_Ser_Anuidade_PF_Nível_Superior()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioCorrente, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual((int)ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior, titulo.TipoCriterioCobrancaID);
            Assert.AreEqual(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior, titulo.AnuidadesProfissional.Last().TipoCriterioCobrancaID);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_De_Um_Profissional_Nível_Técnico_O_Valor_Da_Anuidade_Deve_Ser_O_Valor_Do_Critério_De_Cobrança_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioCorrente, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorAnuidadeTecnico, titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_De_Um_Profissional_Nível_Técnico_O_Tipo_De_Critério_Da_Anuidade_Deve_Ser_Anuidade_PF_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioCorrente, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual((int)ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico, titulo.TipoCriterioCobrancaID);
            Assert.AreEqual(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico, titulo.AnuidadesProfissional.Last().TipoCriterioCobrancaID);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_Em_Que_O_Profissional_Possua_Desconto_Por_Tempo_De_Contribuição_E_O_Exercício_Da_Dívida_Seja_Maior_Ou_Igual_Ao_Ano_Do_Início_Do_Desconto_O_Tipo_De_Desconto_Da_Dívida_Deve_Ser_Por_Tempo_De_Contribuição()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(Today)
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var criterioCobranca = _criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior);
            var acrescimoDecrescimoDesconto = criterioCobranca.AcrescimosDecrescimos.First(ad => ad.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioCorrente, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoDescontoAnuidade.Por_tempo_de_contribuição, titulo.AnuidadesProfissional.Last().TipoDescontoValorID);
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, acrescimoDecrescimoDesconto.Porcentagem), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_Em_Que_O_Profissional_Possua_Desconto_Por_Tempo_De_Contribuição_E_O_Exercício_Da_Dívida_Seja_Menor_Que_Ano_Do_Início_Do_Desconto_O_Tipo_De_Desconto_Da_Dívida_Deve_Ser_Nulo()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(Today)
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente - 1, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioCorrente - 1, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(null, titulo.AnuidadesProfissional.Last().TipoDescontoValorID);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_Em_Que_O_Profissional_Possua_Desconto_Por_Idade_E_O_Exercício_Da_Dívida_Seja_Maior_Ou_Igual_Ao_Ano_Do_Início_Do_Desconto_O_Tipo_De_Desconto_Da_Dívida_Deve_Ser_Por_Idade()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(Today)
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_IDADE)
                .Criar();
            var criterioCobranca = _criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior);
            var acrescimoDecrescimoDesconto = criterioCobranca.AcrescimosDecrescimos.First(ad => ad.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioCorrente, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoDescontoAnuidade.Por_idade, titulo.AnuidadesProfissional.Last().TipoDescontoValorID);
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, acrescimoDecrescimoDesconto.Porcentagem), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_Em_Que_O_Profissional_Possua_Desconto_Por_Idade_E_O_Exercício_Da_Dívida_Seja_Menor_Que_O_Ano_Do_Início_Do_Desconto_O_Tipo_De_Desconto_Da_Dívida_Deve_Ser_Nulo()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(Today)
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_IDADE)
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente - 1, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioCorrente - 1, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(null, titulo.AnuidadesProfissional.Last().TipoDescontoValorID);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_Em_Que_O_Profissional_Possua_Desconto_Por_Doença_Grave_E_O_Exercício_Da_Dívida_Seja_Maior_Ou_Igual_Ao_Ano_Do_Início_Do_Desconto_O_Tipo_De_Desconto_Da_Dívida_Deve_Ser_Por_Doença_Grave()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(Today)
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.PORTADOR_DE_DOENÇA_GRAVE)
                .Criar();
            var criterioCobranca = _criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior);
            var acrescimoDecrescimoDesconto = criterioCobranca.AcrescimosDecrescimos.First(ad => ad.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioCorrente, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoDescontoAnuidade.Portador_de_doença_grave, titulo.AnuidadesProfissional.Last().TipoDescontoValorID);
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, acrescimoDecrescimoDesconto.Porcentagem), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_Em_Que_O_Profissional_Possua_Desconto_Por_Doença_Grave_E_O_Exercício_Da_Dívida_Seja_Menor_Que_O_Ano_Do_Início_Do_Desconto_O_Tipo_De_Desconto_Da_Dívida_Deve_Ser_Nulo()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(Today)
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.PORTADOR_DE_DOENÇA_GRAVE)
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente - 1, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioCorrente - 1, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(null, titulo.AnuidadesProfissional.Last().TipoDescontoValorID);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_Em_Que_O_Profissional_Seja_Sócio_Eireli_E_Sua_Empresa_Esteja_Em_Dia_Com_A_Anuidade_E_O_Exercício_Da_Dívida_Seja_Maior_Ou_Igual_Ao_Ano_Limite_Do_Desconto_O_Tipo_De_Desconto_Da_Dívida_Deve_Ser_Empresário_Individual()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(159)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComNaturezaJuridicaID((int)new NaturezaJuridica().ObterNaturezasEireli().First())
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior)
                .Criar();
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComProfissionalSistema(profissional)
                .ComEmpresaSistema(empresaSistema)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var componenteEmpresa = ComponenteEmpresaBuilder
                .CriarUmNovoComponenteEmpresa()
                .ComProfissionalSistema(quadroTecnico.ProfissionalSistema)
                .ComSituacao(ESituacaoComponenteEmpresa.ATIVO)
                .Criar();
            componenteEmpresa.PessoaJuridica = empresaSistema;
            empresaSistema.Componentes.Add(componenteEmpresa);
            profissional.Empresas.Add(quadroTecnico);
            var configuracaoModulo = ConfiguracaoModuloBuilder
                .CriarUmaNovaConfiguracaoModulo()
                .ComInteiro(ExercicioCorrente)
                .Criar();
            var criterioCobranca = _criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior);
            var acrescimoDecrescimoDesconto = criterioCobranca.AcrescimosDecrescimos.First(ad => ad.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_empresário_individual);
            configuracaoModuloRepository.Setup(_ => _.ObterConfiguracaoAtivaPorTipo(It.IsAny<ETipoConfiguracaoModulo>())).Returns(configuracaoModulo);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioCorrente, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoDescontoAnuidade.Empresário_individual, titulo.AnuidadesProfissional.Last().TipoDescontoValorID);
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, acrescimoDecrescimoDesconto.Porcentagem), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_Em_Que_O_Profissional_Seja_Sócio_Eireli_E_Sua_Empresa_Esteja_Em_Dia_Com_A_Anuidade_E_O_Exercício_Da_Dívida_Seja_Menor_Que_O_Ano_Limite_Do_Desconto_O_Tipo_De_Desconto_Da_Dívida_Deve_Ser_Nulo()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(159)
                .ComNaturezaJuridicaID((int)new NaturezaJuridica().ObterNaturezasEireli().First())
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior)
                .Criar();
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComProfissionalSistema(profissional)
                .ComEmpresaSistema(empresaSistema)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var componenteEmpresa = ComponenteEmpresaBuilder
                .CriarUmNovoComponenteEmpresa()
                .ComProfissionalSistema(quadroTecnico.ProfissionalSistema)
                .ComSituacao(ESituacaoComponenteEmpresa.ATIVO)
                .Criar();
            componenteEmpresa.PessoaJuridica = empresaSistema;
            empresaSistema.Componentes.Add(componenteEmpresa);
            profissional.Empresas.Add(quadroTecnico);
            var configuracaoModulo = ConfiguracaoModuloBuilder
                .CriarUmaNovaConfiguracaoModulo()
                .ComInteiro(ExercicioCorrente)
                .Criar();
            configuracaoModuloRepository.Setup(_ => _.ObterConfiguracaoAtivaPorTipo(It.IsAny<ETipoConfiguracaoModulo>())).Returns(configuracaoModulo);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente - 1, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioCorrente - 1, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(null, titulo.AnuidadesProfissional.Last().TipoDescontoValorID);
        }
    }
}