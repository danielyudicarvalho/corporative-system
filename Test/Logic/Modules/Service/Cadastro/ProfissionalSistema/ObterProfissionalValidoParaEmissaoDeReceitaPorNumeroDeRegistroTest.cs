namespace Test.Logic.Modules.Service.Cadastro.ProfissionalSistema
{
    using Builders.Art;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Services.Cadastro.PessoaFisica.ProfissionalSistema;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class ObterProfissionalValidoParaEmissaoDeReceitaTest
    {
        private readonly IProfissionalSistemaService _service;
        private readonly Mock<IProfissionalSistemaRepository> _repository;

        public ObterProfissionalValidoParaEmissaoDeReceitaTest()
        {
            _repository = new Mock<IProfissionalSistemaRepository>();

            _service = new ProfissionalSistemaService(_repository.Object);
        }

        [Test]
        public void Dado_Um_Número_De_Registro_Vázio_Ou_Nulo_Deve_Retornar_Quebra_De_Regra_Com_Código_Da_Mensagem_Sendo_Profissional_Não_Localizado_Na_Base_De_Dados()
        {
            _repository.Setup(_ => _.ObterPorNumeroRegistroUFRegistro(It.IsAny<string>(), It.IsAny<EUF>()));

            var profissional = _service.ObterProfissionalValidoParaEmissaoDeReceitaPorNumeroDeRegistro(0, string.Empty);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
            Assert.AreEqual(EMensagemValidacao.Profissional_não_localizado_na_base_de_dados, (EMensagemValidacao)profissional.CodigoMensagem);
        }

        [Test]
        public void Dado_Um_Número_De_Registro_Sem_UF_Deve_Retornar_Quebra_De_Regra_Com_Código_Da_Mensagem_Sendo_Profissional_Não_Localizado_Na_Base_De_Dados()
        {
            _repository.Setup(_ => _.ObterPorNumeroRegistroUFRegistro(It.IsAny<string>(), It.IsAny<EUF>()));

            var profissional = _service.ObterProfissionalValidoParaEmissaoDeReceitaPorNumeroDeRegistro(0, "123456");

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
            Assert.AreEqual(EMensagemValidacao.Profissional_não_localizado_na_base_de_dados, (EMensagemValidacao)profissional.CodigoMensagem);
        }

        //[Test]
        //public void Dado_Um_Número_De_Registro_Com_UF_Que_Esteja_Na_Base_Do_Crea_E_Esteja_Com_Débito_De_Anuidade_Deve_Retornar_Quebra_De_Regra_Com_Código_Da_Mensagem_Sendo_Profissional_Com_Pendências_Junto_Ao_CREA_MS()
        //{
        //    var numeroRegistro = "123456";
        //    var ufRegistro = EUF.MS;
        //    var anuidadeAnterior = AnuidadeProfissionalBuilder
        //        .CriarUmaNovaAnuidadeProfissional()
        //        .ComAno(Today.Year - 1)
        //        .ComSituacao(ESituacaoAnuidade.ATIVA)
        //        .EmAberto(500, Today.Year - 1)
        //        .Criar();
        //    var anuidadeProfissional = AnuidadeProfissionalBuilder
        //        .CriarUmaNovaAnuidadeProfissional()
        //        .ComSituacao(ESituacaoAnuidade.ATIVA)
        //        .EmAbertoComNossoNumero(10, Today.Year)
        //        .ComAno(Today.Year)
        //        .Criar();
        //   var art = ArtBuilder
        //        .CriarUmaNovaArt()
        //        .ComArtID(10)
        //        .ComSituacao(ESituacaoART.ATIVA)
        //        .ComSaldoRA(51)
        //        .ComQtdMaximaRA(51)
        //        .ComDataValidadeSaldoRA(Today.AddDays(1))
        //        .Criar();
        //    var profissionalSistema = ProfissionalSistemaBuilder
        //        .CriarUmNovoProfissional()
        //        .ComCpf("03272433503")
        //        .AdicionarAnuidade(anuidadeProfissional)
        //        .AdicionarAnuidade(anuidadeAnterior)
        //        .ComUfRegistro(ufRegistro)
        //        .ComNumeroDeRegistro(numeroRegistro)
        //        .ComRegistroNacionalProfissional("123456")
        //        .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
        //        .AdicionarART(art)
        //        .Criar();
        //    _repository.Setup(_ => _.ObterPorNumeroRegistroUFRegistro(It.IsAny<string>(), It.IsAny<EUF>())).Returns(profissionalSistema);

        //    var profissional = _service.ObterProfissionalValidoParaEmissaoDeReceitaPorNumeroDeRegistro(ufRegistro, numeroRegistro);

        //    Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        //    Assert.AreEqual(EMensagemValidacao.Profissional_com_pendências_junto_ao_CREA___MS, (EMensagemValidacao)profissional.CodigoMensagem);
        //}

        [Test]
        public void Dado_Um_Número_De_Registro_Com_UF_Que_Esteja_Na_Base_Do_Crea_E_Esteja_Com_Débito_De_Anuidade_Não_Deve_Retornar_Quebra_De_Regra()
        {
            const string numeroRegistro = "123456";
            const EUF ufRegistro = EUF.MS;
            var anuidadeAnterior = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAno(Today.Year - 1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(500, Today.Year - 1)
                .Criar();
            var anuidadeProfissional = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAbertoComNossoNumero(10, Today.Year)
                .ComAno(Today.Year)
                .Criar();
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComSaldoRA(51)
                .ComQtdMaximaRA(51)
                .ComDataValidadeSaldoRA(Today.AddDays(1))
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComCpf("03272433503")
                .AdicionarAnuidade(anuidadeProfissional)
                .AdicionarAnuidade(anuidadeAnterior)
                .ComUfRegistro(ufRegistro)
                .ComNumeroDeRegistro(numeroRegistro)
                .ComTituloQueEmiteRA()
                .ComRegistroNacionalProfissional("123456")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarART(art)
                .Criar();
            _repository.Setup(_ => _.ObterPorNumeroRegistroUFRegistro(It.IsAny<string>(), It.IsAny<EUF>())).Returns(profissionalSistema);

            var profissional = _service.ObterProfissionalValidoParaEmissaoDeReceitaPorNumeroDeRegistro(ufRegistro, numeroRegistro);

            Assert.True(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Número_De_Registro_Com_UF_Que_Esteja_Na_Base_Do_Crea_E_Que_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra_Com_Código_Da_Mensagem_Sendo_Profissional_Não_Está_Ativo()
        {
            const string numeroRegistro = "123456";
            const EUF ufRegistro = EUF.MS;
            var anuidadeAnterior = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAno(Today.Year - 1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(500, Today.Year - 1)
                .Criar();
            var anuidadeProfissional = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .QuiteAutomatico(10, Today.Year)
                .ComAno(Today.Year)
                .Criar();
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComSaldoRA(51)
                .ComQtdMaximaRA(51)
                .ComDataValidadeSaldoRA(Today.AddDays(1))
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComCpf("03272433503")
                .AdicionarAnuidade(anuidadeProfissional)
                .AdicionarAnuidade(anuidadeAnterior)
                .ComUfRegistro(ufRegistro)
                .ComNumeroDeRegistro(numeroRegistro)
                .ComTituloQueEmiteRA()
                .ComRegistroNacionalProfissional("123456")
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .AdicionarART(art)
                .Criar();
            _repository.Setup(_ => _.ObterPorNumeroRegistroUFRegistro(It.IsAny<string>(), It.IsAny<EUF>())).Returns(profissionalSistema);

            var profissional = _service.ObterProfissionalValidoParaEmissaoDeReceitaPorNumeroDeRegistro(ufRegistro, numeroRegistro);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
            Assert.AreEqual(EMensagemValidacao.Profissional_não_está_ativo, (EMensagemValidacao)profissional.CodigoMensagem);
        }

        [Test]
        public void Dado_Um_Número_De_Registro_Com_UF_Que_Esteja_Na_Base_Do_Crea_E_Que_Não_Possua_RNP_Deve_Retornar_Quebra_De_Regra_Com_Código_Da_Mensagem_Sendo_Profissional_Não_Possui_RNP()
        {
            const string numeroRegistro = "123456";
            const EUF ufRegistro = EUF.MS;
            var anuidadeAnterior = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAno(Today.Year - 1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(500, Today.Year - 1)
                .Criar();
            var anuidadeProfissional = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .QuiteAutomatico(10, Today.Year)
                .ComAno(Today.Year)
                .Criar();
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComSaldoRA(51)
                .ComQtdMaximaRA(51)
                .ComDataValidadeSaldoRA(Today.AddDays(1))
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComCpf("03272433503")
                .AdicionarAnuidade(anuidadeProfissional)
                .AdicionarAnuidade(anuidadeAnterior)
                .ComUfRegistro(ufRegistro)
                .ComNumeroDeRegistro(numeroRegistro)
                .ComTituloQueEmiteRA()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarART(art)
                .Criar();
            _repository.Setup(_ => _.ObterPorNumeroRegistroUFRegistro(It.IsAny<string>(), It.IsAny<EUF>())).Returns(profissionalSistema);

            var profissional = _service.ObterProfissionalValidoParaEmissaoDeReceitaPorNumeroDeRegistro(ufRegistro, numeroRegistro);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
            Assert.AreEqual(EMensagemValidacao.Profissional_não_possui_RNP, (EMensagemValidacao)profissional.CodigoMensagem);
        }

        //[Test]
        //public void Dado_Um_Número_De_Registro_Com_UF_Que_Esteja_Na_Base_Do_Crea_E_Que_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra_Com_Código_Da_Mensagem_Sendo_Profissional_Não_Possui_Saldo_Para_Emissão_De_RA()
        //{
        //    const string numeroRegistro = "123456";
        //    const EUF ufRegistro = EUF.MS;
        //    var anuidadeAnterior = AnuidadeProfissionalBuilder
        //        .CriarUmaNovaAnuidadeProfissional()
        //        .ComAno(Today.Year - 1)
        //        .ComSituacao(ESituacaoAnuidade.ATIVA)
        //        .EmAberto(500, Today.Year - 1)
        //        .Criar();
        //    var anuidadeProfissional = AnuidadeProfissionalBuilder
        //        .CriarUmaNovaAnuidadeProfissional()
        //        .ComSituacao(ESituacaoAnuidade.ATIVA)
        //        .QuiteAutomatico(10, Today.Year)
        //        .ComAno(Today.Year)
        //        .Criar();
        //    var profissionalSistema = ProfissionalSistemaBuilder
        //        .CriarUmNovoProfissional()
        //        .ComCpf("03272433503")
        //        .AdicionarAnuidade(anuidadeProfissional)
        //        .AdicionarAnuidade(anuidadeAnterior)
        //        .ComUfRegistro(ufRegistro)
        //        .ComNumeroDeRegistro(numeroRegistro)
        //        .ComTituloQueEmiteRA()
        //        .ComRegistroNacionalProfissional("123456")
        //        .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
        //        .Criar();
        //    _repository.Setup(_ => _.ObterPorNumeroRegistroUFRegistro(It.IsAny<string>(), It.IsAny<EUF>())).Returns(profissionalSistema);

        //    var profissional = _service.ObterProfissionalValidoParaEmissaoDeReceitaPorNumeroDeRegistro(ufRegistro, numeroRegistro);

        //    Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        //    Assert.AreEqual(EMensagemValidacao.Profissional_não_possui_saldo_para_emissão_de_RA, (EMensagemValidacao)profissional.CodigoMensagem);
        //}

        [Test]
        public void Dado_Um_Número_De_Registro_Com_UF_Que_Esteja_Na_Base_Do_Crea_E_Que_Não_Esteja_Com_Débito_De_Anuidade_E_Não_Possua_Restrição_E_Não_Possua_Títulos_Que_Emitam_Receita_O_Código_Da_Mensagem_Sendo_Profissional_Não_Está_Habilitado_Para_Emitir_Receita_Agronômica()
        {
            const string numeroRegistro = "123456";
            const EUF ufRegistro = EUF.MS;
            var anuidadeProfissional = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .QuiteAutomatico(10, Today.Year)
                .ComAno(Today.Year)
                .Criar();
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComSaldoRA(51)
                .ComQtdMaximaRA(51)
                .ComDataValidadeSaldoRA(Today.AddDays(1))
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComCpf("03272433503")
                .AdicionarAnuidade(anuidadeProfissional)
                .ComTituloSuperiorDefinitivoValido()
                .ComUfRegistro(ufRegistro)
                .ComNumeroDeRegistro(numeroRegistro)
                .ComRegistroNacionalProfissional("123456")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarART(art)
                .Criar();
            _repository.Setup(_ => _.ObterPorNumeroRegistroUFRegistro(It.IsAny<string>(), It.IsAny<EUF>())).Returns(profissionalSistema);

            var profissional = _service.ObterProfissionalValidoParaEmissaoDeReceitaPorNumeroDeRegistro(ufRegistro, numeroRegistro);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
            Assert.AreEqual(EMensagemValidacao.Profissional_não_está_habilitado_para_emitir_receita_agronômica__________, (EMensagemValidacao)profissional.CodigoMensagem);
        }

        [Test]
        public void Dado_Um_Número_De_Registro_Com_UF_Que_Esteja_Na_Base_Do_Crea_E_Que_Não_Esteja_Com_Débito_De_Anuidade_E_Não_Possua_Restrição_E_Possua_Títulos_Que_Emitam_Receita_Não_Deve_Retornar_Quebra_De_Regra()
        {
            const string numeroRegistro = "123456";
            const EUF ufRegistro = EUF.MS;
            var anuidadeProfissional = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .QuiteAutomatico(10, Today.Year)
                .ComAno(Today.Year)
                .Criar();
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComSaldoRA(51)
                .ComQtdMaximaRA(51)
                .ComDataValidadeSaldoRA(Today.AddDays(1))
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComCpf("03272433503")
                .AdicionarAnuidade(anuidadeProfissional)
                .ComTituloQueEmiteRA()
                .ComUfRegistro(ufRegistro)
                .ComNumeroDeRegistro(numeroRegistro)
                .ComRegistroNacionalProfissional("123456")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarART(art)
                .Criar();
            _repository.Setup(_ => _.ObterPorNumeroRegistroUFRegistro(It.IsAny<string>(), It.IsAny<EUF>())).Returns(profissionalSistema);

            var profissional = _service.ObterProfissionalValidoParaEmissaoDeReceitaPorNumeroDeRegistro(ufRegistro, numeroRegistro);

            Assert.True(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Número_De_Registro_Com_UF_Que_Esteja_Na_Base_Do_Crea_E_Que_Não_Esteja_Com_Débito_De_Anuidade_E_Possua_Restrição_E_Não_Possua_Títulos_Que_Emitam_Receita_Não_Deve_Retornar_Quebra_De_Regra()
        {
            const string numeroRegistro = "123456";
            const EUF ufRegistro = EUF.MS;
            var anuidadeProfissional = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .QuiteAutomatico(10, Today.Year)
                .ComAno(Today.Year)
                .Criar();
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComSaldoRA(51)
                .ComQtdMaximaRA(51)
                .ComDataValidadeSaldoRA(Today.AddDays(1))
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComCpf("03272433503")
                .AdicionarAnuidade(anuidadeProfissional)
                .ComTituloSuperiorDefinitivoValido()
                .ComUfRegistro(ufRegistro)
                .ComNumeroDeRegistro(numeroRegistro)
                .ComRestricaoValida(ETipoRestricao.Decisão_Judicial________Permite_emissão_RA)
                .ComRegistroNacionalProfissional("123456")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarART(art)
                .Criar();
            _repository.Setup(_ => _.ObterPorNumeroRegistroUFRegistro(It.IsAny<string>(), It.IsAny<EUF>())).Returns(profissionalSistema);

            var profissional = _service.ObterProfissionalValidoParaEmissaoDeReceitaPorNumeroDeRegistro(ufRegistro, numeroRegistro);

            Assert.True(profissional.EhValido, profissional.ObterMensagensPorExtenso());
            Assert.True(profissional.HabilitadoEmissaoReceitaPorMandadoSeguranca);
        }

        [Test]
        public void Dado_Um_Número_De_Registro_Com_UF_Que_Esteja_Na_Base_Do_Crea_E_Que_Não_Esteja_Com_Débito_De_Anuidade_E_Possua_Restrição_E_Possua_Títulos_Que_Emitam_Receita_Não_Deve_Retornar_Quebra_De_Regra()
        {
            const string numeroRegistro = "123456";
            const EUF ufRegistro = EUF.MS;
            var anuidadeProfissional = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .QuiteAutomatico(10, Today.Year)
                .ComAno(Today.Year)
                .Criar();
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComSaldoRA(51)
                .ComQtdMaximaRA(51)
                .ComDataValidadeSaldoRA(Today.AddDays(1))
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComCpf("03272433503")
                .AdicionarAnuidade(anuidadeProfissional)
                .ComTituloQueEmiteRA()
                .ComUfRegistro(ufRegistro)
                .ComNumeroDeRegistro(numeroRegistro)
                .ComRestricaoValida(ETipoRestricao.Decisão_Judicial________Permite_emissão_RA)
                .ComRegistroNacionalProfissional("123456")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarART(art)
                .Criar();
            _repository.Setup(_ => _.ObterPorNumeroRegistroUFRegistro(It.IsAny<string>(), It.IsAny<EUF>())).Returns(profissionalSistema);

            var profissional = _service.ObterProfissionalValidoParaEmissaoDeReceitaPorNumeroDeRegistro(ufRegistro, numeroRegistro);

            Assert.True(profissional.EhValido, profissional.ObterMensagensPorExtenso());
            Assert.True(profissional.HabilitadoEmissaoReceitaPorMandadoSeguranca);
        }
    }
}