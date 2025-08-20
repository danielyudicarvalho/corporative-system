namespace Test.Logic.Modules.Service.Processo.Administrativo.InterromperRemoverImpedimento
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Processo;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Infra.Architecture;
    using global::Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;

    [TestFixture]
    public class BaseInterromperRemoverImpedimentoProcessoAdmTest
    {
        protected readonly IImpedimentoProcessoAdministrativoService Service;
        protected readonly Mock<IProcessoAdministrativoRepository> Repository;
        protected readonly Mock<IProcessoMotivoRepository> ProcessoMotivoRepository;
        protected readonly Mock<INotificacaoService> NotificacaoService;
        protected readonly Mock<IMensagemPadraoService> MensagemPadraoService;
        protected readonly Mock<IConfiguracaoSistemaService> configuracaoSistemaService;
        protected readonly UsuarioLogado UsuarioLogado;

        public BaseInterromperRemoverImpedimentoProcessoAdmTest()
        {
            Repository = new Mock<IProcessoAdministrativoRepository>();
            ProcessoMotivoRepository = new Mock<IProcessoMotivoRepository>();
            NotificacaoService = new Mock<INotificacaoService>();
            MensagemPadraoService = new Mock<IMensagemPadraoService>();
            configuracaoSistemaService = new Mock<IConfiguracaoSistemaService>();
            var usuarioRepository = new Mock<IUsuarioRepository>();
            var enviarEmail = new Mock<IEnviarEmail>();
            ConfigurarMock();

            Service = new ImpedimentoProcessoAdministrativoService(Repository.Object, usuarioRepository.Object, enviarEmail.Object, ProcessoMotivoRepository.Object, NotificacaoService.Object, MensagemPadraoService.Object,configuracaoSistemaService.Object);
            UsuarioLogado = new UsuarioLogado
            {
                CPF = "31061756211",
                Email = "teste@teste.com.br",
                GrupoAcessoID = (int)EGrupoAcesso.CREA,
                UsuarioID = 33,
                PessoaID = 36,
                PessoaAreas = new List<PessoaArea>
                {
                    new PessoaArea
                    {
                        AreaID = 10,
                        PessoaID = 1
                    }
                }
            };
        }

        [Test]
        public void Dado_Um_Processo_Que_Não_Esteja_Na_Base_De_Dados_Não_Deve_Permitir_InterromperRemoverImpedimento()
        {
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAdministrativo = Service.InterromperRemoverImpedimento(ObterProcessoTela(), UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Não_Esteja_Ativo_Ou_Interrompido_Não_Deve_Permitir_InterromperRemoverImpedimento()
        {
            var area = AreaBuilder
               .CriarUmaNovaArea()
               .ComAreaID(UsuarioLogado.PessoaAreas.Last().AreaID)
               .ComDescricao("Área")
               .Criar();
            var processoAdministrativoNaoAtivo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ARQUIVADO)
                .ComAreaAtual(area)
                .Criar();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativoNaoAtivo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Interromper, ESituacao.ATIVO);

            var processoAdministrativo = Service.InterromperRemoverImpedimento(ObterProcessoTela(), UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Em_Que_O_Usuário_Não_Tenha_Recebido_O_Processo_Não_Deve_Permitir_InterromperRemoverImpedimento()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            processoAdministrativo.UsuarioRecebimentoAtualID = null;
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Interromper, ESituacao.ATIVO);

            processoAdministrativo = Service.InterromperRemoverImpedimento(ObterProcessoTela(), UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_A_Área_Atual_Não_Esteja_Nas_Áreas_Do_Usuário_Logado_Não_Deve_Permitir_InterromperRemoverImpedimento()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            processoAdministrativo.AreaAtualID = 1;
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Interromper, ESituacao.ATIVO);

            processoAdministrativo = Service.InterromperRemoverImpedimento(ObterProcessoTela(), UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Restrito_Que_O_Usuário_Logado_Não_Esteja_No_Nível_De_Acesso_Não_Deve_Permitir_InterromperRemoverImpedimento()
        {
            var processoAdministrativo = ObterProcessoRestritoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            processoAdministrativo.NivelAcessos = new List<ProcessoAdmNivelAcesso>();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Interromper, ESituacao.ATIVO);

            processoAdministrativo = Service.InterromperRemoverImpedimento(ObterProcessoTela(), UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Restrito_Que_O_Usuário_Logado_Não_Esteja_No_Nível_De_Acesso_Como_Ativo_Não_Deve_Permitir_InterromperRemoverImpedimento()
        {
            var processoAdministrativo = ObterProcessoRestritoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            processoAdministrativo.NivelAcessos.ToList().ForEach(x => { x.SituacaoValorID = ESituacao.CANCELADO; });
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Interromper, ESituacao.ATIVO);

            processoAdministrativo = Service.InterromperRemoverImpedimento(ObterProcessoTela(), UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoTela_Que_Não_Informou_A_Justificativa_Não_Deve_Permitir_InterromperRemoverImpedimento()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Interromper, ESituacao.ATIVO);
            var processoTela = ObterProcessoTela();
            processoTela.Descricao = string.Empty;

            processoAdministrativo = Service.InterromperRemoverImpedimento(processoTela, UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoTela_Que_Não_Informou_O_Motivo_Não_Deve_Permitir_InterromperRemoverImpedimento()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ProcessoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            var processoTela = ObterProcessoTela();
            processoTela.ProcessoMotivoID = null;

            processoAdministrativo = Service.InterromperRemoverImpedimento(processoTela, UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoTela_Que_Informou_Um_Motivo_Que_Não_Esteja_Ativo_Não_Deve_Permitir_InterromperRemoverImpedimento()
        {
            var processoAdministrativo = ObterProcessoValidoPara(ESituacaoProcessoAdministrativo.ATIVO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo.Interromper, ESituacao.CANCELADO);

            processoAdministrativo = Service.InterromperRemoverImpedimento(ObterProcessoTela(), UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        protected ProcessoAdministrativo ObterProcessoValidoPara(ESituacaoProcessoAdministrativo situacaoProcessoAdministrativo)
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome("Usuário")
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(UsuarioLogado.PessoaAreas.Last().AreaID)
                .ComDescricao("Área Atual")
                .Criar();
            return ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtual(areaAtual)
                .ComSituacao(situacaoProcessoAdministrativo)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioRecebimentoAtualID(UsuarioLogado.UsuarioID)
                .ComUsuarioAtualizacao(usuario)
                .Criar();
        }
        protected ProcessoAdministrativo ObterProcessoRestritoValidoPara(ESituacaoProcessoAdministrativo situacaoProcessoAdministrativo)
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome("Usuário")
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(UsuarioLogado.PessoaAreas.Last().AreaID)
                .ComDescricao("Área Atual")
                .Criar();
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComSituacao(ESituacao.ATIVO)
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .Criar();
            return ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarNivelAcesso(nivelAcesso)
                .ComAreaAtual(areaAtual)
                .ComSituacao(situacaoProcessoAdministrativo)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .ComUsuarioRecebimentoAtualID(UsuarioLogado.UsuarioID)
                .ComUsuarioAtualizacao(usuario)
                .Criar();
        }
        protected ProcessoAdministrativo ObterProcessoTela()
        {
            return ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComProcessoMotivoID(1)
                .ComDescricao("Justificativa")
                .Criar();
        }
        private void ConfigurarMock()
        {
            var mensagemPadrao = MensagemPadraoBuilder
                .CriarUmaNovaMensagemPadrao()
                .ComTitulo("Titulo")
                .ComMensagem("Mensagem")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

            MensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(mensagemPadrao);
            Repository.Setup(_ => _.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);
        }
        protected void ConfigurarMockProcessoMotivo(EAcaoProcessoAdministrativo acaoProcessoAdministrativo, ESituacao situacaoValorID)
        {
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComProcessoMotivoID(1)
                .ComSituacao(situacaoValorID)
                .ComDescricao("Motivo")
                .AdicionarAcaoProcessoAdministrativo(acaoProcessoAdministrativo)
                .Criar();

            ProcessoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);
        }
    }
}