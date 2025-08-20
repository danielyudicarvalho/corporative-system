namespace Test.Logic.Modules.Service.Processo.Administrativo
{
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Processo.Administrativo;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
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
    using Test.Logic.Builders.Administracao;
    using System;

    [TestFixture]
    public class CredencialAcessoProcessoAdministrativoTest
    {
        private readonly ICredencialAcessoProcessoAdministrativoService _service;
        private readonly Mock<IProcessoAdministrativoRepository> _processoRepository;
        private readonly Mock<IEnviarEmail> _email;
        private readonly Mock<IUsuarioRepository> _usuarioRepository;
        private readonly Mock<INotificacaoService> _notificacaoService;
        private readonly Mock<IMensagemPadraoService> _mensagemPadraoService;
        private readonly Mock<IConfiguracaoSistemaService> configuracaoSistemaService;
        private readonly UsuarioLogado _usuarioLogado;

        public CredencialAcessoProcessoAdministrativoTest()
        {
            _notificacaoService = new Mock<INotificacaoService>();
            _mensagemPadraoService = new Mock<IMensagemPadraoService>();
            _processoRepository = new Mock<IProcessoAdministrativoRepository>();
            _email = new Mock<IEnviarEmail>();
            configuracaoSistemaService = new Mock<IConfiguracaoSistemaService>();
            _usuarioRepository = new Mock<IUsuarioRepository>();
            _usuarioLogado = new UsuarioLogado { CPF = "74243246599", UsuarioID = 99, Nome = "Teste" };
            _usuarioLogado.PessoaAreas.Add(PessoaAreaBuilder.CriarUmaNovaPessoaArea()
                .ComPessoaID(99)
                .ComArea(AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(EArea.DEPARTAMENTO_DE_FISCALIZAÇÃO.ToInt32())
                .ComDescricao(EArea.DEPARTAMENTO_DE_FISCALIZAÇÃO.Descricao())
                .Criar())
                .ComDataInicio(System.DateTime.Today.AddYears(-5))
                .Criar());
            ConfigurarMock();

            _service = new CredencialAcessoProcessoAdministrativoService(_processoRepository.Object, _email.Object, _usuarioRepository.Object, _notificacaoService.Object, _mensagemPadraoService.Object, configuracaoSistemaService.Object);
        }

        [Test]
        public void Informado_Um_ProcessoAdministrativoID_Não_Cadastrado_No_Banco_De_Dados_Ao_AdicionarUsuarios_Retornar_Quebra_De_Regra()
        {
            var processoID = 0;
            var lista = new List<int>();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var processo = _service.AdicionarUsuario(processoID, lista, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Usuarios_Sem_Informar_Os_IDs_Retornar_Quebra_De_Regra()
        {
            var processoID = 1;
            var lista = new List<int>();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(5)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = _service.AdicionarUsuario(processoID, lista, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Usuarios_Não_Cadastrados_Retornar_Quebra_De_Regra()
        {
            var processoID = 1;
            var lista = new List<int> { 1 };
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(5)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = _service.AdicionarUsuario(processoID, lista, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Usuarios_E_O_Usuario_Não_Esta_Ativo_Retornar_Quebra_De_Regra()
        {
            var processoID = 1;
            var lista = new List<int> { 1 };
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.CANCELADO)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(5)
                .Criar();
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = _service.AdicionarUsuario(processoID, lista, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Usuarios_E_O_Processo_Não_Esta_Ativo_Retornar_Quebra_De_Regra()
        {
            var processoID = 1;
            var lista = new List<int> { 1 };
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComSituacao(ESituacaoProcessoAdministrativo.ARQUIVADO)
                .ComAreaAtualID(5)
                .Criar();
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = _service.AdicionarUsuario(processoID, lista, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Usuarios_E_O_Processo_Não_Esta_Com_O_Nivel_De_Acesso_Restrito_Retornar_Quebra_De_Regra()
        {
            var processoID = 1;
            var lista = new List<int> { 1 };
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .Criar();
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = _service.AdicionarUsuario(processoID, lista, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Usuarios_E_O_Usuario_De_Cadastro_Não_Esta_No_Nivel_De_Acesso_Retornar_Quebra_De_Regra()
        {
            var processoID = 1;
            var lista = new List<int> { 1 };
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(60)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .AdicionarNivelAcesso(nivelAcesso)
                .Criar();
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = _service.AdicionarUsuario(processoID, lista, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Usuarios_E_O_Usuario_Ja_Esta_No_Nivel_De_Acesso_Retornar_Quebra_De_Regra()
        {
            var processoID = 1;
            var lista = new List<int> { 1 };
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var nivelAcessoJaCadstrado = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(1)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .AdicionarNivelAcesso(nivelAcesso)
                .AdicionarNivelAcesso(nivelAcessoJaCadstrado)
                .Criar();
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = _service.AdicionarUsuario(processoID, lista, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Usuarios_Que_Atendam_Todas_As_Regras_De_Negócio_Retornar_Sucesso()
        {
            var processoID = 1;
            var lista = new List<int> { 1 };
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .AdicionarNivelAcesso(nivelAcesso)
                .Criar();
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            var processo = _service.AdicionarUsuario(processoID, lista, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Excluir_Usuario_E_O_Processo_Não_Esta_Ativo_Retornar_Quebra_De_Regra()
        {
            var processoID = 1;
            var usuarioExclusaoID = 1;
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComSituacao(ESituacaoProcessoAdministrativo.ARQUIVADO)
                .ComAreaAtualID(5)
                .Criar();
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = _service.ExcluirUsuario(processoID, usuarioExclusaoID, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Excluir_Usuario_E_O_Processo_Não_Esta_Com_O_Nivel_De_Acesso_Restrito_Retornar_Quebra_De_Regra()
        {
            var processoID = 1;
            var usuarioExclusaoID = 1;
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Externo)
                .Criar();
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = _service.ExcluirUsuario(processoID, usuarioExclusaoID, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Excluir_Usuario_E_O_Usuario_De_Cadastro_Não_Esta_No_Nivel_De_Acesso_Retornar_Quebra_De_Regra()
        {
            var processoID = 1;
            var usuarioExclusaoID = 1;
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(60)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .AdicionarNivelAcesso(nivelAcesso)
                .Criar();
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = _service.ExcluirUsuario(processoID, usuarioExclusaoID, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Excluir_Usuario_Que_Não_Esta_No_Nivel_De_Acesso_Retornar_Quebra_De_Regra()
        {
            var processoID = 1;
            var usuarioExclusaoID = 1;
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .AdicionarNivelAcesso(nivelAcesso)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = _service.ExcluirUsuario(processoID, usuarioExclusaoID, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Excluir_Usuario_Que_Ja_Foi_Excluido_Do_Nivel_De_Acesso_Retornar_Quebra_De_Regra()
        {
            var processoID = 1;
            var usuarioExclusaoID = 1;
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();
            var nivelAcessoExclusao = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacao.EXCLUÍDO)
                .ComUsuario(usuario)
                .Criar();
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .AdicionarNivelAcesso(nivelAcesso)
                .AdicionarNivelAcesso(nivelAcessoExclusao)
                .Criar();
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = _service.ExcluirUsuario(processoID, usuarioExclusaoID, _usuarioLogado);
            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Excluir_O_Unico_Usuario_Retornar_Quebra_Regra()
        {
            var processoID = 1;
            var usuarioExclusaoID = _usuarioLogado.UsuarioID;
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .AdicionarNivelAcesso(nivelAcesso)
                .Criar();
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = _service.ExcluirUsuario(processoID, usuarioExclusaoID, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Usuário_Que_Esteja_Ativo_E_Que_Seja_Monitor_Ao_Excluir_O_Nível_De_Acesso_O_Monitor_Deve_Ser_Excluído()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();
            var nivelAcessoExclusao = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacao.ATIVO)
                .ComUsuario(usuario)
                .Criar();
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var monitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .AdicionarNivelAcesso(nivelAcesso)
                .AdicionarNivelAcesso(nivelAcessoExclusao)
                .AdicionarMonitor(monitor)
                .Criar();
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            var processo = _service.ExcluirUsuario(retornoProcesso.ProcessoAdministrativoID, usuario.UsuarioID, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.True(processo.MonitoresAtivos.All(m => m.UsuarioID != nivelAcesso.UsuarioID));
        }

        [Test]
        public void Ao_Excluir_Usuario_Que_Atenda_As_Regras_De_Negócio_Retornar_Sucesso()
        {
            var processoID = 1;
            var usuarioExclusaoID = 1;
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();
            var nivelAcessoExclusao = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacao.ATIVO)
                .ComUsuario(usuario)
                .Criar();
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .AdicionarNivelAcesso(nivelAcesso)
                .AdicionarNivelAcesso(nivelAcessoExclusao)
                .Criar();
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            var processo = _service.ExcluirUsuario(processoID, usuarioExclusaoID, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Excluir_Usuario_Que_Possua_Solicitacao_De_Assinatura_Pendente_A_Solicitacao_De_Assinatura_Deve_Ser_Cancelada()
        {
            var processoID = 1;
            var usuarioExclusaoID = 1;
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();
            var nivelAcessoExclusao = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacao.ATIVO)
                .ComUsuario(usuario)
                .Criar();
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(EArea.DEPARTAMENTO_DE_FISCALIZAÇÃO.ToInt32())
                .ComDescricao(EArea.DEPARTAMENTO_DE_FISCALIZAÇÃO.Descricao())
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(areaAtual)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .AdicionarNivelAcesso(nivelAcesso)
                .AdicionarNivelAcesso(nivelAcessoExclusao)
                .AdicionarDocumento(ProcessoAdmDocumentoBuilder
                                    .CriarUmNovoProcessoAdmDocumento()
                                    .ComProcessoAdmDocumentoID(1)
                                    .ComTexto("Teste")
                                    .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                                    .ComTitulo("teste")                                    
                                    .AdicionarControleAssinatura(ProcessoAdmControleAssinaturaBuilder
                                            .CriarUmNovoProcessoAdmControleAssinatura()
                                            .ComProcessoAdmControleAssinaturaID(9)
                                            .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                                            .ComSituacaoValorID(ESituacao.ATIVO)
                                            .ComUsuarioDeveAssinarID(usuarioExclusaoID)                                            
                                            .ComAreaCadastro(areaAtual)
                                            .Criar())
                                    .Criar())
                .Criar();

            retornoProcesso.Documentos.First().Processo = retornoProcesso;

            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            var processo = _service.ExcluirUsuario(processoID, usuarioExclusaoID, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.True(processo.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Any(x => x.Assinaturas.Any(t => t.UsuarioDeveAssinarID == usuarioExclusaoID && t.SituacaoValorID == ESituacao.CANCELADO)));
        }

        [Test]
        public void Ao_Excluir_Usuario_Que_Possua_Solicitacao_De_Assinatura_Assinada_A_Assinatura_Deve_Ser_Mantida()
        {
            var processoID = 1;
            var usuarioExclusaoID = 1;
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();
            var nivelAcessoExclusao = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacao.ATIVO)
                .ComUsuario(usuario)
                .Criar();
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(EArea.DEPARTAMENTO_DE_FISCALIZAÇÃO.ToInt32())
                .ComDescricao(EArea.DEPARTAMENTO_DE_FISCALIZAÇÃO.Descricao())
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(areaAtual)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .AdicionarNivelAcesso(nivelAcesso)
                .AdicionarNivelAcesso(nivelAcessoExclusao)
                .AdicionarDocumento(ProcessoAdmDocumentoBuilder
                                    .CriarUmNovoProcessoAdmDocumento()
                                    .ComProcessoAdmDocumentoID(1)
                                    .ComTexto("Teste")
                                    .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                                    .ComTitulo("teste")
                                    .AdicionarControleAssinatura(ProcessoAdmControleAssinaturaBuilder
                                            .CriarUmNovoProcessoAdmControleAssinatura()
                                            .ComProcessoAdmControleAssinaturaID(9)
                                            .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                                            .ComSituacaoValorID(ESituacao.ATIVO)
                                            .ComUsuarioDeveAssinarID(usuarioExclusaoID)
                                            .ComDataAssinatura(DateTime.Now)                                            
                                            .ComAreaCadastro(areaAtual)
                                            .Criar())
                                    .Criar())
                .Criar();

            retornoProcesso.Documentos.First().Processo = retornoProcesso;

            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            var processo = _service.ExcluirUsuario(processoID, usuarioExclusaoID, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.True(processo.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Any(x => x.Assinaturas.Any(t => t.UsuarioDeveAssinarID == usuarioExclusaoID && t.SituacaoValorID == ESituacao.ATIVO)));
        }



        [Test]
        public void Ao_Excluir_Usuario_Que_Possua_Solicitacao_De_Ciencia_Pendente_A_Solicitacao_Pendente_Deve_Ser_Excluida()
        {
            var processoID = 1;
            var usuarioExclusaoID = 1;
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();
            var nivelAcessoExclusao = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacao.ATIVO)
                .ComUsuario(usuario)
                .Criar();
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(EArea.DEPARTAMENTO_DE_FISCALIZAÇÃO.ToInt32())
                .ComDescricao(EArea.DEPARTAMENTO_DE_FISCALIZAÇÃO.Descricao())
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUsuarioRecebimentoAtualID(77)
                .ComAreaAtual(areaAtual)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .AdicionarNivelAcesso(nivelAcesso)
                .AdicionarNivelAcesso(nivelAcessoExclusao)
                .AdicionarDocumento(ProcessoAdmDocumentoBuilder
                                    .CriarUmNovoProcessoAdmDocumento()
                                    .ComProcessoAdmDocumentoID(1)
                                    .ComTexto("Teste")
                                    .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                                    .ComTitulo("teste")
                                    .AdicionarCiencia(ProcessoAdmDocumentoCienciaBuilder
                                        .CriarUmaNovoProcessoAdmDocumentoCiencia()
                                        .ComProcessoAdmDocumentoCienciaID(1)
                                        .ComUsuarioNotificadoID(1)
                                        .ComAreaCadastroID(areaAtual.AreaID)
                                        .ComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO)
                                        .Criar())
                                    .Criar())
                .Criar();

            retornoProcesso.Documentos.First().Processo = retornoProcesso;
            retornoProcesso.Documentos.First().Ciencias.First().ProcessoAdmDocumento = retornoProcesso.Documentos.First();

            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            var processo = _service.ExcluirUsuario(processoID, usuarioExclusaoID, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.True(processo.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Any(x => x.Ciencias.Any(t => t.SituacaoValorID == ESituacaoProcessoAdmDocumentoCiencia.EXCLUÍDO && t.UsuarioNotificadoID == usuarioExclusaoID)));
        }

        [Test]
        public void Ao_Excluir_Usuario_Que_Possua_Solicitacao_De_Ciencia_Realizada_A_Solicitacao_Deve_Ser_Mantida()
        {
            var processoID = 1;
            var usuarioExclusaoID = 1;
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();
            var nivelAcessoExclusao = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacao.ATIVO)
                .ComUsuario(usuario)
                .Criar();
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(EArea.DEPARTAMENTO_DE_FISCALIZAÇÃO.ToInt32())
                .ComDescricao(EArea.DEPARTAMENTO_DE_FISCALIZAÇÃO.Descricao())
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUsuarioRecebimentoAtualID(77)
                .ComAreaAtual(areaAtual)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .AdicionarNivelAcesso(nivelAcesso)
                .AdicionarNivelAcesso(nivelAcessoExclusao)
                .AdicionarDocumento(ProcessoAdmDocumentoBuilder
                                    .CriarUmNovoProcessoAdmDocumento()
                                    .ComProcessoAdmDocumentoID(1)
                                    .ComTexto("Teste")
                                    .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                                    .ComTitulo("teste")
                                    .AdicionarCiencia(ProcessoAdmDocumentoCienciaBuilder
                                        .CriarUmaNovoProcessoAdmDocumentoCiencia()
                                        .ComProcessoAdmDocumentoCienciaID(1)
                                        .ComUsuarioNotificadoID(1)
                                        .ComDataVisto(DateTime.Now)
                                        .ComAreaCadastroID(areaAtual.AreaID)
                                        .ComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO)
                                        .Criar())
                                    .Criar())
                .Criar();

            retornoProcesso.Documentos.First().Processo = retornoProcesso;
            retornoProcesso.Documentos.First().Ciencias.First().ProcessoAdmDocumento = retornoProcesso.Documentos.First();

            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            var processo = _service.ExcluirUsuario(processoID, usuarioExclusaoID, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.True(processo.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Any(x => x.Ciencias.Any(t => t.SituacaoValorID == ESituacaoProcessoAdmDocumentoCiencia.ATIVO && t.UsuarioNotificadoID == usuarioExclusaoID)));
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
