namespace Test.Logic.Modules.Service.Processo.AutoInfracao.Confissao
{
    using Builders.Administracao;
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Cadastro.Arquivo.Documento;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.Fiscalizacao.Auto;
    using Builders.Fiscalizacao.Ficha;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using global::Domain.Logic.Entities.Galera.Financeiro;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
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
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class NovaConfissaoDividaProcessoAITest : BaseServiceTest
    {
        private readonly IProcessoAutoInfracaoService _service;
        private readonly Mock<IProcessoAutoInfracaoRepository> _repository;
        private readonly Mock<IBoletoSistemaLegadoRepository> _boletoGaleraRepository;
        private readonly Mock<IBoletoRepository> _boletoRepository;
        private readonly Mock<IProcessoAIConfissaoDividaParcelaRepository> _processoAIConfissaoDividaParcelaRepository;
        private readonly Mock<IDocumentoProcessoAdministrativoService> _documentoProcessoAdmService;
        private readonly Mock<IDocumentoRepository> _documentoRepository;
        private readonly Mock<IPessoaSimplificadaService> _pessoaSimplificadaService;
        private readonly Mock<IPessoaRepository> _pessoaRepository;
        private const string NomeBancoArquivo = "bdTeste";

        public NovaConfissaoDividaProcessoAITest()
        {
            _repository = new Mock<IProcessoAutoInfracaoRepository>();
            _boletoGaleraRepository = new Mock<IBoletoSistemaLegadoRepository>();
            _boletoRepository = new Mock<IBoletoRepository>();
            _processoAIConfissaoDividaParcelaRepository = new Mock<IProcessoAIConfissaoDividaParcelaRepository>();
            _documentoProcessoAdmService = new Mock<IDocumentoProcessoAdministrativoService>();
            _documentoRepository = new Mock<IDocumentoRepository>();
            _pessoaRepository = new Mock<IPessoaRepository>();
            _pessoaSimplificadaService = new Mock<IPessoaSimplificadaService>();

            var processoMotivoRepository = new Mock<IProcessoMotivoRepository>();
            var processoAIInstanciaJulgadoraRepository = new Mock<IProcessoAIInstanciaJulgadoraRepository>();
            var processoAdministrativoRepository = new Mock<IProcessoAdministrativoRepository>();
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

            _service = new ProcessoAutoInfracaoService(_repository.Object, processoMotivoRepository.Object, _documentoProcessoAdmService.Object, processoAIInstanciaJulgadoraRepository.Object,
                processoAdministrativoRepository.Object, _boletoGaleraRepository.Object, new DocumentoService(_documentoRepository.Object, servicoRepository.Object, metadadoRepository.Object), boletoRetornoGaleraRepository.Object, boletoService.Object, defesaRecursoService.Object,
                enviarEmail.Object, _boletoRepository.Object, autoInfracaoService.Object, novoProcessoAdministrativoService.Object, _processoAIConfissaoDividaParcelaRepository.Object,
                tramitarProcessoAdministrativoService.Object, andamentoProcessoAdministrativoService.Object, receberProcessoAdministrativoService.Object, atribuirProcessoAdministrativoService.Object,
                profissionalSistemaRepository.Object, anexoService.Object, arquivarDesarquivarProcessoAdministrativoService.Object, usuarioRepository.Object, mensagemPadraoService.Object,
                geraTituloProcessoAIService.Object, protocoloService.Object, notificaoService.Object, _pessoaSimplificadaService.Object, _pessoaRepository.Object, calculoDataTermoInicialDividaAtivaAIService.Object);
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.NovaConfissao(NovaConfissaoValida(), NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Não_Esteja_Com_A_Situação_Julgado_Ou_Apresentar_Recurso_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.GERADO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(NovaConfissaoValida(), NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Em_Que_O_ProcessoAdministrativo_Não_Esteja_Ativo_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.INTERROMPIDO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(NovaConfissaoValida(), NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Em_Que_A_Confissão_De_Dívida_Já_Tenha_Sido_Informada_E_Esteja_Ativa_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ConfissoesDeDivida.Add(new ProcessoAIConfissaoDivida { SituacaoValorID = ESituacaoProcessoAIConfissaoDivida.ATIVO });
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(NovaConfissaoValida(), NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Confissão_Que_O_Último_Julgamento_Não_Esteja_Ativo_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.Julgamentos.Last().SituacaoValorID = ESituacaoProcessoAIJulgamento.CANCELADO;
            var novaConfissao = NovaConfissaoValida();
            novaConfissao.Anexo = null;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(novaConfissao, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Confissão_Que_Não_Tenha_Informado_O_Anexo_Do_Termo_Não_Esteja_Ativo_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novaConfissao = NovaConfissaoValida();
            novaConfissao.Anexo = null;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(novaConfissao, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Confissão_Que_Não_Tenha_Informado_Ao_Menos_Uma_Parcela_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novaConfissao = NovaConfissaoValida();
            novaConfissao.Parcelas.Clear();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(novaConfissao, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Confissão_Que_Tenha_Informado_Uma_Parcela_Com_Nosso_Número_Que_Não_Exista_No_ECrea_E_No_Sistema_Legado_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(NovaConfissaoValida(), NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Confissão_Que_Tenha_Informado_Uma_Parcela_Com_Nosso_Número_Que_Esteja_Sendo_Utilizada_Por_Outra_Parcela_Ativa_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado);
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(true);

            processoAutoInfracao = _service.NovaConfissao(NovaConfissaoValida(), NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Confissão_Em_Que_A_SituaçãoPenalidadeValorID_Do_Último_Julgamento_Seja_Diferente_De_Grau_Máximo_Ou_Mínimo_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j => j.SituacaoPenalidadeValorID = ESituacaoPenalidade.Arquivamento);
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado);
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(NovaConfissaoValida(), NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Confissão_Que_Tenha_Informado_Uma_Parcela_Cujo_Boleto_Seja_Do_ECrea_E_Que_Não_Pertença_Ao_Autuado_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var boletoAutuado = BoletoAutuado();
            boletoAutuado.PagadorPessoa.PessoaID = boletoAutuado.PagadorPessoa.PessoaID + 1;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(boletoAutuado);
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(NovaConfissaoValida(), NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Confissão_Que_Tenha_Informado_Uma_Parcela_Cujo_Boleto_Seja_Do_Sistema_Legado_E_Que_Não_Pertença_Ao_Autuado_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var boletoAutuado = BoletoSistemaLegadoAutuado();
            boletoAutuado.Cpf = "12345678911";
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(boletoAutuado);
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(NovaConfissaoValida(), NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Confissão_Que_Não_Tenha_O_Documento_Automático_Ativo_Do_Tipo_Termo_De_Confissão_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>()));
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(NovaConfissaoValida(), NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Confissão_Que_Não_Tenha_Informado_A_Quantidade_De_Parcelas_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novaConfissao = NovaConfissaoValida();
            novaConfissao.QuantidadeParcela = 0;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(novaConfissao, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Confissão_Que_Tenha_Informado_A_Quantidade_De_Parcelas_Maior_Que_O_Permitido_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novaConfissao = NovaConfissaoValida();
            novaConfissao.QuantidadeParcela = (int)ELimiteParcelaConfissaoDivida.Máximo + 1;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(novaConfissao, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Confissão_Que_Não_Tenha_Informado_A_Data_Da_Geração_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novaConfissao = NovaConfissaoValida();
            novaConfissao.DataGeracao = MinValue;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(novaConfissao, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Confissão_Que_Tenha_Informado_A_Data_Da_Geração_Maior_Que_O_Dia_De_Hoje_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novaConfissao = NovaConfissaoValida();
            novaConfissao.DataGeracao = Today.AddDays(1);
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(novaConfissao, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Confissão_Que_Tenha_Informado_Uma_Parcela_Sem_Número_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novaConfissao = NovaConfissaoValida();
            novaConfissao.Parcelas.ToList().ForEach(p => p.Numero = 0);
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(novaConfissao, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Confissão_Que_Tenha_Informado_Uma_Parcela_Com_Número_Maior_Que_O_Limite_Máximo_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novaConfissao = NovaConfissaoValida();
            novaConfissao.Parcelas.ToList().ForEach(p => p.Numero = (int)ELimiteParcelaConfissaoDivida.Máximo + 1);
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(novaConfissao, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Confissão_Que_Tenha_Informado_Uma_Parcela_Sem_Valor_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novaConfissao = NovaConfissaoValida();
            novaConfissao.Parcelas.ToList().ForEach(p => p.Valor = 0);
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(novaConfissao, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Confissão_Que_Tenha_Informado_Uma_Parcela_Sem_Data_De_Vencimento_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novaConfissao = NovaConfissaoValida();
            novaConfissao.Parcelas.ToList().ForEach(p => p.DataVencimento = MinValue);
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(novaConfissao, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Confissão_Que_Tenha_Informado_Uma_Parcela_Sem_O_Nosso_Número_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novaConfissao = NovaConfissaoValida();
            novaConfissao.Parcelas.ToList().ForEach(p => p.NossoNumero = string.Empty);
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(novaConfissao, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Confissão_Que_Tenha_Informado_A_Quantidade_De_Parcelas_Diferente_Do_Total_Parcelas_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novaConfissao = NovaConfissaoValida();
            novaConfissao.QuantidadeParcela = novaConfissao.Parcelas.Count + 1;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(novaConfissao, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Confissão_Que_Tenha_Informado_Uma_Parcela_Com_Número_Repetido_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novaConfissao = NovaConfissaoValida();
            novaConfissao.Parcelas.Add(novaConfissao.Parcelas.First());
            novaConfissao.QuantidadeParcela = novaConfissao.Parcelas.Count;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(novaConfissao, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Confissão_Que_Tenha_Informado_Uma_Parcela_Com_NossoNumero_Repetido_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novaConfissao = NovaConfissaoValida();
            var parcela = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComNossoNumero(novaConfissao.Parcelas.Last().NossoNumero)
                .ComNumero(novaConfissao.Parcelas.Last().Numero + 1)
                .ComValor(100)
                .ComDataVencimento(Today.AddDays(30))
                .Criar();
            novaConfissao.Parcelas.Add(parcela);
            novaConfissao.QuantidadeParcela = novaConfissao.Parcelas.Count;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(novaConfissao, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Confissão_De_Um_Processo_Que_Tenha_Vínculo_Com_O_AI_E_O_TipoCriterioCobrancaID_Do_Titulo_Do_Boleto_Não_Seja_O_TipoCriterioCobrancaID_Da_Penalidade_Da_Irregularidade_Do_AI_Não_Deve_Permitir_Informar_Confissão_De_Dívida()
        {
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
            var irregularidadeAtividadeResponsavelFichaVisita = IrregularidadeAtividadeResponsavelFichaVisitaBuilder
                .CriarUmaIrregularidadeAtividadeResponsavelFichaVisita()
                .ComIrregularidadeAtividadeID(1)
                .ComIrregularidadeFiscalizada(irregularidadeFiscalizada)
                .Criar();
            var autoInfracao = AutoInfracaoBuilder
                .CriarUmNovoAutoInfracao()
                .ComAutoInfracaoID(1)
                .ComIrregularidadeAtividadeResponsavelFichaVisita(irregularidadeAtividadeResponsavelFichaVisita)
                .Criar();
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.AutoInfracao = autoInfracao;
            processoAutoInfracao.AutoInfracaoID = autoInfracao.AutoInfracaoID;
            var boletoAutuado = BoletoAutuado();
            boletoAutuado.Guias.First().Titulo.TipoCriterioCobrancaID = (int)ETipoCriterioCobrancaAutoInfracaoPF.Multa________PF________Alínea_B________Grau_Máximo;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(boletoAutuado);
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(NovaConfissaoValida(), NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Confissão_Realizada_O_Processo_De_Auto_De_Infração_Deve_Possuir_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novaConfissao = NovaConfissaoValida();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(novaConfissao, NomeBancoArquivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ConfissoesDeDivida.Any());
        }

        [Test]
        public void Dada_Uma_Confissão_Realizada_O_Total_De_Parcelas_Pagas_Deve_Ser_O_Total_De_Parcelas_Com_Data_De_Pagamento_Preenchida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novaConfissao = NovaConfissaoValida();
            novaConfissao.Parcelas.ToList().ForEach(p =>
            {
                p.DataPagamento = p.DataVencimento;
                p.ValorPago = p.Valor;
            });
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(novaConfissao, NomeBancoArquivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.ConfissoesDeDivida.Last().TotalParcelaPaga, novaConfissao.Parcelas.Count(x => x.DataPagamento.HasValue));
        }

        [Test]
        public void Dada_Uma_Confissão_Realizada_Em_Que_O_Nosso_Número_Pertença_Ao_ECrea_O_Campo_BoletoID_Da_Parcela_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novaConfissao = NovaConfissaoValida();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(novaConfissao, NomeBancoArquivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ConfissoesDeDivida.Last().Parcelas.Any(p => p.BoletoID.HasValue));
        }

        [Test]
        public void Dada_Uma_Confissão_Realizada_Em_Que_O_Nosso_Número_Pertença_Ao_Sistema_Legado_O_Campo_BoletoID_Da_Parcela_Não_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novaConfissao = NovaConfissaoValida();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(novaConfissao, NomeBancoArquivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(processoAutoInfracao.ConfissoesDeDivida.Last().Parcelas.Any(p => p.BoletoID.HasValue));
        }

        [Test]
        public void Dada_Uma_Confissão_Realizada_O_Valor_Deve_Ser_A_Somatória_Dos_Valores_Das_Parcelas()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novaConfissao = NovaConfissaoValida();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(novaConfissao, NomeBancoArquivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.ConfissoesDeDivida.Last().Valor, novaConfissao.Parcelas.Sum(x => x.Valor));
        }

        [Test]
        public void Dada_Uma_Confissão_Realizada_O_Campo_DataAtualizacao_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(NovaConfissaoValida(), NomeBancoArquivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.DataAtualizacao.HasValue);
        }

        [Test]
        public void Dada_Uma_Confissão_Realizada_O_Campo_DataAtualizacao_Do_Processo_De_Auto_De_Infração_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(NovaConfissaoValida(), NomeBancoArquivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.DataAtualizacao.HasValue);
            Assert.AreEqual(processoAutoInfracao.DataAtualizacao.Value.Date, Today);
        }

        [Test]
        public void Dada_Uma_Confissão_Realizada_O_Campo_UsuarioAtualizacaoID_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(NovaConfissaoValida(), NomeBancoArquivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.UsuarioAtualizacaoID.HasValue);
        }

        [Test]
        public void Dada_Uma_Confissão_Realizada_O_Campo_UsuarioAtualizacaoID_Do_Processo_De_Auto_De_Infração_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(NovaConfissaoValida(), NomeBancoArquivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.UsuarioAtualizacaoID, _usuarioLogado.UsuarioID);
        }

        [Test]
        public void Dada_Uma_Confissão_Realizada_O_Campo_SituaçãoValorID_Do_Processo_De_Auto_De_Infração_Deve_Ser_Em_Pagamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(NovaConfissaoValida(), NomeBancoArquivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.SituacaoValorID, ESituacaoProcessoAutoInfracao.EM_PAGAMENTO);
        }

        [Test]
        public void Dada_Uma_Confissão_Realizada_O_Campo_AcaoValorID_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Ser_Nova_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(NovaConfissaoValida(), NomeBancoArquivo, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.AcaoValorID, EAcaoProcessoAutoInfracao.Nova_Confissão_de_Dívida);
        }

        [Test]
        public void Dada_Uma_Confissão_Realizada_O_Campo_SituaçãoValorID_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Ser_A_Mesma_Situação_Do_Processo_De_Auto_De_Infração()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(NovaConfissaoValida(), NomeBancoArquivo, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.SituacaoValorID, processoAutoInfracao.SituacaoValorID);
        }

        [Test]
        public void Dada_Uma_Confissão_Realizada_O_Campo_UltimaAcaoValorID_Do_Processo_De_Auto_De_Infração_Deve_Ser_Nova_Confissão_de_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.NovaConfissao(NovaConfissaoValida(), NomeBancoArquivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.UltimaAcaoValorID, EAcaoProcessoAutoInfracao.Nova_Confissão_de_Dívida);
        }

        private ProcessoAIConfissaoDivida NovaConfissaoValida()
        {
            var anexo = new Anexo { NomeArquivo = "Teste.pdf", Arquivo = new byte[10] };
            var parcela = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComNossoNumero("123456")
                .ComNumero(1)
                .ComValor(100)
                .ComDataVencimento(Today.AddDays(30))
                .Criar();
            return ProcessoAIConfissaoDividaBuilder
                .CriarUmNovoProcessoAIConfissaoDivida()
                .ComQuantidadeParcela(1)
                .ComDataGeracao(Today)
                .AdicionarParcela(parcela)
                .ComAnexo(anexo)
                .Criar();
        }
        private ProcessoAutoInfracao ProcessoAutoInfracaoValido()
        {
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
                .ComPessoaID(10)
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
        private Boleto BoletoAutuado()
        {
            var pagador = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComNome("Pagador")
                .ComPessoaID(10)
                .ComCpfCnpj(ProcessoAutoInfracaoValido().ObterAutuado().CpfCnpj)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComDataVencimento(Today)
                .ComValor(100)
                .ComSaldo(100)
                .ComTipoCriterioCobrancaID((ETipoCriterioCobranca)ETipoCriterioCobrancaAutoInfracaoPJ.Multa________PJ________Alínea_A________Grau_Máximo)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComTitulo(titulo)
                .ComValor(titulo.Valor)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComExercicio(Today.Year)
                .Criar();
            titulo.Guias.Add(guia);
            return BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1)
                .ComDataVencimento(Today)
                .ComNossoNumero("123456")
                .ComPagadorPessoa(pagador)
                .AdicionarGuia(guia)
                .Criar();
        }
        private BoletoGaleraPoco BoletoSistemaLegadoAutuado()
        {
            return new BoletoGaleraPoco
            {
                Cpf = ProcessoAutoInfracaoValido().ObterAutuado().CpfCnpj,
                Vencimento = Today,
                Valor = 10,
                NossoNumero = "123456"
            };
        }
        private Documento DocumentoTermoConfissaoDivida()
        {
            return DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(1)
                .ComDescricao("Documento")
                .ComTipoDocumentoAutomatico(ETipoDocumentoAutomatico.Processo_de_Auto_de_Infração)
                .Automatico()
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .Criar();
        }
    }
}