namespace Test.Logic.Modules.Service.Processo.Administrativo.Documento
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class NovoDocumentoProcessoAdministrativoTest : BaseDocumentoProcessoAdministrativoTest
    {
        [Test]
        public void Dado_Um_Processo_Que_Não_Esteja_Na_Base_De_Dados_Não_Deve_Permitir_Criar_Documento()
        {
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAdministrativo = Service.NovoDocumento(DocumentoTela(), UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Não_Esteja_Ativo_Não_Deve_Permitir_Criar_Documento()
        {
            var area = AreaBuilder
               .CriarUmaNovaArea()
               .ComAreaID(UsuarioLogado.PessoaAreas.Last().AreaID)
               .ComDescricao("Área")
               .Criar();
            var processoAdministrativoNaoAtivo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.INTERROMPIDO)
                .ComAreaAtual(area)
                .Criar();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativoNaoAtivo);
            var documento = DocumentoTela();

            documento = Service.NovoDocumento(documento, UsuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Em_Que_O_Usuário_Não_Tenha_Recebido_O_Processo_Não_Deve_Permitir_Criar_Documento()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            processoAdministrativo.UsuarioRecebimentoAtualID = null;
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoTela();

            documento = Service.NovoDocumento(documento, UsuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_A_Área_Atual_Não_Esteja_Nas_Áreas_Do_Usuário_Logado_Não_Deve_Permitir_Criar_Documento()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            processoAdministrativo.AreaAtualID = UsuarioLogado.PessoaAreas.First().AreaID + 1;
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoTela();

            documento = Service.NovoDocumento(documento, UsuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Restrito_Que_O_Usuário_Logado_Não_Esteja_No_Nível_De_Acesso_Não_Deve_Permitir_Criar_Documento()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            processoAdministrativo.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoTela();

            documento = Service.NovoDocumento(documento, UsuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Restrito_Que_O_Usuário_Logado_Não_Esteja_No_Nível_De_Acesso_Como_Ativo_Não_Deve_Permitir_Criar_Documento()
        {
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComSituacao(ESituacao.CANCELADO)
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .Criar();
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            processoAdministrativo.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;
            processoAdministrativo.NivelAcessos.Add(nivelAcesso);
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoTela();

            documento = Service.NovoDocumento(documento, UsuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Documento_Sem_Título_Não_Deve_Permitir_Criar_Documento()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoTela();
            documento.Titulo = null;

            documento = Service.NovoDocumento(documento, UsuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Documento_Sem_Texto_Não_Deve_Permitir_Criar_Documento()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoTela();
            documento.Texto = null;

            documento = Service.NovoDocumento(documento, UsuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Inclusão_De_Documento_Realizada_À_Área_De_Cadastro_Do_Documento_Deve_Corresponder_À_Área_Atual_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoTela();

            documento = Service.NovoDocumento(documento, UsuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Documentos.Last().AreaCadastroID, processoAdministrativo.AreaAtualID);
        }

        [Test]
        public void Dada_Uma_Inclusão_De_Documento_Realizada_A_Situação_Do_Documento_Deve_Ser_Pendente()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoTela();

            documento = Service.NovoDocumento(documento, UsuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Documentos.Last().SituacaoValorID, ESituacaoProcessoAdmDocumento.PENDENTE);
        }

        [Test]
        public void Dada_Uma_Inclusão_De_Documento_Realizada_A_Data_De_Cadastro_Do_Documento_Deve_Ser_O_Dia_De_Hoje()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoTela();

            documento = Service.NovoDocumento(documento, UsuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Documentos.Last().DataCadastro.Date, Today);
        }

        [Test]
        public void Dada_Uma_Inclusão_De_Documento_Realizada_O_Usuário_De_Cadastro_Do_Documento_Deve_Ser_O_Usuário_Logado()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoTela();

            documento = Service.NovoDocumento(documento, UsuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Documentos.Last().UsuarioCadastroID, UsuarioLogado.UsuarioID);
        }

        [Test]
        public void Dada_Uma_Inclusão_De_Documento_Realizada_A_Data_De_Atualização_Do_Processo_Deve_Estar_Preenchida()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoTela();
            documento.ProcessoAdmDocumentoID = 1;

            documento = Service.NovoDocumento(documento, UsuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.DataAtualizacao.HasValue);
        }

        [Test]
        public void Dada_Uma_Inclusão_De_Documento_Realizada_A_Data_De_Atualização_Do_Processo_Deve_Ser_O_Dia_De_Hoje()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoTela();
            documento.ProcessoAdmDocumentoID = 1;

            documento = Service.NovoDocumento(documento, UsuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.DataAtualizacao.HasValue);
            Assert.AreEqual(processoAdministrativo.DataAtualizacao.Value.Date, Today);
        }

        [Test]
        public void Dada_Uma_Inclusão_De_Documento_Realizada_O_Usuário_De_Atualização_Do_Processo_Deve_Estar_Preenchido()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoTela();
            documento.ProcessoAdmDocumentoID = 1;

            documento = Service.NovoDocumento(documento, UsuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.UsuarioAtualizacaoID.HasValue);
        }

        [Test]
        public void Dada_Uma_Inclusão_De_Documento_Realizada_O_Usuário_De_Atualização_Do_Processo_Deve_Ser_O_Usuário_Logado()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoTela();
            documento.ProcessoAdmDocumentoID = 1;

            documento = Service.NovoDocumento(documento, UsuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.UsuarioAtualizacaoID, UsuarioLogado.UsuarioID);
        }

        [Test]
        public void Ao_Incluir_Um_Novo_Documento_O_Codigo_Verificador_Deve_Estar_Preenchido()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoTela();
            documento.ProcessoAdmDocumentoID = 1;

            documento = Service.NovoDocumento(documento, UsuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(!string.IsNullOrEmpty(documento.CodigoVerificador));
        }

        private ProcessoAdmDocumento DocumentoTela()
        {
            return ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComTitulo("Titulo titulo")
                .ComTexto("Texto texto")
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
                .Criar();
            return ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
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