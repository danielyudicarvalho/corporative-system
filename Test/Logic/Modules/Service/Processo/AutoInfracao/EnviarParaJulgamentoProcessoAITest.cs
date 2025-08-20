namespace Test.Logic.Modules.Service.Processo.AutoInfracao
{
    using Builders.Administracao;
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Cadastro.Arquivo.Documento;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Fiscalizacao;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using Commons.Util;
    using Commons.Util.ConstantTypes;
    using Commons.Util.PDF;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Poco.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class EnviarParaJulgamentoProcessoAITest : BaseProcessoAIServiceTest
    {
        private const string NomeBancoAtivo = "NomeBancoAtivo";
        private readonly Documento _documentoAutomaticoAutoInfracao;

        public EnviarParaJulgamentoProcessoAITest()
        {
            _documentoAutomaticoAutoInfracao = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComTipoDocumentoAutomatico(ETipoDocumentoAutomatico.Processo_de_Auto_de_Infração)
                .ComDescricao("Documento")
                .ComDocumentoID(1)
                .Automatico()
                .Criar();

            ConfigurarMock();
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Enviar_Para_Julgamento()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.EnviarParaJulgamento(ProcessoAIJulgamentoValido(), null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        /// <summary>
        /// Situações válidas Gerado, Julgado, Recurso Apresentado ou Reanálise
        /// </summary>
        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Não_Esteja_Com_Situação_Válida_Para_Envio_Não_Deve_Permitir_Enviar_Para_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO;
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(ProcessoAIJulgamentoValido(), null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Esteja_Julgado_E_Não_Possua_Recurso_Informado_Para_A_Próxima_Instância_Não_Deve_Permitir_Enviar_Para_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.JULGADO;
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAutoInfracao.Julgamentos.Add(processoAIJulgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = processoAIJulgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = processoAIJulgamento.ProcessoAIJulgamentoID;
            processoAutoInfracao.Recursos.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(ProcessoAIJulgamentoValido(), null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Em_Que_O_Processo_Administrativo_Não_Esteja_Ativo_Não_Deve_Permitir_Enviar_Para_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Que_Não_Tenha_Informado_A_Instância_Não_Deve_Permitir_Enviar_Para_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.NivelInstanciaValorID = 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Que_Não_Tenha_Informado_A_Instância_Julgadora_Não_Deve_Permitir_Enviar_Para_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.ProcessoAIInstanciaJulgadoraID = 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Que_Tenha_Informado_A_Instância_Julgadora_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Enviar_Para_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Que_Tenha_Informado_A_Instância_Julgadora_Que_Não_Esteja_Ativo_Não_Deve_Permitir_Enviar_Para_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            var processoInstancia = processoAIJulgamento.ProcessoAIInstanciaJulgadora;
            processoInstancia.SituacaoValorID = ESituacao.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoInstancia);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Já_Tenha_Julgamento_Em_Primeira_Instância_Pela_Câmara_E_O_Envio_Para_Julgamento_Não_Tenha_Informado_Segunda_Instância_Não_Deve_Permitir_Enviar_Para_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relator = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComNome("Relator")
                .ComPessoaID(1)
                .Criar();
            var terceiraInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Terceira Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                .ComProcessoAIInstanciaJulgadoraID(30)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var segundaInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Segunda Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                .ComProximaInstanciaJulgadora(terceiraInstancia)
                .ComProcessoAIInstanciaJulgadoraID(20)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var processoPrimeiraInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Primeira Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComProximaInstanciaJulgadora(segundaInstancia)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComProcessoAIInstanciaJulgadora(processoPrimeiraInstancia)
                .ComDataEnvioInstancia(Today)
                .ComRelatorProcesso(relator)
                .ComExercicioSessao(Today.Year)
                .ComNumeroSessao(123)
                .ComTipoSessao(ETipoSessao.Extraordinária)
                .ComDataDecisaoInstancia(Today)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Grau_máximo)
                .ComProcessoAutoInfracao(processoAutoInfracao)
                .Criar();
            processoAutoInfracao.Julgamentos.Add(julgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = julgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = julgamento.ProcessoAIJulgamentoID;
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.NivelInstanciaValorID = ENivelInstanciaProcesso.Terceira_Instância;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Já_Tenha_Julgamento_Em_Primeira_Instância_Pela_Câmara_E_O_Envio_Para_Julgamento_Não_Tenha_Informado_Instância_Plenário_Não_Deve_Permitir_Enviar_Para_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relator = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComNome("Relator")
                .ComPessoaID(1)
                .Criar();
            var terceiraInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Terceira Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                .ComProcessoAIInstanciaJulgadoraID(30)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var segundaInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Segunda Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                .ComProximaInstanciaJulgadora(terceiraInstancia)
                .ComProcessoAIInstanciaJulgadoraID(20)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var processoPrimeiraInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Primeira Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComProximaInstanciaJulgadora(segundaInstancia)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComProcessoAIInstanciaJulgadora(processoPrimeiraInstancia)
                .ComDataEnvioInstancia(Today)
                .ComRelatorProcesso(relator)
                .ComExercicioSessao(Today.Year)
                .ComNumeroSessao(123)
                .ComTipoSessao(ETipoSessao.Extraordinária)
                .ComDataDecisaoInstancia(Today)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Grau_máximo)
                .ComProcessoAutoInfracao(processoAutoInfracao)
                .Criar();
            processoAutoInfracao.Julgamentos.Add(julgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = julgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = julgamento.ProcessoAIJulgamentoID;
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            var instanciaConfea = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Confea Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            processoAIJulgamento.NivelInstanciaValorID = ENivelInstanciaProcesso.Segunda_Instância;
            processoAIJulgamento.ProcessoAIInstanciaJulgadora = instanciaConfea;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Já_Tenha_Julgamento_Em_Primeira_Instância_Pelo_Plenário_E_O_Envio_Para_Julgamento_Não_Tenha_Informado_Segunda_Instância_Não_Deve_Permitir_Enviar_Para_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relator = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComNome("Relator")
                .ComPessoaID(1)
                .Criar();
            var segundaInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Segunda Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                .ComProcessoAIInstanciaJulgadoraID(20)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var processoPrimeiraInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Primeira Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComProximaInstanciaJulgadora(segundaInstancia)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComProcessoAIInstanciaJulgadora(processoPrimeiraInstancia)
                .ComDataEnvioInstancia(Today)
                .ComRelatorProcesso(relator)
                .ComExercicioSessao(Today.Year)
                .ComNumeroSessao(123)
                .ComTipoSessao(ETipoSessao.Extraordinária)
                .ComDataDecisaoInstancia(Today)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Grau_máximo)
                .ComProcessoAutoInfracao(processoAutoInfracao)
                .Criar();
            processoAutoInfracao.Julgamentos.Add(julgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = julgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = julgamento.ProcessoAIJulgamentoID;
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.NivelInstanciaValorID = ENivelInstanciaProcesso.Terceira_Instância;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Já_Tenha_Julgamento_Em_Primeira_Instância_Pelo_Plenário_E_O_Envio_Para_Julgamento_Não_Tenha_Informado_Instância_Confea_Não_Deve_Permitir_Enviar_Para_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relator = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComNome("Relator")
                .ComPessoaID(1)
                .Criar();
            var segundaInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Terceira Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                .ComProcessoAIInstanciaJulgadoraID(30)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var processoPrimeiraInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Primeira Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComProximaInstanciaJulgadora(segundaInstancia)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComProcessoAIInstanciaJulgadora(processoPrimeiraInstancia)
                .ComDataEnvioInstancia(Today)
                .ComRelatorProcesso(relator)
                .ComExercicioSessao(Today.Year)
                .ComNumeroSessao(123)
                .ComTipoSessao(ETipoSessao.Extraordinária)
                .ComDataDecisaoInstancia(Today)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Grau_máximo)
                .ComProcessoAutoInfracao(processoAutoInfracao)
                .Criar();
            processoAutoInfracao.Julgamentos.Add(julgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = julgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = julgamento.ProcessoAIJulgamentoID;
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID((int)EAreaInstancia.Plenário)
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();
            var instanciaPlenario = ProcessoAIInstanciaJulgadoraBuilder
                    .CriarUmNovoProcessoAIInstanciaJulgadora()
                    .ComDescricao("Plenário Instância")
                    .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                    .ComProcessoAIInstanciaJulgadoraID(1)
                    .ComSituacao(ESituacao.ATIVO)
                    .ComArea(area)
                    .Criar();
            processoAIJulgamento.NivelInstanciaValorID = ENivelInstanciaProcesso.Segunda_Instância;
            processoAIJulgamento.ProcessoAIInstanciaJulgadora = instanciaPlenario;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Já_Tenha_Julgamento_Em_Segunda_Instância_Pelo_Plenário_E_O_Envio_Para_Julgamento_Não_Tenha_Informado_Terceira_Instância_Não_Deve_Permitir_Enviar_Para_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relator = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComNome("Relator")
                .ComPessoaID(1)
                .Criar();
            var proximaInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Segunda Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var processoSegundaInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Segunda Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComProximaInstanciaJulgadora(proximaInstancia)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComNivelInstancia(ENivelInstanciaProcesso.Segunda_Instância)
                .ComProcessoAIInstanciaJulgadora(processoSegundaInstancia)
                .ComDataEnvioInstancia(Today)
                .ComRelatorProcesso(relator)
                .ComExercicioSessao(Today.Year)
                .ComNumeroSessao(123)
                .ComTipoSessao(ETipoSessao.Extraordinária)
                .ComDataDecisaoInstancia(Today)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Grau_máximo)
                .ComProcessoAutoInfracao(processoAutoInfracao)
                .Criar();
            processoAutoInfracao.Julgamentos.Add(julgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = julgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = julgamento.ProcessoAIJulgamentoID;
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.NivelInstanciaValorID = ENivelInstanciaProcesso.Segunda_Instância;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Já_Tenha_Julgamento_Em_Segunda_Instância_Pelo_Plenário_E_O_Envio_Para_Julgamento_Não_Tenha_Informado_Instância_Confea_Não_Deve_Permitir_Enviar_Para_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relator = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComNome("Relator")
                .ComPessoaID(1)
                .Criar();
            var proximaInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Segunda Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var processoSegundaInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Segunda Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComProximaInstanciaJulgadora(proximaInstancia)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComNivelInstancia(ENivelInstanciaProcesso.Segunda_Instância)
                .ComProcessoAIInstanciaJulgadora(processoSegundaInstancia)
                .ComDataEnvioInstancia(Today)
                .ComRelatorProcesso(relator)
                .ComExercicioSessao(Today.Year)
                .ComNumeroSessao(123)
                .ComTipoSessao(ETipoSessao.Extraordinária)
                .ComDataDecisaoInstancia(Today)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Grau_máximo)
                .ComProcessoAutoInfracao(processoAutoInfracao)
                .Criar();
            processoAutoInfracao.Julgamentos.Add(julgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = julgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = julgamento.ProcessoAIJulgamentoID;
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID((int)EAreaInstancia.Plenário)
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();
            var instanciaPlenario = ProcessoAIInstanciaJulgadoraBuilder
                    .CriarUmNovoProcessoAIInstanciaJulgadora()
                    .ComDescricao("Plenário Instância")
                    .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                    .ComProcessoAIInstanciaJulgadoraID(1)
                    .ComSituacao(ESituacao.ATIVO)
                    .ComArea(area)
                    .Criar();
            processoAIJulgamento.NivelInstanciaValorID = ENivelInstanciaProcesso.Terceira_Instância;
            processoAIJulgamento.ProcessoAIInstanciaJulgadora = instanciaPlenario;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Não_Tenha_Julgamento_E_O_Envio_Para_Julgamento_Tenha_Informado_Segunda_Instância_Não_Deve_Permitir_Enviar_Para_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.NivelInstanciaValorID = ENivelInstanciaProcesso.Segunda_Instância;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Não_Tenha_Julgamento_E_O_Envio_Para_Julgamento_Tenha_Informado_Instância_Confea_Não_Deve_Permitir_Enviar_Para_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            var instanciaConfea = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Confea Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            processoAIJulgamento.NivelInstanciaValorID = ENivelInstanciaProcesso.Primeira_Instância;
            processoAIJulgamento.ProcessoAIInstanciaJulgadora = instanciaConfea;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Tenha_Recurso_Para_A_Próxima_Instância_Do_Último_Julgamento_E_Não_Tenha_Documento_Automático_Para_O_Serviço_Auto_De_Infração_Não_Deve_Permitir_Enviar_Para_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoComJulgamentoComRecursoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID((int)EAreaInstancia.Plenário)
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();
            var instanciaPlenario = ProcessoAIInstanciaJulgadoraBuilder
                    .CriarUmNovoProcessoAIInstanciaJulgadora()
                    .ComDescricao("Plenário Instância")
                    .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                    .ComProcessoAIInstanciaJulgadoraID(1)
                    .ComSituacao(ESituacao.ATIVO)
                    .ComArea(area)
                    .Criar();
            processoAIJulgamento.ProcessoAIInstanciaJulgadora = instanciaPlenario;
            processoAIJulgamento.NivelInstanciaValorID = ENivelInstanciaProcesso.Segunda_Instância;
            var documentoAutomaticoAutoInfracao = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComTipoDocumentoAutomatico(ETipoDocumentoAutomatico.Processo_de_Auto_de_Infração)
                .ComDescricao("Documento")
                .ComDocumentoID(1)
                .Automatico()
                .Criar();
            documentoAutomaticoAutoInfracao.EhValido = false;
            var documentoRecurso = new DocumentoPdf { Arquivo = new byte[10], Data = Today, DocumentoID = 10, TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF };
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, documentoRecurso, null, NomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Tenha_Recurso_Para_A_Próxima_Instância_Do_Último_Julgamento_E_O_Relatório_Do_Recurso_Não_Tenha_Sido_Gerado_Não_Deve_Permitir_Enviar_Para_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoComJulgamentoComRecursoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID((int)EAreaInstancia.Plenário)
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();
            var instanciaPlenario = ProcessoAIInstanciaJulgadoraBuilder
                    .CriarUmNovoProcessoAIInstanciaJulgadora()
                    .ComDescricao("Plenário Instância")
                    .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                    .ComProcessoAIInstanciaJulgadoraID(1)
                    .ComSituacao(ESituacao.ATIVO)
                    .ComArea(area)
                    .Criar();
            processoAIJulgamento.ProcessoAIInstanciaJulgadora = instanciaPlenario;
            processoAIJulgamento.NivelInstanciaValorID = ENivelInstanciaProcesso.Segunda_Instância;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Realizado_Em_Que_A_Instância_Julgadora_Não_Seja_O_Confea_A_Situação_Do_Processo_De_Auto_De_Infração_Deve_Ser_Aguardando_Distribuição()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.SituacaoValorID, ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO);
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Realizado_Em_Que_A_Instância_Julgadora_Não_Seja_O_Confea_O_Campo_AreaAtualID_Do_Processo_Administrativo_Deve_Corresponder_Ao_Campo_AreaID_Da_Instância_Informada()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.ProcessoAdministrativo.AreaAtualID, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID);
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Realizado_Em_Que_A_Instância_Julgadora_Seja_O_Confea_A_Situação_Do_Processo_De_Auto_De_Infração_Deve_Ser_Aguardando_Decisão()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relator = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComNome("Relator")
                .ComPessoaID(1)
                .Criar();
            var proximaInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Segunda Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var processoSegundaInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Segunda Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComProximaInstanciaJulgadora(proximaInstancia)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComNivelInstancia(ENivelInstanciaProcesso.Segunda_Instância)
                .ComProcessoAIInstanciaJulgadora(processoSegundaInstancia)
                .ComDataEnvioInstancia(Today)
                .ComRelatorProcesso(relator)
                .ComExercicioSessao(Today.Year)
                .ComNumeroSessao(123)
                .ComTipoSessao(ETipoSessao.Extraordinária)
                .ComDataDecisaoInstancia(Today)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Grau_máximo)
                .ComProcessoAutoInfracao(processoAutoInfracao)
                .Criar();
            processoAutoInfracao.Julgamentos.Add(julgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = julgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = julgamento.ProcessoAIJulgamentoID;
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            var instanciaConfea = ProcessoAIInstanciaJulgadoraBuilder
                    .CriarUmNovoProcessoAIInstanciaJulgadora()
                    .ComDescricao("Confea Instância")
                    .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                    .ComProcessoAIInstanciaJulgadoraID(1)
                    .ComSituacao(ESituacao.ATIVO)
                    .Criar();
            processoAIJulgamento.NivelInstanciaValorID = ENivelInstanciaProcesso.Terceira_Instância;
            processoAIJulgamento.ProcessoAIInstanciaJulgadora = instanciaConfea;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.SituacaoValorID, ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO);
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Realizado_Em_Que_A_Instância_Julgadora_Seja_O_Confea_O_Campo_AreaAtualID_Do_Processo_Administrativo_Deve_Permanecer_O_Mesmo()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var areaAtualIDProcessoAdm = processoAutoInfracao.ProcessoAdministrativo.AreaAtualID;
            var relator = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComNome("Relator")
                .ComPessoaID(1)
                .Criar();
            var proximaInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Segunda Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var processoSegundaInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Segunda Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComProximaInstanciaJulgadora(proximaInstancia)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComNivelInstancia(ENivelInstanciaProcesso.Segunda_Instância)
                .ComProcessoAIInstanciaJulgadora(processoSegundaInstancia)
                .ComDataEnvioInstancia(Today)
                .ComRelatorProcesso(relator)
                .ComExercicioSessao(Today.Year)
                .ComNumeroSessao(123)
                .ComTipoSessao(ETipoSessao.Extraordinária)
                .ComDataDecisaoInstancia(Today)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Grau_máximo)
                .ComProcessoAutoInfracao(processoAutoInfracao)
                .Criar();
            processoAutoInfracao.Julgamentos.Add(julgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = julgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = julgamento.ProcessoAIJulgamentoID;
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            var instanciaConfea = ProcessoAIInstanciaJulgadoraBuilder
                    .CriarUmNovoProcessoAIInstanciaJulgadora()
                    .ComDescricao("Confea Instância")
                    .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                    .ComProcessoAIInstanciaJulgadoraID(1)
                    .ComSituacao(ESituacao.ATIVO)
                    .Criar();
            processoAIJulgamento.NivelInstanciaValorID = ENivelInstanciaProcesso.Terceira_Instância;
            processoAIJulgamento.ProcessoAIInstanciaJulgadora = instanciaConfea;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, areaAtualIDProcessoAdm));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.ProcessoAdministrativo.AreaAtualID, areaAtualIDProcessoAdm);
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Realizado_O_Processo_De_Auto_De_Infração_Deve_Possuir_Julgamentos()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.Julgamentos.Any());
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Realizado_O_Campo_ProcessoAIJulgamentoValido_Deve_Corresponder_Ao_Último_Julgamento_Ativo()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last(), processoAutoInfracao.ProcessoAIJulgamentoValido);
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Realizado_Em_Que_O_Processo_De_Auto_De_Infração_Possua_Recurso_Para_A_Próxima_Instância_Do_Último_Julgamento_O_Recurso_Deve_Possuir_Documentos()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoComJulgamentoComRecursoValido();
            var tipoInstanciaJulgadoraValorID = processoAutoInfracao.Julgamentos.Last().ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadora.TipoInstanciaJulgadoraValorID;
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID((int)EAreaInstancia.Plenário)
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();
            var segundaInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Segunda Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                .ComProcessoAIInstanciaJulgadoraID(20)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var instanciaPlenario = ProcessoAIInstanciaJulgadoraBuilder
                    .CriarUmNovoProcessoAIInstanciaJulgadora()
                    .ComDescricao("Plenário Instância")
                    .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                    .ComProcessoAIInstanciaJulgadoraID(1)
                    .ComSituacao(ESituacao.ATIVO)
                    .ComArea(area)
                    .ComProximaInstanciaJulgadora(segundaInstancia)
                    .Criar();
            processoAIJulgamento.ProcessoAIInstanciaJulgadora = instanciaPlenario;
            processoAIJulgamento.NivelInstanciaValorID = ENivelInstanciaProcesso.Segunda_Instância;
            var documentoRecurso = new DocumentoPdf { Arquivo = new byte[10], Data = Today, DocumentoID = 10, TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF };
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, documentoRecurso, null, NomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ObterRecursoAtivosPorInstanciaJulgadora(tipoInstanciaJulgadoraValorID).Any());
            Assert.True(processoAutoInfracao.ObterRecursoAtivosPorInstanciaJulgadora(tipoInstanciaJulgadoraValorID).All(x => x.Documentos.Any()));
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Realizado_Em_Que_A_Justificativa_Tenha_Sido_Informada_O_Campo_AcaoValorID_Do_Penúltimo_Histórico_Do_Processo_Administrativo_Deve_Ser_Deve_Ser_Ativo()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            var processoAdministrativo = processoAutoInfracao.ProcessoAdministrativo;
            processoAdministrativo.AreaAtualID = processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID ?? 0;
            var historicoAndamento = ProcessoAdmHistoricoBuilder
                .CriarUmNovoProcessoAdmHistorico()
                .ComAcao(EAcaoProcessoAdministrativo.Atualizar_o_Andamento)
                .ComDescricao("Teste")
                .Criar();
            var historicoTramite = ProcessoAdmHistoricoBuilder
                .CriarUmNovoProcessoAdmHistorico()
                .ComAcao(EAcaoProcessoAdministrativo.Tramitar)
                .Criar();
            processoAdministrativo.Historicos.Add(historicoAndamento);
            processoAdministrativo.Historicos.Add(historicoTramite);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(processoAdministrativo);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAdministrativo);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, "Teste", NomeBancoAtivo, _usuarioLogado);
            var penultimoHistoricoProcessoAdm = processoAutoInfracao.ProcessoAdministrativo.Historicos.ToList()[processoAutoInfracao.ProcessoAdministrativo.Historicos.Count - 2];

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(penultimoHistoricoProcessoAdm.AcaoValorID, EAcaoProcessoAdministrativo.Atualizar_o_Andamento);
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Realizado_O_Campo_SituaçãoValorID_Do_Último_Julgamento_Deve_Ser_Ativo()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.Julgamentos.Last().SituacaoValorID, ESituacaoProcessoAIJulgamento.ATIVO);
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Realizado_O_Campo_DataEnvioInstancia_Do_Último_Julgamento_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.Julgamentos.Last().DataEnvioInstancia.Date, Today);
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Realizado_O_Campo_DataAtualizacao_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.DataAtualizacao.HasValue);
            Assert.AreEqual(processoAutoInfracao.DataAtualizacao.Value.Date, Today);
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Realizado_O_Campo_UsuarioAtualizacaoID_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(processoAutoInfracao.UsuarioAtualizacaoID, _usuarioLogado.UsuarioID);
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Realizado_O_Campo_ProcessoAIInstanciaJulgadoraID_Do_Processo_De_Auto_De_Infração_Não_Deve_Sofrer_Alteração()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            var processoAIInstanciaJulgadoraID = processoAutoInfracao.ProcessoAIInstanciaJulgadoraID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.ProcessoAIInstanciaJulgadoraID, processoAIInstanciaJulgadoraID);
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Realizado_O_Campo_UltimaAcaoValorID_Do_Processo_De_Auto_De_Infração_Deve_Ser_Enviado_para_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.UltimaAcaoValorID, EAcaoProcessoAutoInfracao.Enviado_para_Julgamento);
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Realizado_A_Situação_Do_Último_Histórico_Deve_Correspnder_A_Situação_Do_Processo_De_Auto_De_Infração()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.SituacaoValorID, processoAutoInfracao.SituacaoValorID);
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Realizado_O_Campo_AcaoValorID_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Ser_Enviado_para_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.AcaoValorID, EAcaoProcessoAutoInfracao.Enviado_para_Julgamento);
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Realizado_O_Campo_ProcessoAIInstanciaJulgadoraID_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Ser_A_Instância_Informada()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.ProcessoAIInstanciaJulgadoraID, processoAIJulgamento.ProcessoAIInstanciaJulgadoraID);
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Realizado_O_Campo_DataCadastro_Do_Último_Histórico_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.DataCadastro.Date, Today);
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Realizado_O_Campo_UsuarioCadastroID_Do_Último_Histórico_Deve_Ser_O_Usuário_Logado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, processoAIJulgamento.ProcessoAIInstanciaJulgadora.AreaID));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoAutoInfracao);

            processoAutoInfracao = _service.EnviarParaJulgamento(processoAIJulgamento, null, null, NomeBancoAtivo, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.UsuarioCadastroID, _usuarioLogado.UsuarioID);
        }

        private ProcessoAIJulgamento ProcessoAIJulgamentoValido()
        {
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID((int)EAreaInstancia.Câmara_Especializada_de_Agronomia)
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();
            var segundaInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Primeira Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                .ComArea(area)
                .ComProcessoAIInstanciaJulgadoraID(20)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var processoPrimeiraInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Primeira Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComArea(area)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComProximaInstanciaJulgadora(segundaInstancia)
                .Criar();
            var relator = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComNome("Relator")
                .ComPessoaID(1)
                .Criar();
            return ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAutoInfracao(ProcessoAutoInfracaoValido())
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComProcessoAIInstanciaJulgadora(processoPrimeiraInstancia)
                .ComDataEnvioInstancia(Today.AddDays(-5))
                .ComDataDecisaoInstancia(Today)
                .ComExercicioSessao(Today.Year)
                .ComRelatorProcesso(relator)
                .ComNumeroSessao(123)
                .ComTipoSessao(ETipoSessao.Extraordinária)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Grau_máximo)
                .ComProcessoAIJulgamentoID(1)
                .Criar();
        }
        private ProcessoAutoInfracao ProcessoAutoInfracaoValido()
        {
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();
            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Digital)
                .ComAreaAtual(areaAtual)
                .ComAreaOrigem(areaAtual)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .AdicionarDocumento(documento)
                .Criar();
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.GERADO)
                .Criar();
        }
        private ProcessoAutoInfracao ProcessoAutoInfracaoComJulgamentoComRecursoValido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID((int)EAreaInstancia.Câmara_Especializada_de_Agronomia)
                .ComDescricao(EAreaInstancia.Câmara_Especializada_de_Agronomia.Descricao())
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();
            var terceiraInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Terceira Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                .ComProcessoAIInstanciaJulgadoraID(30)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var segundaInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Segunda Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                .ComProximaInstanciaJulgadora(terceiraInstancia)
                .ComProcessoAIInstanciaJulgadoraID(20)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Instância")
                .ComSituacao(ESituacao.ATIVO)
                .ComArea(area)
                .ComProcessoAIInstanciaJulgadoraID(10)
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComProximaInstanciaJulgadora(segundaInstancia)
                .Criar();
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComProtocoloID(1052)
                .ComNumeroProtocolo("2018354646562")
                .ComTipoProtocolo(ETipoProtocolo.Defesa_Recurso)
                .Criar();
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComAnexoID(1)
                .ComNomeArquivo("Teste.pdf")
                .ComArquivoID(Guid.NewGuid())
                .ComChavePrimariaTabela(1)
                .ComNomeBanco("Teste")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var defesaRecurso = DefesaRecursoBuilder
                .CriarUmaNovaDefesaRecurso()
                .ComDefesaRecursoID(10)
                .ComDataDefesa(Today)
                .ComProtocolo(protocolo)
                .AdicionarAnexo(anexo)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            var recurso = ProcessoAIRecursoBuilder
                .CriarUmNovoProcessoAIRecurso()
                .ComSituacaoValorID(ESituacaoProcessoAIRecurso.ATIVO)
                .ComDefesaRecurso(defesaRecurso)
                .ComInstanciaJulgadora(julgamento.ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadora)
                .Criar();

            processoAutoInfracao.Julgamentos.Add(julgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = julgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = julgamento.ProcessoAIJulgamentoID;
            processoAutoInfracao.Recursos.Add(recurso);
            return processoAutoInfracao;
        }
        private void ConfigurarMock()
        {
            var processoAdministrativo = ProcessoAdministrativoTramitado(ProcessoAutoInfracaoValido().ProcessoAdministrativo, ProcessoAIJulgamentoValido().ProcessoAIInstanciaJulgadora.AreaID ?? 0);
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(15)
                .ComAreaCadastroID(processoAdministrativo.AreaAtualID)
                .ComDocumentoID(1)
                .ComTitulo("Titulo")
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .Criar();
            processoAdministrativo.Documentos.Add(processoAdmDocumento);

            _repository.Setup(_ => _.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAdministrativo);
            _anexoService.Setup(_ => _.ObterAtivosPorChaveENomeTabela(It.IsAny<int>(), It.IsAny<string>())).Returns(new List<Anexo>());
        }
    }
}