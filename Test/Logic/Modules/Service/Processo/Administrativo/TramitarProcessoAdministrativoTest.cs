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
    using global::Domain.Logic.Entities.Poco.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Infra.Architecture;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    [TestFixture]
    public class TramitarProcessoAdministrativoTest
    {
        private readonly ITramitarProcessoAdministrativoService _service;
        private readonly Mock<IProcessoAdministrativoRepository> _processoRepository;
        private readonly Mock<IAreaRepository> _areaRepository;
        private readonly Mock<IEnviarEmail> _email;
        private readonly Mock<IUsuarioRepository> _usuarioRepository;
        private readonly Mock<INotificacaoService> _notificacaoService;
        private readonly Mock<IMensagemPadraoService> _mensagemPadraoService;
        private readonly Mock<IConfiguracaoSistemaService> configuracaoSistemaService;
        private readonly UsuarioLogado _usuarioLogado;

        public TramitarProcessoAdministrativoTest()
        {
            _processoRepository = new Mock<IProcessoAdministrativoRepository>();
            _areaRepository = new Mock<IAreaRepository>();
            _email = new Mock<IEnviarEmail>();
            _usuarioRepository = new Mock<IUsuarioRepository>();
            _notificacaoService = new Mock<INotificacaoService>();
            _mensagemPadraoService = new Mock<IMensagemPadraoService>();
            configuracaoSistemaService = new Mock<IConfiguracaoSistemaService>();
            _usuarioLogado = new UsuarioLogado
            {
                CPF = "74243246599",
                GrupoAcessoID = (int)EGrupoAcesso.CREA,
                UsuarioID = 99,
                Nome = "Teste",
                PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = 1 } }
            };
            ConfigurarMock();

            _service = new TramitarProcessoAdministrativoService(_processoRepository.Object, _areaRepository.Object, _email.Object, _usuarioRepository.Object, _notificacaoService.Object, _mensagemPadraoService.Object,configuracaoSistemaService.Object);
        }

        [Test]
        public void Informado_Um_ProcessoAdministrativoID_Não_Cadastrado_No_Banco_De_Dados_Ao_Tramitar_Retornar_Quebra_De_Regra()
        {
            var processoTramitar = new ProcessoAdmTramitar
            {
                ProcessoAdministrativoID = 0,
                AreaDestinoID = 0,
                DesejaAcompanharOProcesso = false,
                UsuarioID = 0
            };

            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var processo = _service.Tramitar(processoTramitar, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Em_Que_A_Última_Ação_Seja_Tramitado_Não_Deve_Permitir_Tramitar()
        {
            var processoTramitar = new ProcessoAdmTramitar
            {
                ProcessoAdministrativoID = 1,
                AreaDestinoID = 12,
                DesejaAcompanharOProcesso = false,
                UsuarioID = _usuarioLogado.UsuarioID
            };
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(processoTramitar.UsuarioID)
                .ComNome("Usuário Teste")
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .ComAreaOrigemID(65)
                .ComUsuarioAtualizacao(usuario)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(new Area { AreaID = _usuarioLogado.PessoaAreas.First().AreaID, Descricao = "Area teste" })
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Tramitar)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);
            _areaRepository.Setup(x => x.AreaEstaAtiva(It.IsAny<int>())).Returns(true);
            ConfigurarMockUsuarioMonitor(processoTramitar.UsuarioID);

            var processoAdministrativo = _service.Tramitar(processoTramitar, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_O_Usuário_Logado_Não_Pertença_A_Área_Atual_Do_Processo_Não_Deve_Permitir_O_Trâmite()
        {
            var usuarioLogado = new UsuarioLogado { UsuarioID = 1, GrupoAcessoID = (int)EGrupoAcesso.CREA, CPF = "04837694012", Nome = "Usuario Logado", PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = 2 } } };
            var processoTramitar = new ProcessoAdmTramitar
            {
                ProcessoAdministrativoID = 1,
                AreaDestinoID = 12,
                DesejaAcompanharOProcesso = false,
                UsuarioID = _usuarioLogado.UsuarioID
            };
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(processoTramitar.UsuarioID)
                .ComNome("Usuário Teste")
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUsuarioAtualizacao(usuario)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(new Area { AreaID = _usuarioLogado.PessoaAreas.First().AreaID, Descricao = "Area teste" })
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);
            _areaRepository.Setup(x => x.AreaEstaAtiva(It.IsAny<int>())).Returns(true);
            ConfigurarMockUsuarioMonitor(processoTramitar.UsuarioID);

            var processoAdministrativo = _service.Tramitar(processoTramitar, usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Válido_Para_Trâmite_Com_Usuário_Logado_Pertencendo_A_Área_Atual_Do_Processo_Deve_Permitir_O_Trâmite()
        {
            var processoTramitar = new ProcessoAdmTramitar
            {
                ProcessoAdministrativoID = 1,
                AreaDestinoID = 12,
                DesejaAcompanharOProcesso = false,
                UsuarioID = _usuarioLogado.UsuarioID
            };
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(processoTramitar.UsuarioID)
                .ComNome("Usuário Teste")
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .ComAreaOrigemID(65)
                .ComUsuarioAtualizacao(usuario)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(new Area { AreaID = _usuarioLogado.PessoaAreas.First().AreaID, Descricao = "Area teste" })
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);
            _areaRepository.Setup(x => x.AreaEstaAtiva(It.IsAny<int>())).Returns(true);
            ConfigurarMockUsuarioMonitor(processoTramitar.UsuarioID);

            var processoAdministrativo = _service.Tramitar(processoTramitar, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Informado_Um_AreID_Que_Não_Esta_Ativa_Ou_Cadastrada_No_Banco_De_Dados_Ao_Tramitar_Retornar_Quebra_De_Regra()
        {
            var processoTramitar = new ProcessoAdmTramitar
            {
                ProcessoAdministrativoID = 1,
                AreaDestinoID = 0,
                DesejaAcompanharOProcesso = false,
                UsuarioID = _usuarioLogado.UsuarioID
            };
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _areaRepository.Setup(x => x.AreaEstaAtiva(It.IsAny<int>())).Returns(false);
            ConfigurarMockUsuarioMonitor(processoTramitar.UsuarioID);

            var processo = _service.Tramitar(processoTramitar, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Informado_Um_AreID_Que_E_A_Mesma_Area_Atual_Ao_Tramitar_Retornar_Quebra_De_Regra()
        {
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var processoTramitar = new ProcessoAdmTramitar
            {
                ProcessoAdministrativoID = 1,
                AreaDestinoID = _usuarioLogado.PessoaAreas.First().AreaID,
                DesejaAcompanharOProcesso = false,
                UsuarioID = _usuarioLogado.UsuarioID
            };
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _areaRepository.Setup(x => x.AreaEstaAtiva(It.IsAny<int>())).Returns(true);
            ConfigurarMockUsuarioMonitor(processoTramitar.UsuarioID);

            var processo = _service.Tramitar(processoTramitar, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Tramitar_Um_Processo_E_O_Mesmo_Nao_Esiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var processoTramitar = new ProcessoAdmTramitar
            {
                ProcessoAdministrativoID = 1,
                AreaDestinoID = 12,
                DesejaAcompanharOProcesso = false,
                UsuarioID = _usuarioLogado.UsuarioID
            };
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(processoTramitar.UsuarioID)
                .ComNome("Usuário Teste")
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ARQUIVADO)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .ComAreaOrigemID(65)
                .ComUsuarioAtualizacao(usuario)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(new Area { AreaID = _usuarioLogado.PessoaAreas.First().AreaID, Descricao = "Area teste" })
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);
            _areaRepository.Setup(x => x.AreaEstaAtiva(It.IsAny<int>())).Returns(true);
            ConfigurarMockUsuarioMonitor(processoTramitar.UsuarioID);

            var processo = _service.Tramitar(processoTramitar, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Informado_Uma_AreID_Que_Não_E_A_Mesma_Area_Atual_Com_Area_De_Origem_Ao_Tramitar_Retornar_Sucesso()
        {
            var processoTramitar = new ProcessoAdmTramitar
            {
                ProcessoAdministrativoID = 1,
                AreaDestinoID = 12,
                DesejaAcompanharOProcesso = false,
                UsuarioID = _usuarioLogado.UsuarioID
            };
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(processoTramitar.UsuarioID)
                .ComNome("Usuário Teste")
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .ComAreaOrigemID(65)
                .ComUsuarioAtualizacao(usuario)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(new Area { AreaID = _usuarioLogado.PessoaAreas.First().AreaID, Descricao = "Area teste" })
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);
            _areaRepository.Setup(x => x.AreaEstaAtiva(It.IsAny<int>())).Returns(true);
            ConfigurarMockUsuarioMonitor(processoTramitar.UsuarioID);

            var processo = _service.Tramitar(processoTramitar, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Um_Usuario_ParaAconpanhamento_Que_Ja_Faz_Parte_Dos_Acompanhantes_Ao_Tramitar_Retornar_Quebra_De_Regra()
        {
            int usuarioID = _usuarioLogado.UsuarioID;
            int processoID = 1;
            var processoTramitar = new ProcessoAdmTramitar
            {
                ProcessoAdministrativoID = processoID,
                AreaDestinoID = 5,
                DesejaAcompanharOProcesso = true,
                UsuarioID = usuarioID
            };
            var monitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComUsuarioID(usuarioID)
                .ComProcessoAdmMonitorID(1)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataCadastro(DateTime.Today)
                .ComProcessoAdministrativoID(processoID)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .AdicionarMonitor(monitor)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaOrigemID(65)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);
            _areaRepository.Setup(x => x.AreaEstaAtiva(It.IsAny<int>())).Returns(true);
            ConfigurarMockUsuarioMonitor(usuarioID);

            var processo = _service.Tramitar(processoTramitar, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Um_Usuario_ParaAconpanhamento_Que_Não_Faz_Parte_Dos_Acompanhantes_Ao_Tramitar_Retornar_Sucesso()
        {
            int usuarioID = _usuarioLogado.UsuarioID;
            int usuarioAcompanhamentoID = 6;
            int processoID = 1;
            int areaAtualID = _usuarioLogado.PessoaAreas.First().AreaID;
            var processoTramitar = new ProcessoAdmTramitar
            {
                ProcessoAdministrativoID = processoID,
                AreaDestinoID = 5,
                DesejaAcompanharOProcesso = true,
                UsuarioID = usuarioID
            };
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .ComNome("Usuário Teste")
                .Criar();
            var monitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComUsuarioID(usuarioAcompanhamentoID)
                .ComProcessoAdmMonitorID(1)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataCadastro(DateTime.Today)
                .ComProcessoAdministrativoID(processoID)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaAtualID(areaAtualID)
                .AdicionarMonitor(monitor)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUsuarioAtualizacao(usuario)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(new Area { AreaID = areaAtualID, Descricao = "Area teste" })
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);
            _areaRepository.Setup(x => x.AreaEstaAtiva(It.IsAny<int>())).Returns(true);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            ConfigurarMockUsuarioMonitor(usuarioID);

            var processo = _service.Tramitar(processoTramitar, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Para_Enviar_Email_E_Não_Informar_Email_Ao_Tramitar_Retornar_Quebra_De_Regra()
        {
            int usuarioID = _usuarioLogado.UsuarioID;
            int usuarioAcompanhamentoID = 6;
            int processoID = 1;
            int areaAtualID = _usuarioLogado.PessoaAreas.First().AreaID;
            var processoTramitar = new ProcessoAdmTramitar
            {
                ProcessoAdministrativoID = processoID,
                AreaDestinoID = 5,
                DesejaAcompanharOProcesso = true,
                UsuarioID = usuarioID,
                EnviarEmail = true
            };
            var monitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComUsuarioID(usuarioAcompanhamentoID)
                .ComProcessoAdmMonitorID(1)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataCadastro(DateTime.Today)
                .ComProcessoAdministrativoID(processoID)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaAtualID(areaAtualID)
                .AdicionarMonitor(monitor)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaOrigemID(65)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);
            _areaRepository.Setup(x => x.AreaEstaAtiva(It.IsAny<int>())).Returns(true);
            ConfigurarMockUsuarioMonitor(usuarioID);

            var processo = _service.Tramitar(processoTramitar, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Para_Enviar_Email_E_Informar_Email_Ao_Tramitar_Retornar_Sucesso()
        {
            int usuarioID = _usuarioLogado.UsuarioID;
            int usuarioAcompanhamentoID = 6;
            int processoID = 1;
            int areaAtualID = _usuarioLogado.PessoaAreas.First().AreaID;
            var processoTramitar = new ProcessoAdmTramitar
            {
                ProcessoAdministrativoID = processoID,
                AreaDestinoID = 5,
                DesejaAcompanharOProcesso = true,
                UsuarioID = usuarioID,
                EnviarEmail = true,
                Emails = new List<ProcessoAdmEmail> { new ProcessoAdmEmail { Email = "teste@teste.com", Nome = "Teste" } }
            };
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .ComNome("Usuário Teste")
                .Criar();
            var monitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComUsuarioID(usuarioAcompanhamentoID)
                .ComProcessoAdmMonitorID(1)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataCadastro(DateTime.Today)
                .ComProcessoAdministrativoID(processoID)
                .ComUsuario(usuario)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaAtualID(areaAtualID)
                .ComAreaAtual(new Area { AreaID = areaAtualID, Descricao = "Area teste" })
                .AdicionarMonitor(monitor)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201826656565")
                .ComUsuarioAtualizacao(usuario)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            _areaRepository.Setup(x => x.AreaEstaAtiva(It.IsAny<int>())).Returns(true);
            ConfigurarMockUsuarioMonitor(usuarioID);

            var processo = _service.Tramitar(processoTramitar, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Tramitar_Um_Processo_Validar_Os_Campos_Do_Do_Processo_Foram_Preenchidos_Corretamente()
        {
            int usuarioID = _usuarioLogado.UsuarioID;
            int usuarioAcompanhamentoID = 6;
            int processoID = 1;
            int areaAtualID = _usuarioLogado.PessoaAreas.First().AreaID;
            int areaDestinoID = 5;
            var processoTramitar = new ProcessoAdmTramitar
            {
                ProcessoAdministrativoID = processoID,
                AreaDestinoID = areaDestinoID,
                DesejaAcompanharOProcesso = true,
                UsuarioID = usuarioID,
                EnviarEmail = true,
                Emails = new List<ProcessoAdmEmail> { new ProcessoAdmEmail { Email = "teste@teste.com", Nome = "Teste" } }
            };
            var usuario = UsuarioBuilder.CriarUmNovoUsuario().ComUsuarioID(1).ComNome("Usuário Teste").Criar();
            var monitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComUsuarioID(usuarioAcompanhamentoID)
                .ComProcessoAdmMonitorID(1)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataCadastro(DateTime.Today)
                .ComProcessoAdministrativoID(processoID)
                .ComUsuario(usuario)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaAtualID(areaAtualID)
                .ComAreaAtual(new Area { AreaID = areaAtualID, Descricao = "Area teste" })
                .AdicionarMonitor(monitor)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201826656565")
                .ComUsuarioAtualizacao(usuario)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            _areaRepository.Setup(x => x.AreaEstaAtiva(It.IsAny<int>())).Returns(true);
            ConfigurarMockUsuarioMonitor(usuarioID);

            var processo = _service.Tramitar(processoTramitar, _usuarioLogado);

            Assert.AreEqual(areaDestinoID, processo.AreaAtualID);
            Assert.AreEqual(null, processo.UsuarioRecebimentoAtualID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, processo.UsuarioAtualizacaoID);
            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Tramite_Realizado_A_Última_Ação_Do_Processo_Deve_Ser_Tramitar()
        {
            int usuarioID = _usuarioLogado.UsuarioID;
            int usuarioAcompanhamentoID = 6;
            int processoID = 1;
            int areaAtualID = _usuarioLogado.PessoaAreas.First().AreaID;
            int areaDestinoID = 5;
            var processoTramitar = new ProcessoAdmTramitar
            {
                ProcessoAdministrativoID = processoID,
                AreaDestinoID = areaDestinoID,
                DesejaAcompanharOProcesso = true,
                UsuarioID = usuarioID,
                EnviarEmail = true,
                Emails = new List<ProcessoAdmEmail> { new ProcessoAdmEmail { Email = "teste@teste.com", Nome = "Teste" } }
            };
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .ComNome("Usuário Teste")
                .Criar();
            var monitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComUsuarioID(usuarioAcompanhamentoID)
                .ComProcessoAdmMonitorID(1)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataCadastro(DateTime.Today)
                .ComProcessoAdministrativoID(processoID)
                .ComUsuario(usuario)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaAtualID(areaAtualID)
                .ComAreaAtual(new Area { AreaID = areaAtualID, Descricao = "Area teste" })
                .AdicionarMonitor(monitor)
                .ComAreaOrigemID(65)
                .ComNumeroProtocolo("201826656565")
                .ComUsuarioAtualizacao(usuario)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            _areaRepository.Setup(x => x.AreaEstaAtiva(It.IsAny<int>())).Returns(true);
            ConfigurarMockUsuarioMonitor(usuarioID);

            var processo = _service.Tramitar(processoTramitar, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(processo.UltimaAcaoValorID, EAcaoProcessoAdministrativo.Tramitar);
        }

        [Test]
        public void Dado_Um_Tramite_Realizado_O_Usuário_De_Atribuição_Deve_Estar_Vazio()
        {
            int usuarioID = _usuarioLogado.UsuarioID;
            int usuarioAcompanhamentoID = 6;
            int processoID = 1;
            int areaAtualID = _usuarioLogado.PessoaAreas.First().AreaID;
            int areaDestinoID = 5;
            var processoTramitar = new ProcessoAdmTramitar
            {
                ProcessoAdministrativoID = processoID,
                AreaDestinoID = areaDestinoID,
                DesejaAcompanharOProcesso = true,
                UsuarioID = usuarioID,
                EnviarEmail = true,
                Emails = new List<ProcessoAdmEmail> { new ProcessoAdmEmail { Email = "teste@teste.com", Nome = "Teste" } }
            };
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .ComNome("Usuário Teste")
                .Criar();
            var monitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComUsuarioID(usuarioAcompanhamentoID)
                .ComProcessoAdmMonitorID(1)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataCadastro(DateTime.Today)
                .ComProcessoAdministrativoID(processoID)
                .ComUsuario(usuario)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaAtualID(areaAtualID)
                .ComAreaAtual(new Area { AreaID = areaAtualID, Descricao = "Area teste" })
                .AdicionarMonitor(monitor)
                .ComAreaOrigemID(65)
                .ComNumeroProtocolo("201826656565")
                .ComUsuarioAtualizacao(usuario)
                .ComAtribuidoAoUsuario(usuario)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            _areaRepository.Setup(x => x.AreaEstaAtiva(It.IsAny<int>())).Returns(true);
            ConfigurarMockUsuarioMonitor(usuarioID);

            var processo = _service.Tramitar(processoTramitar, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.True(!processo.UsuarioAtribuicaoID.HasValue);
        }

        [Test]
        public void Ao_Tramitar_Um_Processo_Validar_Os_Campos_Do_Histórico_Foram_Preenchidos_Corretamente()
        {
            int usuarioID = _usuarioLogado.UsuarioID;
            int usuarioAcompanhamentoID = 6;
            int processoID = 1;
            int areaAtualID = _usuarioLogado.PessoaAreas.First().AreaID;
            int areaDestinoID = 5;
            var processoTramitar = new ProcessoAdmTramitar
            {
                ProcessoAdministrativoID = processoID,
                AreaDestinoID = areaDestinoID,
                DesejaAcompanharOProcesso = true,
                UsuarioID = usuarioID,
                EnviarEmail = true,
                Emails = new List<ProcessoAdmEmail> { new ProcessoAdmEmail { Email = "teste@teste.com", Nome = "Teste" } }
            };
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .ComNome("Usuário Teste")
                .Criar();
            var monitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComUsuarioID(usuarioAcompanhamentoID)
                .ComProcessoAdmMonitorID(1)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataCadastro(DateTime.Today)
                .ComProcessoAdministrativoID(processoID)
                .ComUsuario(usuario)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaAtualID(areaAtualID)
                .ComAreaAtual(new Area { AreaID = areaAtualID, Descricao = "Area teste" })
                .AdicionarMonitor(monitor)
                .ComAreaOrigemID(65)
                .ComNumeroProtocolo("201826656565")
                .ComUsuarioAtualizacao(usuario)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            _areaRepository.Setup(x => x.AreaEstaAtiva(It.IsAny<int>())).Returns(true);
            ConfigurarMockUsuarioMonitor(usuarioID);

            var processo = _service.Tramitar(processoTramitar, _usuarioLogado);
            var historico = processo.Historicos.First();

            Assert.AreEqual(areaDestinoID, historico.AreaAtualID);
            Assert.AreEqual(EAcaoProcessoAdministrativo.Tramitar, historico.AcaoValorID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, historico.UsuarioAcaoID);
            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        private void ConfigurarMockUsuarioMonitor(int usuarioID)
        {
            var usuarioMonitor = UsuarioBuilder
            .CriarUmNovoUsuario()
            .ComUsuarioID(usuarioID)
            .SendoFuncionarioDoCrea()
            .Criar();

            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuarioMonitor);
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
        }
    }
}