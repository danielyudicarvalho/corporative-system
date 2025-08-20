namespace Test.Logic.Modules.Service.Processo.AutoInfracao.Confissao
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Cadastro.Arquivo.Documento;
    using Builders.Cadastro.Endereco;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Financeiro;
    using Builders.Fiscalizacao.Ficha;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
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

    public class SolicitarAssinaturaConfissaoDividaProcessoAIServiceTest : BaseServiceTest
    {
        private readonly IProcessoAutoInfracaoService _service;
        private readonly Mock<IProcessoAutoInfracaoRepository> _repository;
        private readonly Mock<IDocumentoProcessoAdministrativoService> _documentoProcessoAdmService;
        private readonly Mock<IDocumentoRepository> _documentoRepository;
        private readonly Mock<IUsuarioRepository> _usuarioRepository;
        private readonly Mock<IPessoaSimplificadaService> pessoSimplificadaService;
        private readonly Mock<IPessoaRepository> pessoaRepository;
        private const string NomeBancoArquivo = "bdTeste";

        public SolicitarAssinaturaConfissaoDividaProcessoAIServiceTest()
        {
            pessoSimplificadaService = new Mock<IPessoaSimplificadaService>();
            pessoaRepository = new Mock<IPessoaRepository>();
            _repository = new Mock<IProcessoAutoInfracaoRepository>();
            _documentoProcessoAdmService = new Mock<IDocumentoProcessoAdministrativoService>();
            _usuarioRepository = new Mock<IUsuarioRepository>();
            _documentoRepository = new Mock<IDocumentoRepository>();

            var boletoGaleraRepository = new Mock<IBoletoSistemaLegadoRepository>();
            var boletoRepository = new Mock<IBoletoRepository>();
            var processoAIConfissaoDividaParcelaRepository = new Mock<IProcessoAIConfissaoDividaParcelaRepository>();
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
            var mensagemPadraoService = new Mock<IMensagemPadraoService>();
            var geraTituloProcessoAIService = new Mock<IGeraTituloProcessoAIService>();
            var protocoloService = new Mock<IProtocoloService>();
            var servicoRepository = new Mock<IServicoRepository>();
            var metadadoRepository = new Mock<IMetadadoRepository>();
            var notificacaoService = new Mock<INotificacaoService>();
            var calculoDataTermoInicialDividaAtivaAIService = new Mock<ICalculoDataTermoInicialDividaAtivaAIService>();

            _repository.Setup(_ => _.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _repository.Setup(_ => _.Inserir(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _usuarioRepository.Setup(_ => _.ExisteUsuarioNoGrupoAcesso(It.IsAny<int>())).Returns(true);
            _usuarioRepository.Setup(_ => _.ExisteUsuarioPorPessoaID(It.IsAny<int>())).Returns(true);
            geraTituloProcessoAIService.Setup(x => x.GerarParcelamento(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<int>(), _usuarioLogado)).Returns(TituloParcelamento());

            _service = new ProcessoAutoInfracaoService(_repository.Object, processoMotivoRepository.Object, _documentoProcessoAdmService.Object, processoAIInstanciaJulgadoraRepository.Object,
                processoAdministrativoRepository.Object, boletoGaleraRepository.Object, new DocumentoService(_documentoRepository.Object, servicoRepository.Object, metadadoRepository.Object), boletoRetornoGaleraRepository.Object, boletoService.Object, defesaRecursoService.Object,
                enviarEmail.Object, boletoRepository.Object, autoInfracaoService.Object, novoProcessoAdministrativoService.Object, processoAIConfissaoDividaParcelaRepository.Object,
                tramitarProcessoAdministrativoService.Object, andamentoProcessoAdministrativoService.Object, receberProcessoAdministrativoService.Object, atribuirProcessoAdministrativoService.Object,
                profissionalSistemaRepository.Object, anexoService.Object, arquivarDesarquivarProcessoAdministrativoService.Object, _usuarioRepository.Object, mensagemPadraoService.Object,
                geraTituloProcessoAIService.Object, protocoloService.Object, notificacaoService.Object, pessoSimplificadaService.Object, pessoaRepository.Object, calculoDataTermoInicialDividaAtivaAIService.Object);
        }

        [Test]
        public void Ao_Solicitar_Assinatura_Do_Termo_Para_Um_Processo_De_Auto_De_Infração_Que_Não_Exista_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.SolicitarAssinaturaConfissao(0, 0, null, null, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Assinatura_Do_Termo_Para_Um_Processo_De_Auto_De_Infração_Em_Que_O_ProcessoAdministrativo_Não_Esteja_Ativo_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.INTERROMPIDO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.SolicitarAssinaturaConfissao(1, 0, null, null, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Assinatura_Do_Termo_Para_Um_Processo_De_Auto_De_Infração_Que_Não_Possua_Termo_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ConfissoesDeDivida.Clear();

            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.SolicitarAssinaturaConfissao(1, 0, null, null, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Assinatura_Do_Termo_Para_Um_Processo_De_Auto_De_Infração_Que_Possua_Mais_De_Um_Termo_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();

            var confissao = ProcessoAIConfissaoDividaBuilder.CriarUmNovoProcessoAIConfissaoDivida()
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComValor(1500)
                .ComQuantidadeParcela(2)
                .Criar();

            processoAutoInfracao.ConfissoesDeDivida.Add(confissao);

            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.SolicitarAssinaturaConfissao(1, 0, null, null, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Assinatura_Do_Termo_Para_Um_Processo_De_Auto_De_Infração_Que_Não_Esteja_Com_A_Situação_Igual_A_AGUARDANDO_SOLICITAR_ASSINATURA_DO_TERMO_DE_CONFISSÃO_DE_DÍVIDA_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.GERADO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.SolicitarAssinaturaConfissao(1, 0, null, null, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Assinatura_Do_Termo_Para_Um_Processo_De_Auto_De_Infração_E_O_Autuado_Não_Possui_Usuario_No_Sistema_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            _usuarioRepository.Setup(x => x.ExisteUsuarioPorPessoaID(It.IsAny<int>())).Returns(false);

            processoAutoInfracao = _service.SolicitarAssinaturaConfissao(1, 2, null, null, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Assinatura_Do_Termo_Para_Um_Processo_De_Auto_De_Infração_E_Não_Informou_O_Anexo_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            _usuarioRepository.Setup(x => x.ExisteUsuarioPorPessoaID(It.IsAny<int>())).Returns(true);

            processoAutoInfracao = _service.SolicitarAssinaturaConfissao(1, 2, null, null, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Assinatura_Do_Termo_Para_Um_Processo_De_Auto_De_Infração_Cujo_Autuado_É_Uma_PJ_E_Não_Informou_O_Usuario_RepresentanteID_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ObterAutuado().CpfCnpj = "30773317000121";

            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _usuarioRepository.Setup(x => x.ExisteUsuarioNoGrupoAcesso(It.IsAny<int>())).Returns(true);

            _usuarioRepository.Setup(x => x.ExisteUsuarioPorPessoaID(It.IsAny<int>())).Returns(false);

            processoAutoInfracao = _service.SolicitarAssinaturaConfissao(1, 2, null, AnexoTermo, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Assinatura_Do_Termo_Para_Um_Processo_De_Auto_De_Infração_Cujo_Autuado_É_Uma_PJ_E_Não_Possui_Usuario_Representante_No_Sistema_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ObterAutuado().CpfCnpj = "30773317000121";

            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _usuarioRepository.Setup(x => x.ExisteUsuarioNoGrupoAcesso(It.IsAny<int>())).Returns(false);

            _usuarioRepository.Setup(x => x.ExisteUsuarioPorPessoaID(It.IsAny<int>())).Returns(false);

            processoAutoInfracao = _service.SolicitarAssinaturaConfissao(1, 2, 5, AnexoTermo, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Assinatura_Do_Termo_Para_Um_Processo_De_Auto_De_Infração_E_Não_For_Possível_Obter_O_Usuario_Autuado_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();

            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            _usuarioRepository.Setup(_ => _.ExisteUsuarioNoGrupoAcesso(It.IsAny<int>())).Returns(true);
            _usuarioRepository.Setup(_ => _.ExisteUsuarioPorPessoaID(It.IsAny<int>())).Returns(true);

            _usuarioRepository.Setup(x => x.ObterUsuarioPorPessoaID(It.IsAny<int>()));

            processoAutoInfracao = _service.SolicitarAssinaturaConfissao(1, 2, null, AnexoTermo, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Assinatura_Do_Termo_Para_Um_Processo_De_Auto_De_Infração_E_Não_For_Possível_Obter_O_Usuario_Representante_Do_Autuado_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ObterAutuado().CpfCnpj = "30773317000121";

            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            _usuarioRepository.Setup(_ => _.ExisteUsuarioNoGrupoAcesso(It.IsAny<int>())).Returns(true);
            _usuarioRepository.Setup(_ => _.ExisteUsuarioPorPessoaID(It.IsAny<int>())).Returns(true);

            _usuarioRepository.Setup(x => x.ObterUsuarioPorPessoaID(It.IsAny<int>()));
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>()));



            processoAutoInfracao = _service.SolicitarAssinaturaConfissao(1, 2, 5, AnexoTermo, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Assinatura_Do_Termo_Para_Um_Processo_De_Auto_De_Infração_E_Não_For_Possível_Obter_O_Usuario_Representante_Não_Possuir_Endereço_De_Correspondencia_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ObterAutuado().CpfCnpj = "30773317000121";

            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            _usuarioRepository.Setup(_ => _.ExisteUsuarioNoGrupoAcesso(It.IsAny<int>())).Returns(true);
            _usuarioRepository.Setup(_ => _.ExisteUsuarioPorPessoaID(It.IsAny<int>())).Returns(true);

            var usuario = UsuarioAssinador();
            usuario.PessoaFisica.Enderecos.Clear();

            _usuarioRepository.Setup(x => x.ObterUsuarioPorPessoaID(It.IsAny<int>()));
            _usuarioRepository.SetupSequence(x => x.ObterPorID(It.IsAny<int>())).Returns(usuario);



            processoAutoInfracao = _service.SolicitarAssinaturaConfissao(1, 2, 5, AnexoTermo, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Assinatura_Do_Termo_Para_Um_Processo_De_Auto_De_Infração_E_Não_For_Possível_Obter_O_Usuario_Representante_Do_Crea_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ObterAutuado().CpfCnpj = "30773317000121";

            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            _usuarioRepository.Setup(_ => _.ExisteUsuarioNoGrupoAcesso(It.IsAny<int>())).Returns(true);
            _usuarioRepository.Setup(_ => _.ExisteUsuarioPorPessoaID(It.IsAny<int>())).Returns(true);

            _usuarioRepository.Setup(x => x.ObterUsuarioPorPessoaID(It.IsAny<int>()));
            _usuarioRepository.SetupSequence(x => x.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinador);



            processoAutoInfracao = _service.SolicitarAssinaturaConfissao(1, 2, 5, AnexoTermo, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Assinatura_Do_Termo_Para_Um_Processo_De_Auto_De_Infração_E_O_Usuario_Representante_Do_Crea_Não_Estar_Vinculado_A_Uma_Area_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ObterAutuado().CpfCnpj = "30773317000121";

            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            _usuarioRepository.Setup(_ => _.ExisteUsuarioNoGrupoAcesso(It.IsAny<int>())).Returns(true);
            _usuarioRepository.Setup(_ => _.ExisteUsuarioPorPessoaID(It.IsAny<int>())).Returns(true);

            _usuarioRepository.Setup(x => x.ObterUsuarioPorPessoaID(It.IsAny<int>()));

            var usuarioECrea = UsuarioECrea();
            usuarioECrea.PessoaFisica.PessoasAreas.Clear();

            _usuarioRepository.SetupSequence(x => x.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinador).Returns(usuarioECrea);

            processoAutoInfracao = _service.SolicitarAssinaturaConfissao(1, 2, 5, AnexoTermo, NomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Assinatura_Do_Termo_Para_Um_Processo_De_Auto_De_Infração_Que_Atenda_Todas_Regras_De_Negócio_Retornar_Sucesso()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();

            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            _usuarioRepository.Setup(_ => _.ExisteUsuarioNoGrupoAcesso(It.IsAny<int>())).Returns(true);
            _usuarioRepository.Setup(_ => _.ExisteUsuarioPorPessoaID(It.IsAny<int>())).Returns(true);
            _usuarioRepository.Setup(x => x.ObterUsuarioPorPessoaID(It.IsAny<int>())).Returns(UsuarioAssinador);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(UsuarioECrea);
            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(),
                    It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>()))
                .Returns(processoAutoInfracao.ProcessoAdministrativo);



            processoAutoInfracao = _service.SolicitarAssinaturaConfissao(1, 2, 5, AnexoTermo, NomeBancoArquivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Assinatura_Do_Termo_Para_Um_Processo_De_Auto_De_Infração_Verificar_A_Situação_Do_Processo()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();

            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            _usuarioRepository.Setup(_ => _.ExisteUsuarioNoGrupoAcesso(It.IsAny<int>())).Returns(true);
            _usuarioRepository.Setup(_ => _.ExisteUsuarioPorPessoaID(It.IsAny<int>())).Returns(true);
            _usuarioRepository.Setup(x => x.ObterUsuarioPorPessoaID(It.IsAny<int>())).Returns(UsuarioAssinador);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(UsuarioECrea);

            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(),
                    It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>()))
                .Returns(processoAutoInfracao.ProcessoAdministrativo);



            processoAutoInfracao = _service.SolicitarAssinaturaConfissao(1, 2, 5, AnexoTermo, NomeBancoArquivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA_DO_TERMO_DE_CONFISSÃO_DE_DÍVIDA, processoAutoInfracao.SituacaoValorID, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Assinatura_Do_Termo_Para_Um_Processo_De_Auto_De_Infração_Verificar_Se_Documento_Foi_Gravado_Na_Confissao()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();

            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            _usuarioRepository.Setup(_ => _.ExisteUsuarioNoGrupoAcesso(It.IsAny<int>())).Returns(true);
            _usuarioRepository.Setup(_ => _.ExisteUsuarioPorPessoaID(It.IsAny<int>())).Returns(true);
            _usuarioRepository.Setup(x => x.ObterUsuarioPorPessoaID(It.IsAny<int>())).Returns(UsuarioAssinador);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(UsuarioECrea);

            _documentoRepository.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoTermoConfissaoDivida());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(),
                    It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>()))
                .Returns(processoAutoInfracao.ProcessoAdministrativo);

            processoAutoInfracao = _service.SolicitarAssinaturaConfissao(1, 2, 5, AnexoTermo, NomeBancoArquivo, _usuarioLogado);
            var confissaoSalva = processoAutoInfracao.ConfissoesDeDivida.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(confissaoSalva.ProcessoAdmDocumentoID > 0, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        private Anexo AnexoTermo => new Anexo { NomeArquivo = "Termo.pdf", Arquivo = new byte[10] };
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

            var pessoaFisica = PessoaBuilder.CriarUmaNovaPessoa()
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
                .ComPessoa(pessoaFisica)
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

            var confissao = ProcessoAIConfissaoDividaBuilder.CriarUmNovoProcessoAIConfissaoDivida()
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComValor(1500)
                .ComQuantidadeParcela(2)
                .Criar();

            var processoAutoInfracao = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_SOLICITAR_ASSINATURA_DO_TERMO_DE_CONFISSÃO_DE_DÍVIDA)
                .ComIrregularidadeFiscalizada(irregularidadeFiscalizada)
                .AdicionarConfissaoDivida(confissao)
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
        private Titulo TituloParcelamento()
        {
            var guia1 = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(200)
                .ComDataVencimento(Today.AddDays(30))
                .ComExercicio(Today.Year)
                .ComNumeroDeParcela(1)
                .Criar();
            var guia2 = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(200)
                .ComDataVencimento(Today.AddDays(60))
                .ComNumeroDeParcela(2)
                .ComExercicio(Today.Year)
                .Criar();
            var guia3 = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(200)
                .ComDataVencimento(Today.AddDays(90))
                .ComNumeroDeParcela(3)
                .ComExercicio(Today.Year)
                .Criar();
            return TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataCadastro(Today)
                .ComSaldo(600)
                .ComValor(600)
                .ComTotalDeParcelas(3)
                .AdicionarGuia(guia1)
                .AdicionarGuia(guia2)
                .AdicionarGuia(guia3)
                .Criar();
        }
        private Usuario UsuarioECrea()
        {
            var pessoaArea = PessoaAreaBuilder.CriarUmaNovaPessoaArea()
                .ComCargoID((int)ECargo.ASSESSOR_TÉCNICO_II)
                .Criar();


            return UsuarioBuilder.CriarUmNovoUsuario()
                .ComNome("Dirson")
                .ComCpf("47312530982")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();
        }
        private Usuario UsuarioAssinador()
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

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                 .ComNome("Usuario Assinador")
                 .ComCpf("84277489060")
                 .ComSituacaoUsuario(ESituacao.ATIVO)
                 .ComPessoaID(1)
                 .Criar();

            usuario.PessoaFisica.Enderecos.Add(enderecoCorrespondencia);


            return usuario;
        }
    }
}