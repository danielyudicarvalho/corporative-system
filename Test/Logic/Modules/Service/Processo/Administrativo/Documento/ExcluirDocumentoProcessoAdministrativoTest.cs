using Commons.Util;

namespace Test.Logic.Modules.Service.Processo.Administrativo.Documento
{
    using Builders.Administracao;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public class ExcluirDocumentoProcessoAdministrativoTest : BaseDocumentoProcessoAdministrativoTest
    {
        [Test]
        public void Informado_Um_ProcessoAdministrativoID_Não_Cadastrado_No_Banco_De_Dados_Ao_Excluir_Documento_Retornar_Quebra_De_Regra()
        {

            var documento = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(0)
                .Criar();

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var processo = Service.ExcluirDocumento(documento, UsuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Informando_Um_DocumentoID_Não_Cadastrado_No_Banco_De_Dados_Ao_Excluir_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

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


            var documento = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComDocumentoID(0)
                .Criar();

            var processo = Service.ExcluirDocumento(documento, UsuarioLogado);
            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Excluir_Um_Documento_Do_Processo_Que_Não_Esta_Ativo_Retornar_Quebra_De_Regra()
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
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);


            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComDocumentoID(1)
                .Criar();

        

            var processo = Service.ExcluirDocumento(documentoAnexo, UsuarioLogado);
            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Excluir_Um_Documento_Do_Processo_Cujo_O_Usuario_Não_Pertence_A_Area_Atual_Retornar_Quebra_De_Regra()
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
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);


            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComDocumentoID(1)
                .Criar();
        

            var processo = Service.ExcluirDocumento(documentoAnexo, UsuarioLogado);
            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Excluir_Um_Documento_Do_Processo_Que_Ainda_Não_Foi_Recebido_Retornar_Quebra_De_Regra()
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
                .Criar();
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);


            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComDocumentoID(1)
                .Criar();

            var processo = Service.ExcluirDocumento(documentoAnexo, UsuarioLogado);
            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Excluir_Um_Documento_Do_Processo_Restrito_Que_O_Usuario_Logado_Não_Esta_No_Nivel_De_Acesso_Retornar_Quebra_De_Regra()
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
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .Criar();
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);


            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComDocumentoID(1)
                .Criar();
       

            var processo = Service.ExcluirDocumento(documentoAnexo, UsuarioLogado);
            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Excluir_Um_Documento_Do_Processo_Restrito_Cujo_A_Area_Atual_Não_Eh_Igual_A_Area_Do_Cadastro_Do_Documento_Retornar_Quebra_De_Regra()
        {
            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var areaDocumento = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(4)
                .ComDescricao("Globo")
                .Criar();


            var nivelAcesso = ProcessoAdmNivelAcessoBuilder.CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(99)
                .ComSituacao(ESituacao.ATIVO)
                .ComProcessoAdministrativoID(processoID)
                .Criar();


            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComProcessoAdmDocumentoID(5)
                .ComDocumentoID(1)
                .ComAreaCadastro(areaDocumento)
                .Criar();


            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarNivelAcesso(nivelAcesso)
                .AdicionarDocumento(documentoAnexo)
                .Criar();

            documentoAnexo.Processo = retornoProcesso;

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            

            var processo = Service.ExcluirDocumento(documentoAnexo, UsuarioLogado);
            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Excluir_Um_Documento_Do_Processo_Restrito_Cujo_o_Documento_Ja_Esta_Com_A_Situação_Excluido_Retornar_Mensagem_Informativa()
        {
            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();


            var nivelAcesso = ProcessoAdmNivelAcessoBuilder.CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(99)
                .ComSituacao(ESituacao.ATIVO)
                .ComProcessoAdministrativoID(processoID)
                .Criar();


            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComProcessoAdmDocumentoID(5)
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoProcessoAdmDocumento.EXCLUÍDO)
                .ComAreaCadastro(areaAtual)
                .Criar();


            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarNivelAcesso(nivelAcesso)
                .AdicionarDocumento(documentoAnexo)
                .Criar();

            documentoAnexo.Processo = retornoProcesso;

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);


            var processo = Service.ExcluirDocumento(documentoAnexo, UsuarioLogado);
            Assert.True(processo.ContemMensagensDoTipo(ETipoMensagem.INFORMATIVO), processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Excluir_Um_Documento_Do_Processo_Que_Atenda_Todas_As_Regras_De_Negócio_Retornar_Sucesso()
        {
            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();


            var nivelAcesso = ProcessoAdmNivelAcessoBuilder.CriarUmProcessoAdmNivelAcesso()
                .ComUsuarioID(99)
                .ComSituacao(ESituacao.ATIVO)
                .ComProcessoAdministrativoID(processoID)
                .Criar();


            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComProcessoAdmDocumentoID(5)
                .ComDocumentoID(1)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComAreaCadastro(areaAtual)
                .Criar();


            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarNivelAcesso(nivelAcesso)
                .AdicionarDocumento(documentoAnexo)
                .Criar();

            documentoAnexo.Processo = retornoProcesso;

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);


            var processo = Service.ExcluirDocumento(documentoAnexo, UsuarioLogado);
            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());

        }
    }
}
