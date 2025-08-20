namespace Test.Logic.Modules.Service.Anuidade.Cobranca
{
    using Builders.Administracao;
    using Builders.Anuidade.Cobranca;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Processo.Administrativo;
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Anuidade.Cobranca;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Anuidade.Cobranca;
    using global::Domain.Logic.Entities.Anuidade.Poco.Cobranca;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class GerarNotificacaoLancamentoAnuidadeCobrancaTest : BaseAnuidadeCobrancaTest
    {
        [Test]
        public void Dada_Uma_Geração_De_Notificação_Em_Que_A_Cobrança_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Gerar_Notificação()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            var anuidadeCobranca = _service.GerarNotificacaoLancamento(NotificacaoLancamentoTela(), _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Em_Que_O_Usuário_Logado_Não_Seja_Funcionário_Do_CREA_E_Não_Seja_O_Proprietário_Da_Cobrança_Não_Deve_Permitir_Gerar_Notificação()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            var usuario = new UsuarioLogado { CPF = "99999999999", GrupoAcessoID = (int)EGrupoAcesso.EXTERNO, GrupoAcessoPerfilID = (int)EGrupoPerfil.EXTERNO, PerfilID = (int)EPerfil.PROFISSIONAL_DO_SISTEMA, UsuarioID = 33, PessoaID = 36 };
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidadeCobranca);
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            anuidadeCobranca = _service.GerarNotificacaoLancamento(NotificacaoLancamentoTela(), usuario);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Em_Que_A_Cobrança_Não_Esteja_Com_A_Situação_Notificação_de_Cobrança_Ou_Aguardando_Assinatura_Não_Deve_Permitir_Gerar_Notificação()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            anuidadeCobranca.SituacaoValorID = ESituacaoAnuidadeCobranca.CANCELADA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidadeCobranca);
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            anuidadeCobranca = _service.GerarNotificacaoLancamento(NotificacaoLancamentoTela(), _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Em_Que_O_Funcionário_Do_Crea_Não_Tenha_Informado_A_Area_Não_Deve_Permitir_Gerar_Notificação()
        {
            var notificacaoLancamentoTela = NotificacaoLancamentoTela();
            notificacaoLancamentoTela.AreaCadastroID = 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            var anuidadeCobranca = _service.GerarNotificacaoLancamento(notificacaoLancamentoTela, _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Em_Que_O_Funcionário_Do_Crea_Tenha_Informado_A_Area_Que_Não_Esteja_Vinculada_Ao_Seu_Usuário_Não_Deve_Permitir_Gerar_Notificação()
        {
            var notificacaoLancamentoTela = NotificacaoLancamentoTela();
            notificacaoLancamentoTela.AreaCadastroID = _usuarioLogado.PessoaAreas.Select(a => a.AreaID).First() + 10;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            var anuidadeCobranca = _service.GerarNotificacaoLancamento(notificacaoLancamentoTela, _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Em_Que_O_Funcionário_Do_Crea_Não_Tenha_Informado_O_Usuário_Da_Assinatura_Não_Deve_Permitir_Gerar_Notificação()
        {
            var notificacaoLancamentoTela = NotificacaoLancamentoTela();
            notificacaoLancamentoTela.UsuarioAssinaturaID = 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            var anuidadeCobranca = _service.GerarNotificacaoLancamento(notificacaoLancamentoTela, _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Em_Que_O_Funcionário_Do_Crea_Tenha_Informado_Um_Usuário_Da_Assinatura_Que_Não_Seja_Funcionário_Do_CREA_Não_Deve_Permitir_Gerar_Notificação()
        {
            var notificacaoLancamentoTela = NotificacaoLancamentoTela();
            var usuarioAssinatura = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinatura);
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            var anuidadeCobranca = _service.GerarNotificacaoLancamento(notificacaoLancamentoTela, _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Em_Que_O_Funcionário_Do_Crea_Não_Tenha_Informado_O_Tipo_Da_Assinatura_Não_Deve_Permitir_Gerar_Notificação()
        {
            var notificacaoLancamentoTela = NotificacaoLancamentoTela();
            notificacaoLancamentoTela.TipoAssinaturaDocumentoValorID = 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            var anuidadeCobranca = _service.GerarNotificacaoLancamento(notificacaoLancamentoTela, _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Em_Que_O_Funcionário_Do_Crea_Não_Tenha_Informado_O_Texto_Da_Notificação_Não_Deve_Permitir_Gerar_Notificação()
        {
            var notificacaoLancamentoTela = NotificacaoLancamentoTela();
            notificacaoLancamentoTela.TextoDocumento = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            var anuidadeCobranca = _service.GerarNotificacaoLancamento(notificacaoLancamentoTela, _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Em_Que_O_Funcionário_Do_Crea_Tenha_Removido_A_Palavra_NumeroOficio_Do_Texto_Da_Notificação_Não_Deve_Permitir_Gerar_Notificação()
        {
            var notificacaoLancamentoTela = NotificacaoLancamentoTela();
            notificacaoLancamentoTela.TextoDocumento = notificacaoLancamentoTela.TextoDocumento.Replace("NumeroOficio", string.Empty);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            var anuidadeCobranca = _service.GerarNotificacaoLancamento(notificacaoLancamentoTela, _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Em_Que_O_Funcionário_Do_Crea_Tenha_Removido_A_Palavra_UsuarioAssinatura_Do_Texto_Da_Notificação_Não_Deve_Permitir_Gerar_Notificação()
        {
            var notificacaoLancamentoTela = NotificacaoLancamentoTela();
            notificacaoLancamentoTela.TextoDocumento = notificacaoLancamentoTela.TextoDocumento.Replace("UsuarioAssinatura", string.Empty);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            var anuidadeCobranca = _service.GerarNotificacaoLancamento(notificacaoLancamentoTela, _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Em_Que_O_Processo_Administrativo_Da_Cobrança_Não_Esteja_Ativo_Não_Deve_Permitir_Gerar_Notificação()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            anuidadeCobranca.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ANEXADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidadeCobranca);
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            anuidadeCobranca = _service.GerarNotificacaoLancamento(NotificacaoLancamentoTela(), _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Em_Que_A_Cobrança_Não_Possua_Exercícios_Ativos_Não_Deve_Permitir_Gerar_Notificação()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            anuidadeCobranca.Exercicios.ToList().ForEach(e => e.SituacaoValorID = ESituacaoAnuidadeCobrancaExercicio.CANCELADO);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidadeCobranca);
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            anuidadeCobranca = _service.GerarNotificacaoLancamento(NotificacaoLancamentoTela(), _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        //[Test]
        //public void Dada_Uma_Geração_De_Notificação_Em_Que_A_Cobrança_Possua_Mais_De_2_Exercícios_Ativos_Não_Deve_Permitir_Gerar_Notificação()
        //{
        //    var anuidadeCobranca = AnuidadeCobrancaValida();
        //    var anuidadeCobrancaExercicio3 = AnuidadeCobrancaExercicioBuilder
        //        .CriarUmaNovaAnuidadeCobrancaExercicio()
        //        .ComAnuidadeCobrancaExercicioID(156874)
        //        .ComAnuidadeCobrancaID(10)
        //        .ComExercicio(Today.Year - 2)
        //        .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
        //        .ComDataCadastro(Today)
        //        .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
        //        .Criar();
        //    anuidadeCobrancaExercicio3.AnuidadeCobranca = anuidadeCobranca;
        //    anuidadeCobranca.Exercicios.Add(anuidadeCobrancaExercicio3);
        //    _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidadeCobranca);
        //    _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
        //    _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
        //    _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
        //    _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
        //    _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

        //    anuidadeCobranca = _service.GerarNotificacaoLancamento(NotificacaoLancamentoTela(), _usuarioLogado);

        //    Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        //}

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Em_Que_A_Cobrança_Possua_Despacho_De_Cancelamento_Gerado_Não_Deve_Permitir_Gerar_Notificação()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            anuidadeCobranca.SituacaoValorID = ESituacaoAnuidadeCobranca.AGUARDANDO_ASSINATURA;
            var despachoCancelamento = AnuidadeCobrancaDocumentoBuilder
                .CriarUmaNovaAnuidadeCobrancaDocumento()
                .ComAnuidadeCobrancaDocumentoID(1597)
                .Criar();
            anuidadeCobranca.Documentos.Add(despachoCancelamento);
            anuidadeCobranca.UltimaAnuidadeCobrancaDespacho = despachoCancelamento;
            anuidadeCobranca.UltimaAnuidadeCobrancaDespachoID = despachoCancelamento.AnuidadeCobrancaDocumentoID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidadeCobranca);
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            anuidadeCobranca = _service.GerarNotificacaoLancamento(NotificacaoLancamentoTela(), _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_De_Um_Profissional_Do_Sistema_Em_Que_A_Cobrança_Possua_Exercícios_Ativos_E_Quitados_Não_Deve_Permitir_Gerar_Notificação()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Profissional")
                .ComCpf(_usuarioLogado.CPF)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioQuitada(anuidadeCobranca.ExerciciosAtivos.Min(e => e.Exercicio), 500, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComAnuidadeDoExercicioEmAberto(anuidadeCobranca.ExerciciosAtivos.Max(e => e.Exercicio), 500, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            anuidadeCobranca.ProfissionalSistema = profissionalSistema;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidadeCobranca);
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            anuidadeCobranca = _service.GerarNotificacaoLancamento(NotificacaoLancamentoTela(), _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_De_Um_Profissional_Do_Sistema_Em_Que_A_Cobrança_Possua_Exercícios_Ativos_E_Pelo_Menos_Um_Exercício_Esteja_Na_Recuperação_De_Crédito_Não_Deve_Permitir_Gerar_Notificação()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Profissional")
                .ComCpf(_usuarioLogado.CPF)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioEmAberto(500, anuidadeCobranca.ExerciciosAtivos.Min(e => e.Exercicio), ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComAnuidadeDoExercicioEmAberto(500, anuidadeCobranca.ExerciciosAtivos.Max(e => e.Exercicio), ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(-2))
                .ComNumeroParcela(1)
                .ComDataPagamento(Today)
                .ComValorPago(150)
                .ComRecuperacaoCreditoParcelaID(1)
                .ComValor(150)
                .Criar();

            var recuperacaoParcela2 = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(1))
                .ComNumeroParcela(2)
                .ComRecuperacaoCreditoParcelaID(2)
                .ComValor(150)
                .Criar();

            var recuperacaoCreditoAnuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComAnuidadeProfissional(profissionalSistema.AnuidadesProfissional.First())
                .Criar();

            var recuperacao = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Anuidade)
                .ComTotalParcelas(2)
                .ComValorDevido(300)
                .AdicionarParcela(recuperacaoParcela)
                .AdicionarParcela(recuperacaoParcela2)
                .AdicionarAnuidade(recuperacaoCreditoAnuidade)
                .Criar();

            profissionalSistema.RecuperacoesCredito.Add(recuperacao);

            anuidadeCobranca.ProfissionalSistema = profissionalSistema;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidadeCobranca);
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            anuidadeCobranca = _service.GerarNotificacaoLancamento(NotificacaoLancamentoTela(), _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }


        [Test]
        public void Dada_Uma_Geração_De_Notificação_De_Uma_Empresa_Do_Sistema_Em_Que_A_Cobrança_Possua_Exercícios_Ativos_E_Quitados_Não_Deve_Permitir_Gerar_Notificação()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Empresa")
                .ComCnpj("51131916000111")
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComAnuidadeDoExercicioQuitada(anuidadeCobranca.ExerciciosAtivos.Min(e => e.Exercicio), 500)
                .ComAnuidadeDoExercicioEmAberto(500, anuidadeCobranca.ExerciciosAtivos.Max(e => e.Exercicio))
                .Criar();
            anuidadeCobranca.ProfissionalSistema = null;
            anuidadeCobranca.ProfissionalSistemaID = null;
            anuidadeCobranca.EmpresaSistema = empresaSistema;
            anuidadeCobranca.EmpresaSistemaID = empresaSistema.PessoaID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidadeCobranca);
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            anuidadeCobranca = _service.GerarNotificacaoLancamento(NotificacaoLancamentoTela(), _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }


        [Test]
        public void Dada_Uma_Geração_De_Notificação_De_Uma_Empresa_Do_Sistema_Em_Que_A_Cobrança_Possua_Exercícios_Ativos_E_Pelo_Menos_Um_Exercício_Esteja_Na_Recuperação_De_Crédito_Não_Deve_Permitir_Gerar_Notificação()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Empresa")
                .ComCnpj("51131916000111")
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComAnuidadeDoExercicioEmAberto(500, anuidadeCobranca.ExerciciosAtivos.Min(e => e.Exercicio))
                .ComAnuidadeDoExercicioEmAberto(500, anuidadeCobranca.ExerciciosAtivos.Max(e => e.Exercicio))
                .Criar();

            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(-2))
                .ComNumeroParcela(1)
                .ComDataPagamento(Today)
                .ComValorPago(150)
                .ComRecuperacaoCreditoParcelaID(1)
                .ComValor(150)
                .Criar();

            var recuperacaoParcela2 = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(1))
                .ComNumeroParcela(2)
                .ComRecuperacaoCreditoParcelaID(2)
                .ComValor(150)
                .Criar();

            var recuperacaoCreditoAnuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComAnuidadeEmpresa(empresaSistema.AnuidadesEmpresa.First())
                .Criar();

            var recuperacao = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Anuidade)
                .ComTotalParcelas(2)
                .ComValorDevido(300)
                .AdicionarParcela(recuperacaoParcela)
                .AdicionarParcela(recuperacaoParcela2)
                .AdicionarAnuidade(recuperacaoCreditoAnuidade)
                .Criar();

            empresaSistema.RecuperacoesCredito.Add(recuperacao);

            anuidadeCobranca.ProfissionalSistema = null;
            anuidadeCobranca.ProfissionalSistemaID = null;
            anuidadeCobranca.EmpresaSistema = empresaSistema;
            anuidadeCobranca.EmpresaSistemaID = empresaSistema.PessoaID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidadeCobranca);
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            anuidadeCobranca = _service.GerarNotificacaoLancamento(NotificacaoLancamentoTela(), _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Realizada_A_Cobrança_Deve_Possuir_Notificações()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            var anuidadeCobranca = _service.GerarNotificacaoLancamento(NotificacaoLancamentoTela(), _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.True(anuidadeCobranca.Documentos.Any());
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Realizada_O_Campo_UltimaAnuidadeCobrancaNotificacao_Da_Cobrança_Deve_Corresponder_A_Última_Notificação()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            var anuidadeCobranca = _service.GerarNotificacaoLancamento(NotificacaoLancamentoTela(), _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.AreEqual(anuidadeCobranca.UltimaAnuidadeCobrancaNotificacao, anuidadeCobranca.Documentos.Last());
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Realizada_Os_Campos_Da_UltimaAnuidadeCobrancaNotificacao_Da_Cobrança_Devem_Corresponder_Aos_Informados_pelo_Usuário()
        {
            var notificacaoLancamentoTela = NotificacaoLancamentoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            var anuidadeCobranca = _service.GerarNotificacaoLancamento(notificacaoLancamentoTela, _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.AreEqual(notificacaoLancamentoTela.TipoAssinaturaDocumentoValorID, anuidadeCobranca.UltimaAnuidadeCobrancaNotificacao.TipoAssinaturaDocumentoValorID);
            Assert.AreEqual(notificacaoLancamentoTela.UsuarioAssinaturaID, anuidadeCobranca.UltimaAnuidadeCobrancaNotificacao.UsuarioAssinaturaID);
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Realizada_O_Documento_Da_UltimaAnuidadeCobrancaNotificacao_Deve_Possuir_Solicitação_De_Assinatura_E_Deve_Corresponder_Ao_Tipo_E_Usuário_Informados()
        {
            var notificacaoLancamentoTela = NotificacaoLancamentoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            var anuidadeCobranca = _service.GerarNotificacaoLancamento(notificacaoLancamentoTela, _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.True(anuidadeCobranca.UltimaAnuidadeCobrancaNotificacao.ProcessoAdmDocumento.AssinaturasAtivas.Any(a => a.TipoAssinaturaValorID == notificacaoLancamentoTela.TipoAssinaturaDocumentoValorID && a.UsuarioDeveAssinarID == notificacaoLancamentoTela.UsuarioAssinaturaID));
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Realizada_A_Palavra_UsuarioAssinatura_Do_Texto_Do_Documento_Da_UltimaAnuidadeCobrancaNotificacao_Deve_Ser_Substituída_Pelo_Nome_Do_Usuário_Assinador()
        {
            var usuarioAssinatura = UsuarioAssinatura();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinatura);
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            var anuidadeCobranca = _service.GerarNotificacaoLancamento(NotificacaoLancamentoTela(), _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.True(anuidadeCobranca.UltimaAnuidadeCobrancaNotificacao.ProcessoAdmDocumento.Texto.Contains(usuarioAssinatura.Nome));
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Realizada_O_Tipo_Do_Documento_Da_UltimaAnuidadeCobrancaNotificacao_Deve_Ser_Notificação_de_Lançamento()
        {
            var usuarioAssinatura = UsuarioAssinatura();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuarioAssinatura);
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            var anuidadeCobranca = _service.GerarNotificacaoLancamento(NotificacaoLancamentoTela(), _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoDocumentoAnuidadeCobranca.Notificação_de_Lançamento_de_Cobrança_de_Anuidade, anuidadeCobranca.UltimaAnuidadeCobrancaNotificacao.TipoDocumentoValorID);
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Realizada_O_Campo_SituaçãoValorID_Da_Cobrança_Deve_Ser_Aguardando_Assinatura()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            var anuidadeCobranca = _service.GerarNotificacaoLancamento(NotificacaoLancamentoTela(), _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoAnuidadeCobranca.AGUARDANDO_ASSINATURA, anuidadeCobranca.SituacaoValorID);
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Realizada_O_Campo_DataAtualizacao_Da_Cobrança_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            var anuidadeCobranca = _service.GerarNotificacaoLancamento(NotificacaoLancamentoTela(), _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.True(anuidadeCobranca.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, anuidadeCobranca.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Realizada_O_Campo_UsuarioAtualizacaoID_Da_Cobrança_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            var anuidadeCobranca = _service.GerarNotificacaoLancamento(NotificacaoLancamentoTela(), _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.True(anuidadeCobranca.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, anuidadeCobranca.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Realizada_O_Campo_SituaçãoValorID_Do_Último_Histórico_Da_Cobrança_Deve_Ser_Aguardando_Assinatura()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            var anuidadeCobranca = _service.GerarNotificacaoLancamento(NotificacaoLancamentoTela(), _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoAnuidadeCobranca.AGUARDANDO_ASSINATURA, anuidadeCobranca.Historicos.Last().SituacaoValorID);
        }

        [Test]
        public void Dada_Uma_Geração_De_Notificação_Realizada_O_Campo_UltimaAnuidadeCobrancaDocumento_Do_Último_Histórico_Da_Cobrança_Deve_Ser_O_Campo_UltimaAnuidadeCobrancaNotificacao_Da_Cobrança()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioAssinatura());
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloOficio());
            _documentoProcessoAdministrativoService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoPendente());
            _documentoProcessoAdministrativoService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoNotificacaoAtivo());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoNotificacao());

            var anuidadeCobranca = _service.GerarNotificacaoLancamento(NotificacaoLancamentoTela(), _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, anuidadeCobranca.Historicos.Last().UltimaAnuidadeCobrancaDocumento);
            Assert.AreEqual(anuidadeCobranca.UltimaAnuidadeCobrancaNotificacao, anuidadeCobranca.Historicos.Last().UltimaAnuidadeCobrancaDocumento);
        }

        private GerarDocumentoAnuidadeCobrancaPoco NotificacaoLancamentoTela()
        {
            return GerarDocumentoAnuidadeCobrancaBuilder
                .GerarUmNovoDocumento()
                .ComAnuidadeCobrancaID(10)
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .ComTextoDocumento("Teste NumeroOficio com UsuarioAssinatura")
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComUsuarioAssinaturaID(_usuarioLogado.UsuarioID)
                .ComTipoDocumento(ETipoDocumentoAnuidadeCobranca.Notificação_de_Lançamento_de_Cobrança_de_Anuidade)
                .Criar();
        }
        private AnuidadeCobranca AnuidadeCobrancaValida()
        {
            var atribuidoAoUsuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome(_usuarioLogado.Nome)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComServico(new Servico { ServicoID = (int)EServico.Processo_de_Cobrança_de_Anuidade, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Digital)
                .ComAreaAtual(areaAtual)
                .ComAreaOrigem(areaAtual)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .ComAtribuidoAoUsuario(atribuidoAoUsuario)
                .ComUsuarioRecebimentoAtual(atribuidoAoUsuario)
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Profissional")
                .ComCpf(_usuarioLogado.CPF)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComDuasAnuidadesEmAberto(500, Today.Year - 1, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            var anuidadeCobrancaExercicio1 = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComAnuidadeCobrancaExercicioID(147)
                .ComAnuidadeCobrancaID(10)
                .ComExercicio(Today.Year - 2)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var anuidadeCobrancaExercicio2 = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComAnuidadeCobrancaExercicioID(148)
                .ComAnuidadeCobrancaID(10)
                .ComExercicio(Today.Year - 1)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var anuidadeCobranca = AnuidadeCobrancaBuilder
                .CriarUmaNovaAnuidadeCobranca()
                .ComAnuidadeCobrancaID(10)
                .ComSituacaoValorID(ESituacaoAnuidadeCobranca.AGUARDANDO_NOTIFICAÇÂO_DE_LANÇAMENTO)
                .ComProfissionalSistema(profissionalSistema)
                .ComProcessoAdministrativo(processoAdministrativo)
                .AdicionarExercicio(anuidadeCobrancaExercicio1)
                .AdicionarExercicio(anuidadeCobrancaExercicio2)
                .Criar();
            anuidadeCobrancaExercicio1.AnuidadeCobranca = anuidadeCobranca;
            anuidadeCobrancaExercicio2.AnuidadeCobranca = anuidadeCobranca;
            return anuidadeCobranca;
        }
        private Usuario UsuarioAssinatura()
        {
            return UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome("Usuário Assinatura Teste")
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .SendoFuncionarioDoCrea()
                .Criar();
        }
        private ProcessoAdmDocumento ProcessoAdmDocumentoNotificacaoPendente()
        {
            var notificacaoLancamentoTela = NotificacaoLancamentoTela();
            var protocoloOficio = ProtocoloOficio();
            var usuarioAssinatura = UsuarioAssinatura();
            var areaCadastro = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var processoAdmDocumentoNotificacao = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(159752)
                .ComProcessoAdministrativo(AnuidadeCobrancaValida().ProcessoAdministrativo)
                .ComTexto(notificacaoLancamentoTela.TextoDocumento.Replace("NumeroOficio", protocoloOficio.ProtocoloFormatado).Replace("UsuarioAssinatura", usuarioAssinatura.Nome))
                .ComSituacao(ESituacaoProcessoAdmDocumento.PENDENTE)
                .ComAreaCadastro(areaCadastro)
                .Criar();
            return processoAdmDocumentoNotificacao;
        }
        private ProcessoAdmDocumento ProcessoAdmDocumentoNotificacaoAtivo()
        {
            var processoAdmDocumentoNotificacao = ProcessoAdmDocumentoNotificacaoPendente();
            processoAdmDocumentoNotificacao.SituacaoValorID = ESituacaoProcessoAdmDocumento.ATIVO;
            return processoAdmDocumentoNotificacao;
        }
        private ProcessoAdministrativo ProcessoAdministrativoDocumentoNotificacao()
        {
            var processoAdministrativo = AnuidadeCobrancaValida().ProcessoAdministrativo;

            var notificacaoLancamentoTela = NotificacaoLancamentoTela();
            var processoAdmDocumentoNotificacao = ProcessoAdmDocumentoNotificacaoAtivo();
            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComAreaCadastro(processoAdmDocumentoNotificacao.AreaCadastro)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComTipoAssinaturaValorID(notificacaoLancamentoTela.TipoAssinaturaDocumentoValorID)
                .ComUsuarioDeveAssinarID(notificacaoLancamentoTela.UsuarioAssinaturaID)
                .Criar();

            processoAdmDocumentoNotificacao.Assinaturas.Add(controleAssinatura);
            processoAdministrativo.Documentos.Add(processoAdmDocumentoNotificacao);
            return processoAdministrativo;
        }
        private Protocolo ProtocoloOficio()
        {
            return ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComTipoProtocolo(ETipoProtocolo.Ofício)
                .ComNumeroProtocolo($"{Today.Year}159753258")
                .Criar();
        }
    }
}