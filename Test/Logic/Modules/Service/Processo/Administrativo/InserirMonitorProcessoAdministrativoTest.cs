namespace Test.Logic.Modules.Service.Processo.Administrativo
{
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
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
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class MonitorarProcessoAdministrativoTest
    {
        private readonly IMonitorarProcessoAdministrativoService _service;
        private readonly UsuarioLogado _usuarioLogado;
        private readonly Mock<IProcessoAdministrativoRepository> _repositorioProcessoAdministrativo;
        private readonly Mock<IUsuarioRepository> _repositorioUsuario;
        private readonly Mock<INotificacaoService> _notificacaoService;
        private readonly Mock<IMensagemPadraoService> _mensagemPadraoService;
        private readonly Mock<IConfiguracaoSistemaService> configuracaoSistemaService;

        public MonitorarProcessoAdministrativoTest()
        {
            _repositorioProcessoAdministrativo = new Mock<IProcessoAdministrativoRepository>();
            _repositorioUsuario = new Mock<IUsuarioRepository>();
            _notificacaoService = new Mock<INotificacaoService>();
            _mensagemPadraoService = new Mock<IMensagemPadraoService>();
            configuracaoSistemaService = new Mock<IConfiguracaoSistemaService>();
            var email = new Mock<IEnviarEmail>();

            _usuarioLogado = new UsuarioLogado { UsuarioID = 1, GrupoAcessoID = (int)EGrupoAcesso.CREA, CPF = "04837694012", Nome = "Usuario Logado", PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = 1 } } };
            ConfigurarMock();

            _service = new MonitorarProcessoAdministrativoService(_repositorioProcessoAdministrativo.Object, _repositorioUsuario.Object, email.Object, _notificacaoService.Object, _mensagemPadraoService.Object,configuracaoSistemaService.Object);
        }

        [Test]
        public void Dada_Uma_Inclusão_De_Monitor_Que_Não_Informou_O_ProcessoAdministrativoID_Ao_Tentar_Inserir_Não_Deve_Permitir_A_Inserção()
        {
            var usuarioMonitor = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .SendoFuncionarioDoCrea()
                .Criar();
            var monitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _repositorioUsuario.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuarioMonitor);

            var processoAdministrativo = _service.InserirMonitor(monitor, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Inclusão_De_Monitor_Que_Não_Informou_O_UsuarioID_Ao_Tentar_Inserir_Não_Deve_Permitir_A_Inserção()
        {
            var usuarioMonitor = UsuarioBuilder
                .CriarUmNovoUsuario()
                .SendoFuncionarioDoCrea()
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var monitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .Criar();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            _repositorioUsuario.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuarioMonitor);

            processoAdministrativo = _service.InserirMonitor(monitor, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Inclusão_De_Monitor_Que_Informou_Um_Monitor_Que_Já_Esteja_Na_Lista_De_Monitores_Com_A_Situação_Ativo_Ao_Tentar_Inserir_Não_Deve_Permitir_A_Inserção()
        {
            var usuarioMonitor = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .SendoFuncionarioDoCrea()
                .Criar();
            var monitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarMonitor(monitor)
               .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            _repositorioUsuario.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuarioMonitor);

            processoAdministrativo = _service.InserirMonitor(monitor, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Inclusão_De_Monitor_Que_Informou_Um_Monitor_Que_Já_Esteja_Na_Lista_De_Monitores_Com_A_Situação_Excluído_Ao_Tentar_Inserir_Deve_Permitir_A_Inserção()
        {
            var usuarioMonitor = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .SendoFuncionarioDoCrea()
                .Criar();
            var monitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComSituacaoValorID(ESituacao.EXCLUÍDO)
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarMonitor(monitor)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var novoMonitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            _repositorioUsuario.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuarioMonitor);

            processoAdministrativo = _service.InserirMonitor(novoMonitor, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Inclusão_De_Monitor_Válida_Para_Inserção_Ao_Final_Da_Operação_O_Monitor_Deve_Estar_Ativo_Na_Lista_De_Monitores()
        {
            var usuarioMonitor = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .SendoFuncionarioDoCrea()
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var novoMonitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            _repositorioUsuario.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuarioMonitor);

            processoAdministrativo = _service.InserirMonitor(novoMonitor, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.Monitores.Any(a => a.SituacaoValorID == ESituacao.ATIVO && a.UsuarioID == novoMonitor.UsuarioID));
        }

        [Test]
        public void Dado_Uma_Inclusão_De_Monitor_Válida_Para_Inserção_Que_O_Processo_Seja_Restrito_E_O_Usuário_Logado_Não_Pertença_Ao_Nível_De_Acesso_Não_Deve_Permitir_A_Inserção()
        {
            var usuarioMonitor = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .SendoFuncionarioDoCrea()
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .Criar();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var novoMonitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            _repositorioUsuario.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuarioMonitor);

            processoAdministrativo = _service.InserirMonitor(novoMonitor, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Inclusão_De_Monitor_Válida_Para_Inserção_Que_O_Processo_Seja_Restrito_E_O_Usuário_Logado_Pertença_Ao_Nível_De_Acesso_Como_Excluído_Não_Deve_Permitir_A_Inserção()
        {
            var usuarioMonitor = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .SendoFuncionarioDoCrea()
                .Criar();
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComSituacao(ESituacao.EXCLUÍDO)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .AdicionarNivelAcesso(nivelAcesso)
                .Criar();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var novoMonitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            _repositorioUsuario.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuarioMonitor);

            processoAdministrativo = _service.InserirMonitor(novoMonitor, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Inclusão_De_Monitor_Válida_Para_Inserção_Que_O_Processo_Seja_Restrito_E_O_Usuário_Logado_Pertença_Ao_Nível_De_Acesso_Como_Ativo_Deve_Permitir_A_Inserção()
        {
            var usuarioMonitor = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .SendoFuncionarioDoCrea()
                .Criar();
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComSituacao(ESituacao.ATIVO)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .AdicionarNivelAcesso(nivelAcesso)
                .Criar();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var novoMonitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            _repositorioUsuario.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuarioMonitor);

            processoAdministrativo = _service.InserirMonitor(novoMonitor, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Inclusão_De_Monitor_Válida_Para_Inserção_Que_O_Processo_Seja_Interno_E_O_Usuário_Logado_Não_Seja_Funcionário_Do_Crea_Não_Deve_Permitir_A_Inserção()
        {
            var usuarioMonitor = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .SendoFuncionarioDoCrea()
                .Criar();
            var usuarioLogadoExterno = new UsuarioLogado { UsuarioID = 1, GrupoAcessoID = (int)EGrupoAcesso.EXTERNO, CPF = "04837694012", Nome = "Usuario Logado" };
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .Criar();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var novoMonitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioID(usuarioLogadoExterno.UsuarioID)
                .Criar();
            _repositorioUsuario.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuarioMonitor);

            processoAdministrativo = _service.InserirMonitor(novoMonitor, usuarioLogadoExterno);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Inclusão_De_Monitor_Válida_Para_Inserção_Que_O_Processo_Seja_Interno_E_O_Usuário_Logado_Seja_Funcionário_Do_Crea_E_O_Monitor_Não_Seja_Funcionário_Do_Crea_Não_Deve_Permitir_A_Inserção()
        {
            var usuarioMonitor = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .Criar();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var novoMonitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            _repositorioUsuario.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuarioMonitor);

            processoAdministrativo = _service.InserirMonitor(novoMonitor, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Inclusão_De_Monitor_Válida_Para_Inserção_Que_O_Processo_Seja_Interno_E_O_Usuário_Logado_Seja_Funcionário_Do_Crea_E_O_Monitor_Seja_Funcionário_Do_Crea_Deve_Permitir_A_Inserção()
        {
            var usuarioMonitor = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .SendoFuncionarioDoCrea()
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .Criar();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var novoMonitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            _repositorioUsuario.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuarioMonitor);

            processoAdministrativo = _service.InserirMonitor(novoMonitor, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Inclusão_De_Monitor_Válida_Para_Inserção_Ao_Final_Da_Operação_O_Usuário_Deve_Estar_Preenchido()
        {
            var usuarioMonitor = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .SendoFuncionarioDoCrea()
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var novoMonitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            _repositorioUsuario.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuarioMonitor);

            processoAdministrativo = _service.InserirMonitor(novoMonitor, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.MonitoresAtivos.Last(a => a.UsuarioID == novoMonitor.UsuarioID)?.Usuario != null);
        }

        private void ConfigurarMock()
        {
            var mensagemPadrao = MensagemPadraoBuilder
                .CriarUmaNovaMensagemPadrao()
                .ComTitulo("Titulo")
                .ComMensagem("Mensagem")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(mensagemPadrao);
            _repositorioProcessoAdministrativo.Setup(_ => _.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);
        }
    }
}