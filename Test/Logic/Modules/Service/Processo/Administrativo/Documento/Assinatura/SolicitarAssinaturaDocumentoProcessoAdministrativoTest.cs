namespace Test.Logic.Modules.Service.Processo.Administrativo.Documento.Assinatura
{
    using Test.Logic.Builders.Cadastro.Arquivo.Documento;
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;

    [TestFixture]
    public class SolicitarAssinaturaDocumentoProcessoAdministrativoTest : BaseDocumentoProcessoAdministrativoTest
    {
        [Test]
        public void Informado_Um_ProcessoAdministrativoID_Não_Cadastrado_No_Banco_De_Dados_Ao_Solicitar_Assinatura_De_Documento_Retornar_Quebra_De_Regra()
        {

            var processoID = 0;
            var lista = new List<int>();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura().Criar();
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var processo = Service.SolicitarAssinaturaDocumento(processoID,lista,controleAssinatura, UsuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Assinatura_De_Documento_E_Não_Informar_Um_Usuario_Para_Assinatura_Retornar_Quebra_De_Regra()
        {
            int processoID = 1;
            var lista = new List<int>();

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Teste")
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .Criar();
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .Criar();

            var processo = Service.SolicitarAssinaturaDocumento(processoID, lista, controleAssinatura, UsuarioLogado);


            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Solicitar_Assinatura_De_Documento_E_Informar_Um_Usuario_Cancelado_Para_Assinatura_Retornar_Quebra_De_Regra()
        {
            int processoID = 1;
            var lista = new List<int> {2};

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(2)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.CANCELADO)
                .Criar();

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Teste")
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .Criar();

            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .Criar();

            var processo = Service.SolicitarAssinaturaDocumento(processoID, lista, controleAssinatura, UsuarioLogado);


            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Solicitar_Assinatura_De_Documento_Para_Um_Processo_Restrito_E_O_Usuario_Para_Assinatura_Não_Esta_No_Nivel_De_Acesso_Retornar_Quebra_De_Regra()
        {
            int processoID = 1;
            var lista = new List<int> { 2 };

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(2)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Teste")
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .Criar();

            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .Criar();

            var processo = Service.SolicitarAssinaturaDocumento(processoID, lista, controleAssinatura, UsuarioLogado);


            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Informando_Um_DocumentoID_Não_Cadastrado_No_Banco_De_Dados_E_Solicitar_Assinatura_De_Documento_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;
            var lista = new List<int> { 2 };

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(2)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Teste")
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .Criar();
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .Criar();

            var processo = Service.SolicitarAssinaturaDocumento(processoID, lista, controleAssinatura, UsuarioLogado);

            
            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }
        
        [Test]
        public void Ao_Solicitar_Assinatura_De_Documento_Para_Processo_Que_Não_Esta_Ativo_Retornar_Quebra_De_Regra()
        {
            int processoID = 1;

            var lista = new List<int> { 2 };

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(2)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Teste")
                .Criar();

            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComProcessoAdmDocumentoID(1)
                .ComDocumentoID(1)
                .ComTexto("Texto")
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.INTERROMPIDO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documentoAnexo)
                .Criar();


            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(1)
                .Criar();

            var processo = Service.SolicitarAssinaturaDocumento(processoID, lista, controleAssinatura, UsuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Solicitar_Assinatura_De_Documento_Para_Processo_Que_Não_Foi_Recebido_Retornar_Quebra_De_Regra()
        {
            int processoID = 1;

            var lista = new List<int> { 2 };

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(2)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Teste")
                .Criar();

            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComProcessoAdmDocumentoID(1)
                .ComDocumentoID(1)
                .ComTexto("Texto")
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documentoAnexo)
                .Criar();


            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(1)
                .Criar();

            var processo = Service.SolicitarAssinaturaDocumento(processoID, lista, controleAssinatura, UsuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Solicitar_Assinatura_De_Documento_Para_O_Processo_Cujo_O_Usuario_Não_Pertence_A_Area_Atual_Retornar_Quebra_De_Regra()
        {
            int processoID = 1;

            var lista = new List<int> { 2 };

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(2)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Teste")
                .Criar();

            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComProcessoAdmDocumentoID(1)
                .ComDocumentoID(1)
                .ComTexto("Texto")
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documentoAnexo)
                .Criar();

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(1)
                .Criar();

            var processo = Service.SolicitarAssinaturaDocumento(processoID, lista, controleAssinatura, UsuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Solicitar_Assinatura_De_Documento_Para_O_Processo_Restrito_Que_O_Usuario_Logado_Não_Esta_No_Nivel_De_Acesso_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var lista = new List<int> { 2 };

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(2)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComProcessoAdmDocumentoID(1)
                .ComDocumentoID(1)
                .ComTexto("Texto")
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(5)
                .AdicionarDocumento(documentoAnexo)
                .Criar();

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(1)
                .Criar();

            var processo = Service.SolicitarAssinaturaDocumento(processoID, lista, controleAssinatura, UsuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Solicitar_Assinatura_De_Documento_Para_O_Processo_E_O_Documento_Não_Esta_Ativo_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var lista = new List<int> { 2 };

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(2)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComProcessoAdmDocumentoID(1)
                .ComDocumentoID(1)
                .ComTexto("Texto")
                .Criar();

            var nivelAcesso = ProcessoAdmNivelAcessoBuilder.CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(99)
                .ComSituacao(ESituacao.ATIVO)
                .ComProcessoAdministrativoID(processoID)
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documentoAnexo)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .ComUsuarioRecebimentoAtualID(5)
                .AdicionarNivelAcesso(nivelAcesso)
                .Criar();

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(1)
                .Criar();

            var processo = Service.SolicitarAssinaturaDocumento(processoID, lista, controleAssinatura, UsuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Solicitar_Assinatura_De_Documento_Para_O_Processo_E_Não_Informar_O_Tipo_De_Assinatura_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var lista = new List<int> { 2 };

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(2)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComProcessoAdmDocumentoID(1)
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComTexto("Texto")
                .Criar();

            var nivelAcesso = ProcessoAdmNivelAcessoBuilder.CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(99)
                .ComSituacao(ESituacao.ATIVO)
                .ComProcessoAdministrativoID(processoID)
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documentoAnexo)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .AdicionarNivelAcesso(nivelAcesso)
                .ComUsuarioRecebimentoAtualID(5)
                .Criar();

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(1)
                .Criar();

            var processo = Service.SolicitarAssinaturaDocumento(processoID, lista, controleAssinatura, UsuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Solicitar_Assinatura_De_Documento_De_Um_Usuario_Que_Ja_Faz_Parte_Dos_Assinadores_Ativos_Retornar_Quebra_De_Regra()
        {
            int processoID = 1;

            var lista = new List<int> { 2 };

            var controleAssinaturaAtivo = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(1)
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComUsuarioDeveAssinarID(2)
                .Criar();

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(2)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComProcessoAdmDocumentoID(1)
                .ComDocumentoID(1)
                .ComTexto("Texto")
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .AdicionarControleAssinatura(controleAssinaturaAtivo)
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documentoAnexo)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioAtualizacao(usuario)
                .Criar();

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(1)
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)

                .Criar();

            var processo = Service.SolicitarAssinaturaDocumento(processoID, lista, controleAssinatura, UsuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Solicitar_Assinatura_De_Documento_Com_Arquivo_Que_Não_Permite_Assinatura_Retornar_Quebra_De_Regra()
        {
            int processoID = 1;

            var lista = new List<int> { 2 };

            var controleAssinaturaAtivo = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(1)
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.LOGIN__SENHA)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComUsuarioDeveAssinarID(5)
                .Criar();

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(2)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var sumarioAnexo = new SumarioAnexo
            {
                SumarioAnexoID = 1,
                NomeArquivo = "teste.xls",
                SituacaoValorID = ESituacaoSumarioAnexo.ATIVO
            };

            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComProcessoAdmDocumentoID(1)
                .ComDocumentoID(1)
                .ComSumarioAnexo(sumarioAnexo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .AdicionarControleAssinatura(controleAssinaturaAtivo)
                .AdicionarMetadado(ProcessoAdmDocumentoMetadadoBuilder
                    .CriarUmNovoProcessoAdmDocumentoMetadadoBuilder()
                    .ComMetadado(MetadadoBuilder.CriarUmNovoMetadado()
                        .ComDescricao("Teste")
                        .ComTipoMetaDado(ETipoMetadado.Texto)
                        .Criar())
                    .ComTexto("Teste")
                    .Criar())
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documentoAnexo)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioAtualizacao(usuario)
                .Criar();

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(1)
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.LOGIN__SENHA)

                .Criar();

            var processo = Service.SolicitarAssinaturaDocumento(processoID, lista, controleAssinatura, UsuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Assinatura_De_Documento_Com_Tipo_Diferente_Da_Lista_De_Assinadores_Ativos_Retornar_Quebra_De_Regra()
        {
            int processoID = 1;

            var lista = new List<int> { 2 };

            var controleAssinaturaAtivo = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(1)
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.LOGIN__SENHA)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComUsuarioDeveAssinarID(5)
                .Criar();

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(2)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComProcessoAdmDocumentoID(1)
                .ComDocumentoID(1)
                .ComTexto("Texto")
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .AdicionarControleAssinatura(controleAssinaturaAtivo)
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documentoAnexo)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioAtualizacao(usuario)
                .Criar();

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(1)
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)

                .Criar();

            var processo = Service.SolicitarAssinaturaDocumento(processoID, lista, controleAssinatura, UsuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Assinatura_De_Documento_Gerado_Pelo_Sistema_Para_O_Processo_Com_Todos_Campos_Obrigatorios_Preenchidos_Retornar_Sucesso()
        {
            int processoID = 1;

            var lista = new List<int> { 2 };

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(2)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComProcessoAdmDocumentoID(1)
                .ComDocumentoID(1)
                .ComTexto("Texto")
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documentoAnexo)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioAtualizacao(usuario)
                .Criar();

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(1)
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)

                .Criar();

            var processo = Service.SolicitarAssinaturaDocumento(processoID, lista, controleAssinatura, UsuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Solicitar_Assinatura_De_Documento_Para_O_Processo_Com_Todos_Campos_Obrigatorios_Preenchidos_Retornar_Sucesso()
        {
            int processoID = 1;

            var lista = new List<int> { 2 };

            var controleAssinaturaAtivo = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(1)
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.LOGIN__SENHA)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComUsuarioDeveAssinarID(5)
                .Criar();

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(2)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var sumarioAnexo = new SumarioAnexo
            {
                SumarioAnexoID = 1,
                NomeArquivo = "teste.png",
                SituacaoValorID = ESituacaoSumarioAnexo.ATIVO
            };

            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComProcessoAdmDocumentoID(1)
                .ComDocumentoID(1)
                .ComSumarioAnexo(sumarioAnexo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .AdicionarControleAssinatura(controleAssinaturaAtivo)
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documentoAnexo)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioAtualizacao(usuario)
                .Criar();

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(1)
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.LOGIN__SENHA)

                .Criar();

            var processo = Service.SolicitarAssinaturaDocumento(processoID, lista, controleAssinatura, UsuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Validar_Campos_Apos_Solicitar_Assinatura_De_Documento_E_Retornar_Sucesso()
        {
            int processoID = 1;

            var lista = new List<int> { 2 };

            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(2)
                .ComNome("Usuário Teste")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComProcessoAdmDocumentoID(1)
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComTexto("Texto")
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(documentoAnexo)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioAtualizacao(usuario)
                .Criar();

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            UsuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmDocumentoID(1)
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)

                .Criar();

            var processo = Service.SolicitarAssinaturaDocumento(processoID, lista, controleAssinatura, UsuarioLogado);

            var assinatura = processo.Documentos.First().Assinaturas.First();

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(assinatura.UsuarioCadastroID, UsuarioLogado.UsuarioID);
            Assert.AreEqual(assinatura.SituacaoValorID,ESituacao.ATIVO);
            Assert.AreEqual(assinatura.UsuarioDeveAssinarID, usuario.UsuarioID);
            Assert.AreEqual(assinatura.TipoAssinaturaValorID, controleAssinatura.TipoAssinaturaValorID);

        }
    }
}