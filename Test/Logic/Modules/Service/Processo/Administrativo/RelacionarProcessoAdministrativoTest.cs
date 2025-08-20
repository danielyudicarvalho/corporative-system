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
    public class RelacionarProcessoAdministrativoTest
    {
        private readonly IRelacionarProcessoAdministrativoService _service;
        private readonly Mock<IProcessoAdministrativoRepository> _processoRepository;
        private readonly Mock<IEnviarEmail> _email;
        private readonly Mock<IUsuarioRepository> _usuarioRepository;
        private readonly Mock<INotificacaoService> _notificacaoService;
        private readonly Mock<IMensagemPadraoService> _mensagemPadraoService;
        private readonly Mock<IConfiguracaoSistemaService> configuracaoSistemaService; 
        private readonly UsuarioLogado _usuarioLogado;
        private const string numeroProtocoloAnexado = "20186333333333";

        public RelacionarProcessoAdministrativoTest()
        {
            _processoRepository = new Mock<IProcessoAdministrativoRepository>();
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
                PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = 1, Area = new Area { Descricao = "Área" } } }
            };

            ConfigurarMock();

            _service = new RelacionarProcessoAdministrativoService(_processoRepository.Object, _usuarioRepository.Object, _email.Object, _notificacaoService.Object, _mensagemPadraoService.Object,configuracaoSistemaService.Object);
        }

        [Test]
        public void Informado_Um_ProcessoAdministrativoID_Não_Cadastrado_No_Banco_De_Dados_Ao_Relacionar_Processo_Retornar_Quebra_De_Regra()
        {

            var processo = _service.RelacionarProcesso(0, string.Empty, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Relacionar_Processo_Em_Um_Processo_Que_Não_Esta_Ativo_Retornar_Quebra_De_Regra()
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

            var processo = _service.RelacionarProcesso(processoID, string.Empty, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Relacionar_Processo_Em_Um_Processo_Não_Foi_Recebido_Retornar_Quebra_De_Regra()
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

            var processo = _service.RelacionarProcesso(processoID, string.Empty, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Relacionar_Processo_Em_Um_Processo_Cujo_Usuario_Não_Pertence_A_Area_Atual_Do_Processo_Retornar_Quebra_De_Regra()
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

            var processo = _service.RelacionarProcesso(processoID, string.Empty, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Relacionar_Processo_Em_Um_Processo_E_Restrito_E_O_Usuario_Não_Esta_No_Nivel_De_Acesso_Retornar_Quebra_De_Regra()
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

            var processo = _service.RelacionarProcesso(processoID, string.Empty, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Relacionar_Processo_Em_Um_Processo_Restrito_E_O_Processo_A_Ser_Relacionado_Não_Cadastrado_No_Banco_De_Dados_Retornar_Quebra_De_Regra()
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

            var processo = _service.RelacionarProcesso(processoID, string.Empty, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Relacionar_Processo_Em_Um_Processo_E_O_Processo_A_Ser_Relacionado_Não_Esta_Ativo_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;
            int processoAnexadoID = 3;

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
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .Criar();

            var retornoProcessoAnexado = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoAnexadoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ARQUIVADO)
                .ComNumeroProtocolo(numeroProtocoloAnexado)
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .Criar();

            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(retornoProcesso);

            _processoRepository.Setup(x => x.ObterProcessoPorNumeroDeProtocolo(It.IsAny<string>()))
                .Returns(retornoProcessoAnexado);

            var processo = _service.RelacionarProcesso(processoID, numeroProtocoloAnexado, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        // Regra removida
        /*
        [Test]
        public void Ao_Relacionar_Processo_Em_Um_Processo_E_O_Processo_A_Ser_Relacionado_Não_Foi_Recebido_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;
            int processoAnexadoID = 3;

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
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .Criar();

            var retornoProcessoAnexado = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoAnexadoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("20186333333333")
                .ComAreaAtual(areaAtual)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .Criar();

            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(retornoProcesso);

            _processoRepository.Setup(x => x.ObterProcessoPorNumeroDeProtocolo(It.IsAny<string>()))
                .Returns(retornoProcessoAnexado);

            var processo = _service.RelacionarProcesso(processoID, numeroProtocoloAnexado, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Relacionar_Processo_Em_Um_Processo_E_O_Processo_A_Ser_Relacionado_Cuja_A_Area_Atual_Não_E_Do_Usuario_Logado_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;
            int processoAnexadoID = 3;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var areaAtualAnexado = AreaBuilder.CriarUmaNovaArea()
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
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .Criar();

            var retornoProcessoAnexado = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoAnexadoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("20186333333333")
                .ComUsuarioRecebimentoAtualID(8)
                .ComAreaAtual(areaAtualAnexado)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .Criar();

            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(retornoProcesso);

            _processoRepository.Setup(x => x.ObterProcessoPorNumeroDeProtocolo(It.IsAny<string>()))
                .Returns(retornoProcessoAnexado);

            var processo = _service.RelacionarProcesso(processoID, numeroProtocoloAnexado, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }*/

        [Test]
        public void Ao_Relacionar_Processo_Em_Um_Processo_E_O_Processo_A_Ser_Relacionado_E_Restrito_E_O_Usuario_Não_Esta_No_Nivel_De_Acesso_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;
            int processoAnexadoID = 3;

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
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .Criar();

            var retornoProcessoAnexado = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoAnexadoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("20186333333333")
                .ComUsuarioRecebimentoAtualID(8)
                .ComAreaAtual(areaAtual)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .Criar();

            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(retornoProcesso);

            _processoRepository.Setup(x => x.ObterProcessoPorNumeroDeProtocolo(It.IsAny<string>()))
                .Returns(retornoProcessoAnexado);

            var processo = _service.RelacionarProcesso(processoID, numeroProtocoloAnexado, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }
        [Test]
        public void Ao_Relacionar_Processo_Ao_Mesmo_Processo_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;
            int processoAnexadoID = 3;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(1)
                .ComPessoaID(1)
                .ComCpfCnpj("89456158900")
                .ComNome("Interessado")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

            var interessado2 = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(2)
                .ComPessoaID(1)
                .ComCpfCnpj("45773816059")
                .ComNome("Interessado 2")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComTitulo("TESTE")
                .ComTexto("Teste teste teste")
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComDataCadastro(DateTime.Now.AddHours(-1))
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(5)
                .AdicionarInteressado(interessado)
                .AdicionarInteressado(interessado2)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .Criar();

            var retornoProcessoAnexado = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoAnexadoID)
                .ComAreaOrigemID(65)
                .ComDataCadastro(DateTime.Now)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComUsuarioRecebimentoAtualID(8)
                .ComAreaAtual(areaAtual)
                .AdicionarInteressado(interessado)
                .AdicionarInteressado(interessado2)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .AdicionarDocumento(documento)
                .Criar();

            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(retornoProcesso);

            _processoRepository.Setup(x => x.ObterProcessoPorNumeroDeProtocolo(It.IsAny<string>()))
                .Returns(retornoProcessoAnexado);

            var processo = _service.RelacionarProcesso(processoID, numeroProtocoloAnexado, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Relacionar_Processo_Que_Ja_Esta_Relacionado_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;
            int processoRelacionadoID = 3;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var relacionado = ProcessoAdmRelacionadoBuilder.CriarUmNovoProcessoRelacionado()
                .ComDataCadastro(DateTime.Now)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComProcessoAdministrativoRelacionadoID(processoRelacionadoID)
                .ComProcessoAdministrativoID(processoID)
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

            var retornoProcessoRelacionado = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoRelacionadoID)
                .ComAreaOrigemID(65)
                .ComDataCadastro(DateTime.Now)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("20186333333333")
                .ComUsuarioRecebimentoAtualID(8)
                .ComAreaAtual(areaAtual)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .Criar();

            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(retornoProcesso);

            _processoRepository.Setup(x => x.ObterProcessoPorNumeroDeProtocolo(It.IsAny<string>()))
                .Returns(retornoProcessoRelacionado);

            var processo = _service.RelacionarProcesso(processoID, numeroProtocoloAnexado, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Relacionar_Processo_Em_Um_Processo_Que_Atenda_Todas_Regras_De_Negócio_Retornar_Sucesso()
        {

            int processoID = 1;
            int processoAnexadoID = 3;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(1)
                .ComPessoaID(1)
                .ComCpfCnpj("89456158900")
                .ComNome("Interessado")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

            var interessado2 = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(2)
                .ComPessoaID(1)
                .ComCpfCnpj("45773816059")
                .ComNome("Interessado 2")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComDataCadastro(DateTime.Now.AddHours(-1))
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(5)
                .AdicionarInteressado(interessado)
                .AdicionarInteressado(interessado2)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .Criar();

            var retornoProcessoAnexado = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoAnexadoID)
                .ComAreaOrigemID(65)
                .ComDataCadastro(DateTime.Now)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("20186333333333")
                .ComUsuarioRecebimentoAtualID(8)
                .ComAreaAtual(areaAtual)
                .AdicionarInteressado(interessado)
                .AdicionarInteressado(interessado2)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .Criar();

            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(retornoProcesso);

            _processoRepository.Setup(x => x.ObterProcessoPorNumeroDeProtocolo(It.IsAny<string>()))
                .Returns(retornoProcessoAnexado);

            var processo = _service.RelacionarProcesso(processoID, numeroProtocoloAnexado, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Relacionar_Processo_Em_Um_Processo_Que_Atenda_Todas_Regras_De_Negócio_Validar_Campos_Do_Processo()
        {

            int processoID = 1;
            int processoRelacionadoID = 2;


            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(1)
                .ComPessoaID(1)
                .ComCpfCnpj("89456158900")
                .ComNome("Interessado")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

            var interessado2 = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(2)
                .ComPessoaID(1)
                .ComCpfCnpj("45773816059")
                .ComNome("Interessado 2")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComTitulo("TESTE")
                .ComTexto("Teste teste teste")
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComDataCadastro(DateTime.Now.AddHours(-1))
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(5)
                .AdicionarInteressado(interessado)
                .AdicionarInteressado(interessado2)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .Criar();

            var retornoProcessoRelacionado = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoRelacionadoID)
                .ComAreaOrigemID(65)
                .ComDataCadastro(DateTime.Now)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("20186333333333")
                .ComUsuarioRecebimentoAtualID(8)
                .ComAreaAtual(areaAtual)
                .AdicionarInteressado(interessado)
                .AdicionarInteressado(interessado2)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .AdicionarDocumento(documento)
                .Criar();

            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(retornoProcesso);

            _processoRepository.Setup(x => x.ObterProcessoPorNumeroDeProtocolo(It.IsAny<string>()))
                .Returns(retornoProcessoRelacionado);

            var processo = _service.RelacionarProcesso(processoID, numeroProtocoloAnexado, _usuarioLogado);

            var relacionado = retornoProcesso.ProcessosOrigemRelacionados.Last();

            Assert.AreEqual(processoRelacionadoID, relacionado.ProcessoAdministrativoRelacionadoID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, relacionado.UsuarioCadastroID);
            Assert.AreEqual(retornoProcesso.AreaAtualID, relacionado.AreaCadastroID);
            Assert.AreEqual(ESituacao.ATIVO, relacionado.SituacaoValorID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, retornoProcesso.UsuarioAtualizacaoID);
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