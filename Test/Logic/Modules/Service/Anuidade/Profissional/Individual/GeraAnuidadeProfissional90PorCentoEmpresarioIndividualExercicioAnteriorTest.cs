using Domain.Logic.ConstantTypes.Cadastro;

namespace Test.Logic.Modules.Service.Anuidade.Profissional.Individual
{
    using Builders.Administracao;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Anuidade;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Cadastro.PJ;
    using global::Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Moq;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class GeraAnuidadeProfissionalTest
    {
        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Com_Direito_90_Porcento_De_Desconto_Por_Ser_Sócio_Eirele_Com_Todas_As_Empresas_Com_Os_Exercícios_Menores_Que_O_Exercício_Da_Geração_Da_Anuidade_Em_Dia_Com_Exercício_Anterior_Em_Aberto_Com_A_Geração_Ocorrendo_Antes_De_Abril_Deve_Gerar_Anuidade_Individual_Com_Desconto_Somente_No_Exercício_Da_Geração_Da_Anuidade()
        {
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta);
            var valor = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento);
            var valorAnuidade = decimal.Round(valor + valorExercicioAnterior, 2);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(159)
                .ComPontuacao(EmpresaSistema.PontuacaoEmpresaNormal)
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
                .ComInteiro(ExercicioGeracaoAnuidade)
                .Criar();
            configuracaoModuloRepository.Setup(_ => _.ObterConfiguracaoAtivaPorTipo(It.IsAny<ETipoConfiguracaoModulo>())).Returns(configuracaoModulo);

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaMarco, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorAnuidade, anuidade.ValorMenosDesconto());
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Com_Direito_90_Porcento_De_Desconto_Por_Ser_Sócio_Eirele_Com_Todas_As_Empresas_Com_As_Anuidades_Em_Dia_E_Com_Exercício_Anterior_Em_Aberto_Com_A_Geração_Ocorrendo_Antes_De_Abril_E_Com_Exercício_Limite_De_Desconto_Maior_Ou_Igual_Ao_Exercício_Em_Aberto_Deve_Gerar_Anuidade_Individual_Com_Desconto_Em_Ambos_Os_Exercícios()
        {
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta), PorcentagemDesconto90PorCento);
            var valor = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento);
            var valorAnuidade = decimal.Round(valor + valorExercicioAnterior, 2);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(159)
                .ComPontuacao(EmpresaSistema.PontuacaoEmpresaNormal)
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
            configuracaoModuloRepository.Setup(_ => _.ObterConfiguracaoAtivaPorTipo(It.IsAny<ETipoConfiguracaoModulo>())).Returns(configuracaoModulo);

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaMarco, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorAnuidade, anuidade.ValorMenosDesconto());
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Com_Direito_90_Porcento_De_Desconto_Por_Ser_Sócio_Eirele_Com_Exercício_Anterior_Em_Aberto_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Empresário_Individual()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(159)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComPontuacao(EmpresaSistema.PontuacaoEmpresaNormal)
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

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaMarco, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).Any());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).GroupBy(g => g.Exercicio).All(g => g.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_empresário_individual && x.Descricao == ETipoDescontoAnuidade.Empresário_individual.Descricao())));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Com_Direito_90_Porcento_De_Desconto_Por_Ser_Sócio_Eirele_Com_Exercício_Anterior_Em_Aberto_O_Campo_AcrescimoDecrescimoID_Das_Guias_Do_Exercício_Atual_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Empresário_Individual()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(159)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComPontuacao(EmpresaSistema.PontuacaoEmpresaNormal)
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
                .ComInteiro(ExercicioGeracaoAnuidade)
                .Criar();
            configuracaoModuloRepository.Setup(_ => _.ObterConfiguracaoAtivaPorTipo(It.IsAny<ETipoConfiguracaoModulo>())).Returns(configuracaoModulo);

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaMarco, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioGeracaoAnuidade).Any());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioGeracaoAnuidade).GroupBy(g => g.Exercicio).All(g => g.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_empresário_individual && x.Descricao == ETipoDescontoAnuidade.Empresário_individual.Descricao())));
        }
    }
}