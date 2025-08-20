namespace Test.Logic.Modules.Service.Anuidade.Profissional.Registro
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
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using Moq;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class GerarAnuidadeRegistroTest
    {

        [Test]
        public void Ao_Solicitar_Registro_Em_Janeiro_E_For_Sócio_Eirele_De_Uma_Empresa_Do_Tipo_Visto_Gera_Anuidade_Valor_Integral_Sem_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDescontoJaneiro);
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(159)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO)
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
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }


        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Janeiro_E_Tem_Desconto_90_Porcento_De_Desconto_Por_Ser_Sócio_Eirele_Gera_Anuidade_Valor_Integral_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento);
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
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Fevereiro_E_Tem_Desconto_90_Porcento_De_Desconto_Por_Ser_Sócio_Eirele_Gera_Anuidade_Valor_De_11_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento);
            esperado = decimal.Round((esperado / 12) * 11, 2);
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
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.FEVEREIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Marco_E_Tem_Desconto_90_Porcento_De_Desconto_Por_Ser_Sócio_Eirele_Gera_Anuidade_Valor_De_10_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 10);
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
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.MARÇO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Abril_E_Tem_Desconto_90_Porcento_De_Desconto_Por_Ser_Sócio_Eirele_Gera_Anuidade_Valor_De_9_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 9);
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
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.ABRIL, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Maio_E_Tem_Desconto_90_Porcento_De_Desconto_Por_Ser_Sócio_Eirele_Gera_Anuidade_Valor_De_8_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 8);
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
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.MAIO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Junho_E_Tem_Desconto_90_Porcento_De_Desconto_Por_Ser_Sócio_Eirele_Gera_Anuidade_Valor_De_7_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 7);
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
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Julho_E_Tem_Desconto_90_Porcento_De_Desconto_Por_Ser_Sócio_Eirele_Gera_Anuidade_Valor_De_6_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 6);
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
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.JULHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Agosto_E_Tem_Desconto_90_Porcento_De_Desconto_Por_Ser_Sócio_Eirele_Gera_Anuidade_Valor_De_5_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 5);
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
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Setembro_E_Tem_Desconto_90_Porcento_De_Desconto_Por_Ser_Sócio_Eirele_Gera_Anuidade_Valor_De_4_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 4);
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
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.SETEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Outubro_E_Tem_Desconto_90_Porcento_De_Desconto_Por_Ser_Sócio_Eirele_Gera_Anuidade_Valor_De_3_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 3);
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
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.OUTUBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Novembro_E_Tem_Desconto_90_Porcento_De_Desconto_Por_Ser_Sócio_Eirele_Gera_Anuidade_Valor_De_2_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 2);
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
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.NOVEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Registro_Em_Dezembro_E_Tem_Desconto_90_Porcento_De_Desconto_Por_Ser_Sócio_Eirele_Gera_Anuidade_Valor_De_1_Duodecimo()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 1);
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
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.DEZEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Com_Direito_90_Porcento_De_Desconto_Por_Ser_Sócio_Eirele_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Idade()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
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
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimoID.HasValue));
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_empresário_individual && g.Descricao == ETipoDescontoAnuidade.Empresário_individual.Descricao()));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Sem_Direito_90_Porcento_De_Desconto_Por_Ser_Sócio_Eirele_O_Campo_AcrescimoDecrescimoID_Das_Guias_Não_Devem_Estar_Preenchidos()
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
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimo?.AcrescimoDecrescimoValorID != EAcrescimoDecrescimo.Desconto_empresário_individual));
        }
    }
}