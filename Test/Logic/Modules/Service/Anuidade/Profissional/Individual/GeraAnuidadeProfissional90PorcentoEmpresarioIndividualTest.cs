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
    using static System.DateTime;

    [TestFixture]
    public partial class GeraAnuidadeProfissionalTest
    {
        [Test]
        public void Dado_Profissional_Com_Direito_90_Porcento_De_Desconto_Por_Ser_Sócio_Eirele_Com_O_Exercício_De_Desconto_Sendo_Maior_Que_A_Geração_Da_Anuidade_Deve_Gerar_Anuidade_Individual_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(159)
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
                .ComInteiro(ExercicioGeracaoAnuidade + 1)
                .Criar();
            configuracaoModuloRepository.Setup(_ => _.ObterConfiguracaoAtivaPorTipo(It.IsAny<ETipoConfiguracaoModulo>())).Returns(configuracaoModulo);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaMarco, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorAnuidadeSuperior, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Profissional_Com_Direito_90_Porcento_De_Desconto_Por_Ser_Sócio_Eirele_Com_Todas_As_Empresas_Com_Todos_Os_Exercícios_Em_Dia_Com_A_Geração_Ocorrendo_Antes_De_Abril_Deve_Gerar_Anuidade_Individual_Com_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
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

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaMarco, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Profissional_Com_Direito_90_Porcento_De_Desconto_Por_Ser_Sócio_Eirele_Com_Todas_As_Empresas_Com_Todos_Os_Exercícios_Em_Dia_Com_A_Geração_Ocorrendo_A_Partir_De_Abril_Deve_Gerar_Anuidade_Individual_Com_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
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
                .ComAnuidadeDoExercicioQuitada(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior)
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
            var valorComMultaEComDesconto = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta), PorcentagemDesconto90PorCento);
            configuracaoModuloRepository.Setup(_ => _.ObterConfiguracaoAtivaPorTipo(It.IsAny<ETipoConfiguracaoModulo>())).Returns(configuracaoModulo);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorComMultaEComDesconto, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Com_Direito_90_Porcento_De_Desconto_Por_Ser_Sócio_Eirele_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Empresário_Individual()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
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

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, Now, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimoID.HasValue));
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_empresário_individual && g.Descricao == ETipoDescontoAnuidade.Empresário_individual.Descricao()));
        }
    }
}