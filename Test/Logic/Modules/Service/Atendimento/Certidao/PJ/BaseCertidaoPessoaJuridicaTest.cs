namespace Test.Logic.Modules.Service.Atendimento.Certidao.PJ
{
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using FluentDateTime;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Atendimento.Certidao.PJ;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using global::Domain.Logic.Interfaces.Repository.Modules.Atendimento.Certidao.PJ;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Atendimento.Certidao.PF;
    using global::Domain.Logic.Interfaces.Service.Modules.Atendimento.Certidao.PJ;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using global::Domain.Logic.Services.Atendimento.Certidao.PJ;
    using Moq;
    using System;
    using static System.DateTime;

    public abstract class BaseCertidaoPessoaJuridicaTest
    {
        protected readonly ICertidaoPessoaJuridicaService _service;
        protected readonly Mock<ICertidaoPessoaJuridicaRepository> _repository;
        protected readonly Mock<IEmpresaSistemaService> _empresaSerice;
        protected readonly Mock<ICertidaoPessoaFisicaService> _certidaoPFService;
        protected readonly Mock<IProcessoAutoInfracaoRepository> _processoAIRepository;
        protected readonly UsuarioLogado _usuarioLogado;
        protected readonly DateTime _dataValidadeLimiteProfissional = new DateTime(Today.Year + 1, (int)EMes.MARÇO, 1).LastDayOfMonth();

        protected BaseCertidaoPessoaJuridicaTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "94235276808", Email = "email@gmail.com", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 33, PessoaID = 36 };
            _repository = new Mock<ICertidaoPessoaJuridicaRepository>();
            _empresaSerice = new Mock<IEmpresaSistemaService>();
            _certidaoPFService = new Mock<ICertidaoPessoaFisicaService>();
            _processoAIRepository = new Mock<IProcessoAutoInfracaoRepository>();

            _repository.Setup(x => x.Inserir(It.IsAny<CertidaoPessoaJuridica>())).Returns(true);
            _repository.Setup(x => x.Atualizar(It.IsAny<CertidaoPessoaJuridica>())).Returns(true);

            _service = new CertidaoPessoaJuridicaService(_repository.Object, _empresaSerice.Object, _certidaoPFService.Object, _processoAIRepository.Object);
        }

        protected EmpresaSistema ObterEmpresaValida(int empresaPessoaID)
        {
            var naturezaJuridica = NaturezaJuridicaBuilder
                .CriarUmaNovaNaturezaJuridicaBuilder()
                .ComNaturezaJuridicaID(15)
                .ComNome("Teste")
                .ComCodigo("1541")
                .ComGrupoNatureza(EGrupoNaturezaJuridica.ENTIDADES_EMPRESARIAIS)
                .Criar();
            var componente = ComponenteEmpresaBuilder
                .CriarUmNovoComponenteEmpresa()
                .ComCpfCnpj("27539331119")
                .ComNome("Componente nome")
                .ComFormacao("Formacao teste")
                .ComQuantidadeCotas(100)
                .ComQualificacaoPJID(EQualificacaoPJ.Administrador)
                .ComSituacao(ESituacaoComponenteEmpresa.ATIVO)
                .Criar();
            var componente2 = ComponenteEmpresaBuilder
                .CriarUmNovoComponenteEmpresa()
                .ComCpfCnpj("99999999999")
                .ComNome("Componente nome 2")
                .ComFormacao("Formacao teste 2")
                .ComQuantidadeCotas(200)
                .ComQualificacaoPJID(EQualificacaoPJ.Empresário)
                .ComSituacao(ESituacaoComponenteEmpresa.ATIVO)
                .Criar();
            var versao = VersaoBuilder
                .CriarUmaNovaVersao()
                .ComVersaoID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComTipoVersao(ETipoVersao.CNAE)
                .Criar();
            var cnae = CnaeBuilder
                .CriarUmNovoCnae()
                .ComCnaeID(1)
                .ComClasse("Teste Classe")
                .ComVersao(versao)
                .Criar();
            var atividaeEconomica = AtividadeEconomicaPessoaJuridicaBuilder
                .CriarUmaNovaAtividadeEconomicaPessoaJuridica()
                .ComCnae(cnae)
                .ComSituacao(ESituacaoAtividadeEconomicaPessoaJuridica.ATIVA)
                .SendoAtividadePrimaria()
                .Criar();
            var cnae2 = CnaeBuilder
                .CriarUmNovoCnae()
                .ComCnaeID(2)
                .ComClasse("Teste Classe 2")
                .ComVersao(versao)
                .Criar();
            var atividaeEconomica2 = AtividadeEconomicaPessoaJuridicaBuilder
                .CriarUmaNovaAtividadeEconomicaPessoaJuridica()
                .ComCnae(cnae2)
                .ComSituacao(ESituacaoAtividadeEconomicaPessoaJuridica.ATIVA)
                .Criar();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComAnuidadeDoExercicioQuitada(Today.Year, 539, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPessoaID(3)
                .ComNome("Prof")
                .ComNumeroDeRegistro("1454542")
                .ComUfRegistro(EUF.MS)
                .ComRegistroNacionalProfissional("741236985")
                .ComTituloSuperiorDefinitivoValido()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComQuadroTecnicoID(1)
                .ComEmpresaPessoaID(empresaPessoaID)
                .ComSituacao(ESituacao.ATIVO)
                .ComDataInicio(Today.AddMonths(-5))
                .ComNumeroART("130000000")
                .ComProfissionalSistema(profissional)
                .Criar();
            var profissional2 = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComAnuidadeDoExercicioQuitada(Today.Year, 539, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPessoaID(147)
                .ComNome("ProfissionalSistema")
                .ComNumeroDeRegistro("158522")
                .ComUfRegistro(EUF.MS)
                .ComRegistroNacionalProfissional("159753")
                .ComTituloSuperiorDefinitivoValido()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            var quadroTecnico2 = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComQuadroTecnicoID(2)
                .ComEmpresaPessoaID(empresaPessoaID)
                .ComSituacao(ESituacao.ATIVO)
                .ComDataInicio(Today.AddMonths(-6))
                .ComNumeroART("1300000007455")
                .ComProfissionalSistema(profissional2)
                .Criar();
            var empresaOutroQuadroTecnico = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(empresaPessoaID + empresaPessoaID)
                .ComRazaoSocial("Razão social")
                .ComCnpj("95236587412358")
                .Criar();
            var quadroTecnicoOutraEmpresa = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComQuadroTecnicoID(14752)
                .ComEmpresaSistema(empresaOutroQuadroTecnico)
                .ComSituacao(ESituacao.ATIVO)
                .ComDataInicio(Today.AddMonths(-6))
                .ComNumeroART("1300000007455")
                .ComProfissionalSistema(profissional2)
                .Criar();
            profissional2.Empresas.Add(quadroTecnicoOutraEmpresa);
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(empresaPessoaID)
                .ComAnuidadeDoExercicioQuitada(Today.Year, 500)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComCapitalSocial(1000)
                .ComRazaoSocial("Razão social")
                .ComObjetoSocial("ObjetoSocial")
                .ComNaturezaJuridica(naturezaJuridica)
                .ComCnpj("01641511000155")
                .ComDataAbertura(Today.AddYears(-2))
                .ComDataRegistro(Now.AddYears(-1))
                .ComEnderecoDeCorrespondencia()
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_ESPECIAL)
                .AdicionarComponenteEmpresa(componente)
                .AdicionarComponenteEmpresa(componente2)
                .AdicionarAtividadeEconomica(atividaeEconomica)
                .AdicionarAtividadeEconomica(atividaeEconomica2)
                .AdicionarQuadroTecnico(quadroTecnico)
                .AdicionarQuadroTecnico(quadroTecnico2)
                .Criar();

            quadroTecnico.EmpresaSistema = empresa;
            quadroTecnico2.EmpresaSistema = empresa;
            return empresa;
        }
    }
}