namespace Test.Logic.Modules.Service.Processo.AutoInfracao
{
    using Builders.Cadastro;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.AutoInfracao;
    using global::Domain.Logic.Services.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class AtualizarProcessoAITest : BaseServiceTest
    {
        private readonly Mock<IProcessoAutoInfracaoRepository> _repository;
        private readonly IAtualizarProcessoAIService _service;

        public AtualizarProcessoAITest()
        {
            _repository = new Mock<IProcessoAutoInfracaoRepository>();
            var tramitarProcessoAdministrativoService = new Mock<ITramitarProcessoAdministrativoService>();
            var receberProcessoAdministrativoService = new Mock<IReceberProcessoAdministrativoService>();

            _repository.Setup(x => x.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);

            _service = new AtualizarProcessoAIService(_repository.Object, tramitarProcessoAdministrativoService.Object, receberProcessoAdministrativoService.Object);
        }

        [Test]
        public void Ao_Tentar_Atualizar_Processo_Assinado_Que_Estao_Aguardando_Assinatura_E_Não_Encontrar_Registro_Na_Base_De_Dados_Retornar_Mensagem_Informativa()
        {
            _repository.Setup(x => x.ObterProcessosComParcelasEmAbertoQueForamPagas()).Returns(new List<ProcessoAutoInfracao>().AsQueryable());
            _repository.Setup(x => x.ObterProcessosComConfissaoDividaQueForamAssinadas()).Returns(new List<ProcessoAutoInfracao>().AsQueryable());
            _repository.Setup(x => x.ObterProcessosComSituacaoEmPagamentoQueForamQuitados()).Returns(new List<ProcessoAutoInfracao>().AsQueryable());
            _repository.Setup(x => x.ObterProcessosQueEstaoAguardandoAssinaturaEForamAssinados()).Returns(new List<ProcessoAutoInfracao>().AsQueryable());

            var atualizarProcessoAI = _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            Assert.True(atualizarProcessoAI.Mensagens.Contains("Não foi encontrado processo que estava aguardando assinatura e foi assinado!"));
        }

        [Test]
        public void Ao_Atualizar_Processo_Assinado_Que_A_Situacao_Do_Processo_Nao_Esta_Aguardando_Assinatura_Retornar_Quebra_De_Regra()
        {
            var processoAI = ObterProcessoParaAssinatura();
            processoAI.SituacaoValorID = ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO;
            _repository.Setup(x => x.ObterProcessosQueEstaoAguardandoAssinaturaEForamAssinados()).Returns(new List<ProcessoAutoInfracao> { processoAI }.AsQueryable());

            _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            Assert.False(processoAI.EhValido, processoAI.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_Processo_Assinado_Que_A_Situacao_Do_Julgamento_Valido_Nao_Esta_Ativa_Retornar_Quebra_De_Regra()
        {
            var processoAI = ObterProcessoParaAssinatura();
            processoAI.ProcessoAIJulgamentoValido.SituacaoValorID = ESituacaoProcessoAIJulgamento.CANCELADO;
            _repository.Setup(x => x.ObterProcessosQueEstaoAguardandoAssinaturaEForamAssinados()).Returns(new List<ProcessoAutoInfracao> { processoAI }.AsQueryable());

            _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            Assert.False(processoAI.EhValido, processoAI.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_Processo_Assinado_E_A_Decisao_Nao_Foi_Informada_Retornar_Quebra_De_Regra()
        {
            var processoAI = ObterProcessoParaAssinatura();
            processoAI.ProcessoAIJulgamentoValido.ProcessoAdmDocumento = null;
            _repository.Setup(x => x.ObterProcessosQueEstaoAguardandoAssinaturaEForamAssinados()).Returns(new List<ProcessoAutoInfracao> { processoAI }.AsQueryable());

            _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            Assert.False(processoAI.EhValido, processoAI.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_Processo_Assinado_E_A_Decisao_Nao_Foi_Completamente_Assinada_Retornar_Quebra_De_Regra()
        {
            var processoAI = ObterProcessoParaAssinatura();
            processoAI.ProcessoAIJulgamentoValido.ProcessoAdmDocumento.Assinaturas.Add(
                ProcessoAdmControleAssinaturaBuilder.CriarUmNovoProcessoAdmControleAssinatura()
                    .ComSituacaoValorID(ESituacao.ATIVO)
                    .ComUsuarioDeveAssinarID(5)
                    .ComUsuarioCadastroID(4)
                    .ComDataCadastro(Today)
                    .Criar());

            _repository.Setup(x => x.ObterProcessosQueEstaoAguardandoAssinaturaEForamAssinados()).Returns(new List<ProcessoAutoInfracao> { processoAI }.AsQueryable());

            _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            Assert.False(processoAI.EhValido, processoAI.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_Processo_Assinado_Que_Estao_Aguardando_Assinatura_Verifica_Se_Os_Dados_Foram_Atualizados_Corretamente()
        {
            var processoAI = ObterProcessoParaAssinatura();
            _repository.Setup(x => x.ObterProcessosQueEstaoAguardandoAssinaturaEForamAssinados()).Returns(new List<ProcessoAutoInfracao> { processoAI }.AsQueryable());

            _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);
            var historico = processoAI.Historicos.Last();

            Assert.AreEqual(ESituacaoProcessoAutoInfracao.JULGADO, historico.SituacaoValorID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, historico.UsuarioCadastroID);
            Assert.AreEqual(EAcaoProcessoAutoInfracao.Julgado, historico.AcaoValorID);
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.JULGADO, processoAI.SituacaoValorID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, processoAI.UsuarioAtualizacaoID);
            Assert.True(processoAI.EhValido);
        }

        [Test]
        public void Ao_Tentar_Atualizar_Processo_Com_Confissao_De_Dívida_Que_Estao_Com_Parcelas_Em_Aberto_E_Não_Encontrar_Registro_Com_Pagamento_Na_Base_De_Dados_Retornar_Mensagem_Informativa()
        {
            var atualizarProcessoAI = _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            Assert.True(atualizarProcessoAI.Mensagens.Contains("Não foi encontrado processo com situação em pagamento que foi quitado!"));
        }

        [Test]
        public void Ao_Atualizar_Processo_Com_Parcelas_Pagas_Verifica_Se_Os_Dados_Foram_Atualizados_Corretamente()
        {
            var dataPagamento = Today.AddDays(-5);
            const int valorPago = 150;
            var tituloMovimento = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComDataCredito(dataPagamento)
                .ComDataPagamento(dataPagamento)
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .ComValor(valorPago)
                .ComGuiaID(15)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(valorPago)
                .ComGuiaID(15)
                .AdicionarMovimento(tituloMovimento)
                .ComExercicio(Today.Year)
                .Criar();
            var boleto = BoletoBuilder.CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .ComValor(valorPago)
                .ComBoletoID(10)
                .AdicionarGuia(guia)
                .Criar();
            var confissaoParcela = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComNumero(1)
                .ComBoleto(boleto)
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComValor(150)
                .Criar();
            var confissaoDivida = ProcessoAIConfissaoDividaBuilder
                .CriarUmNovoProcessoAIConfissaoDivida()
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComProcessoAIConfissaoDividaID(1)
                .AdicionarParcela(confissaoParcela)
                .Criar();
            confissaoParcela.ConfissaoDivida = confissaoDivida;
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtualID(EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA)
                .Criar();
            var processoAI = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarConfissaoDivida(confissaoDivida)
                .Criar();
            _repository.Setup(x => x.ObterProcessosComParcelasEmAbertoQueForamPagas()).Returns(new List<ProcessoAutoInfracao> { processoAI }.AsQueryable());

            _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            var parcela = processoAI.ConfissoesDeDivida.Last().Parcelas.Last();
            var confissao = processoAI.ConfissoesDeDivida.Last();
            Assert.AreEqual(dataPagamento, parcela.DataPagamento);
            Assert.AreEqual(valorPago, parcela.ValorPago);
            Assert.AreEqual(_usuarioLogado.UsuarioID, parcela.UsuarioAtualizacaoID);
            Assert.AreEqual(1, confissao.TotalParcelaPaga);
        }

        [Test]
        public void Ao_Tentar_Atualizar_Processo_Confissao_Dívida_Assinado_Que_Estao_Aguardando_Assinatura_E_Não_Encontrar_Registro_Na_Base_De_Dados_Retornar_Mensagem_Informativa()
        {
            var atualizarProcessoAI = _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            Assert.True(atualizarProcessoAI.Mensagens.Contains("Não foi encontrado processo com confissão de dívida assinada!"));
        }

        [Test]
        public void Ao_Atualizar_Processo_Confissao_Dívida_Assinado_Que_Estao_Aguardando_Assinatura_Verifica_Se_Os_Dados_Foram_Atualizados_Corretamente()
        {
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComProcessoAIJulgamentoID(1)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtualID(EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA)
                .Criar();
            var processoAI = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.JULGADO)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComProcessoAdministrativo(processoAdm)
                .Criar();
            _repository.Setup(x => x.ObterProcessosComConfissaoDividaQueForamAssinadas()).Returns(new List<ProcessoAutoInfracao> { processoAI }.AsQueryable());

            _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);
            var historico = processoAI.Historicos.Last();

            Assert.AreEqual(ESituacaoProcessoAutoInfracao.EM_PAGAMENTO, historico.SituacaoValorID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, historico.UsuarioCadastroID);
            Assert.AreEqual(EAcaoProcessoAutoInfracao.Nova_Confissão_de_Dívida, historico.AcaoValorID);
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.EM_PAGAMENTO, processoAI.SituacaoValorID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, processoAI.UsuarioAtualizacaoID);
        }

        [Test]
        public void Ao_Tentar_Atualizar_Processo_Em_Pagamento_E_Não_Encontrar_Registro_Na_Base_De_Dados_Retornar_Mensagem_Informativa()
        {
            var atualizarProcessoAI = _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            Assert.True(atualizarProcessoAI.Mensagens.Contains("Não foi encontrado processo com situação em pagamento que foi quitado!"));
        }

        [Test]
        public void Ao_Atualizar_Processo_Em_Pagamento_E_Possuir_Mais_De_Uma_Confissao_Ativa_Retornar_Mensagem()
        {
            var dataPagamento = Today.AddDays(-5);
            const int valorPago = 150;
            var confissaoParcela = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComNumero(1)
                .ComValorPago(valorPago)
                .ComDataPagamento(dataPagamento)
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComValor(150)
                .Criar();
            var confissaoDivida = ProcessoAIConfissaoDividaBuilder
                .CriarUmNovoProcessoAIConfissaoDivida()
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComProcessoAIConfissaoDividaID(1)
                .ComTotalParcelaPaga(1)
                .ComValor(valorPago)
                .AdicionarParcela(confissaoParcela)
                .Criar();
            var processoAI = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.EM_PAGAMENTO)
                .AdicionarConfissaoDivida(confissaoDivida)
                .AdicionarConfissaoDivida(confissaoDivida)
                .Criar();
            _repository.Setup(x => x.ObterProcessosComSituacaoEmPagamentoQueForamQuitados()).Returns(new List<ProcessoAutoInfracao> { processoAI }.AsQueryable());

            var atualizarProcessoAI = _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            Assert.True(atualizarProcessoAI.Mensagens.Contains("O processo nº   possui mais de uma Confissão de Dívida informado!"));
        }

        [Test]
        public void Ao_Atualizar_Processo_Em_Pagamento_Que_Foram_Quitados_Verifica_Se_Os_Dados_Foram_Atualizados_Corretamente()
        {
            var dataPagamento = Today.AddDays(-5);
            const int valorPago = 150;
            var confissaoParcela = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComNumero(1)
                .ComValorPago(valorPago)
                .ComDataPagamento(dataPagamento)
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComValor(150)
                .Criar();
            var confissaoDivida = ProcessoAIConfissaoDividaBuilder
                .CriarUmNovoProcessoAIConfissaoDivida()
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComProcessoAIConfissaoDividaID(1)
                .ComTotalParcelaPaga(1)
                .ComValor(valorPago)
                .AdicionarParcela(confissaoParcela)
                .Criar();
            var processoAI = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.EM_PAGAMENTO)
                .AdicionarConfissaoDivida(confissaoDivida)
                .Criar();
            _repository.Setup(x => x.ObterProcessosComSituacaoEmPagamentoQueForamQuitados()).Returns(new List<ProcessoAutoInfracao> { processoAI }.AsQueryable());

            _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            Assert.AreEqual(ESituacaoProcessoAutoInfracao.MULTA_QUITADA, processoAI.SituacaoValorID);
            Assert.True(processoAI.Historicos.Any(h => h.SituacaoValorID == ESituacaoProcessoAutoInfracao.MULTA_QUITADA && h.AcaoValorID == EAcaoProcessoAutoInfracao.Atualizar_Situação));
            Assert.AreEqual(_usuarioLogado.UsuarioID, processoAI.UsuarioAtualizacaoID);
        }
        
        [Test]
        public void Ao_Atualizar_Processo_Em_Pagamento_Que_Foram_Quitados_E_Os_Mesmos_Possuirem_Motoivo_E_Justificativa_Os_Campos_Devem_Ser_Apagados()
        {
            var dataPagamento = Today.AddDays(-5);
            const int valorPago = 150;
            var confissaoParcela = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComNumero(1)
                .ComValorPago(valorPago)
                .ComDataPagamento(dataPagamento)
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComValor(150)
                .Criar();
            var confissaoDivida = ProcessoAIConfissaoDividaBuilder
                .CriarUmNovoProcessoAIConfissaoDivida()
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComProcessoAIConfissaoDividaID(1)
                .ComTotalParcelaPaga(1)
                .ComValor(valorPago)
                .AdicionarParcela(confissaoParcela)
                .Criar();
            var processoAI = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.EM_PAGAMENTO)
                .ComJustificativa("TESTE")
                .ComProcessoMotivoID(55)
                .AdicionarConfissaoDivida(confissaoDivida)
                .Criar();
            _repository.Setup(x => x.ObterProcessosComSituacaoEmPagamentoQueForamQuitados()).Returns(new List<ProcessoAutoInfracao> { processoAI }.AsQueryable());

            _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            Assert.AreEqual(ESituacaoProcessoAutoInfracao.MULTA_QUITADA, processoAI.SituacaoValorID);
            Assert.True(processoAI.Historicos.Any(h => h.SituacaoValorID == ESituacaoProcessoAutoInfracao.MULTA_QUITADA && h.AcaoValorID == EAcaoProcessoAutoInfracao.Atualizar_Situação));
            Assert.AreEqual(_usuarioLogado.UsuarioID, processoAI.UsuarioAtualizacaoID);
            Assert.AreEqual(null,processoAI.Justificativa);
            Assert.AreEqual(null, processoAI.ProcessoMotivoID);
        }
        
        [Test]
        public void Ao_Atualizar_Processo_Que_Não_Esta_Regularizado_E_Foram_E_O_Titulo_Financeiro_Possuir_Saldo_Não_Regularizar()
        {
            var movimento = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComValor(1000)
                .ComDataCredito(Today)
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .Criar();
            var titulo = TituloBuilder.CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComSaldo(500)
                .ComValor(1500)
                .AdicionarMovimento(movimento)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComTitulo(titulo)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComProcessoAIJulgamentoID(15)
                .Criar();
            var processoAI = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.EM_PAGAMENTO)
                .ComProcessoAIJulgamentoValido(julgamento)
                .Criar();
            _repository.Setup(x => x.ObterProcessosComSituacaoEmPagamentoQueForamQuitados()).Returns(new List<ProcessoAutoInfracao> { processoAI }.AsQueryable());

            _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            Assert.AreNotEqual(ESituacaoProcessoAutoInfracao.MULTA_QUITADA, processoAI.SituacaoValorID);
        }

        [Test]
        public void Ao_Atualizar_Processo_Que_Não_Esta_Regularizado_E_Foram_Quitados_Verifica_Se_Os_Dados_Foram_Atualizados_Corretamente()
        {
            var movimento = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComValor(1500)
                .ComDataCredito(Today)
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComSaldo(0)
                .ComValor(1500)
                .AdicionarMovimento(movimento)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComTitulo(titulo)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComProcessoAIJulgamentoID(15)
                .Criar();
            var processoAI = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.EM_PAGAMENTO)
                .ComProcessoAIJulgamentoValido(julgamento)
                .Criar();
            _repository.Setup(x => x.ObterProcessosComSituacaoEmPagamentoQueForamQuitados()).Returns(new List<ProcessoAutoInfracao> { processoAI }.AsQueryable());

            _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            Assert.AreEqual(ESituacaoProcessoAutoInfracao.MULTA_QUITADA, processoAI.SituacaoValorID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, processoAI.UsuarioAtualizacaoID);
        }

        [Test]
        public void Ao_Atualizar_Processo_Com_Boletos_Gerados_Que_Não_Foram_Vinculados_Verifica_Se_Os_Dados_Foram_Atualizados_Corretamente()
        {
            const int valor = 150;
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComBoletoID(1)
                .ComNossoNumero("140000000003698349")
                .ComValor(valor)
                .ComDataVencimento(Today)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComValor(valor)
                .ComSaldo(valor)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComBoleto(boleto)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(valor)
                .ComDataVencimento(Today)
                .ComNumeroDeParcela(1)
                .ComTitulo(titulo)
                .ComExercicio(Today.Year)
                .Criar();
            var confissaoParcela = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComNumero(1)
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComValor(valor)
                .AdicionarGuia(guia)
                .Criar();
            var confissaoDivida = ProcessoAIConfissaoDividaBuilder
                .CriarUmNovoProcessoAIConfissaoDivida()
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComProcessoAIConfissaoDividaID(1)
                .ComValor(valor)
                .AdicionarParcela(confissaoParcela)
                .Criar();
            var processoAI = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.EM_PAGAMENTO)
                .AdicionarConfissaoDivida(confissaoDivida)
                .Criar();
            _repository.Setup(x => x.ObterProcessosCujaAsParcelasDaConfissaoNaoEstaoComBoletoPreenchidosMasJaForamGerados()).Returns(new List<ProcessoAutoInfracao> { processoAI }.AsQueryable());

            _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            Assert.AreEqual(boleto.NossoNumero, confissaoParcela.NossoNumero);
            Assert.AreEqual(boleto.BoletoID, confissaoParcela.BoletoID);
        }

        [Test]
        public void Ao_Atualizar_Processo_Com_Confissao_Com_Parcela_Com_Boletos_Substituidos_Verifica_Se_Os_Dados_Foram_Atualizados_Corretamente()
        {
            const int valor = 150;
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComBoletoID(1)
                .ComNossoNumero("140000000003698373")
                .ComValor(valor)
                .ComDataVencimento(Today)
                .Criar();
            var boletoSubstituido = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.SUBSTITUÍDO)
                .ComBoletoID(1)
                .ComNossoNumero("140000000003698349")
                .ComValor(valor)
                .ComDataVencimento(Today.AddDays(-1))
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComValor(valor)
                .ComSaldo(valor)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            var guiaSubstituida = GuiaBuilder
                .CriarUmaGuia()
                .ComBoleto(boletoSubstituido)
                .ComSituacao(ESituacaoGuia.CANCELADO)
                .ComValor(valor)
                .ComDataVencimento(Today.AddDays(-1))
                .ComNumeroDeParcela(1)
                .ComTitulo(titulo)
                .ComExercicio(Today.Year)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComBoleto(boleto)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(valor)
                .ComDataVencimento(Today)
                .ComNumeroDeParcela(1)
                .ComTitulo(titulo)
                .ComExercicio(Today.Year)
                .Criar();
            titulo.Guias.Add(guiaSubstituida);
            titulo.Guias.Add(guia);
            boletoSubstituido.Guias.Add(guiaSubstituida);
            var confissaoParcela = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComNumero(1)
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComValor(valor)
                .ComBoleto(boletoSubstituido)
                .Criar();
            var confissaoDivida = ProcessoAIConfissaoDividaBuilder
                .CriarUmNovoProcessoAIConfissaoDivida()
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComProcessoAIConfissaoDividaID(1)
                .ComValor(valor)
                .AdicionarParcela(confissaoParcela)
                .Criar();
            var processoAI = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.EM_PAGAMENTO)
                .AdicionarConfissaoDivida(confissaoDivida)
                .Criar();
            _repository.Setup(x => x.ObterProcessosCujaAsParcelasDaConfissaoEstaoComBoletosSubstituidos()).Returns(new List<ProcessoAutoInfracao> { processoAI }.AsQueryable());

            _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            Assert.AreEqual(boleto.NossoNumero, confissaoParcela.NossoNumero);
            Assert.AreEqual(boleto.BoletoID, confissaoParcela.BoletoID);
        }

        [Test]
        public void Ao_Atualizar_Processo_Cujo_Ofício_Do_Julgamento_Foi_Assinado_Mas_O_Vinculo_Da_Postagem_Ainda_Não_Foi_Criado_Verifica_Se_Os_Dados_Foram_Atualizados_Corretamente()
        {
            var assinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComDataAssinatura(Today)
                .ComUsuarioCadastroID(4)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComProcessoAdmDocumentoID(1)
                .ComUsuarioDeveAssinarID(1)
                .Criar();
            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComUsuarioCadastroID(4)
                .ComProcessoAdmDocumentoID(1)
                .AdicionarControleAssinatura(assinatura)
                .AdicionarControleAssinatura(ProcessoAdmControleAssinaturaBuilder
                    .CriarUmNovoProcessoAdmControleAssinatura()
                    .ComSituacaoValorID(ESituacao.ATIVO)
                    .ComDataAssinatura(Now)
                    .ComUsuarioCadastroID(1)
                    .ComUsuarioDeveAssinarID(66)
                    .Criar())
                .Criar();
            var oficio = ProcessoAIJulgamentoOficioBuilder
                .CriarUmNovoProcessoAIJulgamentoOficio()
                .ComUsuarioCadastroID(4)
                .ComProcessoAdmDocumento(documento)
                .ComUsuarioDeveAssinarID(1)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComProcessoAIJulgamentoID(1)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComProcessoAdmDocumentoID(5)
                .ComDataDecisaoInstancia(Today)
                .AdicionarOficio(oficio)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("57987653772")
                .ComNome("Profissional")
                .ComPessoaID(5)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComCpfCnpj("57987653772")
                .ComNome("Profissional")
                .ComPessoaID(105)
                .ComSituacao(ESituacao.ATIVO)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro(Now)
                .ComPessoaID(5)
                .ComPessoa(pessoa)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtualID(EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA)
                .ComProcessoAdministrativoID(5)
                .AdicionarInteressado(interessado)
                .Criar();
            var processoAI = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComProcessoAdministrativo(processoAdm)
                .Criar();
            julgamento.ProcessoAutoInfracao = processoAI;
            _repository.Setup(x => x.ObterProcessosCujoOficioDoJulgamentoFoiAssinadoENaoPossuiVinculoDePostagem()).Returns(new List<ProcessoAutoInfracao> { processoAI }.AsQueryable());

            _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            Assert.True(julgamento.Postagem != null);
            Assert.True(processoAI.EhValido);
        }

        [Test]
        public void Ao_Atualizar_Processo_E_Alterar_Situacao_Do_Processo_Apos_Assinatura_Da_InstrucaoTecnica_E_A_Situacao_Do_Processo_Nao_For_AGUARDANDO_ASSINATURA_DA_INSTRUCAO_Retornar_Quebra_De_Regra()
        {
            var processo = ProcessoAIAlterarSituacaoInstrucaoTecnica();

            processo.SituacaoValorID = ESituacaoProcessoAutoInfracao.AGUARDANDO_INSTRUÇÃO;

            _repository.Setup(x => x.ObterProcessosQueEstaoAguardandoAssinaturaDaInstrucaoTecnicaEForamAssinados()).Returns(new List<ProcessoAutoInfracao> { processo }.AsQueryable());

            _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            Assert.False(processo.EhValido);
        }

        [Test]
        public void Ao_Atualizar_Processo_E_Alterar_Situacao_Do_Processo_Apos_Assinatura_Da_InstrucaoTecnica_E_Nao_Possuir_Julgamento_Valido_Retornar_Quebra_De_Regra()
        {
            var processo = ProcessoAIAlterarSituacaoInstrucaoTecnica();

            processo.ProcessoAIJulgamentoValidoID = null;

            _repository.Setup(x => x.ObterProcessosQueEstaoAguardandoAssinaturaDaInstrucaoTecnicaEForamAssinados()).Returns(new List<ProcessoAutoInfracao> { processo }.AsQueryable());

            _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            Assert.False(processo.EhValido);
        }

        [Test]
        public void Ao_Atualizar_Processo_E_Alterar_Situacao_Do_Processo_Apos_Assinatura_Da_InstrucaoTecnica_E_O_Julgamento_Valido_Nao_Possuir_Instrucao_Retornar_Quebra_De_Regra()
        {
            var processo = ProcessoAIAlterarSituacaoInstrucaoTecnica();
            processo.ProcessoAIJulgamentoValido.InstrucaoTecnica = null;
            _repository.Setup(x => x.ObterProcessosQueEstaoAguardandoAssinaturaDaInstrucaoTecnicaEForamAssinados()).Returns(new List<ProcessoAutoInfracao> { processo }.AsQueryable());

            _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            Assert.False(processo.EhValido);
        }

        [Test]
        public void Ao_Atualizar_Processo_E_Alterar_Situacao_Do_Processo_Apos_Assinatura_Da_InstrucaoTecnica_E_A_Instrucao_Nao_Possuir_Documento_Retornar_Quebra_De_Regra()
        {
            var processo = ProcessoAIAlterarSituacaoInstrucaoTecnica();
            processo.ProcessoAIJulgamentoValido.InstrucaoTecnica.Documento = null;
            _repository.Setup(x => x.ObterProcessosQueEstaoAguardandoAssinaturaDaInstrucaoTecnicaEForamAssinados()).Returns(new List<ProcessoAutoInfracao> { processo }.AsQueryable());

            _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            Assert.False(processo.EhValido);
        }

        [Test]
        public void Ao_Atualizar_Processo_E_Alterar_Situacao_Do_Processo_Apos_Assinatura_Da_InstrucaoTecnica_E_O_Documento_Da_Instrucao_NAo_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var processo = ProcessoAIAlterarSituacaoInstrucaoTecnica();
            processo.ProcessoAIJulgamentoValido.InstrucaoTecnica.Documento.SituacaoValorID = ESituacaoProcessoAdmDocumento.PENDENTE;
            _repository.Setup(x => x.ObterProcessosQueEstaoAguardandoAssinaturaDaInstrucaoTecnicaEForamAssinados()).Returns(new List<ProcessoAutoInfracao> { processo }.AsQueryable());

            _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            Assert.False(processo.EhValido);
        }

        [Test]
        public void Ao_Atualizar_Processo_E_Alterar_Situacao_Do_Processo_Apos_Assinatura_Da_InstrucaoTecnica_E_O_Documento_Da_Instrucao_NAo_Estiver_Assinado_Retornar_Quebra_De_Regra()
        {
            var processo = ProcessoAIAlterarSituacaoInstrucaoTecnica();
            processo.ProcessoAIJulgamentoValido.InstrucaoTecnica.Documento.Assinaturas.First().DataAssinatura = null;
            _repository.Setup(x => x.ObterProcessosQueEstaoAguardandoAssinaturaDaInstrucaoTecnicaEForamAssinados()).Returns(new List<ProcessoAutoInfracao> { processo }.AsQueryable());

            _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            Assert.False(processo.EhValido);
        }

        [Test]
        public void Ao_Atualizar_Processo_E_Alterar_Situacao_Do_Processo_Apos_Assinatura_Da_InstrucaoTecnica_O_Processo_Deve_Ficar_Com_A_Situacao_Aguardando_Distribuicao()
        {
            var processo = ProcessoAIAlterarSituacaoInstrucaoTecnica();
            _repository.Setup(x => x.ObterProcessosQueEstaoAguardandoAssinaturaDaInstrucaoTecnicaEForamAssinados()).Returns(new List<ProcessoAutoInfracao> { processo }.AsQueryable());

            _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO, processo.SituacaoValorID);
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO, processo.Historicos.Last().SituacaoValorID);
            Assert.AreEqual(EAcaoProcessoAutoInfracao.Atualizar_Situação, processo.Historicos.Last().AcaoValorID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, processo.Historicos.Last().UsuarioCadastroID);
        }

        [Test]
        public void Dado_Atualizar_Processo_Realizado_Em_Que_O_Mesmo_Possua_Instrução_Técnica_Assinada_A_Situação_Da_Instrução_Técnica_Deve_Ser_Alterada_Para_Finalizada()
        {
            var processo = ProcessoAIAlterarSituacaoInstrucaoTecnica();
            _repository.Setup(x => x.ObterProcessosQueEstaoAguardandoAssinaturaDaInstrucaoTecnicaEForamAssinados()).Returns(new List<ProcessoAutoInfracao> { processo }.AsQueryable());

            _service.AtualizarProcessos((total, processados) => { }, mensagem => { }, _usuarioLogado);
            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAIJulgamentoInstrucaoTecnica.FINALIZADA, processo.ProcessoAIJulgamentoValido.InstrucaoTecnica.SituacaoValorID);
        }

        private ProcessoAutoInfracao ProcessoAIAlterarSituacaoInstrucaoTecnica()
        {
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA_DA_INSTRUÇÃO)
                .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                    .CriarUmNovoProcessoAdministrativo()
                    .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                    .Criar())
                .ComProcessoAIJulgamentoValido(ProcessoAIJulgamentoBuilder
                    .CriarUmNovoProcessoAIJulgamento()
                    .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                    .ComProcessoAIJulgamentoID(15)
                    .ComInstrucaoTecnica(ProcessoAIJulgamentoInstrucaoTecnicaBuilder
                        .CriarUmaNovaInstrucaoTecnica()
                        .ComSituacao(ESituacaoProcessoAIJulgamentoInstrucaoTecnica.PENDENTE)
                        .ComSituacaoPenalidade(ESituacaoPenalidadeComSituacaoRelato.ARQUIVAMENTO)
                        .ComDocumento(ProcessoAdmDocumentoBuilder
                            .CriarUmNovoProcessoAdmDocumento()
                            .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                            .ComProcessoAdmDocumentoID(5)
                            .ComDataAssinatura(dataAssinatura: Now)
                            .AdicionarControleAssinatura(ProcessoAdmControleAssinaturaBuilder
                                .CriarUmNovoProcessoAdmControleAssinatura()
                                .ComSituacaoValorID(ESituacao.ATIVO)
                                .ComUsuarioDeveAssinarID(1)
                                .ComDataAssinatura(Today)
                                .Criar())
                            .ComTexto("teste")
                            .Criar())
                        .Criar())
                    .Criar())
                .Criar();
        }
        private ProcessoAutoInfracao ObterProcessoParaAssinatura()
        {
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComProcessoAIJulgamentoID(1)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComProcessoAdmDocumentoID(5)
                .ComDataDecisaoInstancia(Today)
                .ComProcessoAdmDocumento(ProcessoAdmDocumentoBuilder
                    .CriarUmNovoProcessoAdmDocumento()
                    .AdicionarControleAssinatura(ProcessoAdmControleAssinaturaBuilder
                        .CriarUmNovoProcessoAdmControleAssinatura()
                        .ComDataAssinatura(Now)
                        .ComSituacaoValorID(ESituacao.ATIVO)
                        .ComUsuarioDeveAssinarID(55)
                        .ComUsuarioCadastroID(45)
                        .ComDataCadastro(Today)
                        .Criar())
                    .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                    .Criar())
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("57987653772")
                .ComNome("Profissional")
                .ComPessoaID(5)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComCpfCnpj("57987653772")
                .ComNome("Profissional")
                .ComPessoaID(105)
                .ComSituacao(ESituacao.ATIVO)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro(Now)
                .ComPessoaID(5)
                .ComPessoa(pessoa)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtualID(EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA)
                .ComProcessoAdministrativoID(5)
                .AdicionarInteressado(interessado)
                .Criar();
            var processoAI = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComProcessoAdministrativo(processoAdm)
                .Criar();
            julgamento.ProcessoAutoInfracao = processoAI;

            return processoAI;
        }
    }
}