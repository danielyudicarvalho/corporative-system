namespace Test.Logic.Modules.Service.DividaAtiva.TermoConfissao
{
    using Builders.Administracao;
    using Builders.Autenticacao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Cadastro.Arquivo.Documento;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaJuridica;
    using Builders.DividaAtiva;
    using Builders.GestaoPessoal.Colaborador;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Cadastro.PF;
    using global::Domain.Logic.Entities.Cadastro.PJ;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using global::Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using global::Domain.Logic.Entities.Poco.DividaAtiva.TermoConfissao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Repository.Modules.GestaoPessoal;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva.TermoConfissao;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.DividaAtiva.TermoConfissao;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class SolicitarAssinaturaDividaAtivaTermoConfissaoServiceTest
    {
        private readonly ISolicitarAssinaturaDividaAtivaTermoConfissaoService _service;
        private readonly Mock<IDividaAtivaTermoConfissaoRepository> _repository;
        private readonly Mock<IUsuarioRepository> _usuarioRepository;
        private readonly Mock<IColaboradorRepository> _colaboradorRepository;
        private readonly Mock<IDocumentoService> _documentoService;
        private readonly Mock<IDocumentoProcessoAdministrativoService> _documentoProcessoAdministrativoService;
        private readonly UsuarioLogado _usuarioLogado;
        private const string _nomeDoBancoArquivoAtivo = "nomeDoBancoArquivoAtivo";

        public SolicitarAssinaturaDividaAtivaTermoConfissaoServiceTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "74243246599", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 99, Nome = "Teste", PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = 10, Area = new Area { Descricao = "Área" } } } };
            _repository = new Mock<IDividaAtivaTermoConfissaoRepository>();
            _usuarioRepository = new Mock<IUsuarioRepository>();
            _colaboradorRepository = new Mock<IColaboradorRepository>();
            _documentoService = new Mock<IDocumentoService>();
            _documentoProcessoAdministrativoService = new Mock<IDocumentoProcessoAdministrativoService>();

            _repository.Setup(_ => _.Atualizar(It.IsAny<DividaAtivaTermoConfissao>())).Returns(true);

            _service = new SolicitarAssinaturaDividaAtivaTermoConfissaoService(_repository.Object, _usuarioRepository.Object, _colaboradorRepository.Object, _documentoService.Object, _documentoProcessoAdministrativoService.Object);
        }

        [Test]
        public void Dada_Termo_De_Confissão_Que_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns(SegundaTestemunha()).Returns(ProcuradorEmpresa());

            var dividaAtivaTermoConfissao = _service.AnexarTermo(SolicitarAssinaturaTermoConfissaoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Assinadores_Em_Que_O_Termo_De_Confissão_Não_Esteja_Com_A_Situação_Aguardando_Solicitar_Assinatura_Ou_Aguardando_Assinatura_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValido();
            dividaAtivaTermoConfissao.SituacaoValorID = ESituacaoDividaAtivaTermoConfissao.CANCELADO;
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns(SegundaTestemunha());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.InformarAssinadores(solicitarAssinaturaTermoConfissaoTela, _usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Anexar_Termo_Em_Que_O_Termo_De_Confissão_Não_Esteja_Com_A_Situação_Aguardando_Solicitar_Assinatura_Ou_Aguardando_Assinatura_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValido();
            dividaAtivaTermoConfissao.SituacaoValorID = ESituacaoDividaAtivaTermoConfissao.CANCELADO;
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns(SegundaTestemunha());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.AnexarTermo(solicitarAssinaturaTermoConfissaoTela, _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Assinadores_Em_Que_O_Processo_Administrativo_Da_Dívida_Ativa_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValido();
            dividaAtivaTermoConfissao.Pagamentos.Last().ControlesDePagamentos.Last().Cobranca.Dividas.Last().ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns(SegundaTestemunha());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.InformarAssinadores(solicitarAssinaturaTermoConfissaoTela, _usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Anexar_Termo_Em_Que_O_Processo_Administrativo_Da_Dívida_Ativa_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValido();
            dividaAtivaTermoConfissao.Pagamentos.Last().ControlesDePagamentos.Last().Cobranca.Dividas.Last().ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.AnexarTermo(solicitarAssinaturaTermoConfissaoTela, _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Assinadores_Em_Que_O_Interessado_Do_Termo_De_Confissão_Seja_Pessoa_Física_Sem_Usuário_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValido();
            (dividaAtivaTermoConfissao.PessoaInteressado as PessoaFisica)?.Usuarios.Clear();
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            solicitarAssinaturaTermoConfissaoTela.ProprioDevedorVaiAssinar = true;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns(SegundaTestemunha());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.InformarAssinadores(solicitarAssinaturaTermoConfissaoTela, _usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Assinadores_Que_Não_Tenha_Informado_O_Colaborador_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValido();
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            solicitarAssinaturaTermoConfissaoTela.ColaboradorID = 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns(SegundaTestemunha());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.InformarAssinadores(solicitarAssinaturaTermoConfissaoTela, _usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Assinadores_Que_Tenha_Informado_Um_Colaborador_Sem_Usuário_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValido();
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            solicitarAssinaturaTermoConfissaoTela.Colaborador.PessoaFisica.Usuarios.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitarAssinaturaTermoConfissaoTela.Colaborador);
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns(SegundaTestemunha());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.InformarAssinadores(SolicitarAssinaturaTermoConfissaoTela(), _usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Assinadores_Que_Não_Tenha_Informado_A_Primeira_Testemunha_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValido();
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            solicitarAssinaturaTermoConfissaoTela.UsuarioPrimeiraTestemunhaID = 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns(SegundaTestemunha());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.InformarAssinadores(solicitarAssinaturaTermoConfissaoTela, _usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Assinadores_Que_Tenha_Informado_A_Primeira_Testemunha_E_A_Testemunha_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValido();
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            solicitarAssinaturaTermoConfissaoTela.Colaborador = Colaborador();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns((Usuario)null).Returns(SegundaTestemunha());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.InformarAssinadores(solicitarAssinaturaTermoConfissaoTela, _usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Assinadores_Que_Não_Tenha_Informado_A_Segunda_Testemunha_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValido();
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            solicitarAssinaturaTermoConfissaoTela.Colaborador = Colaborador();
            solicitarAssinaturaTermoConfissaoTela.UsuarioSegundaTestemunhaID = 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns(SegundaTestemunha());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.InformarAssinadores(solicitarAssinaturaTermoConfissaoTela, _usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Assinadores_Que_Tenha_Informado_A_Segunda_Testemunha_E_A_Testemunha_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValido();
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns((Usuario)null);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.InformarAssinadores(solicitarAssinaturaTermoConfissaoTela, _usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Assinadores_Que_Tenha_Informado_As_Mesmas_Testemunhas_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValido();
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            solicitarAssinaturaTermoConfissaoTela.UsuarioPrimeiraTestemunhaID = solicitarAssinaturaTermoConfissaoTela.UsuarioSegundaTestemunhaID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns(SegundaTestemunha());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.InformarAssinadores(solicitarAssinaturaTermoConfissaoTela, _usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Assinadores_Que_O_Devedor_Seja_Empresa_E_Não_Tenha_Informado_O_Procurador_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValidoEmpresa();
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            solicitarAssinaturaTermoConfissaoTela.UsuarioRepresentanteLegalID = 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns(SegundaTestemunha()).Returns(ProcuradorEmpresa());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.InformarAssinadores(solicitarAssinaturaTermoConfissaoTela, _usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Assinadores_Que_O_Devedor_Seja_Empresa_E_Tenha_Informado_O_Procurador_E_O_Procurador_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValidoEmpresa();
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            solicitarAssinaturaTermoConfissaoTela.UsuarioRepresentanteLegalID = ProcuradorEmpresa().UsuarioID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns(SegundaTestemunha()).Returns((Usuario)null);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.InformarAssinadores(solicitarAssinaturaTermoConfissaoTela, _usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Assinadores_Que_O_Devedor_Seja_Empresa_E_Tenha_Informado_O_Procurador_E_O_Procurador_Não_Seja_Usuário_Da_Empresa_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValidoEmpresa();
            (dividaAtivaTermoConfissao.PessoaInteressado as PessoaJuridica)?.GrupoAcessos.Clear();
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            solicitarAssinaturaTermoConfissaoTela.UsuarioRepresentanteLegalID = ProcuradorEmpresa().UsuarioID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns(SegundaTestemunha()).Returns(ProcuradorEmpresa());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.InformarAssinadores(solicitarAssinaturaTermoConfissaoTela, _usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Anexar_Termo_Assinatura_Que_Não_Tenha_Informado_O_PDF_Do_Termo_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValido();
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            solicitarAssinaturaTermoConfissaoTela.Anexo.Arquivo = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns(SegundaTestemunha());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.AnexarTermo(solicitarAssinaturaTermoConfissaoTela, _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_De_Assinatura_Realizada_O_Campo_SituaçãoValorID_Do_Termo_De_Confissão_Deve_Ser_Aguardando_Assinatura()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoAnexoValido();
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);

            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.AnexarTermo(solicitarAssinaturaTermoConfissaoTela, _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_ASSINATURA, dividaAtivaTermoConfissao.SituacaoValorID);
        }

        [Test]
        public void Dada_Solicitação_De_Assinatura_Realizada_Os_Campos_UsuarioAtualizacaoID_E_DataAtualizacao_Do_Termo_De_Confissão_Devem_Estar_Preenchidos_E_Devem_Ser_Válidos()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoAnexoValido();
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns(SegundaTestemunha());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.AnexarTermo(solicitarAssinaturaTermoConfissaoTela, _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.DataAtualizacao.HasValue);
            Assert.True(dividaAtivaTermoConfissao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, dividaAtivaTermoConfissao.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, dividaAtivaTermoConfissao.UsuarioAtualizacaoID);
        }

        [Test]
        public void Ao_Informar_Assinadores_Realizada_De_Um_Termo_De_Confissão_Que_Já_EstavaCom_A_Situação_Aguardando_Assinatura_O_Termo_De_Confissão_Deve_Possuir_Documentos_Excluídos()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValido();
            dividaAtivaTermoConfissao.SituacaoValorID = ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_ASSINATURA;
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .ComDescricao("Área Atual")
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1574)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComTitulo("Termo de Confissão")
                .ComAreaCadastro(areaAtual)
                .Criar();
            dividaAtivaTermoConfissao.DocumentoTermoConfissao = processoAdmDocumento;
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            solicitarAssinaturaTermoConfissaoTela.ProprioDevedorVaiAssinar = true;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns(SegundaTestemunha());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));
            _documentoProcessoAdministrativoService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoExcluido(dividaAtivaTermoConfissao));

            dividaAtivaTermoConfissao = _service.InformarAssinadores(solicitarAssinaturaTermoConfissaoTela, _usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            _documentoProcessoAdministrativoService.Verify(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());

        }

        [Test]
        public void Dada_Solicitação_De_Assinatura_Realizada_De_Um_Termo_De_Confissão_De_Pessoa_Física_O_Termo_De_Confissão_Deve_Possuir_Documentos_Válidos()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoAnexoValido();
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns(SegundaTestemunha());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.AnexarTermo(solicitarAssinaturaTermoConfissaoTela, _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, dividaAtivaTermoConfissao.DocumentoTermoConfissao);
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any());
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any(ass => ass.TipoAssinaturaValorID == ETipoAssinaturaDocumento.LOGIN__SENHA));
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any(ass => ass.UsuarioDeveAssinarID == dividaAtivaTermoConfissao.Colaborador.PessoaFisica.Usuarios.Last().UsuarioID));
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any(ass => ass.UsuarioDeveAssinarID == dividaAtivaTermoConfissao.UsuarioPrimeiraTestemunhaID));
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any(ass => ass.UsuarioDeveAssinarID == dividaAtivaTermoConfissao.UsuarioSegundaTestemunhaID));
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any(ass => ass.UsuarioDeveAssinarID == ((PessoaFisica)dividaAtivaTermoConfissao.PessoaInteressado).Usuarios.Last().UsuarioID));
        }

        [Test]
        public void Dada_Solicitação_De_Assinatura_Realizada_De_Um_Termo_De_Confissão_De_Empresa_O_Termo_De_Confissão_Deve_Possuir_Documentos_Válidos()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValidoEmpresa();
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            solicitarAssinaturaTermoConfissaoTela.UsuarioRepresentanteLegalID = ProcuradorEmpresa().UsuarioID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns(SegundaTestemunha()).Returns(ProcuradorEmpresa());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.AnexarTermo(solicitarAssinaturaTermoConfissaoTela, _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, dividaAtivaTermoConfissao.DocumentoTermoConfissao);
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any());
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any(ass => ass.TipoAssinaturaValorID == ETipoAssinaturaDocumento.LOGIN__SENHA));
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any(ass => ass.UsuarioDeveAssinarID == dividaAtivaTermoConfissao.Colaborador.PessoaFisica.Usuarios.Last().UsuarioID));
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any(ass => ass.UsuarioDeveAssinarID == dividaAtivaTermoConfissao.UsuarioPrimeiraTestemunhaID));
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any(ass => ass.UsuarioDeveAssinarID == dividaAtivaTermoConfissao.UsuarioSegundaTestemunhaID));
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any(ass => ass.UsuarioDeveAssinarID == dividaAtivaTermoConfissao.UsuarioRepresentanteLegalID));
        }

        [Test]
        public void Dada_Solicitação_De_Assinatura_Realizada_De_Um_Termo_De_Confissão_Em_Fase_Executiva_De_Pessoa_Física_O_Termo_De_Confissão_Deve_Possuir_Documentos_Válidos()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoAnexoValido();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .Criar();
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
            dividaAtivaTermoConfissao.Pagamentos.First().ControlesDePagamentos.First().Cobranca.FaseValorID = EFaseDividaAtiva.Executiva;
            dividaAtivaTermoConfissao.Pagamentos.First().ControlesDePagamentos.First().Cobranca.ExecucaoFiscal = execucaoFiscal;
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns(SegundaTestemunha());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.AnexarTermo(solicitarAssinaturaTermoConfissaoTela, _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.AreNotEqual(null, dividaAtivaTermoConfissao.DocumentoTermoConfissao);
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any());
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any(ass => ass.TipoAssinaturaValorID == ETipoAssinaturaDocumento.LOGIN__SENHA));
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any(ass => ass.UsuarioDeveAssinarID == dividaAtivaTermoConfissao.Colaborador.PessoaFisica.Usuarios.Last().UsuarioID));
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any(ass => ass.UsuarioDeveAssinarID == dividaAtivaTermoConfissao.UsuarioPrimeiraTestemunhaID));
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any(ass => ass.UsuarioDeveAssinarID == dividaAtivaTermoConfissao.UsuarioSegundaTestemunhaID));
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any(ass => ass.UsuarioDeveAssinarID == ((PessoaFisica)dividaAtivaTermoConfissao.PessoaInteressado).Usuarios.Last().UsuarioID));
        }

        [Test]
        public void Dada_Solicitação_De_Assinatura_Realizada_De_Um_Termo_De_Confissão_Em_Fase_Executiva_De_Empresa_O_Termo_De_Confissão_Deve_Possuir_Documentos_Válidos()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValidoEmpresa();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .Criar();
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
            dividaAtivaTermoConfissao.Pagamentos.First().ControlesDePagamentos.First().Cobranca.FaseValorID = EFaseDividaAtiva.Executiva;
            dividaAtivaTermoConfissao.Pagamentos.First().ControlesDePagamentos.First().Cobranca.ExecucaoFiscal = execucaoFiscal;
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            solicitarAssinaturaTermoConfissaoTela.UsuarioRepresentanteLegalID = ProcuradorEmpresa().UsuarioID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns(SegundaTestemunha()).Returns(ProcuradorEmpresa());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.AnexarTermo(solicitarAssinaturaTermoConfissaoTela, _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, dividaAtivaTermoConfissao.DocumentoTermoConfissao);
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any());
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any(ass => ass.TipoAssinaturaValorID == ETipoAssinaturaDocumento.LOGIN__SENHA));
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any(ass => ass.UsuarioDeveAssinarID == dividaAtivaTermoConfissao.Colaborador.PessoaFisica.Usuarios.Last().UsuarioID));
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any(ass => ass.UsuarioDeveAssinarID == dividaAtivaTermoConfissao.UsuarioPrimeiraTestemunhaID));
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any(ass => ass.UsuarioDeveAssinarID == dividaAtivaTermoConfissao.UsuarioSegundaTestemunhaID));
            Assert.True(dividaAtivaTermoConfissao.DocumentoTermoConfissao.AssinaturasAtivas.Any(ass => ass.UsuarioDeveAssinarID == dividaAtivaTermoConfissao.UsuarioRepresentanteLegalID));
        }

        [Test]
        public void Dada_Solicitação_De_Assinatura_Realizada_De_Um_Termo_De_Confissão_De_Pessoa_Física_O_Termo_De_Confissão_Deve_Possuir_Histórico_Válido()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoAnexoValido();
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns(SegundaTestemunha());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.AnexarTermo(solicitarAssinaturaTermoConfissaoTela, _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.Historicos.Any());
            //Assert.True(dividaAtivaTermoConfissao.Historicos.Any(h => h.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_ASSINATURA
            //    && h.AcaoValorID == EAcaoDividaAtivaTermoConfissao.Assinatura_Solicitada
            //    && h.ColaboradorID == solicitarAssinaturaTermoConfissaoTela.ColaboradorID
            //    && h.UsuarioPrimeiraTestemunhaID == dividaAtivaTermoConfissao.UsuarioPrimeiraTestemunhaID
            //    && h.UsuarioSegundaTestemunhaID == dividaAtivaTermoConfissao.UsuarioSegundaTestemunhaID));
        }

        [Test]
        public void Dada_Solicitação_De_Assinatura_Realizada_De_Um_Termo_De_Confissão_De_Empresa_O_Termo_De_Confissão_Deve_Possuir_Histórico_Válido()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValidoEmpresa();
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            solicitarAssinaturaTermoConfissaoTela.UsuarioRepresentanteLegalID = ProcuradorEmpresa().UsuarioID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns(SegundaTestemunha()).Returns(ProcuradorEmpresa());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));

            dividaAtivaTermoConfissao = _service.AnexarTermo(solicitarAssinaturaTermoConfissaoTela, _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.Historicos.Any());
            Assert.True(dividaAtivaTermoConfissao.Historicos.Any(h =>
                h.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_ASSINATURA
                && h.AcaoValorID == EAcaoDividaAtivaTermoConfissao.Situação_Atualizada
                && h.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_ASSINATURA));
        }

        [Test]
        public void Ao_Informar_Os_Assinadores_Realizada_De_Um_Termo_De_Confissão_De_Empresa_O_Termo_De_Confissão_Deve_Possuir_Histórico_Válido()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoValidoEmpresa();
            var solicitarAssinaturaTermoConfissaoTela = SolicitarAssinaturaTermoConfissaoTela();
            solicitarAssinaturaTermoConfissaoTela.UsuarioRepresentanteLegalID = ProcuradorEmpresa().UsuarioID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtivaTermoConfissao);
            _colaboradorRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Colaborador());
            _usuarioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(PrimeiraTestemunha()).Returns(SegundaTestemunha()).Returns(ProcuradorEmpresa());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumento(dividaAtivaTermoConfissao));
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(dividaAtivaTermoConfissao, solicitarAssinaturaTermoConfissaoTela));
            _documentoProcessoAdministrativoService.Setup(x => x.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo { EhValido = true });

            dividaAtivaTermoConfissao = _service.InformarAssinadores(solicitarAssinaturaTermoConfissaoTela, _usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.Historicos.Any());
            Assert.True(dividaAtivaTermoConfissao.Historicos.Any(h =>
                h.AcaoValorID == EAcaoDividaAtivaTermoConfissao.Informar_Assinadores
                && h.ColaboradorID == solicitarAssinaturaTermoConfissaoTela.ColaboradorID
             && h.UsuarioPrimeiraTestemunhaID == dividaAtivaTermoConfissao.UsuarioPrimeiraTestemunhaID
            && h.UsuarioSegundaTestemunhaID == dividaAtivaTermoConfissao.UsuarioSegundaTestemunhaID
             && h.UsuarioRepresentanteLegalID == dividaAtivaTermoConfissao.UsuarioRepresentanteLegalID));
        }

        private DividaAtivaTermoConfissao TermoConfissaoValido()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("99999999999")
                .ComNome("Pessoa Física Devedora")
                .ComPessoaID(15)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(158236547)
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .AdicionarUsuario(usuario)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .ComDescricao("Área Atual")
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtual(areaAtual)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .AdicionarDividaAtiva(dividaAtiva)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComCobranca(cobranca)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var cobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComDividaAtivaCobrancaPagamentoID(1574)
                .AdicionarControlePagamento(controlePagamento)
                .Criar();
            cobranca.ControlePagamentoValido = controlePagamento;
            cobranca.ControlesDePagamentos.Add(controlePagamento);
            controlePagamento.Cobranca = cobranca;
            cobrancaPagamento.ControlesDePagamentos.Add(controlePagamento);
            var termoConfissao = DividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissao()
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_SOLICITAR_ASSINATURA)
                .ComTotalParcelasPagas(2)
                .ComPessoaInteressado(pessoaFisica)
                .AdicionarCobrancaPagamento(cobrancaPagamento)
                .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                    .CriarUmNovoProcessoAdministrativo()
                    .ComAreaAtual(areaAtual)
                    .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                    .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                    .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                    .Criar())
                .Criar();
            return termoConfissao;
        }

        private DividaAtivaTermoConfissao TermoConfissaoAnexoValido()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("99999999999")
                .ComNome("Pessoa Física Devedora")
                .ComPessoaID(15)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(158236547)
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .AdicionarUsuario(usuario)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .ComDescricao("Área Atual")
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtual(areaAtual)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .AdicionarDividaAtiva(dividaAtiva)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComCobranca(cobranca)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var cobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComDividaAtivaCobrancaPagamentoID(1574)
                .AdicionarControlePagamento(controlePagamento)
                .Criar();
            cobranca.ControlePagamentoValido = controlePagamento;
            cobranca.ControlesDePagamentos.Add(controlePagamento);
            controlePagamento.Cobranca = cobranca;
            cobrancaPagamento.ControlesDePagamentos.Add(controlePagamento);
            var termoConfissao = DividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissao()
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_SOLICITAR_ASSINATURA)
                .ComTotalParcelasPagas(2)
                .ComPessoaInteressado(pessoaFisica)
                .AdicionarCobrancaPagamento(cobrancaPagamento)
                .ComColaborador(Colaborador())
                .ComPrimeiraTestemunha(PrimeiraTestemunha())
                .ComSegundaTestemunha(SegundaTestemunha())
                .ComUsuarioDevedor(UsuarioBuilder
                    .CriarUmNovoUsuario()
                    .ComUsuarioID(5656)
                    .Criar())
                .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                    .CriarUmNovoProcessoAdministrativo()
                    .ComAreaAtual(areaAtual)
                    .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                    .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                    .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                    .Criar())
                .Criar();
            return termoConfissao;
        }

        private DividaAtivaTermoConfissao TermoConfissaoValidoEmpresa()
        {
            var dividaAtivaTermoConfissao = TermoConfissaoAnexoValido();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("99999999999999")
                .ComNome("Pessoa Devedora")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .ComPessoaID(15)
                .Criar();
            var usuarioGrupoAcessoPerfil = UsuarioGrupoAcessoPerfilBuilder
                .CriarUmNovoUsuarioGrupoAcessoPerfil()
                .ComUsuario(ProcuradorEmpresa())
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var grupoAcessoPerfil = GrupoAcessoPerfilBuilder
                .CriarUmNovoGrupoAcessoPerfil()
                .ComPerfilID((int)EPerfil.EMPRESA_DO_SISTEMA)
                .AdicionarUsuarioGrupoAcessoPerfil(usuarioGrupoAcessoPerfil)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var grupoAcesso = GrupoAcessoBuilder
                .CriarUmNovoGrupoAcesso()
                .AdicionarGrupoAcessoPerfil(grupoAcessoPerfil)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var pessoaJuridica = PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComPessoa(pessoa)
                .AdicionarGrupoAcesso(grupoAcesso)
                .Criar();
            dividaAtivaTermoConfissao.PessoaInteressado = pessoaJuridica;
            dividaAtivaTermoConfissao.RepresentanteLegal = ProcuradorEmpresa();
            dividaAtivaTermoConfissao.UsuarioRepresentanteLegalID = ProcuradorEmpresa().UsuarioID;
            return dividaAtivaTermoConfissao;
        }
        private SolicitarAssinaturaDividaAtivaTermoConfissaoPoco SolicitarAssinaturaTermoConfissaoTela()
        {
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[50])
                .Criar();
            return SolicitarAssinaturaDividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaSolicitarAssinaturaDividaAtivaTermoConfissao()
                .ComColaborador(Colaborador())
                .ComUsuarioPrimeiraTestemunhaID(PrimeiraTestemunha().UsuarioID)
                .ComUsuarioSegundaTestemunhaID(SegundaTestemunha().UsuarioID)
                .ComDividaAtivaTermoConfissaoID(1)
                .ComAnexo(anexo)
                .Criar();
        }
        private Colaborador Colaborador()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("99999999999")
                .ComNome("Pessoa Física Devedora")
                .ComPessoaID(159753)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(147852)
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .AdicionarUsuario(usuario)
                .Criar();
            return ColaboradorBuilder
                .CriarUmNovoColaborador()
                .ComColaboradorID(1)
                .ComPessoaFisica(pessoaFisica)
                .Criar();
        }
        private Usuario PrimeiraTestemunha()
        {
            return UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(10)
                .Criar();
        }
        private Usuario SegundaTestemunha()
        {
            return UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(20)
                .Criar();
        }
        private Usuario ProcuradorEmpresa()
        {
            return UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(30)
                .Criar();
        }
        private ProcessoAdministrativo ProcessoAdministrativoComDocumento(DividaAtivaTermoConfissao termoConfissao)
        {
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .ComDescricao("Área Atual")
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1574)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComTitulo("Termo de Confissão")
                .ComAreaCadastro(areaAtual)
                .Criar();

            termoConfissao.ProcessoAdministrativo.Documentos.Add(processoAdmDocumento);
            return termoConfissao.ProcessoAdministrativo;
        }
        private ProcessoAdministrativo ProcessoAdministrativoComDocumentoExcluido(DividaAtivaTermoConfissao termoConfissao)
        {
            termoConfissao.ProcessoAdministrativo.Documentos.Add(termoConfissao.DocumentoTermoConfissao);
            return termoConfissao.ProcessoAdministrativo;
        }
        private ProcessoAdministrativo ProcessoAdministrativoComDocumentoComSolicitacaoAssinatura(DividaAtivaTermoConfissao termoConfissao, SolicitarAssinaturaDividaAtivaTermoConfissaoPoco solicitarAssinaturaTermoConfissao)
        {
            var processoAdministrativo = ProcessoAdministrativoComDocumento(termoConfissao);
            var usuarioDevedorOuProcuradorID = termoConfissao.PessoaInteressado is PessoaJuridica ? solicitarAssinaturaTermoConfissao.UsuarioRepresentanteLegalID ?? 0 : (termoConfissao.PessoaInteressado as PessoaFisica)?.Usuarios.LastOrDefault()?.UsuarioID ?? 0;
            var controleAssinaturaDevedorOuProcurador = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComAreaCadastro(processoAdministrativo.Documentos.Last().AreaCadastro)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.LOGIN__SENHA)
                .ComUsuarioDeveAssinarID(usuarioDevedorOuProcuradorID)
                .Criar();
            var controleAssinaturaColaborador = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComAreaCadastro(processoAdministrativo.Documentos.Last().AreaCadastro)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.LOGIN__SENHA)
                .ComUsuarioDeveAssinarID(solicitarAssinaturaTermoConfissao.Colaborador.PessoaFisica.Usuarios.LastOrDefault()?.UsuarioID ?? 0)
                .Criar();
            var controleAssinaturaPrimeiraTestemunha = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComAreaCadastro(processoAdministrativo.Documentos.Last().AreaCadastro)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.LOGIN__SENHA)
                .ComUsuarioDeveAssinarID(solicitarAssinaturaTermoConfissao.UsuarioPrimeiraTestemunhaID)
                .Criar();
            var controleAssinaturaSegundaTestemunha = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComAreaCadastro(processoAdministrativo.Documentos.Last().AreaCadastro)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.LOGIN__SENHA)
                .ComUsuarioDeveAssinarID(solicitarAssinaturaTermoConfissao.UsuarioSegundaTestemunhaID)
                .Criar();

            processoAdministrativo.Documentos.Last().Assinaturas.Add(controleAssinaturaDevedorOuProcurador);
            processoAdministrativo.Documentos.Last().Assinaturas.Add(controleAssinaturaColaborador);
            processoAdministrativo.Documentos.Last().Assinaturas.Add(controleAssinaturaPrimeiraTestemunha);
            processoAdministrativo.Documentos.Last().Assinaturas.Add(controleAssinaturaSegundaTestemunha);
            return processoAdministrativo;
        }
        private Documento Documento()
        {
            return DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(15874)
                .ComTipoDocumentoAutomatico(ETipoDocumentoAutomatico.Processo_Administrativo)
                .ComDescricao("Documento")
                .Criar();
        }
    }
}