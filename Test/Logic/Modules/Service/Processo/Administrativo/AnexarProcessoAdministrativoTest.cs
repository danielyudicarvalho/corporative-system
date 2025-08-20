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
    public partial class AnexarProcessoAdministrativoTest
    {
        private readonly IAnexoProcessoAdministrativoService service;
        private readonly Mock<IProcessoAdministrativoRepository> processoRepository;
        private readonly Mock<IEnviarEmail> email;
        private readonly Mock<IUsuarioRepository> usuarioRepository;
        private readonly Mock<INotificacaoService> notificacaoService;
        private readonly Mock<IMensagemPadraoService> mensagemPadraoService;
        private readonly Mock<IConfiguracaoSistemaService> configuracaoSistemaService;
        private readonly UsuarioLogado usuarioLogado;
        private const string numeroProtocoloAnexado = "20186333333333";

        public AnexarProcessoAdministrativoTest()
        {
            notificacaoService = new Mock<INotificacaoService>();
            mensagemPadraoService = new Mock<IMensagemPadraoService>();
            processoRepository = new Mock<IProcessoAdministrativoRepository>();
            email = new Mock<IEnviarEmail>();
            usuarioRepository = new Mock<IUsuarioRepository>();
            configuracaoSistemaService = new Mock<IConfiguracaoSistemaService>();
            usuarioLogado = new UsuarioLogado
            {
                CPF = "74243246599",
                GrupoAcessoID = (int)EGrupoAcesso.CREA,
                UsuarioID = 99,
                Nome = "Teste",
                PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = 1, Area = new Area { Descricao = "Área" } } }
            };
            ConfigurarMock();

            service = new AnexoProcessoAdministrativoService(processoRepository.Object, usuarioRepository.Object, email.Object, notificacaoService.Object, mensagemPadraoService.Object,configuracaoSistemaService.Object);
        }

        [Test]
        public void Informado_Um_ProcessoAdministrativoID_Não_Cadastrado_No_Banco_De_Dados_Ao_Anexar_Processo_Retornar_Quebra_De_Regra()
        {

            var processo = service.AnexarProcesso(0, string.Empty, usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Anexer_Processo_Em_Um_Processo_Que_Não_Esta_Ativo_Retornar_Quebra_De_Regra()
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

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = service.AnexarProcesso(processoID, string.Empty, usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Anexer_Processo_Em_Um_Processo_Não_Foi_Recebido_Retornar_Quebra_De_Regra()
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

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = service.AnexarProcesso(processoID, string.Empty, usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Anexer_Processo_Em_Um_Processo_Cujo_Usuario_Não_Pertence_A_Area_Atual_Do_Processo_Retornar_Quebra_De_Regra()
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

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = service.AnexarProcesso(processoID, string.Empty, usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Anexer_Processo_Em_Um_Processo_E_Restrito_E_O_Usuario_Não_Esta_No_Nivel_De_Acesso_Retornar_Quebra_De_Regra()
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

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = service.AnexarProcesso(processoID, string.Empty, usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Anexer_Processo_Em_Um_Processo_E_Restrito_E_O_Processo_A_Ser_Anexado_Não_Cadastrado_No_Banco_De_Dados_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComSituacao(ESituacao.ATIVO)
                .ComUsuarioID(usuarioLogado.UsuarioID)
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

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = service.AnexarProcesso(processoID, string.Empty, usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Anexer_Processo_Em_Um_Processo_E_O_Processo_A_Ser_Anexado_Não_Esta_Ativo_Retornar_Quebra_De_Regra()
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

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(retornoProcesso);

            processoRepository.Setup(x => x.ObterProcessoPorNumeroDeProtocolo(It.IsAny<string>()))
                .Returns(retornoProcessoAnexado);

            var processo = service.AnexarProcesso(processoID, numeroProtocoloAnexado, usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Anexer_Processo_Em_Um_Processo_E_O_Processo_A_Ser_Anexado_Não_Foi_Recebido_Retornar_Quebra_De_Regra()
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

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(retornoProcesso);

            processoRepository.Setup(x => x.ObterProcessoPorNumeroDeProtocolo(It.IsAny<string>()))
                .Returns(retornoProcessoAnexado);

            var processo = service.AnexarProcesso(processoID, numeroProtocoloAnexado, usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Anexer_Processo_Em_Um_Processo_E_O_Processo_A_Ser_Anexado_Cuja_A_Area_Atual_Não_E_Do_Usuario_Logado_Retornar_Quebra_De_Regra()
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

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(retornoProcesso);

            processoRepository.Setup(x => x.ObterProcessoPorNumeroDeProtocolo(It.IsAny<string>()))
                .Returns(retornoProcessoAnexado);

            var processo = service.AnexarProcesso(processoID, numeroProtocoloAnexado, usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Anexer_Processo_Em_Um_Processo_E_O_Processo_A_Ser_Anexado_E_Restrito_E_O_Usuario_Não_Esta_No_Nivel_De_Acesso_Retornar_Quebra_De_Regra()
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

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(retornoProcesso);

            processoRepository.Setup(x => x.ObterProcessoPorNumeroDeProtocolo(It.IsAny<string>()))
                .Returns(retornoProcessoAnexado);

            var processo = service.AnexarProcesso(processoID, numeroProtocoloAnexado, usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Anexer_Processo_Em_Um_Processo_E_O_Processo_A_Ser_Anexado_E_Restrito_E_Não_Tem_Documentos_Ativos_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;
            int processoAnexadoID = 3;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComSituacao(ESituacao.ATIVO)
                .ComUsuarioID(usuarioLogado.UsuarioID)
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
                .AdicionarNivelAcesso(nivelAcesso)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .Criar();

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(retornoProcesso);

            processoRepository.Setup(x => x.ObterProcessoPorNumeroDeProtocolo(It.IsAny<string>()))
                .Returns(retornoProcessoAnexado);

            var processo = service.AnexarProcesso(processoID, numeroProtocoloAnexado, usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Anexer_Processo_Em_Um_Processo_E_O_Processo_A_Ser_Anexado_E_Mais_Antigo_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;
            int processoAnexadoID = 3;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComTitulo("TESTE")
                .ComTexto("Teste teste teste")
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComDataCadastro(DateTime.Now)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .Criar();

            var retornoProcessoAnexado = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoAnexadoID)
                .ComAreaOrigemID(65)
                .ComDataCadastro(DateTime.Now.AddDays(-1))
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("20186333333333")
                .ComUsuarioRecebimentoAtualID(8)
                .ComAreaAtual(areaAtual)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .AdicionarDocumento(documento)
                .Criar();

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(retornoProcesso);

            processoRepository.Setup(x => x.ObterProcessoPorNumeroDeProtocolo(It.IsAny<string>()))
                .Returns(retornoProcessoAnexado);

            var processo = service.AnexarProcesso(processoID, numeroProtocoloAnexado, usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        // Tarefa Tarefa nº 50737
        //[Test]
        //public void Ao_Anexer_Processo_Em_Um_Processo_Cujo_Interessados_Sejam_Diferentes_Retornar_Quebra_De_Regra()
        //{

        //    int processoID = 1;
        //    int processoAnexadoID = 3;

        //    var areaAtual = AreaBuilder.CriarUmaNovaArea()
        //        .ComAreaID(1)
        //        .ComDescricao("Teste")
        //        .Criar();

        //    var interessado = ProcessoAdmInteressadoBuilder
        //        .CriarUmNovoProcessoAdmInteressado()
        //        .ComProcessoAdmInteressadoID(1)
        //        .ComPessoaID(1)
        //        .ComCpfCnpj("89456158900")
        //        .ComNome("Interessado")
        //        .ComSituacao(ESituacao.ATIVO)
        //        .Criar();

        //    var interessado2 = ProcessoAdmInteressadoBuilder
        //        .CriarUmNovoProcessoAdmInteressado()
        //        .ComProcessoAdmInteressadoID(2)
        //        .ComPessoaID(1)
        //        .ComCpfCnpj("45773816059")
        //        .ComNome("Interessado 2")
        //        .ComSituacao(ESituacao.ATIVO)
        //        .Criar();

        //    var documento = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
        //        .ComSituacaoValorID(ESituacaoProcessoAdmDocumento.ATIVO)
        //        .ComTitulo("TESTE")
        //        .ComTexto("Teste teste teste")
        //        .Criar();

        //    var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
        //        .ComProcessoAdministrativoID(processoID)
        //        .ComAreaOrigemID(65)
        //        .ComDataCadastro(DateTime.Now.AddHours(-1))
        //        .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
        //        .ComNumeroProtocolo("201865656565")
        //        .ComAreaAtual(areaAtual)
        //        .ComUsuarioRecebimentoAtualID(5)
        //        .AdicionarInteressado(interessado)
        //        .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
        //        .Criar();

        //    var retornoProcessoAnexado = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
        //        .ComProcessoAdministrativoID(processoAnexadoID)
        //        .ComAreaOrigemID(65)
        //        .ComDataCadastro(DateTime.Now)
        //        .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
        //        .ComNumeroProtocolo("20186333333333")
        //        .ComUsuarioRecebimentoAtualID(8)
        //        .ComAreaAtual(areaAtual)
        //        .AdicionarInteressado(interessado2)
        //        .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
        //        .AdicionarDocumento(documento)
        //        .Criar();

        //    _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
        //        .Returns(retornoProcesso);

        //    _processoRepository.Setup(x => x.ObterProcessoPorNumeroDeProtocolo(It.IsAny<string>()))
        //        .Returns(retornoProcessoAnexado);

        //    var processo = _service.AnexarProcesso(processoID, numeroProtocoloAnexado, _usuarioLogado);

        //    Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        //}

        [Test]
        public void Ao_Anexer_Processo_Ao_Mesmo_Processo_Retornar_Quebra_De_Regra()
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

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(retornoProcesso);

            processoRepository.Setup(x => x.ObterProcessoPorNumeroDeProtocolo(It.IsAny<string>()))
                .Returns(retornoProcessoAnexado);

            var processo = service.AnexarProcesso(processoID, numeroProtocoloAnexado, usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Anexer_Processo_Em_Um_Processo_Que_Atenda_Todas_Regras_De_Negócio_Retornar_Sucesso()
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
                .ComProcessoAdministrativoID(processoAnexadoID)
                .ComProcessoAdmDocumentoID(processoAnexadoID)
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
                .ComNumeroProtocolo("20186333333333")
                .ComUsuarioRecebimentoAtualID(8)
                .ComAreaAtual(areaAtual)
                .AdicionarInteressado(interessado)
                .AdicionarInteressado(interessado2)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .AdicionarDocumento(documento)
                .Criar();

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(retornoProcesso);

            processoRepository.Setup(x => x.ObterProcessoPorNumeroDeProtocolo(It.IsAny<string>()))
                .Returns(retornoProcessoAnexado);

            var processo = service.AnexarProcesso(processoID, numeroProtocoloAnexado, usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Anexer_Processo_Em_Um_Processo_Que_Atenda_Todas_Regras_De_Negócio_Validar_Campos_Do_Processo()
        {

            int processoID = 1;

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
                .ComProcessoAdministrativoID(2)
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
                .ComProcessoAdministrativoID(2)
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

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(retornoProcesso);

            processoRepository.Setup(x => x.ObterProcessoPorNumeroDeProtocolo(It.IsAny<string>()))
                .Returns(retornoProcessoAnexado);

            var processo = service.AnexarProcesso(processoID, numeroProtocoloAnexado, usuarioLogado);


            var hist = retornoProcessoAnexado.Historicos.Last();

            var doc = processo.Documentos.Last();

            Assert.AreEqual(EAcaoProcessoAdministrativo.Anexado, hist.AcaoValorID);
            Assert.AreEqual(processo.ProcessoAdministrativoID, hist.ProcessoAdministrativoAnexadoID);
            Assert.AreEqual(processo.NumeroProtocolo, hist.Descricao.Trim());
            Assert.AreEqual(ESituacaoProcessoAdministrativo.ANEXADO, retornoProcessoAnexado.SituacaoValorID);
            Assert.AreEqual(usuarioLogado.UsuarioID, retornoProcessoAnexado.UsuarioAtualizacaoID);
            Assert.AreEqual(documento.Titulo, doc.Titulo);
            Assert.AreEqual(documento.Texto, doc.Texto);
            Assert.AreEqual(usuarioLogado.UsuarioID,doc.UsuarioCadastroID);
            Assert.True(hist.HistoricoDocumentos.Any());
            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Anexer_Processo_Em_Um_Processo_O_Usuario_De_Cadastro_Dos_Novos_Documentos_Deve_Ser_O_Usuario_Logado()
        {

            int processoID = 1;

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
                .ComProcessoAdministrativoID(2)
                .ComTitulo("TESTE")
                .ComTexto("Teste teste teste")
                .ComUsuarioCadastroID(9896656)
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
                .ComProcessoAdministrativoID(2)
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

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(retornoProcesso);

            processoRepository.Setup(x => x.ObterProcessoPorNumeroDeProtocolo(It.IsAny<string>()))
                .Returns(retornoProcessoAnexado);

            var processo = service.AnexarProcesso(processoID, numeroProtocoloAnexado, usuarioLogado);


            var doc = processo.Documentos.Last();

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(usuarioLogado.UsuarioID, doc.UsuarioCadastroID);
        }


        [Test]
        public void Ao_Anexer_Processo_Em_Um_Processo_O_E_Mesmo_Possuir_Volume_Gerado_Os_Docunentos_Anexados_Devem_Estar_Vinculados_Ao_Volume()
        {

            int processoID = 1;

            var voloume = ProcessoAdmVolumeBuilder.CriarUmNovoVolume()
                .ComDescricao("I")
                .ComOrdem(1)
                .ComDataCadastro(DateTime.Today)
                .ComUsuarioCadastroID(88)
                .Criar();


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
                .ComProcessoAdministrativoID(2)
                .ComProcessoAdmDocumentoID(99)
                .ComTitulo("TESTE")
                .ComTexto("Teste teste teste")
                .ComUsuarioCadastroID(9896656)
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
                .AdicionarVolume(voloume)
                .Criar();

            var retornoProcessoAnexado = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(2)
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

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(retornoProcesso);

            processoRepository.Setup(x => x.ObterProcessoPorNumeroDeProtocolo(It.IsAny<string>()))
                .Returns(retornoProcessoAnexado);

            var processo = service.AnexarProcesso(processoID, numeroProtocoloAnexado, usuarioLogado);


            var doc = processo.Documentos.Last();

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(usuarioLogado.UsuarioID, doc.UsuarioCadastroID);
            Assert.True(processo.Volumes.Any(x => x.Documentos.Any()));
            Assert.True(processo.Volumes.Any(x => x.Documentos.Any( d=>d.ProcessoAdmDocumentoOrigemID == doc.ProcessoAdmDocumentoOrigemID)));
        }

        

        private void ConfigurarMock()
        {
            var mensagemPadrao = MensagemPadraoBuilder
                .CriarUmaNovaMensagemPadrao()
                .ComTitulo("Titulo")
                .ComMensagem("Mensagem")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

            mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(mensagemPadrao);
            processoRepository.Setup(_ => _.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);
        }
    }
}
