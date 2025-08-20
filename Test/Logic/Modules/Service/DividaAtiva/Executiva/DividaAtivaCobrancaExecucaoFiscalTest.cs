namespace Test.Logic.Modules.Service.DividaAtiva.Executiva
{
    using Builders.Cadastro;
    using Builders.DividaAtiva;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva.Executiva;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Executiva;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.DividaAtiva.Executiva;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaCobrancaExecucaoFiscalTest
    {
        private readonly Mock<IDividaAtivaCobrancaExecucaoFiscalRepository> _repository;
        private readonly Mock<IDividaAtivaRepository> _dividaAtivaRepository;
        private readonly Mock<IDividaAtivaMemoriaCalculoService> _dividaAtivaMemoriaCalculoService;
        private readonly IDividaAtivaCobrancaExecucaoFiscalService _service;
        private readonly Mock<IDocumentoProcessoAdministrativoService> _documentoProcessoAdministrativoService;
        private readonly Mock<IDocumentoService> _documentoService;
        private readonly UsuarioLogado _usuarioLogado;

        public DividaAtivaCobrancaExecucaoFiscalTest()
        {
            _repository = new Mock<IDividaAtivaCobrancaExecucaoFiscalRepository>();
            _dividaAtivaRepository = new Mock<IDividaAtivaRepository>();
            var dividaAtivaCobrancaRepository = new Mock<IDividaAtivaCobrancaRepository>();
            var novoProcessoAdmService = new Mock<INovoProcessoAdministrativoService>();
            var relacionarProcessoAdmService = new Mock<IRelacionarProcessoAdministrativoService>();
            var usuarioRepository = new Mock<IUsuarioRepository>();
            var credencialAcessoProcessoAdmService = new Mock<ICredencialAcessoProcessoAdministrativoService>();
            _dividaAtivaMemoriaCalculoService = new Mock<IDividaAtivaMemoriaCalculoService>();
            _documentoProcessoAdministrativoService = new Mock<IDocumentoProcessoAdministrativoService>();
            _documentoService = new Mock<IDocumentoService>();
            var execucaoFiscalAcompanhamentoTipoRepository = new Mock<IExecucaoFiscalAcompanhamentoTipoRepository>();
            var processoMotivoRepository = new Mock<IProcessoMotivoRepository>();
            var criterioCobrancaRepository = new Mock<ICriterioCobrancaRepository>();

            _usuarioLogado = new UsuarioLogado
            {
                CPF = "31061756211",
                Email = "teste@teste.com.br",
                Nome = "João",
                GrupoAcessoID = (int)EGrupoAcesso.CREA,
                UsuarioID = 33,
                PessoaID = 36,
                PessoaAreas = new List<PessoaArea>
                {
                    new PessoaArea
                    {
                        AreaID = (int)EArea.ÁREA_DE_DÍVIDA_ATIVA,
                        PessoaID = 36
                    }
                }
            };

            _repository.Setup(_ => _.Inserir(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>())).Returns(true);
            _repository.Setup(_ => _.Atualizar(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>())).Returns(true);
            dividaAtivaCobrancaRepository.Setup(x => x.Inserir(It.IsAny<DividaAtivaCobranca>())).Returns(true);
            dividaAtivaCobrancaRepository.Setup(x => x.Atualizar(It.IsAny<DividaAtivaCobranca>())).Returns(true);

            novoProcessoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoADMRetorno());
            relacionarProcessoAdmService.Setup(x => x.RelacionarProcesso(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoADMRetorno);
            credencialAcessoProcessoAdmService.Setup(x => x.AdicionarUsuario(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoADMRetorno);

            _service = new DividaAtivaCobrancaExecucaoFiscalService(_repository.Object, _dividaAtivaRepository.Object, dividaAtivaCobrancaRepository.Object, novoProcessoAdmService.Object,
                relacionarProcessoAdmService.Object, usuarioRepository.Object, credencialAcessoProcessoAdmService.Object, _dividaAtivaMemoriaCalculoService.Object,
                execucaoFiscalAcompanhamentoTipoRepository.Object, _documentoProcessoAdministrativoService.Object, _documentoService.Object, processoMotivoRepository.Object,
                criterioCobrancaRepository.Object);
        }

        private ProcessoAdministrativo ProcessoADMRetorno()
        {
            return ProcessoAdministrativoBuilder
                  .CriarUmNovoProcessoAdministrativo()
                  .ComProcessoAdministrativoID(9)
                  .ComNumeroProtocolo("9999999999")
                  .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                  .Criar();
        }
        private List<DividaAtiva> ObterDividas()
        {
            var lista = new List<DividaAtiva>();
            var dividaAI1 = DividaAtivaAIBuilder.CriarUmaNovaDividaAtivaAI()
                .ComDividaAtivaID(5)
                .ComDataRecebimentoAR(Today)
                .ComSituacao(ESituacaoDividaAtivaAI.ATIVA)
                .Criar();
            var certidaoDividaAtiva1 = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("167852369")
                .ComDataEmissao(Today.AddDays(-1))
                .ComDataEnvioProtesto(Today)
                .ComDataProtesto(Today)
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .Criar();
            var cobranca1 = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComUsuarioCadastroID(5)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComValor(100)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva1)
                .Criar();
            certidaoDividaAtiva1.Cobrancas.Add(cobranca1);
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("32747587444")
                .ComNome("Teste")
                .ComPessoaID(25)
                .Criar();
            var interessado1 = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComCpfCnpj("32747587444")
                .ComProcessoAdmInteressadoID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComPessoa(pessoa)
                .ComNome("Teste")
                .Criar();
            var processoAdm1 = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarInteressado(interessado1)
                .ComNumeroProtocolo("123456")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            var divida1 = DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComSituacao(ESituacaoDividaAtiva.CDA_GERADA)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComDividaAtivaAI(dividaAI1)
                .ComDataRecebimento(Today)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(5)
                .ComProcessoAdministrativoID(5)
                .ComDividaAtivaID(1)
                .AdicionarCobranca(cobranca1)
                .ComDividaAtivaCobrancaValida(cobranca1)
                .ComProcessoAdministrativo(processoAdm1)
                .Criar();
            var dividaAI2 = DividaAtivaAIBuilder.CriarUmaNovaDividaAtivaAI()
               .ComDividaAtivaID(5)
               .ComDataRecebimentoAR(Today)
               .ComSituacao(ESituacaoDividaAtivaAI.ATIVA)
               .Criar();
            var certidaoDividaAtiva2 = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("4857887855")
                .ComDataEmissao(Today.AddDays(-1))
                .ComDataEnvioProtesto(Today)
                .ComDataProtesto(Today)
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .Criar();
            var cobranca2 = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComUsuarioCadastroID(5)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva2)
                .ComValor(150)
                .Criar();
            certidaoDividaAtiva2.Cobrancas.Add(cobranca2);
            var interessado2 = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComCpfCnpj("32747587444")
                .ComProcessoAdmInteressadoID(2)
                .ComSituacao(ESituacao.ATIVO)
                .ComNome("Teste")
                .ComPessoa(pessoa)
                .Criar();
            var processoAdm2 = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarInteressado(interessado2)
                .ComNumeroProtocolo("56448484")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            var divida2 = DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComSituacao(ESituacaoDividaAtiva.CDA_GERADA)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComDividaAtivaAI(dividaAI2)
                .ComDataRecebimento(Today)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(5)
                .ComProcessoAdministrativoID(5)
                .ComDividaAtivaID(2)
                .AdicionarCobranca(cobranca2)
                .ComDividaAtivaCobrancaValida(cobranca2)
                .ComProcessoAdministrativo(processoAdm2)
                .Criar();

            lista.Add(divida1);
            lista.Add(divida2);
            return lista;
        }
    }
}