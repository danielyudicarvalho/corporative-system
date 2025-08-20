namespace Test.Logic.Modules.Service.Processo.AutoInfracao
{
    using Builders.Administracao;
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Cadastro.Arquivo.Documento;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.Postagem;
    using Builders.Fiscalizacao;
    using Builders.Processo;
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
    using global::Domain.Logic.Entities.Postagem;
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
    public class InformarJulgamentoProcessoAITest : BaseProcessoAIServiceTest
    {
        public InformarJulgamentoProcessoAITest()
        {
            _documentoAutomaticoJulgamento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComTipoDocumentoAutomatico(ETipoDocumentoAutomatico.Processo_de_Auto_de_Infração)
                .ComDescricao("Documento")
                .ComDocumentoID(1)
                .Automatico()
                .Criar();

            _repository.Setup(_ => _.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _repository.Setup(_ => _.Inserir(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _anexoService.Setup(_ => _.ObterAtivosPorChaveENomeTabela(It.IsAny<int>(), It.IsAny<string>())).Returns(new List<Anexo>());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Informar_Julgamento()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.InformarJulgamento(ProcessoAIJulgamentoValido(), null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Esteja_Com_Situação_Válida_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO;
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(ProcessoAIJulgamentoValido(), null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Esteja_Julgado_E_Não_Possua_Recurso_Informado_Para_A_Próxima_Instância_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.JULGADO;
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAutoInfracao.Julgamentos.Add(processoAIJulgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = processoAIJulgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = processoAIJulgamento.ProcessoAIJulgamentoID;
            processoAutoInfracao.Recursos.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(ProcessoAIJulgamentoValido(), null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Não_Tenha_Informado_A_Instância_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.NivelInstanciaValorID = 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Não_Tenha_Informado_A_Instância_Julgadora_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.ProcessoAIInstanciaJulgadoraID = 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Tenha_Informado_A_Instância_Julgadora_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Tenha_Informado_A_Instância_Julgadora_Que_Não_Esteja_Ativo_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            var processoInstancia = processoAIJulgamento.ProcessoAIInstanciaJulgadora;
            processoInstancia.SituacaoValorID = ESituacao.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoInstancia);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Não_Tenha_Informado_A_Data_Do_Envio_Para_A_Instância_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.DataEnvioInstancia = MinValue;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Tenha_Informado_A_Data_Do_Envio_Para_A_Instância_Maior_Que_O_Dia_De_Hoje_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.DataEnvioInstancia = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Tenha_Informado_A_Data_Do_Envio_Para_A_Instância_Menor_Que_A_Data_Do_Recebimento_Do_Processo_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.DataRecebimentoProcesso = Today;
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.DataEnvioInstancia = Today.AddDays(-1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Tenha_Informado_A_Data_Do_Envio_Para_A_Instância_No_Mesmo_Dia_Que_A_Data_Do_Recebimento_Do_Processo_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.DataRecebimentoProcesso = Today.AddHours(1);
            processoAutoInfracao.DataRecebimentoProcesso = processoAutoInfracao.DataRecebimentoProcesso.Value.AddMinutes(1);
            processoAutoInfracao.DataRecebimentoProcesso = processoAutoInfracao.DataRecebimentoProcesso.Value.AddSeconds(1);
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.DataEnvioInstancia = Today;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, new ControlePostagem(), null, NomeBanco, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Tenha_Informado_A_Data_Da_Conclusão_Do_Relator_Maior_Que_O_Dia_De_Hoje_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.DataConclusaoRelator = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Tenha_Informado_A_Data_Da_Conclusão_Do_Relator_Menor_Que_A_Data_Do_Recebimento_Do_Relator_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.DataConclusaoRelator = Today.AddDays(-1);
            processoAIJulgamento.DataRecebimentoRelator = Today;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Tenha_Informado_A_Data_De_Recebimento_Do_Relator_Maior_Que_O_Dia_De_Hoje_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.DataRecebimentoRelator = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Tenha_Informado_A_Data_De_Recebimento_Do_Relator_Menor_Que_A_Data_De_Envio_À_Instância_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.DataRecebimentoRelator = Today.AddDays(-1);
            processoAIJulgamento.DataEnvioInstancia = Today;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Não_Tenha_Informado_O_Relator_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.RelatorProcessoID = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Não_Tenha_Informado_O_Relator_E_O_Tipo_Da_Instância_Julgadora_Seja_Plenário_Do_CONFEA_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var primeiraInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Primeira Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var ultimoJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAutoInfracao(processoAutoInfracao)
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComProcessoAIInstanciaJulgadora(primeiraInstancia)
                .ComProcessoAIJulgamentoID(10)
                .Criar();
            processoAutoInfracao.ProcessoAIJulgamentoValido = ultimoJulgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = ultimoJulgamento.ProcessoAIJulgamentoID;
            processoAutoInfracao.Julgamentos.Add(ultimoJulgamento);
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.RelatorProcessoID = null;
            processoAIJulgamento.NivelInstanciaValorID = ENivelInstanciaProcesso.Segunda_Instância;
            processoAIJulgamento.ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadora.TipoInstanciaJulgadoraValorID = ETipoInstanciaJulgadora.Plenário_do_CONFEA;
            processoAIJulgamento.ProcessoAIInstanciaJulgadoraID = processoAIJulgamento.ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadoraID ?? 0;
            processoAIJulgamento.ProcessoAIInstanciaJulgadora = processoAIJulgamento.ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadora;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Não_Tenha_Informado_O_Exercício_Da_Sessão_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.ExercicioSessao = 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Tenha_Informado_O_Exercício_Da_Sessão_Posterior_Ao_Exercício_Corrente_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.ExercicioSessao = Today.Year + 1;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Não_Tenha_Informado_O_Número_Da_Sessão_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.NumeroSessao = 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Não_Tenha_Informado_O_Tipo_Da_Sessão_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.TipoSessaoValorID = 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Não_Tenha_Informado_A_Data_Da_Decisão_Da_Instância_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.DataDecisaoInstancia = MinValue;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Tenha_Informado_A_Data_Da_Decisão_Da_Instância_Maior_Que_O_Dia_De_Hoje_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.DataDecisaoInstancia = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Tenha_Informado_A_Data_Da_Decisão_Da_Instância_Menor_Que_A_Data_De_Conclusão_Do_Relator_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.DataDecisaoInstancia = Today.AddDays(-1);
            processoAIJulgamento.DataConclusaoRelator = Today;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Não_Tenha_Informado_A_Situação_Da_Penalidade_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.SituacaoPenalidadeValorID = 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Tenha_Informado_A_Situação_Da_Penalidade_Como_Nulidade_E_Não_Tenha_Informado_O_Motivo_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.SituacaoPenalidadeValorID = ESituacaoPenalidade.Nulidade;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Tenha_Informado_A_Situação_Da_Penalidade_Como_Nulidade_E_Tenha_Informado_O_Motivo_Inativo_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.SituacaoPenalidadeValorID = ESituacaoPenalidade.Nulidade;
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComProcessoMotivoID(147)
                .ComSituacao(ESituacao.INATIVO)
                .AdicionarSituacaoPenalidade(ESituacaoPenalidadeComSituacaoRelato.NULIDADE)
                .Criar();
            processoAIJulgamento.ProcessoMotivo = processoMotivo;
            processoAIJulgamento.ProcessoMotivoID = processoMotivo.ProcessoMotivoID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Tenha_Informado_A_Situação_Da_Penalidade_Como_Nulidade_E_Tenha_Informado_O_Motivo_Inválido_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.SituacaoPenalidadeValorID = ESituacaoPenalidade.Nulidade;
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComProcessoMotivoID(147)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            processoAIJulgamento.ProcessoMotivo = processoMotivo;
            processoAIJulgamento.ProcessoMotivoID = processoMotivo.ProcessoMotivoID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Tenha_Informado_A_Situação_Da_Penalidade_Como_Arquivamento_E_Não_Tenha_Informado_O_Motivo_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.SituacaoPenalidadeValorID = ESituacaoPenalidade.Arquivamento;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Tenha_Informado_A_Situação_Da_Penalidade_Como_Arquivamento_E_Tenha_Informado_O_Motivo_Inativo_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.SituacaoPenalidadeValorID = ESituacaoPenalidade.Arquivamento;
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComProcessoMotivoID(147)
                .ComSituacao(ESituacao.INATIVO)
                .AdicionarSituacaoPenalidade(ESituacaoPenalidadeComSituacaoRelato.ARQUIVAMENTO)
                .Criar();
            processoAIJulgamento.ProcessoMotivo = processoMotivo;
            processoAIJulgamento.ProcessoMotivoID = processoMotivo.ProcessoMotivoID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Tenha_Informado_A_Situação_Da_Penalidade_Como_Arquivamento_E_Tenha_Informado_O_Motivo_Inválido_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.SituacaoPenalidadeValorID = ESituacaoPenalidade.Arquivamento;
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComProcessoMotivoID(147)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            processoAIJulgamento.ProcessoMotivo = processoMotivo;
            processoAIJulgamento.ProcessoMotivoID = processoMotivo.ProcessoMotivoID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Julgamento_Que_Não_Tenha_Informado_O_Anexo_Da_Decisão_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.Anexo = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Já_Tenha_Julgamento_Em_Primeira_Instância_Pela_Câmara_E_O_Novo_Julgamento_Não_Tenha_Informado_Segunda_Instância_Não_Deve_Permitir_Informar_Julgamento()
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
                .ComDescricao("Terceira Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                .ComProcessoAIInstanciaJulgadoraID(20)
                .ComSituacao(ESituacao.ATIVO)
                .ComProximaInstanciaJulgadora(terceiraInstancia)
                .Criar();
            var primeiraInstancia = ProcessoAIInstanciaJulgadoraBuilder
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
                .ComProcessoAIInstanciaJulgadora(primeiraInstancia)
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
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Já_Tenha_Julgamento_Em_Primeira_Instância_Pela_Câmara_E_O_Novo_Julgamento_Não_Tenha_Informado_Instância_Plenário_Não_Deve_Permitir_Informar_Julgamento()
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
                .ComProcessoAIInstanciaJulgadoraID(20)
                .ComSituacao(ESituacao.ATIVO)
                .ComProximaInstanciaJulgadora(terceiraInstancia)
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
            processoAIJulgamento.NivelInstanciaValorID = ENivelInstanciaProcesso.Segunda_Instância;
            processoAIJulgamento.ProcessoAIInstanciaJulgadora = terceiraInstancia;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Já_Tenha_Julgamento_Em_Primeira_Instância_Pelo_Plenário_E_O_Novo_Julgamento_Não_Tenha_Informado_Segunda_Instância_Não_Deve_Permitir_Informar_Julgamento()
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
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Já_Tenha_Julgamento_Em_Primeira_Instância_Pelo_Plenário_E_O_Novo_Julgamento_Não_Tenha_Informado_Instância_Confea_Não_Deve_Permitir_Informar_Julgamento()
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
            var primeiraInstancia = ProcessoAIInstanciaJulgadoraBuilder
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
                .ComProcessoAIInstanciaJulgadora(primeiraInstancia)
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
            processoAIJulgamento.ProcessoAIInstanciaJulgadora = primeiraInstancia;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Já_Tenha_Julgamento_Em_Segunda_Instância_Pelo_Plenário_E_O_Novo_Julgamento_Não_Tenha_Informado_Terceira_Instância_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relator = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComNome("Relator")
                .ComPessoaID(1)
                .Criar();
            var terceiraInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Segunda Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                .ComProcessoAIInstanciaJulgadoraID(20)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var processoSegundaInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Segunda Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComProximaInstanciaJulgadora(terceiraInstancia)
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
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Já_Tenha_Julgamento_Em_Segunda_Instância_Pelo_Plenário_E_O_Novo_Julgamento_Não_Tenha_Informado_Instância_Confea_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relator = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComNome("Relator")
                .ComPessoaID(1)
                .Criar();
            var terceiraInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Segunda Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                .ComProcessoAIInstanciaJulgadoraID(20)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var segundaInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Segunda Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComProximaInstanciaJulgadora(terceiraInstancia)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComNivelInstancia(ENivelInstanciaProcesso.Segunda_Instância)
                .ComProcessoAIInstanciaJulgadora(segundaInstancia)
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
            processoAIJulgamento.ProcessoAIInstanciaJulgadora = segundaInstancia;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Não_Tenha_Julgamento_E_O_Novo_Julgamento_Tenha_Informado_Segunda_Instância_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.NivelInstanciaValorID = ENivelInstanciaProcesso.Segunda_Instância;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Não_Tenha_Julgamento_E_O_Novo_Julgamento_Tenha_Informado_Instância_Confea_Não_Deve_Permitir_Informar_Julgamento()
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
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Não_Tenha_Documento_Automático_Para_O_Serviço_Do_Processo_Com_O_Tipo_Julgamento_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            var documentoAutomaticoAutoInfracao = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComTipoDocumentoAutomatico(ETipoDocumentoAutomatico.Processo_de_Auto_de_Infração)
                .ComDescricao("Documento")
                .ComDocumentoID(1)
                .Automatico()
                .Criar();
            documentoAutomaticoAutoInfracao.EhValido = false;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomaticoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_A_Data_De_Envio_Do_AR_For_Menor_Que_A_Decisao_Da_Instancia_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.GeradoOficioManual = true;
            processoAIJulgamento.ProcessoAutoInfracao.DataRecebimentoProcesso = Today;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            var controle = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComNumeroAR("MS333333333BR")
                .ComDataPostagem((processoAIJulgamento.DataDecisaoInstancia ?? MinValue).AddDays(-1))
                .Criar();

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, controle, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_A_Data_De_Recebimento_Do_AR_For_Menor_Que_A_Decisao_Da_Instancia_Não_Deve_Permitir_Informar_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.GeradoOficioManual = true;
            processoAIJulgamento.ProcessoAutoInfracao.DataRecebimentoProcesso = Today;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            var controle = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComNumeroAR("MS333333333BR")
                .ComDataPostagem(processoAIJulgamento.DataDecisaoInstancia ?? MinValue)
                .ComDataRecebimento((processoAIJulgamento.DataDecisaoInstancia ?? MinValue).AddDays(-1))
                .Criar();

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, controle, null, NomeBanco, _usuarioLogado);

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
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(documentoAutomaticoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, documentoRecurso, NomeBanco, _usuarioLogado);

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
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Cadastro_De_Julgamento_Realizado_O_Processo_De_Auto_De_Infração_Deve_Possuir_Julgamentos()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, null, NomeBanco, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.Julgamentos.Any());
        }

        [Test]
        public void Dado_Um_Cadastro_De_Julgamento_Realizado_O_Campo_SituaçãoValorID_Do_Último_Julgamento_Deve_Ser_Ativo()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, new ControlePostagem(), null, NomeBanco, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.Julgamentos.Last().SituacaoValorID, ESituacaoProcessoAIJulgamento.ATIVO);
        }

        [Test]
        public void Dado_Um_Cadastro_De_Julgamento_Realizado_O_Campo_ProcessoAIJulgamentoValido_Deve_Corresponder_Ao_Último_Julgamento_Ativo()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, new ControlePostagem(), null, NomeBanco, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last(), processoAutoInfracao.ProcessoAIJulgamentoValido);
        }

        [Test]
        public void Dado_Um_Cadastro_De_Julgamento_Realizado_De_Um_Processo_De_Auto_De_Infração_Que_Estava_Em_Reanálise_O_Campo_ProcessoAIJulgamentoAnteriorID_Do_Último_Julgamento_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.REANÁLISE;
            var processoAIJulgamentoCancelado = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComSituacao(ESituacaoProcessoAIJulgamento.CANCELADO)
                .ComProcessoAIJulgamentoID(1)
                .Criar();
            processoAutoInfracao.Julgamentos.Add(processoAIJulgamentoCancelado);
            processoAutoInfracao.ProcessoAIJulgamentoValido = processoAIJulgamentoCancelado;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = processoAIJulgamentoCancelado.ProcessoAIJulgamentoID;
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, new ControlePostagem(), null, NomeBanco, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.Julgamentos.Last().ProcessoAIJulgamentoAnteriorID.HasValue);
        }

        [Test]
        public void Dado_Um_Cadastro_De_Julgamento_Realizado_De_Um_Processo_De_Auto_De_Infração_Que_Estava_Em_Reanálise_O_Campo_ProcessoMotivoID_Não_Deve_Possuir_Valor()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.REANÁLISE;
            processoAutoInfracao.ProcessoMotivoID = 10;
            var processoAIJulgamentoCancelado = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComSituacao(ESituacaoProcessoAIJulgamento.CANCELADO)
                .ComProcessoAIJulgamentoID(1)
                .Criar();
            processoAutoInfracao.Julgamentos.Add(processoAIJulgamentoCancelado);
            processoAutoInfracao.ProcessoAIJulgamentoValido = processoAIJulgamentoCancelado;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = processoAIJulgamentoCancelado.ProcessoAIJulgamentoID;
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, new ControlePostagem(), null, NomeBanco, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(processoAutoInfracao.ProcessoMotivoID.HasValue);
        }

        [Test]
        public void Dado_Um_Cadastro_De_Julgamento_Realizado_De_Um_Processo_De_Auto_De_Infração_Que_Estava_Em_Reanálise_O_Campo_Justificativa_Não_Deve_Possuir_Valor()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.REANÁLISE;
            processoAutoInfracao.Justificativa = "Justificativa";
            var processoAIJulgamentoCancelado = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComSituacao(ESituacaoProcessoAIJulgamento.CANCELADO)
                .ComProcessoAIJulgamentoID(1)
                .Criar();
            processoAutoInfracao.Julgamentos.Add(processoAIJulgamentoCancelado);
            processoAutoInfracao.ProcessoAIJulgamentoValido = processoAIJulgamentoCancelado;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = processoAIJulgamentoCancelado.ProcessoAIJulgamentoID;
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, new ControlePostagem(), null, NomeBanco, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(string.IsNullOrEmpty(processoAutoInfracao.Justificativa));
        }

        [Test]
        public void Dado_Um_Cadastro_De_Julgamento_Realizado_De_Um_Processo_De_Auto_De_Infração_Que_Estava_Em_Reanálise_O_Campo_ProcessoAIJulgamentoAnteriorID_Deve_Corresponder_Ao_ProcessoAIJulgamentoID_Do_Último_Julgamento_Cancelado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.REANÁLISE;
            var processoAIJulgamentoCancelado = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComSituacao(ESituacaoProcessoAIJulgamento.CANCELADO)
                .ComProcessoAIJulgamentoID(1)
                .Criar();
            processoAutoInfracao.Julgamentos.Add(processoAIJulgamentoCancelado);
            processoAutoInfracao.ProcessoAIJulgamentoValido = processoAIJulgamentoCancelado;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = processoAIJulgamentoCancelado.ProcessoAIJulgamentoID;
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, new ControlePostagem(), null, NomeBanco, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.Julgamentos.Last().ProcessoAIJulgamentoAnteriorID.HasValue);
            Assert.AreEqual(processoAutoInfracao.Julgamentos.Last().ProcessoAIJulgamentoAnteriorID, processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.CANCELADO).LastOrDefault()?.ProcessoAIJulgamentoID);
        }

        [Test]
        public void Dado_Um_Cadastro_De_Julgamento_Realizado_Em_Que_A_Situação_Da_Penalidade_Seja_Diferente_De_Arquivado_A_Situação_Do_Processo_Deve_Ser_Julgado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, new ControlePostagem(), null, NomeBanco, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.SituacaoValorID, ESituacaoProcessoAutoInfracao.JULGADO);
        }

        [Test]
        public void Dado_Um_Cadastro_De_Julgamento_Realizado_O_Campo_DataAtualizacao_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, new ControlePostagem(), null, NomeBanco, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.DataAtualizacao.HasValue);
        }

        [Test]
        public void Dado_Um_Cadastro_De_Julgamento_Realizado_O_Campo_DataAtualizacao_Do_Processo_De_Auto_De_Infração_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, new ControlePostagem(), null, NomeBanco, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.DataAtualizacao.HasValue);
            Assert.AreEqual(processoAutoInfracao.DataAtualizacao.Value.Date, Today);
        }

        [Test]
        public void Dado_Um_Cadastro_De_Julgamento_Realizado_O_Campo_UsuarioAtualizacaoID_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, new ControlePostagem(), null, NomeBanco, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.UsuarioAtualizacaoID.HasValue);
        }

        [Test]
        public void Dado_Um_Cadastro_De_Julgamento_Realizado_O_Campo_UsuarioAtualizacaoID_Do_Processo_De_Auto_De_Infração_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, new ControlePostagem(), null, NomeBanco, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.UsuarioAtualizacaoID, _usuarioLogado.UsuarioID);
        }

        [Test]
        public void Dado_Um_Cadastro_De_Julgamento_Realizado_O_Campo_UltimaAcaoValorID_Do_Processo_De_Auto_De_Infração_Deve_Ser_Julgado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, new ControlePostagem(), null, NomeBanco, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.UltimaAcaoValorID, EAcaoProcessoAutoInfracao.Julgado);
        }

        [Test]
        public void Dado_Um_Cadastro_De_Julgamento_Realizado_A_Situação_Do_Último_Histórico_Deve_Correspnder_A_Situação_Do_Processo_De_Auto_De_Infração()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            processoAIJulgamento.SituacaoPenalidadeValorID = ESituacaoPenalidade.Arquivamento;
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComProcessoMotivoID(147)
                .ComSituacao(ESituacao.ATIVO)
                .AdicionarSituacaoPenalidade(ESituacaoPenalidadeComSituacaoRelato.ARQUIVAMENTO)
                .Criar();
            processoAIJulgamento.ProcessoMotivo = processoMotivo;
            processoAIJulgamento.ProcessoMotivoID = processoMotivo.ProcessoMotivoID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, new ControlePostagem(), null, NomeBanco, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.SituacaoValorID, processoAutoInfracao.SituacaoValorID);
        }

        [Test]
        public void Dado_Um_Cadastro_De_Julgamento_Realizado_Em_Que_A_Situação_Da_Penalidade_Seja_Diferente_De_Arquivado_A_Ação_Do_Último_Histórico_Deve_Ser_Julgado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, new ControlePostagem(), null, NomeBanco, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.AcaoValorID, EAcaoProcessoAutoInfracao.Julgado);
        }

        [Test]
        public void Dado_Um_Cadastro_De_Julgamento_Realizado_O_Campo_ProcessoAIJulgamentoID_Do_Último_Histórico_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, new ControlePostagem(), null, NomeBanco, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(ultimoHistorico.ProcessoAIJulgamentoID.HasValue);
        }

        [Test]
        public void Dado_Um_Cadastro_De_Julgamento_Realizado_O_Campo_ProcessoAIJulgamentoID_Do_Último_Histórico_Deve_Corresponder_Ao_ProcessoAIJulgamentoID_Do_Último_Julgamento_Do_Processo_De_Auto_De_Infração()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, new ControlePostagem(), null, NomeBanco, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(ultimoHistorico.ProcessoAIJulgamentoID.HasValue);
            Assert.AreEqual(ultimoHistorico.ProcessoAIJulgamentoID, processoAutoInfracao.Julgamentos.Last().ProcessoAIJulgamentoID);
        }

        [Test]
        public void Dado_Um_Cadastro_De_Julgamento_Realizado_O_Campo_DataCadastro_Do_Último_Histórico_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, new ControlePostagem(), null, NomeBanco, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.DataCadastro.Date, Today);
        }

        [Test]
        public void Dado_Um_Cadastro_De_Julgamento_Realizado_O_Campo_UsuarioCadastroID_Do_Último_Histórico_Deve_Ser_O_Usuário_Logado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, new ControlePostagem(), null, NomeBanco, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.UsuarioCadastroID, _usuarioLogado.UsuarioID);
        }

        [Test]
        public void Dado_Um_Envio_Para_Julgamento_Realizado_Em_Que_O_Processo_De_Auto_De_Infração_Possua_Recurso_Para_A_Próxima_Instância_Do_Último_Julgamento_O_Recurso_Deve_Possuir_Documentos()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoComJulgamentoComRecursoValido();
            var processoAIJulgamento = ProcessoAIJulgamentoValido();
            var tipoInstanciaJulgadoraValorID = processoAutoInfracao.Julgamentos.Last().ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadora.TipoInstanciaJulgadoraValorID;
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
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(_documentoAutomaticoJulgamento);
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAIJulgamento.ProcessoAIInstanciaJulgadora);

            processoAutoInfracao = _service.InformarJulgamento(processoAIJulgamento, null, documentoRecurso, NomeBanco, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ObterRecursoAtivosPorInstanciaJulgadora(tipoInstanciaJulgadoraValorID).Any());
            Assert.True(processoAutoInfracao.ObterRecursoAtivosPorInstanciaJulgadora(tipoInstanciaJulgadoraValorID).All(x => x.Documentos.Any()));
        }

        private ProcessoAIJulgamento ProcessoAIJulgamentoValido()
        {
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComAnexoID(1)
                .ComArquivo(new byte[10])
                .ComArquivoID(Guid.NewGuid())
                .ComNomeArquivo("Nome.pdf")
                .ComNomeBanco(NomeBanco)
                .ComNomeTabela("NomeTabela")
                .ComSituacao(ESituacao.ATIVO)
                .ComChavePrimariaTabela(1)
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
                .ComProcessoAIInstanciaJulgadoraID(20)
                .ComSituacao(ESituacao.ATIVO)
                .ComProximaInstanciaJulgadora(terceiraInstancia)
                .Criar();
            var processoPrimeiraInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Primeira Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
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
                .ComAnexo(anexo)
                .ComProcessoAIJulgamentoID(1)
                .Criar();
        }
        private ProcessoAutoInfracao ProcessoAutoInfracaoValido()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("65035520846")
                .ComPessoaID(5)
                .ComNome("Interessado")
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .Criar();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(pessoaFisica)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComPessoa(profissional)
                .ComCpfCnpj(pessoa.CpfCnpj)
                .ComPessoaID(pessoa.PessoaID)
                .ComNome(pessoa.Nome)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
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
                .ComUsuarioRecebimentoAtualID(5)
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .AdicionarInteressado(interessado)
                .AdicionarDocumento(documento)
                .Criar();
            var endereco = EnderecoFiscalizacaoBuilder
                .CriarUmNovoEndereco()
                .ComCep("99999998")
                .ComBairro("Bairro Alterado")
                .ComComplemento("Complemento Alterado")
                .ComLogradouro("Logradouro Alterado")
                .ComMunicipioID(11)
                .ComNumero("Número")
                .Criar();
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.GERADO)
                .ComEnderecoAutuado(endereco)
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
    }
}