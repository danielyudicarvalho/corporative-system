using Test.Logic.Builders.Processo.AutoInfracao;

namespace Test.Logic.Modules.Service.Processo.Administrativo.Postagem
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Cadastro.Arquivo.Documento;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Entities.Processo.Administrativo.Postagem;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class ProcessoAdmPostagemInformarPublicacaoDiarioOficialServiceTest : BaseProcessoAdmPostagemServiceTest
    {
        private const string _nomeBancoArquivoAtivo = "NomeBancoArquivoAtivo";

        public ProcessoAdmPostagemInformarPublicacaoDiarioOficialServiceTest()
        {
            ConfigurarMockInformarPublicacaoDiarioOficial();
        }

        [Test]
        public void Dado_Um_Processo_Adm_Postagem_Que_Não_Tenha_Informado_O_Campo_ProcessoAdmPostagemID_Não_Deve_Permitir_Informar_Publicação_Em_Diário_Oficial()
        {
            var processoAdmPostagemTela = ProcessoAdmPostagemTela();
            processoAdmPostagemTela.ProcessoAdmPostagemID = 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdmPostagemValido());

            var processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(processoAdmPostagemTela, _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Adm_Postagem_Que_Não_Tenha_Informado_O_Campo_TipoPublicacaoDiarioOficialValorID_Não_Deve_Permitir_Informar_Publicação_Em_Diário_Oficial()
        {
            var processoAdmPostagemTela = ProcessoAdmPostagemTela();
            processoAdmPostagemTela.TipoPublicacaoDiarioOficialValorID = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdmPostagemValido());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(processoAdmPostagemTela, _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Adm_Postagem_Que_Não_Tenha_Informado_O_Campo_DataPublicacao_Não_Deve_Permitir_Informar_Publicação_Em_Diário_Oficial()
        {
            var processoAdmPostagemTela = ProcessoAdmPostagemTela();
            processoAdmPostagemTela.DataPublicacao = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdmPostagemValido());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(processoAdmPostagemTela, _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Adm_Postagem_Que_Tenha_Informado_O_Campo_DataPublicacao_Menor_Que_A_Data_Limite_Da_Postagem_Não_Deve_Permitir_Informar_Publicação_Em_Diário_Oficial()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            var processoAdmPostagemTela = ProcessoAdmPostagemTela();
            processoAdmPostagemTela.DataPublicacao = processoAdmPostagem.DataLimite.AddDays(-1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(processoAdmPostagemTela, _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Adm_Postagem_Que_Não_Tenha_Informado_O_Campo_Link_Não_Deve_Permitir_Informar_Publicação_Em_Diário_Oficial()
        {
            var processoAdmPostagemTela = ProcessoAdmPostagemTela();
            processoAdmPostagemTela.Link = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdmPostagemValido());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(processoAdmPostagemTela, _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Adm_Postagem_Que_Não_Tenha_Informado_O_Campo_Pagina_Não_Deve_Permitir_Informar_Publicação_Em_Diário_Oficial()
        {
            var processoAdmPostagemTela = ProcessoAdmPostagemTela();
            processoAdmPostagemTela.Pagina = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdmPostagemValido());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(processoAdmPostagemTela, _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Adm_Postagem_Que_Não_Tenha_Informado_O_Campo_Edicao_Não_Deve_Permitir_Informar_Publicação_Em_Diário_Oficial()
        {
            var processoAdmPostagemTela = ProcessoAdmPostagemTela();
            processoAdmPostagemTela.Edicao = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdmPostagemValido());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(processoAdmPostagemTela, _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Adm_Postagem_Que_Não_Tenha_Informado_O_Campo_Secao_Não_Deve_Permitir_Informar_Publicação_Em_Diário_Oficial()
        {
            var processoAdmPostagemTela = ProcessoAdmPostagemTela();
            processoAdmPostagemTela.Secao = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdmPostagemValido());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(processoAdmPostagemTela, _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Adm_Postagem_Que_Não_Tenha_Informado_O_Campo_Anexo_Do_ProcessoAdmDocumentoDiarioOficial_Não_Deve_Permitir_Informar_Publicação_Em_Diário_Oficial()
        {
            var processoAdmPostagemTela = ProcessoAdmPostagemTela();
            processoAdmPostagemTela.ProcessoAdmDocumentoDiarioOficial.Anexo = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdmPostagemValido());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(processoAdmPostagemTela, _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Adm_Postagem_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Informar_Publicação_Em_Diário_Oficial()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(ProcessoAdmPostagemTela(), _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Adm_Postagem_Em_Que_A_Situação_Não_Seja_Ativo_Não_Deve_Permitir_Informar_Publicação_Em_Diário_Oficial()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            processoAdmPostagem.SituacaoValorID = ESituacaoProcessoAdmPostagem.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(ProcessoAdmPostagemTela(), _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Adm_Postagem_Em_Que_A_Situação_Do_Processo_Administrativo_Não_Seja_Ativo_Não_Deve_Permitir_Informar_Publicação_Em_Diário_Oficial()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            processoAdmPostagem.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(ProcessoAdmPostagemTela(), _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Adm_Postagem_Em_Que_A_Área_Atual_Do_Processo_Administrativo_Não_Pertença_A_Área_Do_Usuário_Logado_Não_Deve_Permitir_Informar_Publicação_Em_Diário_Oficial()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            processoAdmPostagem.ProcessoAdministrativo.AreaAtual.AreaID = processoAdmPostagem.ProcessoAdministrativo.AreaAtual.AreaID + 1;
            processoAdmPostagem.ProcessoAdministrativo.AreaAtualID = processoAdmPostagem.ProcessoAdministrativo.AreaAtual.AreaID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(ProcessoAdmPostagemTela(), _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Adm_Postagem_Em_Que_O_Processo_Administrativo_Não_Tenha_Sido_Recebido_Não_Deve_Permitir_Informar_Publicação_Em_Diário_Oficial()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            processoAdmPostagem.ProcessoAdministrativo.UsuarioRecebimentoAtual = null;
            processoAdmPostagem.ProcessoAdministrativo.UsuarioRecebimentoAtualID = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(ProcessoAdmPostagemTela(), _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Adm_Postagem_Em_Que_O_Interessado_Do_Processo_Administrativo_Não_Esteja_Ativo_Não_Deve_Permitir_Informar_Publicação_Em_Diário_Oficial()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            processoAdmPostagem.ProcessoAdministrativo.Interessados.ToList().ForEach(i => i.SituacaoValorID = ESituacao.CANCELADO);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(ProcessoAdmPostagemTela(), _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Adm_Postagem_Em_Que_O_Usuário_Logado_Não_Esteja_Lotado_Na_Area_De_Cadastro_Não_Deve_Permitir_Informar_Publicação_Em_Diário_Oficial()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            processoAdmPostagem.AreaCadastroID = 1000;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(ProcessoAdmPostagemTela(), _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Adm_Postagem_Em_Que_O_Campo_SituaçãoPostagemValorID_Não_Seja_Não_Postado_Ou_Devolvido_Com_Motivo_OuInformado_Identificação_AR_Não_Deve_Permitir_Informar_Publicação_Em_Diário_Oficial()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            processoAdmPostagem.UltimoControlePostagemID = 10;
            processoAdmPostagem.SituacaoPostagemValorID = ESituacaoPostagem.ENVIADO_AOS_CORREIOS;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(ProcessoAdmPostagemTela(), _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Adm_Postagem_Em_Que_O_Documento_Automático_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Informar_Publicação_Em_Diário_Oficial()
        {
            var processoAdmPostagemTela = ProcessoAdmPostagemTela();
            var documento = Documento();
            documento.EhValido = false;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdmPostagemValido());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(documento);

            var processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(processoAdmPostagemTela, _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Informação_De_Publicação_Em_Diário_Oficial_Realizada_O_Campo_TipoPublicacaoDiarioOficialValorID_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Tipo_Da_Publicação_Informada_Pelo_Usuário()
        {
            var processoAdmPostagemTela = ProcessoAdmPostagemTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdmPostagemValido());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(processoAdmPostagemTela, _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.True(processoAdmPostagem.TipoPublicacaoDiarioOficialValorID.HasValue);
            Assert.AreEqual(processoAdmPostagemTela.TipoPublicacaoDiarioOficialValorID, processoAdmPostagem.TipoPublicacaoDiarioOficialValorID);
        }

        [Test]
        public void Dada_Uma_Informação_De_Publicação_Em_Diário_Oficial_Realizada_O_Campo_DataPublicacao_Deve_Estar_Preenchido_E_Deve_Corresponder_A_Data_Da_Publicação_Informada_Pelo_Usuário()
        {
            var processoAdmPostagemTela = ProcessoAdmPostagemTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdmPostagemValido());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(processoAdmPostagemTela, _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.True(processoAdmPostagemTela.DataPublicacao.HasValue);
            Assert.AreEqual(processoAdmPostagemTela.DataPublicacao, processoAdmPostagem.DataPublicacao);
        }

        [Test]
        public void Dada_Uma_Informação_De_Publicação_Em_Diário_Oficial_Realizada_O_Campo_Pagina_Deve_Estar_Preenchido_E_Deve_Corresponder_A_Página_Informada_Pelo_Usuário()
        {
            var processoAdmPostagemTela = ProcessoAdmPostagemTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdmPostagemValido());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(processoAdmPostagemTela, _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.True(processoAdmPostagem.Pagina.HasValue);
            Assert.AreEqual(processoAdmPostagemTela.Pagina, processoAdmPostagem.Pagina);
        }

        [Test]
        public void Dada_Uma_Informação_De_Publicação_Em_Diário_Oficial_Realizada_O_Campo_Edicao_Deve_Estar_Preenchido_E_Deve_Corresponder_A_Edição_Informada_Pelo_Usuário()
        {
            var processoAdmPostagemTela = ProcessoAdmPostagemTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdmPostagemValido());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(processoAdmPostagemTela, _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.True(processoAdmPostagem.Edicao.HasValue);
            Assert.AreEqual(processoAdmPostagemTela.Edicao, processoAdmPostagem.Edicao);
        }

        [Test]
        public void Dada_Uma_Informação_De_Publicação_Em_Diário_Oficial_Realizada_O_Campo_Secao_Deve_Estar_Preenchido_E_Deve_Corresponder_A_Seção_Informada_Pelo_Usuário()
        {
            var processoAdmPostagemTela = ProcessoAdmPostagemTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdmPostagemValido());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(processoAdmPostagemTela, _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.True(processoAdmPostagem.Secao.HasValue);
            Assert.AreEqual(processoAdmPostagemTela.Secao, processoAdmPostagem.Secao);
        }

        [Test]
        public void Dada_Uma_Informação_De_Publicação_Em_Diário_Oficial_Realizada_O_Campo_Link_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Link_Informado_Pelo_Usuário()
        {
            var processoAdmPostagemTela = ProcessoAdmPostagemTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdmPostagemValido());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(processoAdmPostagemTela, _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(processoAdmPostagem.Link));
            Assert.AreEqual(processoAdmPostagemTela.Link, processoAdmPostagem.Link);
        }

        [Test]
        public void Dada_Uma_Informação_De_Publicação_Em_Diário_Oficial_Realizada_O_Campo_ProcessoAdmDocumentoDiarioOficial_Deve_Estar_Preenchido()
        {
            var processoAdmPostagemTela = ProcessoAdmPostagemTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdmPostagemValido());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(processoAdmPostagemTela, _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.True(processoAdmPostagem.ProcessoAdmDocumentoDiarioOficial != null);
        }

        [Test]
        public void Dada_Uma_Informação_De_Publicação_Em_Diário_Oficial_Realizada_O_Campo_SituaçãoPostagemValorID_Deve_Estar_Preenchido_E_Deve_Ser_Publicado_Em_Diário_Oficial()
        {
            var processoAdmPostagemTela = ProcessoAdmPostagemTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdmPostagemValido());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(processoAdmPostagemTela, _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoPostagem.PUBLICADO_EM_DIÁRIO_OFICIAL, processoAdmPostagem.SituacaoPostagemValorID);
        }

        [Test]
        public void Dada_Uma_Informação_De_Publicação_Em_Diário_Oficial_Realizada_O_Campo_DataAtualizacao_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdmPostagemValido());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(ProcessoAdmPostagemTela(), _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.True(processoAdmPostagem.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, processoAdmPostagem.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dada_Uma_Informação_De_Publicação_Em_Diário_Oficial_Realizada_O_Campo_UsuarioAtualizacaoID_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdmPostagemValido());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(ProcessoAdmPostagemTela(), _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.True(processoAdmPostagem.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, processoAdmPostagem.UsuarioAtualizacaoID);
        }


        [Test]
        public void Ao_Informar_A_Publicação_Em_Diário_Oficial_E_A_Mesma_Possuir_Vinculo_Com_Julgamento_Valido_Do_Processo_AI_A_Data_De_Previsao_Do_Termo_Inicial_Deve_Ser_Limpa()
        {

            var postagemBD = ProcessoAdmPostagemValido();

            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComDataPrevisaoTermoInicial(Now.AddDays(-30))
                .ComProcessoAIJulgamentoID(1)
                .Criar();

            julgamento.ProcessoAutoInfracao = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
            .ComProcessoAIJulgamentoValidoID(1)
                .AdicionarJulgamento(julgamento)
                .Criar();


            postagemBD.ProcessoAIJulgamentos.Add(julgamento);

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagemBD);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.InformarPublicacaoDiarioOficial(ProcessoAdmPostagemTela(), _nomeBancoArquivoAtivo, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.True(processoAdmPostagem.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, processoAdmPostagem.UsuarioAtualizacaoID);
            Assert.AreEqual(null,processoAdmPostagem.ProcessoAIJulgamentos.Last().DataPrevisaoTermoInicial);
        }



       

        private ProcessoAdmPostagem ProcessoAdmPostagemTela()
        {
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[10])
                .ComNomeArquivo("Arquivo.pdf")
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComAnexo(anexo)
                .Criar();
            return ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(10)
                .ComDataPublicacao(Today)
                .ComTipoPublicacaoDiarioOficial(ETipoPublicacaoDiarioOficial.Estadual)
                .ComSecao(10)
                .ComEdicao(20)
                .ComPagina(1)
                .ComLink("Link")
                .ComProcessoAdmDocumentoDiarioOficial(processoAdmDocumento)
                .Criar();
        }
        private ProcessoAdmPostagem ProcessoAdmPostagemValido()
        {
            var pessoa = Pessoa();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .ComDescricao("Área")
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .ComUsuarioRecebimentoAtual(usuario)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(159)
                .ComPessoa(pessoa)
                .ComNome(pessoa.Nome)
                .ComCpfCnpj(pessoa.CpfCnpj)
                .ComSituacao(ESituacao.ATIVO)
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
            processoAdministrativo.Interessados.Add(interessado);
            return ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComAreaCadastro(area)
                .ComPessoa(pessoa)
                .ComDataLimite(Today)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                .ComSituacaoPostagem(ESituacaoPostagem.NÃO_POSTADO)
                .Criar();
        }
        private Pessoa Pessoa()
        {
            return PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("76686842630")
                .ComNome("Interessado")
                .ComPessoaID(105)
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
        }
        private void ConfigurarMockInformarPublicacaoDiarioOficial()
        {
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[10])
                .ComNomeArquivo("Arquivo.pdf")
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComAnexo(anexo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComProcessoAdmDocumentoID(10)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(processoAdmDocumento)
                .Criar();

            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAdministrativo);
        }
        private Documento Documento()
        {
            return DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .ComDocumentoID(20)
                .ComDescricao("Documento")
                .ComTipoDocumentoAutomatico(ETipoDocumentoAutomatico.Processo_Administrativo)
                .Criar();
        }
    }
}