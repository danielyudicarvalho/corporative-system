namespace Test.Logic.Modules.Service.Processo.Administrativo
{
    using Builders.Administracao;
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
    using System;
    using System.Collections.Generic;
    using System.Linq;

    [TestFixture]
    public class ExcluirRelacionamentoProcessoAdministrativoTest
    {
        private readonly IRelacionarProcessoAdministrativoService _service;
        private readonly Mock<IProcessoAdministrativoRepository> _processoRepository;
        private readonly Mock<IEnviarEmail> _email;
        private readonly Mock<IUsuarioRepository> _usuarioRepository;
        private readonly Mock<INotificacaoService> _notificacaoService;
        private readonly Mock<IMensagemPadraoService> _mensagemPadraoService;
        private readonly Mock<IConfiguracaoSistemaService> configuracaoSistemaService;
        private readonly UsuarioLogado _usuarioLogado;

        public ExcluirRelacionamentoProcessoAdministrativoTest()
        {
            _notificacaoService = new Mock<INotificacaoService>();
            _mensagemPadraoService = new Mock<IMensagemPadraoService>();
            _processoRepository = new Mock<IProcessoAdministrativoRepository>();
            _email = new Mock<IEnviarEmail>();
            _usuarioRepository = new Mock<IUsuarioRepository>();
            configuracaoSistemaService = new Mock<IConfiguracaoSistemaService>();
            _usuarioLogado = new UsuarioLogado
            {
                CPF = "74243246599",
                GrupoAcessoID = (int)EGrupoAcesso.CREA,
                UsuarioID = 99,
                Nome = "Teste",
                PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = 1, Area = new Area { Descricao = "Área" } } }
            };

            ConfigurarMock();

            _service = new RelacionarProcessoAdministrativoService(_processoRepository.Object, _usuarioRepository.Object, _email.Object, _notificacaoService.Object, _mensagemPadraoService.Object,configuracaoSistemaService.Object);
        }

        [Test]
        public void Informado_Um_ProcessoAdministrativoID_Não_Cadastrado_No_Banco_De_Dados_Ao_Excluir_Relacionamento_Quebra_De_Regra()
        {

            var processo = _service.ExcluirRelacionamento(0, 0, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Excluir_Relacionamento_De_Um_Processo_Que_Não_Esta_Ativo_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Teste")
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.INTERROMPIDO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
               .Criar();

            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = _service.ExcluirRelacionamento(processoID, 0, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Excluir_Relacionamento_De_Um_Processo_Que_Não_Foi_Recebido_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Teste")
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .Criar();

            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = _service.ExcluirRelacionamento(processoID, 0, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Excluir_Relacionamento_De_Um_Processo_Cujo_Usuario_Não_Pertence_A_Area_Atual_Do_Processo_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Teste")
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(5)
                .Criar();

            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = _service.ExcluirRelacionamento(processoID, 0, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Excluir_Relacionamento_De_Um_Processo_E_Restrito_E_O_Usuario_Não_Esta_No_Nivel_De_Acesso_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .Criar();

            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = _service.ExcluirRelacionamento(processoID, 0, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Excluir_Relacionamento_De_Um_Processo_Restrito_E_O_Relacionamento_ID_Não_Pertence_Ao_Processo_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComSituacao(ESituacao.ATIVO)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .AdicionarNivelAcesso(nivelAcesso)
                .Criar();

            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.ObterProcessoPorNumeroDeProtocolo(It.IsAny<string>()));

            var processo = _service.ExcluirRelacionamento(processoID, 0, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Excluir_Relacionamento_De_Um_Processo_Cuja_A_Area_Atual_E_Diferente_Da_Area_Do_Relacionamento_Retornar_Quebra_De_Regra()
        {
            int processoID = 1;
            int processoRelacionadoID = 3;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var relacionado = ProcessoAdmRelacionadoBuilder.CriarUmNovoProcessoRelacionado()
                .ComProcessoAdmRelacionadoID(5)
                .ComDataCadastro(DateTime.Now)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComProcessoAdministrativoRelacionadoID(processoRelacionadoID)
                .ComProcessoAdministrativoID(processoID)
                .ComAreaCadastroID(66)
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComDataCadastro(DateTime.Now.AddHours(-1))
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .AdicionarProcessoRelacionado(relacionado)
                .Criar();

            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(retornoProcesso);

            var processo = _service.ExcluirRelacionamento(processoID, 5, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Excluir_Relacionamento_De_Um_Processo_Cujo_Relacionamento_Ja_Esta_Excluido_Retornar_Quebra_De_Regra()
        {
            int processoID = 1;
            int processoRelacionadoID = 3;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var relacionado = ProcessoAdmRelacionadoBuilder.CriarUmNovoProcessoRelacionado()
                .ComProcessoAdmRelacionadoID(5)
                .ComDataCadastro(DateTime.Now)
                .ComSituacaoValorID(ESituacao.EXCLUÍDO)
                .ComProcessoAdministrativoRelacionadoID(processoRelacionadoID)
                .ComProcessoAdministrativoID(processoID)
                .ComAreaCadastroID(1)
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComDataCadastro(DateTime.Now.AddHours(-1))
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .AdicionarProcessoRelacionado(relacionado)
                .Criar();

            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(retornoProcesso);

            var processo = _service.ExcluirRelacionamento(processoID, 5, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Excluir_Relacionamento_De_Um_Processo_Que_Atenda_Todas_Regras_De_Negócio_Retornar_Sucesso()
        {

            int processoID = 1;
            int processoRelacionadoID = 3;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var relacionado = ProcessoAdmRelacionadoBuilder.CriarUmNovoProcessoRelacionado()
                .ComProcessoAdmRelacionadoID(5)
                .ComDataCadastro(DateTime.Now)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComProcessoAdministrativoRelacionadoID(processoRelacionadoID)
                .ComProcessoAdministrativoID(processoID)
                .ComAreaCadastroID(1)
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComDataCadastro(DateTime.Now.AddHours(-1))
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .AdicionarProcessoRelacionado(relacionado)
                .Criar();

            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(retornoProcesso);

            var processo = _service.ExcluirRelacionamento(processoID, 5, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Relacionar_Processo_Em_Um_Processo_Que_Atenda_Todas_Regras_De_Negócio_Validar_Campos_Do_Processo()
        {
            int processoID = 1;
            int processoRelacionadoID = 3;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var relacionado = ProcessoAdmRelacionadoBuilder.CriarUmNovoProcessoRelacionado()
                .ComProcessoAdmRelacionadoID(5)
                .ComDataCadastro(DateTime.Now)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComProcessoAdministrativoRelacionadoID(processoRelacionadoID)
                .ComProcessoAdministrativoID(processoID)
                .ComAreaCadastroID(1)
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComDataCadastro(DateTime.Now.AddHours(-1))
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .AdicionarProcessoRelacionado(relacionado)
                .Criar();

            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(retornoProcesso);

            var processo = _service.ExcluirRelacionamento(processoID, 5, _usuarioLogado);

            var relacionamento = processo.ProcessosOrigemRelacionados.First(x =>
                x.ProcessoAdmRelacionadoID == relacionado.ProcessoAdmRelacionadoID);

            Assert.AreEqual(ESituacao.EXCLUÍDO, relacionamento.SituacaoValorID, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, relacionamento.UsuarioAtualizacaoID, processo.ObterMensagensPorExtenso());
            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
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
            _processoRepository.Setup(_ => _.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);
        }
    }
}