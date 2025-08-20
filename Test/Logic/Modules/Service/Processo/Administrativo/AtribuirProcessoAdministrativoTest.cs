namespace Test.Logic.Modules.Service.Processo.Administrativo
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.PF;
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

    [TestFixture]
    public class AtribuirProcessoAdministrativoTest
    {
        private readonly IAtribuirProcessoAdministrativoService _service;
        private readonly Mock<IProcessoAdministrativoRepository> _processoRepository;
        private readonly Mock<IEnviarEmail> _email;
        private readonly Mock<IUsuarioRepository> _usuarioRepository;
        private readonly Mock<INotificacaoService> _notificacaoService;
        private readonly Mock<IMensagemPadraoService> _mensagemPadraoService;
        private readonly Mock<IConfiguracaoSistemaService> configuracaoSistemaService;
        private readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { CPF = "74243246599", UsuarioID = 99, Nome = "Teste", PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = 10, PessoaID = 1 } } };

        public AtribuirProcessoAdministrativoTest()
        {
            _notificacaoService = new Mock<INotificacaoService>();
            _mensagemPadraoService = new Mock<IMensagemPadraoService>();
            _processoRepository = new Mock<IProcessoAdministrativoRepository>();
            _email = new Mock<IEnviarEmail>();
            _usuarioRepository = new Mock<IUsuarioRepository>();
            configuracaoSistemaService = new Mock<IConfiguracaoSistemaService>();
            ConfigurarMock();

            _service = new AtribuirProcessoAdministrativoService(_processoRepository.Object, _email.Object, _usuarioRepository.Object, _notificacaoService.Object, _mensagemPadraoService.Object,configuracaoSistemaService.Object);
        }

        [Test]
        public void Informado_Um_ProcessoAdministrativoID_Não_Cadastrado_No_Banco_De_Dados_Ao_Aribuir_Retornar_Quebra_De_Regra()
        {
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));
            var processoID = 0;
            var usuarioAtribuicaoID = 25;
            var processo = _service.Atribuir(processoID, usuarioAtribuicaoID, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Nao_Informar_Um_Usuario_Atribuição_Retornar_Quebra_De_Regra()
        {
            var processoID = 1;
            var usuarioAtribuicaoID = 0;
            var areaAtual = AreaBuilder
               .CriarUmaNovaArea()
               .ComDescricao("Área Atual")
               .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
               .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ARQUIVADO)
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = _service.Atribuir(processoID, usuarioAtribuicaoID, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Um_Usuario_Atribuição_Que_Ja_Foi_Atribuido_Retornar_Quebra_De_Regra()
        {
            var processoID = 1;
            var usuarioAtribuicaoID = 1;
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(usuarioAtribuicaoID)
                .ComNome("Usuário Teste")
                .Criar();
            var areaAtual = AreaBuilder
               .CriarUmaNovaArea()
               .ComDescricao("Área Atual")
               .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
               .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .ComAtribuidoAoUsuario(usuario)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = _service.Atribuir(processoID, usuarioAtribuicaoID, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Um_Usuario_Atribuição_Para_Um_Processo_Cuja_A_Situação_Seja_Diferente_De_Ativo_Retornar_Quebra_De_Regra()
        {
            var processoID = 1;
            var usuarioAtribuicaoID = 1;
            var areaAtual = AreaBuilder
               .CriarUmaNovaArea()
               .ComDescricao("Área Atual")
               .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
               .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacaoProcessoAdministrativo.ARQUIVADO)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = _service.Atribuir(processoID, usuarioAtribuicaoID, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Um_Usuario_Atribuição_Para_Um_Processo_Que_Não_Foi_Recebido_Retornar_Quebra_De_Regra()
        {
            var processoID = 1;
            var usuarioAtribuicaoID = 1;
            var areaAtual = AreaBuilder
               .CriarUmaNovaArea()
               .ComDescricao("Área Atual")
               .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
               .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = _service.Atribuir(processoID, usuarioAtribuicaoID, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Um_Usuario_Atribuição_Que_Não_Pertence_A_Area_Atual_Do_Processo_Retornar_Quebra_De_Regra()
        {
            var processoID = 1;
            var usuarioAtribuicaoID = 1;
            var usuarioRecebimento = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(55)
                .ComNome("Usuário Teste")
                .Criar();
            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .ComSigla("TE")
                .ComDescricao("Teste")
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComAreaAtual(areaAtual)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUsuarioRecebimentoAtual(usuarioRecebimento)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = _service.Atribuir(processoID, usuarioAtribuicaoID, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Um_Usuario_Atribuição_Retornar_Sucesso()
        {
            var processoID = 1;
            var usuarioAtribuicaoID = 55;
            var usuarioRecebimento = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(55)
                .ComNome("Usuário Teste")
                .ComEmail("Teste@teste.com")
                .Criar();
            var usuarioAtribuicao = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(12)
                .ComNome("Usuário Teste")
                .ComEmail("novo@teste.com")
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(new PessoaFisica
                {
                    Nome = "Teste",
                    CpfCnpj = "74243246599",
                    Usuarios = new List<Usuario> { usuarioRecebimento }
                })
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .ComSigla("TE")
                .ComDescricao("Teste")
                .AdicionarPessoaArea(pessoaArea)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("6565656565656")
                .ComAreaAtual(areaAtual)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUsuarioRecebimentoAtual(usuarioRecebimento)
                .ComAtribuidoAoUsuario(usuarioAtribuicao)
                .ComUsuarioAtualizacao(usuarioAtribuicao)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            var processo = _service.Atribuir(processoID, usuarioAtribuicaoID, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atribuir_Um_Usuario_Ao_Processo_Validar_Os_Campos_Foram_Preenchidos()
        {
            var processoID = 1;
            var usuarioAtribuicaoID = 55;
            var usuarioRecebimento = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(55)
                .ComNome("Usuário Teste")
                .ComEmail("Teste@teste.com")
                .Criar();
            var usuarioAtribuicao = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(12)
                .ComNome("Usuário Teste")
                .ComEmail("novo@teste.com")
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(new PessoaFisica
                {
                    Nome = "Teste",
                    CpfCnpj = "74243246599",
                    Usuarios = new List<Usuario> { usuarioRecebimento }
                })
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .ComSigla("TE")
                .ComDescricao("Teste")
                .AdicionarPessoaArea(pessoaArea)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("6565656565656")
                .ComAreaAtual(areaAtual)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUsuarioRecebimentoAtual(usuarioRecebimento)
                .ComAtribuidoAoUsuario(usuarioAtribuicao)
                .ComUsuarioAtualizacao(usuarioAtribuicao)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            var processo = _service.Atribuir(processoID, usuarioAtribuicaoID, _usuarioLogado);

            Assert.AreEqual(usuarioAtribuicaoID, processo.UsuarioAtribuicaoID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, processo.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Um_Processo_Que_A_Área_Atual_Não_Esteja_Nas_Áreas_Do_Usuário_Logado_Não_Deve_Permitir_A_Atribuição()
        {
            var processoID = 1;
            var usuarioAtribuicaoID = 55;
            var usuarioRecebimento = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(55)
                .ComNome("Usuário Teste")
                .ComEmail("Teste@teste.com")
                .Criar();
            var usuarioAtribuicao = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(12)
                .ComNome("Usuário Teste")
                .ComEmail("novo@teste.com")
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(new PessoaFisica
                {
                    Nome = "Teste",
                    CpfCnpj = "74243246599",
                    Usuarios = new List<Usuario> { usuarioRecebimento }
                })
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID + 1)
                .ComSigla("TE")
                .ComDescricao("Teste")
                .AdicionarPessoaArea(pessoaArea)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("6565656565656")
                .ComAreaAtual(areaAtual)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUsuarioRecebimentoAtual(usuarioRecebimento)
                .ComAtribuidoAoUsuario(usuarioAtribuicao)
                .ComUsuarioAtualizacao(usuarioAtribuicao)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            var processoAdministrativo = _service.Atribuir(processoID, usuarioAtribuicaoID, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Atribuição_Realizada_A_Última_Ação_Do_Processo_Deve_Ser_Atribuir()
        {
            var processoID = 1;
            var usuarioAtribuicaoID = 55;
            var usuarioRecebimento = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(55)
                .ComNome("Usuário Teste")
                .ComEmail("Teste@teste.com")
                .Criar();
            var usuarioAtribuicao = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(12)
                .ComNome("Usuário Teste")
                .ComEmail("novo@teste.com")
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(new PessoaFisica
                {
                    Nome = "Teste",
                    CpfCnpj = "74243246599",
                    Usuarios = new List<Usuario> { usuarioRecebimento }
                })
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .ComSigla("TE")
                .ComDescricao("Teste")
                .AdicionarPessoaArea(pessoaArea)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("6565656565656")
                .ComAreaAtual(areaAtual)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUsuarioRecebimentoAtual(usuarioRecebimento)
                .ComAtribuidoAoUsuario(usuarioAtribuicao)
                .ComUsuarioAtualizacao(usuarioAtribuicao)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            var processo = _service.Atribuir(processoID, usuarioAtribuicaoID, _usuarioLogado);
            var hist = processo.Historicos.Last();

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(processo.UltimaAcaoValorID, EAcaoProcessoAdministrativo.Atribuir);
        }

        [Test]
        public void Ao_Atribuir_Um_Usuario_Ao_Processo_Validar_Os_Campos_Do_Histórico_Foram_Preenchidos()
        {
            var processoID = 1;
            var usuarioAtribuicaoID = 55;
            var usuarioRecebimento = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(55)
                .ComNome("Usuário Teste")
                .ComEmail("Teste@teste.com")
                .Criar();
            var usuarioAtribuicao = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(12)
                .ComNome("Usuário Teste")
                .ComEmail("novo@teste.com")
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(new PessoaFisica
                {
                    Nome = "Teste",
                    CpfCnpj = "74243246599",
                    Usuarios = new List<Usuario> { usuarioRecebimento }
                })
                .Criar();
            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .ComSigla("TE")
                .ComDescricao("Teste")
                .AdicionarPessoaArea(pessoaArea)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("6565656565656")
                .ComAreaAtual(areaAtual)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUsuarioRecebimentoAtual(usuarioRecebimento)
                .ComAtribuidoAoUsuario(usuarioAtribuicao)
                .ComUsuarioAtualizacao(usuarioAtribuicao)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            var processo = _service.Atribuir(processoID, usuarioAtribuicaoID, _usuarioLogado);
            var hist = processo.Historicos.Last();

            Assert.AreEqual(usuarioAtribuicaoID, hist.UsuarioAtribuicaoID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, hist.UsuarioAcaoID);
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
