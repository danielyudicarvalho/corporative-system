namespace Test.Logic.Modules.Service.Processo.Administrativo.Documento.Assinatura
{
    using Builders.Administracao;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public class AtribuirInformacaoParaAssinaturaDocumentoProcessoAdministrativoTest : BaseDocumentoProcessoAdministrativoTest
    {
        [Test]
        public void Informado_Um_ProcessoAdministrativoID_Não_Cadastrado_No_Banco_De_Dados_Ao_Atribuir_Informacao_Para_Assinatura_Documento_Retornar_Quebra_De_Regra()
        {

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .Criar();


            var processo = Service.AtribuirInformacaoParaAssinaturaDeDocumento(0, controleAssinatura, UsuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atribuir_Informacao_Para_Assinatura_Documento_Do_Processo_Que_Não_Esta_Ativo_Retornar_Quebra_De_Regra()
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

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComAnexo(new Anexo())
                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .Criar();

            controleAssinatura.Documento = documento;

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = Service.AtribuirInformacaoParaAssinaturaDeDocumento(processoID, controleAssinatura, UsuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atribuir_Informacao_Para_Assinatura_Documento_Do_Processo_Que_Não_Foi_Recebido_Retornar_Quebra_De_Regra()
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

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComAnexo(new Anexo())
                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .Criar();

            controleAssinatura.Documento = documento;

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = Service.AtribuirInformacaoParaAssinaturaDeDocumento(processoID, controleAssinatura, UsuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atribuir_Informacao_Para_Assinatura_Documento_Do_Processo_Cujo_Usuario_Não_Pertence_A_Area_Atual_Do_Processo_Retornar_Quebra_De_Regra()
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

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComAnexo(new Anexo())
                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .Criar();

            controleAssinatura.Documento = documento;

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = Service.AtribuirInformacaoParaAssinaturaDeDocumento(processoID, controleAssinatura, UsuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atribuir_Informacao_Para_Assinatura_Documento_Do_Processo_Cujo_Processo_E_Restrito_E_O_Usuario_Não_Esta_No_Nivel_De_Acesso_Retornar_Quebra_De_Regra()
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

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComAnexo(new Anexo())
                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .Criar();

            controleAssinatura.Documento = documento;

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = Service.AtribuirInformacaoParaAssinaturaDeDocumento(processoID, controleAssinatura, UsuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atribuir_Informacao_Para_Assinatura_Documento_Do_Processo_Cujo_Documento_Não_Pertence_Ao_Documento_Informado_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComSituacao(ESituacao.ATIVO)
                .ComUsuarioID(UsuarioLogado.UsuarioID)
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

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComAnexo(new Anexo())
                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .Criar();

            controleAssinatura.Documento = documento;

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = Service.AtribuirInformacaoParaAssinaturaDeDocumento(processoID, controleAssinatura, UsuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atribuir_Informacao_Para_Assinatura_Documento_Do_Processo_Cujo_Documento_Não_Esta_Ativo_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.EXCLUÍDO)
                .ComAnexo(new Anexo())
                .ComDocumentoID(5)
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .AdicionarDocumento(documento)
                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .Criar();

            controleAssinatura.Documento = documento;

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = Service.AtribuirInformacaoParaAssinaturaDeDocumento(processoID, controleAssinatura, UsuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atribuir_Informacao_Para_Assinatura_Documento_Do_Processo_Cuja_Solicitacao_Não_Esta_Ativo_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();


            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmControleAssinaturaID(9)
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComSituacaoValorID(ESituacao.CANCELADO)
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComAnexo(new Anexo())
                .ComDocumentoID(5)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .AdicionarDocumento(documento)

                .Criar();

            var controleAssinaturaTela = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmControleAssinaturaID(9)
                .Criar();

            controleAssinatura.Documento = documento;

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = Service.AtribuirInformacaoParaAssinaturaDeDocumento(processoID, controleAssinaturaTela, UsuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atribuir_Informacao_Para_Assinatura_Documento_Do_Processo_Cuja_Area_Da_Solicitacao_E_Diferente_Da_Area_Atual_Processo_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();


            var areaSolicitacao = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(5)
                .ComDescricao("Area Solicitação")
                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmControleAssinaturaID(9)
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComAreaCadastro(areaSolicitacao)
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComAnexo(new Anexo())
                .ComDocumentoID(5)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .AdicionarDocumento(documento)
                .Criar();

            documento.Processo = retornoProcesso;

            var controleAssinaturaTela = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmControleAssinaturaID(9)
                .Criar();

            controleAssinatura.Documento = documento;

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = Service.AtribuirInformacaoParaAssinaturaDeDocumento(processoID, controleAssinaturaTela, UsuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atribuir_Informacao_Para_Assinatura_Documento_Do_Sem_Informar_O_Texto_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmControleAssinaturaID(9)
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataAssinatura(DateTime.Now)
                .ComAreaCadastro(areaAtual)
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComAnexo(new Anexo())
                .ComDocumentoID(5)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .AdicionarDocumento(documento)
                .Criar();

            documento.Processo = retornoProcesso;

            var controleAssinaturaTela = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmControleAssinaturaID(9)
                .Criar();

            controleAssinatura.Documento = documento;

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = Service.AtribuirInformacaoParaAssinaturaDeDocumento(processoID, controleAssinaturaTela, UsuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atribuir_Informacao_Para_Assinatura_Documento_Com_O_Mesmo_Texto_Ja_Atribuido_Retornar_Quebra_De_Regra()
        {
            int processoID = 1;
            string texto = "teste";

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmControleAssinaturaID(9)
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComDataAssinatura(DateTime.Now)
                .ComAreaCadastro(areaAtual)
                .ComInformacaoAssinatura(texto)
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComAnexo(new Anexo())
                .ComDocumentoID(5)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .AdicionarDocumento(documento)
                .Criar();

            documento.Processo = retornoProcesso;

            var controleAssinaturaTela = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmControleAssinaturaID(9)
                .ComInformacaoAssinatura(texto)
                .Criar();

            controleAssinatura.Documento = documento;

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = Service.AtribuirInformacaoParaAssinaturaDeDocumento(processoID, controleAssinaturaTela, UsuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atribuir_Informacao_Para_Assinatura_Documento_Do_Processo_Que_Atenda_A_Todas_Regras_De_Negócio_Retornar_Sucesso()
        {
            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmControleAssinaturaID(9)
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComAreaCadastro(areaAtual)
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComAnexo(new Anexo())
                .ComDocumentoID(5)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .AdicionarDocumento(documento)
                .Criar();

            documento.Processo = retornoProcesso;

            var controleAssinaturaTela = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmControleAssinaturaID(9)
                .ComInformacaoAssinatura("Teste")
                .Criar();

            controleAssinatura.Documento = documento;

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = Service.AtribuirInformacaoParaAssinaturaDeDocumento(processoID, controleAssinaturaTela, UsuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atribuir_Informacao_Para_Assinatura_Documento_Verificar_Se_Os_Campos_Foram_Atualizados_Com_Sucesso()
        {
            int processoID = 1;
            var texto = "teste";


            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmControleAssinaturaID(9)
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComAreaCadastro(areaAtual)
                .Criar();

            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComAnexo(new Anexo())
                .ComDocumentoID(5)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .AdicionarDocumento(documento)
                .Criar();

            documento.Processo = retornoProcesso;

            var controleAssinaturaTela = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmControleAssinaturaID(9)
                .ComInformacaoAssinatura(texto)
                .Criar();

            controleAssinatura.Documento = documento;

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = Service.AtribuirInformacaoParaAssinaturaDeDocumento(processoID, controleAssinaturaTela, UsuarioLogado);

            var retorno = processo.Documentos.Last().Assinaturas.Last();

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());

            //Usuario Atualização
            Assert.AreEqual(UsuarioLogado.UsuarioID,retorno.UsuarioAtualizacaoID);

            //Data Atualização
            Assert.True(retorno.DataAtualizacao.HasValue);

            //Situação InformacaoAssinatura
            Assert.AreEqual(texto, retorno.InformacaoAssinatura);

        }
    }
}