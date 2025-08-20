namespace Test.Logic.Modules.Service.Art.Emissao
{
    using Test.Logic.Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Builders.Art;
    using Builders.Cadastro;
    using Builders.Cadastro.Endereco;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Financeiro;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Art;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Art;
    using global::Domain.Logic.Interfaces.Repository.Modules.Art.Cub;
    using global::Domain.Logic.Interfaces.Repository.Modules.Art.Tos;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Art;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro;
    using global::Domain.Logic.Services.Art.Emissao;
    using global::Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Art;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;
    using global::Domain.Logic.Entities.Galera;

    [TestFixture]
    public partial class EmissaoArtTest : BaseServiceTest
    {
        private readonly Mock<IArtRepository> repository;
        private readonly Mock<IProfissionalSistemaRepository> profissionalSistemaRepository;
        private readonly Mock<IFinalidadeArtRepository> _finalidadeArtRepository;
        private readonly Mock<IConvenioRepository> _convenioRepository;
        private readonly Mock<ICubAtividadeTipoObraServicoArtRepository> cubRepository;
        private readonly Mock<ITipoObraServicoArtRepository> tipoObraServicoArtRepository;
        private readonly Mock<IReferenciaCalculoCubRepository> referenciaCalculoCubRepository;
        private readonly Mock<IEntidadeClasseRepository> _entidadeClasseRepository;
        private readonly Mock<IPessoaRepository> _pessoaRepository;
        private readonly Mock<IUnidadeAtividadeArtRepository> unidadeAtividadeArtRepository;
        private readonly Mock<IAtividadeArtRepository> atividadeArtRepository;
        private readonly Mock<INivelOperacaoArtRepository> nivelOperacaoArtRepository;
        private readonly Mock<INumeroArtRaRepository> _numeroArtRaRepository;
        private readonly Mock<IArtSubstituicaoService> _artSubstituicaoService;
        private readonly Mock<ITituloFinanceiroArtService> _gerarTituloFinanceiroArtService;
        private readonly Mock<ICriterioCobrancaRepository> _criterioCobrancaRepository;
        private readonly Mock<IArtSistemaLegadoRepository> artSistemaLegadoRepository;
        private readonly Mock<IConfiguracaoModuloRepository> configuracaoModuloRepository;
        private readonly IEmissaoArtService service;
        private readonly decimal _valorFaixa1ObraServico = new decimal(82.94);
        private readonly decimal _valorFaixa2ObraServico = new decimal(145.15);
        private readonly decimal _valorFaixa3ObraServico = new decimal(218.54);

        public EmissaoArtTest()
        {
            _usuarioLogado.PerfilID = EPerfil.PROFISSIONAL_DO_SISTEMA.ToInt32();
            repository = new Mock<IArtRepository>();
            profissionalSistemaRepository = new Mock<IProfissionalSistemaRepository>();
            _finalidadeArtRepository = new Mock<IFinalidadeArtRepository>();
            _convenioRepository = new Mock<IConvenioRepository>();
            tipoObraServicoArtRepository = new Mock<ITipoObraServicoArtRepository>();
            cubRepository = new Mock<ICubAtividadeTipoObraServicoArtRepository>();
            referenciaCalculoCubRepository = new Mock<IReferenciaCalculoCubRepository>();
            _entidadeClasseRepository = new Mock<IEntidadeClasseRepository>();
            _pessoaRepository = new Mock<IPessoaRepository>();
            unidadeAtividadeArtRepository = new Mock<IUnidadeAtividadeArtRepository>();
            atividadeArtRepository = new Mock<IAtividadeArtRepository>();
            nivelOperacaoArtRepository = new Mock<INivelOperacaoArtRepository>();
            _numeroArtRaRepository = new Mock<INumeroArtRaRepository>();
            _artSubstituicaoService = new Mock<IArtSubstituicaoService>();
            _gerarTituloFinanceiroArtService = new Mock<ITituloFinanceiroArtService>();
            _criterioCobrancaRepository = new Mock<ICriterioCobrancaRepository>();
            artSistemaLegadoRepository = new  Mock<IArtSistemaLegadoRepository>();
            configuracaoModuloRepository = new Mock<IConfiguracaoModuloRepository>();

            repository.Setup(x => x.Inserir(It.IsAny<Art>())).Returns(true);
            repository.Setup(x => x.Atualizar(It.IsAny<Art>())).Returns(true);
            repository.Setup(x => x.AtualizarComExclusao(It.IsAny<Art>())).Returns(true);

            artSistemaLegadoRepository.Setup(x => x.Atualizar(It.IsAny<ArtSistemaLegado>())).Returns(true);

            service = new EmissaoArtService(repository.Object, profissionalSistemaRepository.Object, _finalidadeArtRepository.Object, _convenioRepository.Object, cubRepository.Object,
                tipoObraServicoArtRepository.Object, referenciaCalculoCubRepository.Object, _entidadeClasseRepository.Object, _pessoaRepository.Object, unidadeAtividadeArtRepository.Object,
                atividadeArtRepository.Object, nivelOperacaoArtRepository.Object, _numeroArtRaRepository.Object, _artSubstituicaoService.Object, _gerarTituloFinanceiroArtService.Object, _criterioCobrancaRepository.Object,artSistemaLegadoRepository.Object,configuracaoModuloRepository.Object);
        }


        [Test]
        public void Ao_Emitir_Art_E_O_Profissional_Possuir_Primeira_Anuidade_Em_Aberto_Retornar_Quebra_De_Regra()
        {
            const ETipoArt tipo = ETipoArt.OBRA_SERVIÇO;
            var profissional = ProfissionalSistemaValido();

            var primeiraAnuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(88)
                .ComTipoAnuidade(ETipoAnuidade.Primeira_Anuidade)
                .ComAno(Today.Year)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .EmAberto(500, Today.Year)
                .Criar();
            primeiraAnuidadeEmAberto.Titulo.AnuidadesProfissional.Add(primeiraAnuidadeEmAberto);
            profissional.AnuidadesProfissional.Add(primeiraAnuidadeEmAberto);

            profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissional);

            var art = service.EmitirArt(tipo, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Emitir_Art_E_O_Profissional_Possuir_Anuidade_Proporcional_de_Reabilitação_Em_Aberto_Retornar_Quebra_De_Regra()
        {
            const ETipoArt tipo = ETipoArt.OBRA_SERVIÇO;
            var profissional = ProfissionalSistemaValido();

            var primeiraAnuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(88)
                .ComTipoAnuidade(ETipoAnuidade.Proporcional_de_Reabilitação)
                .ComAno(Today.Year)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .EmAberto(500, Today.Year)
                .Criar();
            primeiraAnuidadeEmAberto.Titulo.AnuidadesProfissional.Add(primeiraAnuidadeEmAberto);
            profissional.AnuidadesProfissional.Add(primeiraAnuidadeEmAberto);

            profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissional);

            var art = service.EmitirArt(tipo, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Emitir_Art_E_O_Profissional_Possuir_Anuidade_Integral_Em_Aberto_Retornar_Emitir()
        {
            const ETipoArt tipo = ETipoArt.OBRA_SERVIÇO;
            var profissional = ProfissionalSistemaValido();

            var primeiraAnuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(88)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(Today.Year)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .EmAberto(500, Today.Year)
                .Criar();
            primeiraAnuidadeEmAberto.Titulo.AnuidadesProfissional.Add(primeiraAnuidadeEmAberto);
            profissional.AnuidadesProfissional.Add(primeiraAnuidadeEmAberto);

            profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissional);

            var art = service.EmitirArt(tipo, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
        }



        [Test]
        public void Dado_Emitir_Art_Realizado_O_Tipo_Da_Art_Deve_Ser_O_Informado_Para_Emissão()
        {
            const ETipoArt tipo = ETipoArt.OBRA_SERVIÇO;
            profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValido());

            var art = service.EmitirArt(tipo, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(tipo, art.TipoArtValorID);
        }

        [Test]
        public void Dado_Emitir_Art_Realizado_Os_Campos_Do_Profissional_Da_Art_Deve_Corresponder_Aos_Do_Profissional_Do_Sistema()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var numeroRegistro = !string.IsNullOrEmpty(profissionalSistema.NumeroRegistro) ? $"{profissionalSistema.UFRegistroID.Descricao()}{profissionalSistema.NumeroRegistro}" : null;
            profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            var art = service.EmitirArt(ETipoArt.OBRA_SERVIÇO, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(profissionalSistema.PessoaID, art.ProfissionalID);
            Assert.AreEqual(profissionalSistema.Cpf, art.CpfProfissional);
            Assert.AreEqual(profissionalSistema.Nome, art.NomeProfissional);
            Assert.AreEqual(profissionalSistema.RegistroNacionalProfissional, art.RnpProfissional);
            Assert.AreEqual(numeroRegistro, art.NumeroRegistroProfissional);
            Assert.AreEqual(profissionalSistema.NumeroVisto, art.NumeroVistoProfissional);
            Assert.True(profissionalSistema.TitulosValidos.All(t => art.Titulos.Any(titulo => titulo.ProfissionalTituloID == t.ProfissionalTituloID)));
        }

        [Test]
        public void Dado_Emitir_Art_Realizado_A_Situação_Da_Art_Deve_Ser_Pendente()
        {
            profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValido());

            var art = service.EmitirArt(ETipoArt.OBRA_SERVIÇO, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.PENDENTE, art.SituacaoValorID);
        }

        [Test]
        public void Dado_Emitir_Art_Multipla_Mensal_Realizado_O_Tipo_Da_Participação_Técnica_Deve_Ser_Individual()
        {
            profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValido());

            var art = service.EmitirArt(ETipoArt.MULTIPLA_MENSAL, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoParticipacaoTecnica.INDIVIDUAL, art.TipoParticipacaoTecnicaValorID);
        }

        private ProfissionalSistema ProfissionalSistemaValido()
        {
            return ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTipoProfissional(ETipoProfissional.Registro)
                .ComNumeroDeRegistro("123456")
                .ComPontuacao(10)
                .ComUfRegistro(EUF.MS)
                .ComRegistroNacionalProfissional("123456")
                .ComTituloSuperiorDefinitivoValido()
                .ComTituloTecnicoDefinitivoValido()
                .ComTituloQueEmiteRA()
                .AdicionarQuadroTecnico(QuadroTecnicoBuilder.CriarUmNovoQuadroTecnico()
                    .ComSituacao(ESituacao.ATIVO)
                    .ComEmpresaSistema(EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                        .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                        .ComPessoaID(6565)
                        .ComNumeroRegistro("999555")
                        .ComNome("Empresa teste")
                        .ComCnpj("45281994000108")
                        .ComRazaoSocial("Razão teste")
                        .Criar())
                    .ComDataInicio(Today)
                    .Criar())
                .ComAnuidadeDoExercicioQuitada(Today.Year, 600, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .AdicionarPessoaFisica(PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComDataEmissaoRG(Today.AddYears(-50))
                .ComDataNascimento(Today.AddYears(-60))
                .ComEstadoCivil(ETipoEstadoCivil.SOLTEIRO)
                .ComFatorRH(EFatorRH.POSITIVO)
                .ComMunicipioEleitoralID(1)
                .ComMunicipioNaturalidadeID(1)
                .ComNaturalidade("Naturalidade")
                .ComNomeMae("Nome mãe")
                .ComNomePai("Nome pai")
                .ComNumeroTituloEleitoral("663311781902")
                .ComOrgaoEmissorID(1)
                .ComPaisNacionalidade(EPais.Brasil)
                .ComPaisNaturalidade(EPais.Brasil)
                .ComRg("139118871")
                .ComSecaoEleitoral(048)
                .ComSexo(ETipoSexo.MASCULINO)
                .ComTipoNecessidadeEspecial(ETipoNecessidadeEspecial.NENHUMA)
                .ComTipoSanguineo(ETipoSanguineo.O)
                .ComUfRG(EUF.MS)
                .ComZonaEleitoral(123)
                .ComPessoa(PessoaBuilder
                    .CriarUmaNovaPessoa()
                    .ComPessoaID(_usuarioLogado.PessoaID)
                    .ComCpfCnpj("94235276808")
                    .ComEmail("email@gmail.com")
                    .ComNome("Nome")
                    .ComSituacao(ESituacaoPessoa.ATIVO)
                    .AdicionarTelefone(TelefoneBuilder
                        .CriarUmNovoTelefone()
                        .ComNumero("12345621")
                        .ComSituacao(ESituacaoTelefone.ATIVO)
                        .ComDDD("67")
                        .ComTipoTelefone(ETipoTelefone.CELULAR)
                        .Criar())
                    .AdicionarEndereco(EnderecoBuilder
                        .CriarUmNovoEndereco()
                        .ComBairro("Bairro")
                        .ComCaixaPostal("123")
                        .ComCep("12345789")
                        .ComEnderecoID(1)
                        .ComLogradouro("Logradouro")
                        .ComMunicipio(MunicipioBuilder
                            .CriarUmNovoMunicipio()
                            .ComNome("Municipio")
                            .ComMunicipioID(1)
                            .ComUnidadeFederativa(UnidadeFederativaBuilder
                                .CriarUmaNovaUnidadeFederativa()
                                .ComConselhoRegionalID(EConselhoRegional.CREA___MS)
                                .ComUf(EUF.MS.Descricao())
                                .ComUnidadeFederativaID((int)EUF.MS)
                                .Criar())
                            .Criar())
                        .ComNumero("123")
                        .ComPaisID(1)
                        .ComSituacao(ESituacaoEndereco.ATIVO)
                        .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                        .Criar())
                    .Criar())
                .Criar())
                .Criar();


        }
        private Art ArtValidaParaContinuarEmissao()
        {
            return ArtBuilder
                .CriarUmaNovaArt()
                .ComProfissional(ProfissionalSistemaValido())
                .ComArtID(10)
                .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                .ComSituacao(ESituacaoART.PENDENTE)
                .Criar();
        }
        private CriterioCobranca CriterioCobrancaObraServico()
        {
            return CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(10)
                .ComAnoReferencia(Today.Year)
                .ComTabelaFaixaReferencia("TabelaFaixaReferencia")
                .ComCampoRetornoFaixaReferencia("CampoRetornoFaixaReferencia")
                .ComCampoPrimaryKeyFaixaReferencia("CampoPrimaryKeyFaixaReferencia")
                .ComFaixasParaArtObraServico(Today.Year, _valorFaixa1ObraServico, _valorFaixa2ObraServico, _valorFaixa3ObraServico)
                .Criar();
        }
    }
}