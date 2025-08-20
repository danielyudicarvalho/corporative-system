namespace Test.Logic.Modules.Service.DividaAtiva.Executiva
{
    using Builders.DividaAtiva;
    using Builders.DividaAtiva.Executiva.Acompanhamento;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DividaAtiva.Executiva;
    using global::Domain.Logic.Entities.DividaAtiva.Executiva.Acompanhamento;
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
    using System;
    using System.Collections.Generic;
    using System.Linq;

    [TestFixture]
    public partial class AcompanharExecucaoFiscalTest
    {
        private readonly Mock<IDividaAtivaCobrancaExecucaoFiscalRepository> repository;
        private readonly Mock<IDividaAtivaRepository> dividaAtivaRepository;
        private readonly Mock<IDividaAtivaCobrancaRepository> dividaAtivaCobrancaRepository;
        private readonly Mock<INovoProcessoAdministrativoService> novoProcessoAdmService;
        private readonly Mock<IRelacionarProcessoAdministrativoService> relacionarProcessoAdmService;
        private readonly Mock<IUsuarioRepository> usuarioRepository;
        private readonly Mock<ICredencialAcessoProcessoAdministrativoService> credencialAcessoProcessoAdmService;
        private readonly IDividaAtivaCobrancaExecucaoFiscalService service;
        private readonly Mock<IDividaAtivaMemoriaCalculoService> memoriaCalculoService;
        private readonly Mock<IExecucaoFiscalAcompanhamentoTipoRepository> execucaoFiscalAcompanhamentoTipoRepository;
        private readonly Mock<IDocumentoProcessoAdministrativoService> documentoProcessoAdministrativoService;
        private readonly Mock<IDocumentoService> documentoService;
        private readonly Mock<IProcessoMotivoRepository> _processoMotivoRepository;
        private readonly Mock<ICriterioCobrancaRepository> _criterioCobrancaRepository;
        private readonly UsuarioLogado usuarioLogado;

        public AcompanharExecucaoFiscalTest()
        {
            repository = new Mock<IDividaAtivaCobrancaExecucaoFiscalRepository>();
            dividaAtivaRepository = new Mock<IDividaAtivaRepository>();
            dividaAtivaCobrancaRepository = new Mock<IDividaAtivaCobrancaRepository>();
            novoProcessoAdmService = new Mock<INovoProcessoAdministrativoService>();
            relacionarProcessoAdmService = new Mock<IRelacionarProcessoAdministrativoService>();
            usuarioRepository = new Mock<IUsuarioRepository>();
            credencialAcessoProcessoAdmService = new Mock<ICredencialAcessoProcessoAdministrativoService>();
            memoriaCalculoService = new Mock<IDividaAtivaMemoriaCalculoService>();
            execucaoFiscalAcompanhamentoTipoRepository = new Mock<IExecucaoFiscalAcompanhamentoTipoRepository>();
            documentoService = new Mock<IDocumentoService>();
            documentoProcessoAdministrativoService = new Mock<IDocumentoProcessoAdministrativoService>();
            _processoMotivoRepository = new Mock<IProcessoMotivoRepository>();
            _criterioCobrancaRepository = new Mock<ICriterioCobrancaRepository>();

            repository.Setup(x => x.Atualizar(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>())).Returns(true);

            usuarioLogado = new UsuarioLogado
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

            service = new DividaAtivaCobrancaExecucaoFiscalService(repository.Object, dividaAtivaRepository.Object, dividaAtivaCobrancaRepository.Object, novoProcessoAdmService.Object,
                relacionarProcessoAdmService.Object, usuarioRepository.Object, credencialAcessoProcessoAdmService.Object, memoriaCalculoService.Object, execucaoFiscalAcompanhamentoTipoRepository.Object,
                documentoProcessoAdministrativoService.Object, documentoService.Object, _processoMotivoRepository.Object, _criterioCobrancaRepository.Object);
        }

        [Test]
        public void Ao_Informar_Novo_Acompanhamento_Da_Execucao_Fiscal_E_A_Mesma_Não_For_Encontrada_Na_Base_De_Dadados_Retornar_Quebra_De_Regra()
        {
            var acompanhamentoTela = DividaAtivaExecucaoFiscalAcompanhamentoBuilder
                .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoBuilder()
                .Criar();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var execucao = service.NovoAcompanhamento(acompanhamentoTela, usuarioLogado);

            Assert.False(execucao.EhValido, execucao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Novo_Acompanhamento_Da_Execucao_Fiscal_E_Não_Encontrar_Tipo_Metadados_Para_Tipo_De_Acompanhamento_Retornar_Quebra_De_Regra()
        {
            var acompanhamentoTela = DividaAtivaExecucaoFiscalAcompanhamentoBuilder
                .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoBuilder()
                .Criar();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ExecucaoValidaAcompanhamento());

            execucaoFiscalAcompanhamentoTipoRepository.Setup(x => x.ObterAtivosPorTipo(It.IsAny<ETipoAcompanhamentoAcaoExecucaoFiscal>())).Returns(new List<ExecucaoFiscalAcompanhamentoTipo>().AsQueryable);

            var execucao = service.NovoAcompanhamento(acompanhamentoTela, usuarioLogado);

            Assert.False(execucao.EhValido, execucao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Novo_Acompanhamento_Da_Execucao_Fiscal_E_A_Situação_Não_For_EXECUÇÃO_FISCAL_Retornar_Quebra_De_Regra()
        {
            var acompanhamentoTela = DividaAtivaExecucaoFiscalAcompanhamentoBuilder
                .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoBuilder()
                .ComTipoAcompanhamentoValorID(ETipoAcompanhamentoAcaoExecucaoFiscal.Custas)
                .Criar();

            var execucaoDD = ExecucaoValidaAcompanhamento();
            execucaoDD.SituacaoValorID = ESituacaoDividaAtivaExecutiva.AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(execucaoDD);

            execucaoFiscalAcompanhamentoTipoRepository.Setup(x => x.ObterAtivosPorTipo(It.IsAny<ETipoAcompanhamentoAcaoExecucaoFiscal>())).Returns(ObterTipos().AsQueryable);

            var execucao = service.NovoAcompanhamento(acompanhamentoTela, usuarioLogado);

            Assert.False(execucao.EhValido, execucao.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Informar_Novo_Acompanhamento_Da_Execucao_Fiscal_E_Não_Informar_Nenhum_Valor_Retornar_Quebra_De_Regra()
        {
            var acompanhamentoTela = DividaAtivaExecucaoFiscalAcompanhamentoBuilder
                .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoBuilder()
                .ComTipoAcompanhamentoValorID(ETipoAcompanhamentoAcaoExecucaoFiscal.Custas)
                .Criar();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ExecucaoValidaAcompanhamento());

            execucaoFiscalAcompanhamentoTipoRepository.Setup(x => x.ObterAtivosPorTipo(It.IsAny<ETipoAcompanhamentoAcaoExecucaoFiscal>())).Returns(ObterTipos().AsQueryable);

            var execucao = service.NovoAcompanhamento(acompanhamentoTela, usuarioLogado);

            Assert.False(execucao.EhValido, execucao.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Informar_Novo_Acompanhamento_Da_Execucao_Fiscal_E_Não_Informar_Todos_Os_Valores_Obrigatorios_Retornar_Quebra_De_Regra()
        {
            var item = DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder
                .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoItemBuilder()
                .ComExecucaoFiscalAcompanhamentoTipoID(1)
                .ComData(DateTime.Today)
                .Criar();

            var acompanhamentoTela = DividaAtivaExecucaoFiscalAcompanhamentoBuilder
                .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoBuilder()
                .ComTipoAcompanhamentoValorID(ETipoAcompanhamentoAcaoExecucaoFiscal.Custas)
                .AdicionarItem(item)
                .Criar();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ExecucaoValidaAcompanhamento());

            execucaoFiscalAcompanhamentoTipoRepository.Setup(x => x.ObterAtivosPorTipo(It.IsAny<ETipoAcompanhamentoAcaoExecucaoFiscal>())).Returns(ObterTipos().AsQueryable);

            var execucao = service.NovoAcompanhamento(acompanhamentoTela, usuarioLogado);

            Assert.False(execucao.EhValido, execucao.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Informar_Novo_Acompanhamento_Da_Execucao_Fiscal_Que_Atenda_Toas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var data = DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder
                .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoItemBuilder()
                .ComExecucaoFiscalAcompanhamentoTipoID(1)
                .ComData(DateTime.Today)
                .Criar();

            var texto = DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder
                .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoItemBuilder()
                .ComExecucaoFiscalAcompanhamentoTipoID(3)
                .ComTexto("Texto")
                .Criar();

            var valor = DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder
                .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoItemBuilder()
                .ComExecucaoFiscalAcompanhamentoTipoID(2)
                .ComValor(500)
                .Criar();

            var acompanhamentoTela = DividaAtivaExecucaoFiscalAcompanhamentoBuilder
                .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoBuilder()
                .ComTipoAcompanhamentoValorID(ETipoAcompanhamentoAcaoExecucaoFiscal.Custas)
                .AdicionarItem(data)
                .AdicionarItem(valor)
                .AdicionarItem(texto)
                .Criar();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ExecucaoValidaAcompanhamento());

            execucaoFiscalAcompanhamentoTipoRepository.Setup(x => x.ObterAtivosPorTipo(It.IsAny<ETipoAcompanhamentoAcaoExecucaoFiscal>())).Returns(ObterTipos().AsQueryable);

            var execucao = service.NovoAcompanhamento(acompanhamentoTela, usuarioLogado);

            Assert.True(execucao.EhValido, execucao.ObterMensagensPorExtenso());

        }
        private List<ExecucaoFiscalAcompanhamentoTipo> ObterTipos()
        {
            var lista = new List<ExecucaoFiscalAcompanhamentoTipo>();

            var data = ExecucaoFiscalAcompanhamentoTipoBuilder
                .CriarUmNovoExecucaoFiscalAcompanhamentoTipoBuilder()
                .ComExecucaoFiscalAcompanhamentoTipoID(1)
                .ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento.ATIVO)
                .ComTipoMetadadoValorID(ETipoMetadado.Data)
                .ComTipoAcompanhamentoValorID(ETipoAcompanhamentoAcaoExecucaoFiscal.Custas)
                .Obrigatorio()
                .Criar();

            lista.Add(data);

            var valor = ExecucaoFiscalAcompanhamentoTipoBuilder
                .CriarUmNovoExecucaoFiscalAcompanhamentoTipoBuilder()
                .ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento.ATIVO)
                .ComExecucaoFiscalAcompanhamentoTipoID(2)
                .ComTipoMetadadoValorID(ETipoMetadado.Decimal)
                .ComTipoAcompanhamentoValorID(ETipoAcompanhamentoAcaoExecucaoFiscal.Custas)
                .Obrigatorio()
                .Criar();

            lista.Add(valor);

            var texto = ExecucaoFiscalAcompanhamentoTipoBuilder
                .CriarUmNovoExecucaoFiscalAcompanhamentoTipoBuilder()
                .ComExecucaoFiscalAcompanhamentoTipoID(3)
                .ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento.ATIVO)
                .ComTipoMetadadoValorID(ETipoMetadado.Texto)
                .ComTipoAcompanhamentoValorID(ETipoAcompanhamentoAcaoExecucaoFiscal.Custas)
                .Obrigatorio()
                .Criar();

            lista.Add(texto);

            return lista;
        }
        private DividaAtivaCobrancaExecucaoFiscal ExecucaoValidaAcompanhamento()
        {
            var cda = CertidaoDividaAtivaBuilder.CriarUmaNovaCertidaoDividaAtiva()
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComDataEmissao(DateTime.Today.AddMonths(-20))
                .Criar();

            return DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDividaAtivaCobrancaExecucaoFiscalID(15)
                .ComNumeroProcessoJudicial("123456")
                .ComOrgaoJulgadorID(15)
                .ComDataDistribuicao(DateTime.Now)
                .ComSituacaoValorID(ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL)
                .AdicionarCertidao(cda)
                .Criar();
        }
    }
}
