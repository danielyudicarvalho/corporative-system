namespace Test.Logic.Modules.Service.Processo.AutoInfracao.Confissao
{
    using Builders.Administracao;
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Cadastro.Endereco;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Financeiro;
    using Builders.Fiscalizacao.Ficha;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao.Confissao;
    using global::Domain.Logic.Interfaces.Infra.Architecture;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Documento;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Processo.AutoInfracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Auto;
    using global::Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.DefesaRecurso;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.AutoInfracao;
    using global::Domain.Logic.Services.Cadastro.Arquivo.Documento;
    using global::Domain.Logic.Services.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class GerarTermoConfissaoDividaProcessoAITest : BaseServiceTest
    {
        private readonly IProcessoAutoInfracaoService _service;
        private readonly Mock<IProcessoAutoInfracaoRepository> _repository;
        private readonly Mock<IDocumentoProcessoAdministrativoService> _documentoProcessoAdmService;
        protected readonly Mock<IPessoaSimplificadaService> _pessoSimplificadaService;
        protected readonly Mock<IPessoaRepository> _pessoaRepository;

        public GerarTermoConfissaoDividaProcessoAITest()
        {
            _repository = new Mock<IProcessoAutoInfracaoRepository>();
            _documentoProcessoAdmService = new Mock<IDocumentoProcessoAdministrativoService>();
            _pessoaRepository = new Mock<IPessoaRepository>();
            _pessoSimplificadaService = new Mock<IPessoaSimplificadaService>();

            var boletoGaleraRepository = new Mock<IBoletoSistemaLegadoRepository>();
            var boletoRepository = new Mock<IBoletoRepository>();
            var processoAIConfissaoDividaParcelaRepository = new Mock<IProcessoAIConfissaoDividaParcelaRepository>();
            var processoMotivoRepository = new Mock<IProcessoMotivoRepository>();
            var processoAIInstanciaJulgadoraRepository = new Mock<IProcessoAIInstanciaJulgadoraRepository>();
            var processoAdministrativoRepository = new Mock<IProcessoAdministrativoRepository>();
            var documentoRepository = new Mock<IDocumentoRepository>();
            var boletoRetornoGaleraRepository = new Mock<IBoletoRetornoSistemaLegadoRepository>();
            var defesaRecursoService = new Mock<IDefesaRecursoService>();
            var enviarEmail = new Mock<IEnviarEmail>();
            var boletoService = new Mock<IBoletoService>();
            var autoInfracaoService = new Mock<IAutoInfracaoService>();
            var novoProcessoAdministrativoService = new Mock<INovoProcessoAdministrativoService>();
            var tramitarProcessoAdministrativoService = new Mock<ITramitarProcessoAdministrativoService>();
            var andamentoProcessoAdministrativoService = new Mock<IAndamentoProcessoAdministrativoService>();
            var atribuirProcessoAdministrativoService = new Mock<IAtribuirProcessoAdministrativoService>();
            var receberProcessoAdministrativoService = new Mock<IReceberProcessoAdministrativoService>();
            var profissionalSistemaRepository = new Mock<IProfissionalSistemaRepository>();
            var anexoService = new Mock<IAnexoService>();
            var arquivarDesarquivarProcessoAdministrativoService = new Mock<IArquivarDesarquivarProcessoAdministrativoService>();
            var usuarioRepository = new Mock<IUsuarioRepository>();
            var mensagemPadraoService = new Mock<IMensagemPadraoService>();
            var geraTituloProcessoAIService = new Mock<IGeraTituloProcessoAIService>();
            var protocoloService = new Mock<IProtocoloService>();
            var notificaoService = new Mock<INotificacaoService>();
            var servicoRepository = new Mock<IServicoRepository>();
            var metadadoRepository = new Mock<IMetadadoRepository>();
            var calculoDataTermoInicialDividaAtivaAIService = new Mock<ICalculoDataTermoInicialDividaAtivaAIService>();

            _repository.Setup(_ => _.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _repository.Setup(_ => _.Inserir(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            usuarioRepository.Setup(_ => _.ExisteUsuarioNoGrupoAcesso(It.IsAny<int>())).Returns(true);
            usuarioRepository.Setup(_ => _.ExisteUsuarioPorPessoaID(It.IsAny<int>())).Returns(true);
            geraTituloProcessoAIService.Setup(x => x.GerarParcelamento(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<int>(), _usuarioLogado)).Returns(TituloParcelamento());

            _service = new ProcessoAutoInfracaoService(_repository.Object, processoMotivoRepository.Object, _documentoProcessoAdmService.Object, processoAIInstanciaJulgadoraRepository.Object,
                processoAdministrativoRepository.Object, boletoGaleraRepository.Object, new DocumentoService(documentoRepository.Object, servicoRepository.Object, metadadoRepository.Object), boletoRetornoGaleraRepository.Object, boletoService.Object, defesaRecursoService.Object,
                enviarEmail.Object, boletoRepository.Object, autoInfracaoService.Object, novoProcessoAdministrativoService.Object, processoAIConfissaoDividaParcelaRepository.Object,
                tramitarProcessoAdministrativoService.Object, andamentoProcessoAdministrativoService.Object, receberProcessoAdministrativoService.Object, atribuirProcessoAdministrativoService.Object,
                profissionalSistemaRepository.Object, anexoService.Object, arquivarDesarquivarProcessoAdministrativoService.Object, usuarioRepository.Object, mensagemPadraoService.Object,
                geraTituloProcessoAIService.Object, protocoloService.Object, notificaoService.Object, _pessoSimplificadaService.Object, _pessoaRepository.Object, calculoDataTermoInicialDividaAtivaAIService.Object);
        }

        [Test]
        public void Ao_Gerar_Novo_Termo_Para_Um_Processo_De_Auto_De_Infração_Que_Não_Exista_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.GerarTermoConfissao(NovaConfissaoValida(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Novo_Termo_Para_Um_Processo_De_Auto_De_Infração_Que_Não_Esteja_Com_A_Situação_Julgado_Ou_Apresentar_Recurso_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.GERADO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarTermoConfissao(NovaConfissaoValida(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Novo_Termo_Para_Um_Processo_De_Auto_De_Infração_Em_Que_O_ProcessoAdministrativo_Não_Esteja_Ativo_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.INTERROMPIDO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarTermoConfissao(NovaConfissaoValida(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Novo_Termo_Para_Um_Processo_De_Auto_De_Infração_Em_Que_A_Confissão_De_Dívida_Já_Tenha_Sido_Informada_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ConfissoesDeDivida.Add(new ProcessoAIConfissaoDivida { SituacaoValorID = ESituacaoProcessoAIConfissaoDivida.ATIVO });
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarTermoConfissao(NovaConfissaoValida(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Novo_Termo_Que_O_Último_Julgamento_Não_Esteja_Ativo_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAIJulgamentoValido.SituacaoValorID = ESituacaoProcessoAIJulgamento.CANCELADO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarTermoConfissao(NovaConfissaoValida(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Novo_Termo_Para_Um_Processo_De_Auto_De_Infração_Que_Atenda_A_Todas_Regras_De_Negócio_Retornar_Sucesso()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var confissao = NovaConfissaoValida();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarTermoConfissao(confissao, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Novo_Termo_Para_Um_Processo_De_Auto_De_Infração_Verificar_Se_Existe_Guias_Vinculadas_As_Parcelas()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var confissao = NovaConfissaoValida();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarTermoConfissao(confissao, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).All(x => x.ParcelasAtivas.All(p => p.Guias.Any())), processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Novo_Termo_Para_Um_Processo_De_Auto_De_Infração_Verificar_Se_O_Valor_Das_Parcelas_E_Igual_Ao_Somatorio_Das_Guias()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var confissao = NovaConfissaoValida();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarTermoConfissao(confissao, _usuarioLogado);
            var novaConfissao = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(novaConfissao.ParcelasAtivas.All(p => p.Valor == p.Guias.Sum(g => g.Valor)), processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Novo_Termo_Para_Um_Processo_De_Auto_De_Infração_Verificar_Se_O_Valor_Das_Parcelas_E_Maior_Que_Zero()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var confissao = NovaConfissaoValida();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarTermoConfissao(confissao, _usuarioLogado);
            var novaConfissao = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(novaConfissao.ParcelasAtivas.All(p => p.Valor > 0), processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Novo_Termo_Para_Um_Processo_De_Auto_De_Infração_Verificar_Se_Data_De_Vencimento_Das_Parcelas_E_Igual_A_Das_Guias()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var confissao = NovaConfissaoValida();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarTermoConfissao(confissao, _usuarioLogado);
            var novaConfissao = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(novaConfissao.ParcelasAtivas.All(p => p.Guias.All(g => g.DataVencimento == p.DataVencimento)), processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Novo_Termo_Para_Um_Processo_De_Auto_De_Infração_Verificar_Se_Data_De_Vencimento_Das_Parcelas_E_Maior_Que_A_Data_Atual()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var confissao = NovaConfissaoValida();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarTermoConfissao(confissao, _usuarioLogado);
            var novaConfissao = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(novaConfissao.ParcelasAtivas.All(p => p.DataVencimento > Today), processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Novo_Termo_Para_Um_Processo_De_Auto_De_Infração_Verificar_Se_BoletoID_E_Nosso_Numero_Das_Parcelas_E_Nulo()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var confissao = NovaConfissaoValida();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarTermoConfissao(confissao, _usuarioLogado);
            var novaConfissao = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(novaConfissao.ParcelasAtivas.All(p => string.IsNullOrEmpty(p.NossoNumero) && !p.BoletoID.HasValue), processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Novo_Termo_Para_Um_Processo_De_Auto_De_Infração_Verificar_Se_Data_De_Da_Geracao_Da_Confissao_E_A_Data_Atual()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var confissao = NovaConfissaoValida();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);

            processoAutoInfracao = _service.GerarTermoConfissao(confissao, _usuarioLogado);
            var novaConfissao = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(novaConfissao.DataGeracao.Date == Today, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(novaConfissao.DataCadastro.Date == Today, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        private ProcessoAIConfissaoDivida NovaConfissaoValida()
        {
            return ProcessoAIConfissaoDividaBuilder
                .CriarUmNovoProcessoAIConfissaoDivida()
                .ComQuantidadeParcela(3)
                .ComDataGeracao(Today)
                .Criar();
        }
        private ProcessoAutoInfracao ProcessoAutoInfracaoValido()
        {
            var enderecoCorrespondencia = EnderecoBuilder
                .CriarUmNovoEndereco()
                .ComEnderecoID(1)
                .ComPessoaID(1)
                .ComBairro("Bairro")
                .ComCaixaPostal("123456")
                .ComCep("79072246")
                .ComLogradouro("Logradouro")
                .ComNumero("123456")
                .ComSituacao(ESituacaoEndereco.ATIVO)
                .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                .Criar();
            var pesssoFisica = PessoaBuilder.CriarUmaNovaPessoa()
                .ComCpfCnpj("06617605292")
                .ComNome("Interessado")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .ComPessoaID(10)
                .AdicionarEndereco(enderecoCorrespondencia)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComNome("Interessado")
                .ComCpfCnpj("06617605292")
                .ComEmail("interessado@gmail.com")
                .ComPessoa(pesssoFisica)
                .Criar();
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComNumeroProtocolo("2018000016465")
                .ComProtocoloID(10)
                .ComTipoProtocolo(ETipoProtocolo.Processo_Administrativo)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComAreaAtual(areaAtual)
                .ComNumeroProtocolo("123456")
                .ComAreaOrigem(areaAtual)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .ComProtocolo(protocolo)
                .ComNumeroProtocolo(protocolo.NumeroProtocolo)
                .AdicionarDocumento(documento)
                .AdicionarInteressado(interessado)
                .Criar();
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComAnexoID(1)
                .ComChavePrimariaTabela(1)
                .ComArquivo(new byte[10])
                .ComArquivoID(Guid.NewGuid())
                .ComNomeArquivo("Anexo.pdf")
                .ComNomeTabela("NomeTabela")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var processoPrimeiraInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Primeira Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var relator = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComNome("Relator")
                .ComPessoaID(1)
                .Criar();
            var penalidade = PenalidadeBuilder
                .CriarUmaNovaPenalidade()
                .ComNome("Penalidade")
                .ComSituacao(ESituacao.ATIVO)
                .ComTipoCriterioCobrancaMaximoPessoaFisica(ETipoCriterioCobrancaAutoInfracaoPF.Multa________PF________Alínea_A________Grau_Máximo)
                .ComTipoCriterioCobrancaMaximoPessoaJuridica(ETipoCriterioCobrancaAutoInfracaoPJ.Multa________PJ________Alínea_A________Grau_Máximo)
                .ComTipoCriterioCobrancaMinimoPessoaFisica(ETipoCriterioCobrancaAutoInfracaoPF.Multa________PF________Alínea_A________Grau_Mínimo)
                .ComTipoCriterioCobrancaMinimoPessoaJuridica(ETipoCriterioCobrancaAutoInfracaoPJ.Multa________PJ________Alínea_A________Grau_Mínimo)
                .Criar();
            var irregularidadeFiscalizada = IrregularidadeFiscalizadaBuilder
                .CriarUmaNovaIrregularidadeFiscalizada()
                .ComIrregularidadeFiscalizadaID(1)
                .ComNome("Irregularidade")
                .ComDescricao("Irregularidade")
                .ComPenalidade(penalidade)
                .ComSituacao(ESituacaoIrregularidadeFiscalizada.ATIVO)
                .Criar();
            var processoAutoInfracao = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.JULGADO)
                .ComIrregularidadeFiscalizada(irregularidadeFiscalizada)
                .Criar();
            var processoAIJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComProcessoAIInstanciaJulgadora(processoPrimeiraInstancia)
                .ComDataEnvioInstancia(Today.AddDays(-5))
                .ComDataDecisaoInstancia(Today)
                .ComExercicioSessao(Today.Year)
                .ComRelatorProcesso(relator)
                .ComNumeroSessao(123)
                .ComTipoSessao(ETipoSessao.Extraordinária)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Grau_máximo)
                .ComAnexo(anexo)
                .ComProcessoAIJulgamentoID(1)
                .ComProcessoAutoInfracao(processoAutoInfracao)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            processoAutoInfracao.Julgamentos.Add(processoAIJulgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = processoAIJulgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = processoAIJulgamento.ProcessoAIJulgamentoID;
            return processoAutoInfracao;
        }
        private Titulo TituloParcelamento()
        {
            var guia1 = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(200)
                .ComDataVencimento(Today.AddDays(30))
                .ComNumeroDeParcela(1)
                .ComExercicio(Today.Year)
                .Criar();
            var guia2 = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(200)
                .ComDataVencimento(Today.AddDays(60))
                .ComExercicio(Today.Year)
                .ComNumeroDeParcela(2)
                .Criar();
            var guia3 = GuiaBuilder.CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(200)
                .ComDataVencimento(Today.AddDays(90))
                .ComNumeroDeParcela(3)
                .ComExercicio(Today.Year)
                .Criar();
            var titulo = TituloBuilder.CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataCadastro(Today)
                .ComSaldo(600)
                .ComValor(600)
                .ComTotalDeParcelas(3)
                .AdicionarGuia(guia1)
                .AdicionarGuia(guia2)
                .AdicionarGuia(guia3)
                .Criar();
            guia1.Titulo = titulo;
            guia2.Titulo = titulo;
            guia3.Titulo = titulo;
            return titulo;
        }
    }
}