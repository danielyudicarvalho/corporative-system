namespace Test.Logic.Modules.Service.Processo.Administrativo.Documento
{
    using Builders.Administracao;
    using Builders.Cadastro.Arquivo.Documento;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public class AnexarDocumentoProcessoAdministrativoTest : BaseDocumentoProcessoAdministrativoTest
    {
        private const string NomeBanco = "bdTeste";

        [Test]
        public void Informado_Um_ProcessoAdministrativoID_Não_Cadastrado_No_Banco_De_Dados_Ao_Anexar_Retornar_Quebra_De_Regra()
        {

            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(0)
                .Criar();

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var processo = Service.AnexarDocumento(documentoAnexo, NomeBanco, UsuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Informando_Um_DocumentoID_Não_Cadastrado_No_Banco_De_Dados_Ao_Anexar_Retornar_Quebra_De_Regra()
        {

            int processoID = 1;

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComNumeroProtocolo("201865656565")
                .Criar();
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);


            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComDocumentoID(0)
                .Criar();

            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var processo = Service.AnexarDocumento(documentoAnexo, NomeBanco, UsuarioLogado);
            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Anexar_Um_Novo_Documento_Ao_Processo_Que_Não_Esta_Ativo_Retornar_Quebra_De_Regra()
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

            var documento = DocumentoBuilder.CriarUmNovoDocumento()
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .ComDocumentoID(1)
                .Criar();

            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(documento);

            var processo = Service.AnexarDocumento(documentoAnexo, NomeBanco, UsuarioLogado);
            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Anexar_Um_Novo_Documento_Ao_Processo_Cujo_O_Usuario_Não_Pertence_A_Area_Atual_Retornar_Quebra_De_Regra()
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

            var documento = DocumentoBuilder.CriarUmNovoDocumento()
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .ComDocumentoID(1)
                .Criar();

            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(documento);

            var processo = Service.AnexarDocumento(documentoAnexo, NomeBanco, UsuarioLogado);
            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Anexar_Um_Novo_Documento_Ao_Processo_Que_Ainda_Não_Foi_Recebido_Retornar_Quebra_De_Regra()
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

            var documento = DocumentoBuilder.CriarUmNovoDocumento()
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .ComDocumentoID(1)
                .Criar();

            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(documento);

            var processo = Service.AnexarDocumento(documentoAnexo, NomeBanco, UsuarioLogado);
            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Anexar_Um_Novo_Documento_Ao_Processo_Restrito_Que_O_Usuario_Logado_Não_Esta_No_Nivel_De_Acesso_Retornar_Quebra_De_Regra()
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

            var documento = DocumentoBuilder.CriarUmNovoDocumento()
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .ComDocumentoID(1)
                .Criar();

            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(documento);

            var processo = Service.AnexarDocumento(documentoAnexo, NomeBanco, UsuarioLogado);
            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Anexar_Um_Novo_Documento_Ao_Processo_Restrito_Cujo_Nome_Do_Documento_Não_Foi_Informado_Retornar_Quebra_De_Regra()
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


            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarNivelAcesso(nivelAcesso)
                .Criar();
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);


            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComDocumentoID(1)
                .Criar();

            var documento = DocumentoBuilder.CriarUmNovoDocumento()
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .ComDocumentoID(1)
                .Criar();

            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(documento);

            var processo = Service.AnexarDocumento(documentoAnexo, NomeBanco, UsuarioLogado);
            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Anexar_Um_Novo_Documento_Ao_Processo_Sem_Informar_Anexo_Retornar_Quebra_De_Regra()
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
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .Criar();
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);


            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComDocumentoID(1)
                .ComTitulo("Teste")
                .Criar();

            var documento = DocumentoBuilder.CriarUmNovoDocumento()
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .ComDocumentoID(1)
                .Criar();

            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(documento);

            var processo = Service.AnexarDocumento(documentoAnexo, NomeBanco, UsuarioLogado);
            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Anexar_Um_Novo_Documento_Ao_Processo_Sem_Informar_Metadados_Retornar_Quebra_De_Regra()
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
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .Criar();
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);


            var anexo = new Anexo { Arquivo = new byte[1] };

            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComDocumentoID(1)
                .ComTitulo("Teste")
                .ComAnexo(anexo)
                .Criar();


            var metadado = MetadadoBuilder.CriarUmNovoMetadado()
                .ComDescricao("Teste")
                .ComTipoMetaDado(ETipoMetadado.Data)
                .EhObrigatorio()
                .Criar();

            var documento = DocumentoBuilder.CriarUmNovoDocumento()
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .ComDocumentoID(1)
                .AdicionarMetadadao(metadado)
                .Criar();

            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(documento);

            var processo = Service.AnexarDocumento(documentoAnexo, NomeBanco, UsuarioLogado);
            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Anexar_Um_Novo_Documento_Ao_Processo_E_Não_Informar_O_Valor_Referente_Ao_Tipo_Do_Metadado_Retornar_Quebra_De_Regra()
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
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .Criar();
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);


            var anexo = new Anexo { Arquivo = new byte[1] };

            var metadado = MetadadoBuilder.CriarUmNovoMetadado()
                .ComMetadadoID(1)
                .ComDescricao("Teste")
                .ComTipoMetaDado(ETipoMetadado.Data)
                .Criar();

            var documento = DocumentoBuilder.CriarUmNovoDocumento()
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .ComDocumentoID(1)
                .AdicionarMetadadao(metadado)
                .Criar();

            var metadadoDocumento = ProcessoAdmDocumentoMetadadoBuilder.CriarUmNovoProcessoAdmDocumentoMetadadoBuilder()
                .ComMetadadoID(1)
                .Criar();

            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComDocumentoID(1)
                .ComTitulo("Teste")
                .ComAnexo(anexo)
                .AdicionarMetadado(metadadoDocumento)
                .Criar();


            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(documento);

            var processo = Service.AnexarDocumento(documentoAnexo, NomeBanco, UsuarioLogado);
            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Anexar_Um_Novo_Documento_Ao_Processo_E_Não_Informar_Todos_Metadados_Obrigatorios_Retornar_Quebra_De_Regra()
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
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .Criar();
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);


            var anexo = new Anexo { Arquivo = new byte[1] };

            var metadado = MetadadoBuilder.CriarUmNovoMetadado()
                .ComMetadadoID(1)
                .ComDescricao("Teste")
                .ComTipoMetaDado(ETipoMetadado.Data)
                .EhObrigatorio()
                .Criar();

            var metadado2 = MetadadoBuilder.CriarUmNovoMetadado()
                .ComMetadadoID(2)
                .ComDescricao("Teste")
                .ComTipoMetaDado(ETipoMetadado.Decimal)
                .EhObrigatorio()
                .Criar();


            var documento = DocumentoBuilder.CriarUmNovoDocumento()
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .ComDocumentoID(1)
                .AdicionarMetadadao(metadado)
                .AdicionarMetadadao(metadado2)
                .Criar();

            var metadadoDocumento = ProcessoAdmDocumentoMetadadoBuilder.CriarUmNovoProcessoAdmDocumentoMetadadoBuilder()
                .ComMetadadoID(1)
                .ComData(DateTime.Now)
                .Criar();

            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComDocumentoID(1)
                .ComTitulo("Teste")
                .ComAnexo(anexo)
                .AdicionarMetadado(metadadoDocumento)
                .Criar();


            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(documento);

            var processo = Service.AnexarDocumento(documentoAnexo, NomeBanco, UsuarioLogado);
            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }
        [Test]
        public void Ao_Anexar_Um_Novo_Documento_Ao_Processo_E_O_Documento_Selecionado_Nao_Possuir_Metadados_Obrigatorios_Retornar_Quebra_De_Regra()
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
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .Criar();
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);


            var anexo = new Anexo { Arquivo = new byte[1], SumarioAnexo = new SumarioAnexo { SumarioAnexoID = 21 } };

            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComDocumentoID(1)
                .ComTitulo("Teste")
                .ComAnexo(anexo)
                .AdicionarMetadado(ProcessoAdmDocumentoMetadadoBuilder.CriarUmNovoProcessoAdmDocumentoMetadadoBuilder()
                    .ComMetadadoID(1)
                    .ComData(DateTime.Now)
                    .Criar())
                .AdicionarMetadado(ProcessoAdmDocumentoMetadadoBuilder.CriarUmNovoProcessoAdmDocumentoMetadadoBuilder()
                    .ComMetadadoID(2)
                    .ComDecimal(15.5m)
                    .Criar())
                .Criar();


            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(DocumentoBuilder.CriarUmNovoDocumento()
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .ComDocumentoID(1)
                .AdicionarMetadadao(MetadadoBuilder.CriarUmNovoMetadado()
                    .ComMetadadoID(1)
                    .ComDescricao("Teste")
                    .ComTipoMetaDado(ETipoMetadado.Data)

                    .Criar())
                .AdicionarMetadadao(MetadadoBuilder.CriarUmNovoMetadado()
                    .ComMetadadoID(2)
                    .ComDescricao("Teste")
                    .ComTipoMetaDado(ETipoMetadado.Decimal)
                    .Criar())
                .Criar());
            ProcessoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            AnexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var processo = Service.AnexarDocumento(documentoAnexo, NomeBanco, UsuarioLogado);
            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Anexar_Um_Novo_Documento_Ao_Processo_E_Informar_Todos_Metadados_Obrigatorios_Retornar_Sucesso()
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
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .Criar();
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);


            var anexo = new Anexo { Arquivo = new byte[1], SumarioAnexo = new SumarioAnexo { SumarioAnexoID = 21 } };

            var metadado = MetadadoBuilder.CriarUmNovoMetadado()
                .ComMetadadoID(1)
                .ComDescricao("Teste")
                .ComTipoMetaDado(ETipoMetadado.Data)
                .EhObrigatorio()
                .Criar();

            var metadado2 = MetadadoBuilder.CriarUmNovoMetadado()
                .ComMetadadoID(2)
                .ComDescricao("Teste")
                .ComTipoMetaDado(ETipoMetadado.Decimal)
                .EhObrigatorio()
                .Criar();


            var documento = DocumentoBuilder.CriarUmNovoDocumento()
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .ComDocumentoID(1)
                .AdicionarMetadadao(metadado)
                .AdicionarMetadadao(metadado2)
                .Criar();

            var metadadoDocumento = ProcessoAdmDocumentoMetadadoBuilder.CriarUmNovoProcessoAdmDocumentoMetadadoBuilder()
                .ComMetadadoID(1)
                .ComData(DateTime.Now)
                .Criar();

            var metadadoDocumento2 = ProcessoAdmDocumentoMetadadoBuilder.CriarUmNovoProcessoAdmDocumentoMetadadoBuilder()
                .ComMetadadoID(2)
                .ComDecimal(15.5m)
                .Criar();

            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComDocumentoID(1)
                .ComTitulo("Teste")
                .ComAnexo(anexo)
                .AdicionarMetadado(metadadoDocumento)
                .AdicionarMetadado(metadadoDocumento2)
                .Criar();


            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(documento);
            ProcessoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            AnexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var processo = Service.AnexarDocumento(documentoAnexo, NomeBanco, UsuarioLogado);
            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Anexar_Um_Documento_E_O_Processo_Nao_Possuir_Volume_O_Documento_Nao_Deve_Ser_Vinculado_Ao_Volume()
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
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .Criar();
            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);


            var anexo = new Anexo { Arquivo = new byte[1], SumarioAnexo = new SumarioAnexo { SumarioAnexoID = 21 } };

            var metadado = MetadadoBuilder.CriarUmNovoMetadado()
                .ComMetadadoID(1)
                .ComDescricao("Teste")
                .ComTipoMetaDado(ETipoMetadado.Data)
                .EhObrigatorio()
                .Criar();

            var metadado2 = MetadadoBuilder.CriarUmNovoMetadado()
                .ComMetadadoID(2)
                .ComDescricao("Teste")
                .ComTipoMetaDado(ETipoMetadado.Decimal)
                .EhObrigatorio()
                .Criar();


            var documento = DocumentoBuilder.CriarUmNovoDocumento()
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .ComDocumentoID(1)
                .AdicionarMetadadao(metadado)
                .AdicionarMetadadao(metadado2)
                .Criar();

            var metadadoDocumento = ProcessoAdmDocumentoMetadadoBuilder.CriarUmNovoProcessoAdmDocumentoMetadadoBuilder()
                .ComMetadadoID(1)
                .ComData(DateTime.Now)
                .Criar();

            var metadadoDocumento2 = ProcessoAdmDocumentoMetadadoBuilder.CriarUmNovoProcessoAdmDocumentoMetadadoBuilder()
                .ComMetadadoID(2)
                .ComDecimal(15.5m)
                .Criar();

            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComDocumentoID(1)
                .ComTitulo("Teste")
                .ComAnexo(anexo)
                .AdicionarMetadado(metadadoDocumento)
                .AdicionarMetadado(metadadoDocumento2)
                .Criar();


            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(documento);
            ProcessoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            AnexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var processo = Service.AnexarDocumento(documentoAnexo, NomeBanco, UsuarioLogado);
            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.False(retornoProcesso.Volumes.Any());

        }

        [Test]
        public void Ao_Anexar_Um_Documento_E_O_Processo_Possuir_Volume_O_Documento_Deve_Ser_Vinculado_Ao_Volume()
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

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .Criar();

            retornoProcesso.Volumes.Add(voloume);

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var anexo = new Anexo { Arquivo = new byte[1], SumarioAnexo = new SumarioAnexo { SumarioAnexoID = 21 } };

            var metadado = MetadadoBuilder.CriarUmNovoMetadado()
                .ComMetadadoID(1)
                .ComDescricao("Teste")
                .ComTipoMetaDado(ETipoMetadado.Data)
                .EhObrigatorio()
                .Criar();

            var metadado2 = MetadadoBuilder.CriarUmNovoMetadado()
                .ComMetadadoID(2)
                .ComDescricao("Teste")
                .ComTipoMetaDado(ETipoMetadado.Decimal)
                .EhObrigatorio()
                .Criar();


            var documento = DocumentoBuilder.CriarUmNovoDocumento()
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .ComDocumentoID(1)
                .AdicionarMetadadao(metadado)
                .AdicionarMetadadao(metadado2)
                .Criar();

            var metadadoDocumento = ProcessoAdmDocumentoMetadadoBuilder.CriarUmNovoProcessoAdmDocumentoMetadadoBuilder()
                .ComMetadadoID(1)
                .ComData(DateTime.Now)
                .Criar();

            var metadadoDocumento2 = ProcessoAdmDocumentoMetadadoBuilder.CriarUmNovoProcessoAdmDocumentoMetadadoBuilder()
                .ComMetadadoID(2)
                .ComDecimal(15.5m)
                .Criar();

            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComDocumentoID(1)
                .ComTitulo("Teste")
                .ComAnexo(anexo)
                .AdicionarMetadado(metadadoDocumento)
                .AdicionarMetadado(metadadoDocumento2)
                .Criar();


            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(documento);
            ProcessoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            AnexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var processo = Service.AnexarDocumento(documentoAnexo, NomeBanco, UsuarioLogado);


            Assert.True(processo.EhValido,processo.ObterMensagensPorExtenso());
            Assert.True(processo.Volumes.Any(x => x.Documentos.Any()));

        }

        [Test]
        public void Ao_Anexar_Um_Documento_E_O_Processo_Possuir_Volume_Com_Maximo_De_Documentos_Vinculados_O_Documento_Finalizado_Deve_Ser_Vinculado_Ao_Novo_Volume()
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

            var retornoProcesso = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioRecebimentoAtualID(5)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .Criar();

            for (int i = 0; i < retornoProcesso.QuantidadeDeDocumentosPorVolume; i++)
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

                retornoProcesso.Documentos.Add(doc);
                voloume.Documentos.Add(doc);
            }
            retornoProcesso.Volumes.Add(voloume);

            ProcessoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var anexo = new Anexo { Arquivo = new byte[1], SumarioAnexo = new SumarioAnexo { SumarioAnexoID = 21 } };

            var metadado = MetadadoBuilder.CriarUmNovoMetadado()
                .ComMetadadoID(1)
                .ComDescricao("Teste")
                .ComTipoMetaDado(ETipoMetadado.Data)
                .EhObrigatorio()
                .Criar();

            var metadado2 = MetadadoBuilder.CriarUmNovoMetadado()
                .ComMetadadoID(2)
                .ComDescricao("Teste")
                .ComTipoMetaDado(ETipoMetadado.Decimal)
                .EhObrigatorio()
                .Criar();


            var documento = DocumentoBuilder.CriarUmNovoDocumento()
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .ComDocumentoID(1)
                .AdicionarMetadadao(metadado)
                .AdicionarMetadadao(metadado2)
                .Criar();

            var metadadoDocumento = ProcessoAdmDocumentoMetadadoBuilder.CriarUmNovoProcessoAdmDocumentoMetadadoBuilder()
                .ComMetadadoID(1)
                .ComData(DateTime.Now)
                .Criar();

            var metadadoDocumento2 = ProcessoAdmDocumentoMetadadoBuilder.CriarUmNovoProcessoAdmDocumentoMetadadoBuilder()
                .ComMetadadoID(2)
                .ComDecimal(15.5m)
                .Criar();

            var documentoAnexo = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdministrativoID(processoID)
                .ComDocumentoID(1)
                .ComTitulo("Teste")
                .ComAnexo(anexo)
                .AdicionarMetadado(metadadoDocumento)
                .AdicionarMetadado(metadadoDocumento2)
                .Criar();


            DocumentoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(documento);
            ProcessoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            AnexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var processo = Service.AnexarDocumento(documentoAnexo, NomeBanco, UsuarioLogado);


            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());

            Assert.True(retornoProcesso.Volumes.Any(x => x.Ordem == 2 && x.Documentos.Any(c => c.DocumentoID == 1)));

        }
    }
}
