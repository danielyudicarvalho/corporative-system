namespace Test.Logic.Modules.Service.Processo.Administrativo.Documento
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using Test.Logic.Builders.Cadastro.Arquivo;
    using Test.Logic.Builders.Cadastro.Arquivo.Documento;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class AnexarDocumentoEmDocumentoPendenteProcessoAdministrativoTest : BaseDocumentoProcessoAdministrativoTest
    {

        private const string nomeDoBanco = "testeDB";

        [Test]
        public void Ao_Anexar_Um_Documento_Em_Documento_Existente_Cujo_Processo_Não_Esteja_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAdministrativo = Service.AnexarEmDocumentoPendente(DocumentoView(), nomeDoBanco, UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Anexar_Um_Documento_Em_Documento_Existente_Cujo_Documento_Não_Esteja_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterProcessoAdministrativoValido());

            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var processoAdministrativo = Service.AnexarEmDocumentoPendente(DocumentoView(), nomeDoBanco, UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Anexar_Um_Documento_Em_Documento_Existente_E_Nao_For_Possivel_Inserir_O_Anexo_Retornar_Quebra_De_Regra()
        {
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterProcessoAdministrativoValido());
            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento());
            AnexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var doc = DocumentoView();
            doc.Anexo.EhValido = false;

            var processoAdministrativo = Service.AnexarEmDocumentoPendente(doc, nomeDoBanco, UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Anexar_Um_Documento_Em_Documento_Existente_E_O_Processo_Adm_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var processoAdm = ObterProcessoAdministrativoValido();
            processoAdm.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;

            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdm);
            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento());
            AnexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var processoAdministrativo = Service.AnexarEmDocumentoPendente(DocumentoView(), nomeDoBanco, UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Anexar_Um_Documento_Em_Documento_Existente_E_O_Usuario_Logado_Nao_Pertencer_A_Area_Atual_Do_Processo_Adm_Retornar_Quebra_De_Regra()
        {
            var processoAdm = ObterProcessoAdministrativoValido();
            processoAdm.AreaAtualID = EArea.COLÉGIO_DE_ENTIDADES_DE_CLASSE_REGIONAIS.ToInt32();

            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdm);
            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento());
            AnexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var processoAdministrativo = Service.AnexarEmDocumentoPendente(DocumentoView(), nomeDoBanco, UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Anexar_Um_Documento_Em_Documento_Existente_E_O_Processo_Adm_Nao_Foi_Recebido_Retornar_Quebra_De_Regra()
        {
            var processoAdm = ObterProcessoAdministrativoValido();
            processoAdm.UsuarioRecebimentoAtualID = null;

            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdm);
            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento());
            AnexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var processoAdministrativo = Service.AnexarEmDocumentoPendente(DocumentoView(), nomeDoBanco, UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Anexar_Um_Documento_Em_Documento_Existente_E_O_Usuario_Logado_Nao_Esta_No_Controle_De_Acesso_Do_Processo_Adm_Restrito_Retornar_Quebra_De_Regra()
        {
            var processoAdm = ObterProcessoAdministrativoValido();
            processoAdm.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;

            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdm);
            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento());
            AnexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var processoAdministrativo = Service.AnexarEmDocumentoPendente(DocumentoView(), nomeDoBanco, UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Anexar_Um_Documento_Em_Documento_Existente_E_O_Documento_Existente_Nao_For_Encontrado_Retornar_Quebra_De_Regra()
        {
            var processoAdm = ObterProcessoAdministrativoValido();

            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdm);
            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento());
            AnexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var doc = DocumentoView();
            doc.ProcessoAdmDocumentoID = 66;

            var processoAdministrativo = Service.AnexarEmDocumentoPendente(doc, nomeDoBanco, UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Anexar_Um_Documento_Em_Documento_Existente_E_O_Documento_Existente_Nao_Esta_Pendente_Retornar_Quebra_De_Regra()
        {
            var processoAdm = ObterProcessoAdministrativoValido();
            processoAdm.Documentos.First().SituacaoValorID = ESituacaoProcessoAdmDocumento.ATIVO;

            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdm);
            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento());
            AnexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var processoAdministrativo = Service.AnexarEmDocumentoPendente(DocumentoView(), nomeDoBanco, UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Anexar_Um_Documento_Em_Documento_Existente_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var processoAdm = ObterProcessoAdministrativoValido();

            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdm);
            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento());
            AnexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var processoAdministrativo = Service.AnexarEmDocumentoPendente(DocumentoView(), nomeDoBanco, UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Anexar_Um_Documento_Em_Documento_Existente_A_Situacao_Do_Mesmo_Deve_Ser_Ativo()
        {
            var processoAdm = ObterProcessoAdministrativoValido();

            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdm);
            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento());
            AnexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var processoAdministrativo = Service.AnexarEmDocumentoPendente(DocumentoView(), nomeDoBanco, UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAdmDocumento.ATIVO, processoAdministrativo.Documentos.Last().SituacaoValorID);
        }

        [Test]
        public void Ao_Anexar_Um_Documento_Em_Documento_Existente_O_Mesmo_Deve_Possuir_Codigo_Verificador()
        {
            var processoAdm = ObterProcessoAdministrativoValido();

            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdm);
            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento());
            AnexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var processoAdministrativo = Service.AnexarEmDocumentoPendente(DocumentoView(), nomeDoBanco, UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(!string.IsNullOrEmpty(processoAdministrativo.Documentos.Last().CodigoVerificador));
        }


        [Test]
        public void Ao_Anexar_Um_Documento_Em_Documento_Existente_O_Titulo_Deve_Corresponder_Ao_Informado()
        {
            var processoAdm = ObterProcessoAdministrativoValido();

            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdm);
            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento());
            AnexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var processoAdministrativo = Service.AnexarEmDocumentoPendente(DocumentoView(), nomeDoBanco, UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(DocumentoView().Titulo, processoAdministrativo.Documentos.Last().Titulo);
        }

        [Test]
        public void Ao_Anexar_Um_Documento_Em_Documento_Existente_O_DocumentoID_Deve_Corresponder_Ao_Informado()
        {
            var processoAdm = ObterProcessoAdministrativoValido();

            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdm);
            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento());
            AnexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var processoAdministrativo = Service.AnexarEmDocumentoPendente(DocumentoView(), nomeDoBanco, UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(DocumentoView().DocumentoID, processoAdministrativo.Documentos.Last().DocumentoID);
        }


        [Test]
        public void Ao_Anexar_Um_Documento_Em_Documento_Existente_O_Usuario_De_Atualizacao_E_Finalizacao_Deve_Corresponder_Ao_Logado()
        {
            var processoAdm = ObterProcessoAdministrativoValido();

            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdm);
            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento());
            AnexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var processoAdministrativo = Service.AnexarEmDocumentoPendente(DocumentoView(), nomeDoBanco, UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(UsuarioLogado.UsuarioID, processoAdministrativo.Documentos.Last().UsuarioAtualizacaoID);
            Assert.AreEqual(UsuarioLogado.UsuarioID, processoAdministrativo.Documentos.Last().UsuarioFinalizacaoID);
        }


        [Test]
        public void Ao_Anexar_Um_Documento_Em_Documento_Existente_A_Data_De_Atualizacao_E_Finalizacao_Deve_Corresponder_A_Atual()
        {
            var processoAdm = ObterProcessoAdministrativoValido();

            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdm);
            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento());
            AnexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var processoAdministrativo = Service.AnexarEmDocumentoPendente(DocumentoView(), nomeDoBanco, UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, processoAdministrativo.Documentos.Last().DataAtualizacao.Value.Date);
            Assert.AreEqual(Today, processoAdministrativo.Documentos.Last().DataFinalizacao.Value.Date);

        }


        [Test]
        public void Ao_Anexar_Um_Documento_Em_Documento_Existente_E_O_Processo_Nao_Possuir_Volume_O_Documento_Nao_Deve_Ser_Vinculado_Ao_Volume()
        {
            var processoAdm = ObterProcessoAdministrativoValido();

            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdm);
            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento());
            AnexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var processoAdministrativo = Service.AnexarEmDocumentoPendente(DocumentoView(), nomeDoBanco, UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.False(processoAdministrativo.Volumes.Any());

        }

        [Test]
        public void Ao_Anexar_Um_Documento_Em_Documento_Existente_E_O_Processo_Possuir_Volume_O_Documento_Deve_Ser_Vinculado_Ao_Volume()
        {
            var processoAdm = ObterProcessoAdministrativoValido();
            var voloume = ProcessoAdmVolumeBuilder.CriarUmNovoVolume()
                .ComDescricao("I")
                .ComOrdem(1)
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(88)
                .Criar();
            processoAdm.Volumes.Add(voloume);
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdm);
            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento());
            AnexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var processoAdministrativo = Service.AnexarEmDocumentoPendente(DocumentoView(), nomeDoBanco, UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.Volumes.Any(x => x.Documentos.Any()));

        }

        [Test]
        public void Ao_Anexar_Um_Documento_Em_Documento_Existente_E_O_Processo_Possuir_Volume_Com_Maximo_De_Documentos_Vinculados_O_Documento_Finalizado_Deve_Ser_Vinculado_Ao_Novo_Volume()
        {
            var processoAdm = ObterProcessoAdministrativoValido();
            var voloume = ProcessoAdmVolumeBuilder.CriarUmNovoVolume()
                .ComProcessoAdmVolumeID(5)
                .ComDescricao("I")
                .ComOrdem(1)
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(88)
                .Criar();

            for (int i = 0; i < processoAdm.QuantidadeDeDocumentosPorVolume; i++)
            {
                var doc = ProcessoAdmDocumentoBuilder
                    .CriarUmNovoProcessoAdmDocumento()
                    .ComProcessoAdmDocumentoID(2 + i)
                    .ComTexto("Texto")
                    .ComTitulo($"Titulo {i}")
                    .ComProcessoAdmVolumeID(voloume.ProcessoAdmVolumeID)
                    .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                    .ComAreaCadastro(AreaBuilder
                        .CriarUmaNovaArea()
                        .ComAreaID(UsuarioLogado.PessoaAreas.Last().AreaID)
                        .ComDescricao("Área Atual")
                        .Criar())
                    .Criar();

                processoAdm.Documentos.Add(doc);
                voloume.Documentos.Add(doc);
            }


            processoAdm.Volumes.Add(voloume);
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdm);
            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDocumento());
            AnexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var processoAdministrativo = Service.AnexarEmDocumentoPendente(DocumentoView(), nomeDoBanco, UsuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.Volumes.Any(x => x.Ordem == 2 && x.Documentos.Any(c => c.ProcessoAdmDocumentoID == 1)));

        }


        private Documento ObterDocumento()
        {
            return DocumentoBuilder.CriarUmNovoDocumento()
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .ComDocumentoID(1)
                .Automatico()
                .Criar();
        }

        private ProcessoAdmDocumento DocumentoView()
        {
            return ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1)
                .ComProcessoAdministrativoID(1)
                .ComDocumentoID(1)
                .ComTitulo("Titulo titulo")
                .ComAnexo(AnexoBuilder.CriarUmNovoAnexo()
                    .ComArquivo(new byte[5666])
                    .ComNomeArquivo("Teste.pdf")
                    .ComSumarioAnexo(SumarioAnexoBuilder.CriarUmNovoAnexo()
                        .ComSumarioAnexoID(1)
                        .Criar())
                    .Criar())
                .Criar();
        }
        private ProcessoAdministrativo ObterProcessoAdministrativoValido()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome("Usuário")
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(UsuarioLogado.PessoaAreas.Last().AreaID)
                .ComDescricao("Área Atual")
                .Criar();
            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1)
                .ComTexto("Texto")
                .ComTitulo("Titulo")
                .ComSituacao(ESituacaoProcessoAdmDocumento.PENDENTE)
                .ComAreaCadastro(areaAtual)
                .ComUsuarioCadastroID(66)
                .ComDataCadastro(Now.AddDays(-1))
                .Criar();
            return ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComAreaAtual(areaAtual)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioRecebimentoAtualID(UsuarioLogado.UsuarioID)
                .ComUsuarioAtualizacao(usuario)
                .AdicionarDocumento(documento)
                .Criar();
        }
    }
}