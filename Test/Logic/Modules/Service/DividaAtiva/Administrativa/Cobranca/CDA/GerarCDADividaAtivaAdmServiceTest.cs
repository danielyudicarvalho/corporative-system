namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Cobranca.CDA
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.Fiscalizacao;
    using Builders.Processo.Administrativo;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class GerarCDADividaAtivaAdmServiceTest : BaseCertidaoDividaAtivaAdmServiceTest
    {
        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Gerar_CDA()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var dividaAtiva = _service.Gerar(1, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_Situação_Não_Seja_Termo_De_Inscricao_Gerado_Não_Deve_Permitir_Gerar_CDA()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.CADIN;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());

            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Que_Esteja_Em_Fase_Executiva_Não_Deve_Permitir_Gerar_CDA()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.FaseValorID = EFaseDividaAtiva.Executiva;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());
            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Que_Possua_Cobrança_Em_Pagamento_Com_Boleto_Não_Vencido_Não_Deve_Permitir_Gerar_CDA()
        {
            var dividaAtiva = DividaAtivaValida();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataVencimento(Today.AddDays(5))
                .ComDividaAtivaCartaCobrancaID(159852)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(Today)
                .ComValor(100)
                .ComBoletoID(1456)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(159666)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComDataVencimento(boleto.DataVencimento)
                .ComExercicio(Today.Year)
                .ComValor(boleto.Valor)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(159635)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .AdicionarGuia(guia)
                .ComValor(guia.Valor)
                .ComSaldo(guia.SaldoGuia)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaCobrancaPagamentoID(1574)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComTitulo(titulo)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var dividaAtivaCobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComControlePagamento(controlePagamento)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida = dividaAtivaCobranca;
            dividaAtiva.DividaAtivaCobrancaValidaID = dividaAtivaCobranca.DividaAtivaCobrancaID;
            dividaAtiva.Cobrancas.Add(dividaAtivaCobranca);
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
          
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculoDividaAtivaAI);
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());
            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_CDA_E_A_Mesma_Possuir_Um_Boleto_De_Segunda_Via_Que_Suas_Guias_Estao_Vencidas_Mas_O_Mesmo_Ainda_Nao_Retornar_Quebra_de_Regra()
        {
            var dividaAtiva = DividaAtivaValida();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataVencimento(Today.AddDays(5))
                .ComDividaAtivaCartaCobrancaID(159852)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(Today)
                .ComValor(100)
                .ComBoletoID(1456)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(159666)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComDataVencimento(Today.AddDays(-10))
                .ComExercicio(Today.Year)
                .ComValor(boleto.Valor)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(159635)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .AdicionarGuia(guia)
                .ComValor(guia.Valor)
                .ComSaldo(guia.SaldoGuia)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaCobrancaPagamentoID(1574)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComTitulo(titulo)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var dividaAtivaCobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComControlePagamento(controlePagamento)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida = dividaAtivaCobranca;
            dividaAtiva.DividaAtivaCobrancaValidaID = dividaAtivaCobranca.DividaAtivaCobrancaID;
            dividaAtiva.Cobrancas.Add(dividaAtivaCobranca);
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
           
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculoDividaAtivaAI);
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());
            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_CDA_E_A_Mesma_Possuir_Um_Boleto_Com_Pagamento_E_A_Situacao_Do_Pagamento_For_Em_Pagamento_Retornar_Quebra_de_Regra()
        {
            var dividaAtiva = DividaAtivaValida();
            
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataVencimento(Today.AddDays(5))
                .ComDividaAtivaCartaCobrancaID(159852)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(Today)
                .ComValor(100)
                .ComBoletoID(1456)
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(159666)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComDataVencimento(Today.AddDays(-10))
                .ComExercicio(Today.Year)
                .ComValor(boleto.Valor)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(159635)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .AdicionarGuia(guia)
                .ComValor(guia.Valor)
                .ComSaldo(0)
                .ComPagamento(guia.Valor)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaCobrancaPagamentoID(1574)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComTitulo(titulo)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var dividaAtivaCobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComControlePagamento(controlePagamento)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida = dividaAtivaCobranca;
            dividaAtiva.DividaAtivaCobrancaValidaID = dividaAtivaCobranca.DividaAtivaCobrancaID;
            dividaAtiva.Cobrancas.Add(dividaAtivaCobranca);
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
          
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculoDividaAtivaAI);
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());
            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_CDA_E_A_Mesma_Possuir_Um_Boleto_Com_Pagamento_E_A_Situacao_Do_Pagamento_For_Pago_Retornar_Quebra_de_Regra()
        {
            var dividaAtiva = DividaAtivaValida();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataVencimento(Today.AddDays(5))
                .ComDividaAtivaCartaCobrancaID(159852)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(Today)
                .ComValor(100)
                .ComBoletoID(1456)
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(159666)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComDataVencimento(Today.AddDays(-10))
                .ComExercicio(Today.Year)
                .ComValor(boleto.Valor)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(159635)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .AdicionarGuia(guia)
                .ComValor(guia.Valor)
                .ComSaldo(0)
                .ComPagamento(guia.Valor)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaCobrancaPagamentoID(1574)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComTitulo(titulo)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var dividaAtivaCobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.PAGO)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComControlePagamento(controlePagamento)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida = dividaAtivaCobranca;
            dividaAtiva.DividaAtivaCobrancaValidaID = dividaAtivaCobranca.DividaAtivaCobrancaID;
            dividaAtiva.Cobrancas.Add(dividaAtivaCobranca);
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
           
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculoDividaAtivaAI);
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());
            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_O_Processo_Administrativo_Não_Esteja_Ativo_Não_Deve_Permitir_Gerar_CDA()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ANEXADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());
            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_O_Interessado_Do_Processo_Administrativo_Possua_Restrição_Decisão_Judicial_Impede_Inscrição_Cobrança_Em_Dívida_Ativa_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtivaValida();
            var restricao = RestricaoBuilder
                .CriarUmaNovaRestricao()
                .ComDataFinal(Today.AddYears(1))
                .ComDataInicio(Today.AddYears(-1))
                .ComRestricaoID(10)
                .ComSituacao(ESituacaoRestricao.ATIVO)
                .ComTipoRestricao(ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa)
                .Criar();
            dividaAtiva.ProcessoAdministrativo.Interessados.Last().Pessoa.Restricoes.Add(restricao);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
           
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());
            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        //[Test]
        //public void Dada_Uma_Geração_De_CDA_Em_Que_O_UsuarioAssinaturaID_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Gerar_CDA()
        //{
        //    var dividaAtiva = DividaAtivaValida();
        //    _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            
        //    _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());

        //    dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, 0, _usuarioLogado);

        //    Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        //}

        //[Test]
        //public void Dada_Uma_Geração_De_CDA_Em_Que_O_UsuarioAssinatura_Não_Seja_Funcionário_Do_CREA_Não_Deve_Permitir_Gerar_CDA()
        //{
        //    var dividaAtiva = DividaAtivaValida();
        //    var usuarioNaoFuncionario = UsuarioBuilder
        //        .CriarUmNovoUsuario()
        //        .ComUsuarioID(_usuarioLogado.UsuarioID)
        //        .ComNome(_usuarioLogado.Nome)
        //        .ComCpf(_usuarioLogado.CPF)
        //        .Criar();
        //    _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
        //    _usuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuarioNaoFuncionario);
        //    _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());

        //    dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

        //    Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        //}

        [Test]
        public void Dada_Uma_Geração_De_CDA_Realizada_A_Dívida_Ativa_Deve_Possuir_Cobrança_Ativa()
        {
            var dividaAtiva = DividaAtivaValida();
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
           
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculoDividaAtivaAI);
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());
            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA));
        }

        [Test]
        public void Ao_Gerar_CDA_E_A_Mesma_Possuir_Um_Boleto_Vencido_Sem_Pagamento_E_A_Situacao_Do_Pagamento_For_Em_Pagamento_Retornar_Sucesso()
        {
            var dividaAtiva = DividaAtivaValida();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataVencimento(Today.AddDays(5))
                .ComDividaAtivaCartaCobrancaID(159852)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(Today.AddDays(-10))
                .ComValor(100)
                .ComBoletoID(1456)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(159666)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComDataVencimento(Today.AddDays(-10))
                .ComExercicio(Today.Year)
                .ComValor(boleto.Valor)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(159635)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .AdicionarGuia(guia)
                .ComValor(guia.Valor)
                .ComSaldo(guia.Valor)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaCobrancaPagamentoID(1574)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComTitulo(titulo)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var dividaAtivaCobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComControlePagamento(controlePagamento)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida = dividaAtivaCobranca;
            dividaAtiva.DividaAtivaCobrancaValidaID = dividaAtivaCobranca.DividaAtivaCobrancaID;
            dividaAtiva.Cobrancas.Add(dividaAtivaCobranca);
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
           
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculoDividaAtivaAI);
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());
            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_CDA_Realizada_A_Dívida_Ativa_Deve_Possuir_Histórico_Correspondente_A_Geração_Da_CDA()
        {
            var dividaAtiva = DividaAtivaValida();
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
           
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculoDividaAtivaAI);
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());
            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Historicos.Any());
            Assert.True(dividaAtiva.Historicos.Any(h => h.AcaoValorID == EAcaoDividaAtiva.CDA_Gerada && h.SituacaoValorID == ESituacaoDividaAtiva.CDA_GERADA));
        }

        [Test]
        public void Dada_Uma_Geração_De_CDA_Realizada_O_Campo_SituaçãoValorID_Da_Dívida_Ativa_Deve_Ser_CDA_GERADA()
        {
            var dividaAtiva = DividaAtivaValida();
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
           
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculoDividaAtivaAI);
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());
            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.CDA_GERADA, dividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Dada_Uma_Geração_De_CDA_Realizada_O_Campo_DividaAtivaCobrancaValida_Da_Dívida_Ativa_Deve_Corresponder_A_Última_Cobrança_Ativa()
        {
            var dividaAtiva = DividaAtivaValida();
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
           
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculoDividaAtivaAI);
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());
            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA), dividaAtiva.DividaAtivaCobrancaValida);
        }

        [Test]
        public void Dada_Uma_Geração_De_CDA_Realizada_O_Campo_UsuarioAssinaturaID_Da_CDA_Da_Última_Cobrança_Válida_Da_Dívida_Ativa_Nao_Deve_Estar_Preenchido()
        {
            var dividaAtiva = DividaAtivaValida();
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
           
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculoDividaAtivaAI);
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());
            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.False(dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.UsuarioAssinaturaID.HasValue);
            Assert.AreNotEqual(_usuarioLogado.UsuarioID, dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.UsuarioAssinaturaID);
        }

        [Test]
        public void Dada_Uma_Geração_De_CDA_Realizada_O_Campo_SituaçãoValorID_Da_CDA_Da_Última_Cobrança_Válida_Da_Dívida_Ativa_Deve_Ser_Ativo()
        {
            var dividaAtiva = DividaAtivaValida();
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
           
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculoDividaAtivaAI);
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());
            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoDividaAtiva.ATIVA, dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Dada_Uma_Geração_De_CDA_Realizada_O_Campo_UsuarioCadastroID_Da_CDA_Da_Última_Cobrança_Válida_Da_Dívida_Ativa_Deve_Ser_Ativo()
        {
            var dividaAtiva = DividaAtivaValida();
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
           
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculoDividaAtivaAI);
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());
            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.UsuarioCadastroID);
        }

        [Test]
        public void Dada_Uma_Geração_De_CDA_Realizada_O_Campo_DataEmissao_E_DataCadastro_Da_CDA_Da_Última_Cobrança_Válida_Da_Dívida_Ativa_Devem_Corresponder_Ao_Dia_De_Hoje()
        {
            var dividaAtiva = DividaAtivaValida();
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
           
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculoDividaAtivaAI);
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());
            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataEmissao.Date);
            Assert.AreEqual(Today, dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataCadastro.Date);
        }

        [Test]
        public void Dada_Uma_Geração_De_CDA_Realizada_O_Campo_SituaçãoValorID_Da_Última_Cobrança_Válida_Da_Dívida_Ativa_Deve_Ser_Ativo()
        {
            var dividaAtiva = DividaAtivaValida();
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
           
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculoDividaAtivaAI);
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());
            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtivaCobranca.ATIVA, dividaAtiva.DividaAtivaCobrancaValida.SituacaoValorID);
        }

        [Test]
        public void Dada_Uma_Geração_De_CDA_Realizada_O_Campo_UsuarioCadastroID_Da_Última_Cobrança_Válida_Da_Dívida_Ativa_Deve_Ser_Ativo()
        {
            var dividaAtiva = DividaAtivaValida();
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
           
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculoDividaAtivaAI);
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());
            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, dividaAtiva.DividaAtivaCobrancaValida.UsuarioCadastroID);
        }

        [Test]
        public void Dada_Uma_Geração_De_CDA_Realizada_O_Campo_DataCadastro_Da_Última_Cobrança_Válida_Da_Dívida_Ativa_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var dividaAtiva = DividaAtivaValida();
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
           
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculoDividaAtivaAI);
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());
            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, dividaAtiva.DividaAtivaCobrancaValida.DataCadastro.Date);
        }

        [Test]
        public void Dada_Uma_Geração_De_CDA_De_Auto_De_Infração_A_Última_Cobrança_Válida_Da_Dívida_Ativa_Deve_Possuir_Apenas_Uma_Memória_De_Cálculo()
        {
            var dividaAtiva = DividaAtivaValida();
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
           
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculoDividaAtivaAI);
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());
            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(1, dividaAtiva.DividaAtivaCobrancaValida.MemoriasDeCalculos.Count);
            Assert.AreEqual(dividaAtiva.DividaAtivaAI, dividaAtiva.DividaAtivaCobrancaValida.MemoriasDeCalculos.Last().AutoInfracao);
        }

        [Test]
        public void Dada_Uma_Geração_De_CDA_De_Anuidade_A_Última_Cobrança_Válida_Da_Dívida_Ativa_Deve_Possuir_Memória_De_Cálculo_Para_Cada_Anuidade()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.DividaAtivaAI = null;
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var anuidade1 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComExercicio(dividaAtiva.DataRecebimento.Year + 1)
                .ComValorOriginal(2000)
                .ComValorDevido(2001)
                .ComValorCorrigido(2001)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComDataPrescricao(new DateTime(dividaAtiva.DataRecebimento.Year + 1, 4, 1).AddYears(5))
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(5)
                .ComDividaAtiva(dividaAtiva)
                .Criar();
            var anuidade2 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComExercicio(dividaAtiva.DataRecebimento.Year + 2)
                .ComDataPrescricao(new DateTime(dividaAtiva.DataRecebimento.Year + 2, 4, 1).AddYears(5))
                .ComValorOriginal(2000)
                .ComValorDevido(2001)
                .ComValorCorrigido(2001)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(5)
                .ComDividaAtiva(dividaAtiva)
                .Criar();
            dividaAtiva.Anuidades.Add(anuidade1);
            dividaAtiva.Anuidades.Add(anuidade2);
            var memoriaCalculoDividaAtivaAnuidade = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(anuidade2.ValorOriginal)
                .ComValorAtualizado(anuidade2.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
           
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoProcessoAnuidade(It.IsAny<DividaAtiva>(), It.IsAny<DividaAtivaAnuidade>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculoDividaAtivaAnuidade);
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());
            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtiva.AnuidadesAtivas.Count(), dividaAtiva.DividaAtivaCobrancaValida.MemoriasDeCalculos.Count);
            Assert.True(dividaAtiva.AnuidadesAtivas.Any(a => dividaAtiva.DividaAtivaCobrancaValida.MemoriasDeCalculos.Any(m => m.DividaAtivaAnuidadeID == a.DividaAtivaAnuidadeID)));
        }

        [Test]
        public void Dada_Uma_Geração_De_CDA_Realizada_O_Campo_Valor_Da_Última_Cobrança_Válida_Da_Dívida_Ativa_Deve_Ser_A_Somatória_Das_Memórias_De_Cálculo()
        {
            var dividaAtiva = DividaAtivaValida();
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
           
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculoDividaAtivaAI);
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(ProtocoloCDA());
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());
            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtiva.DividaAtivaCobrancaValida.MemoriasDeCalculos.Sum(m => m.MemoriaCalculo.ValorAtualizado), dividaAtiva.DividaAtivaCobrancaValida.Valor);
        }

        [Test]
        public void Dada_Uma_Geração_De_CDA_Realizada_O_Campo_Numero_Da_CDA_Da_Última_Cobrança_Válida_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Número_Do_Protocolo()
        {
            var dividaAtiva = DividaAtivaValida();
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            var protocolo = ProtocoloCDA();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
           
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculoDividaAtivaAI);
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(protocolo);
            _documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(
                    ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(1).Criar());
            dividaAtiva = _service.Gerar(dividaAtiva.DividaAtivaID, _usuarioLogado.UsuarioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.Numero));
            Assert.AreEqual(protocolo.NumeroProtocolo, dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.Numero);
        }

        private DividaAtiva DividaAtivaValida()
        {
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome(_usuarioLogado.Nome)
                .ComCpf(_usuarioLogado.CPF)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj(_usuarioLogado.CPF ?? _usuarioLogado.CNPJ)
                .ComNome(_usuarioLogado.Nome)
                .ComPessoaID(_usuarioLogado.PessoaID)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(20)
                .ComSituacao(ESituacao.ATIVO)
                .ComNome(pessoa.Nome)
                .ComCpfCnpj(pessoa.CpfCnpj)
                .ComPessoa(pessoa)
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
                .ComUsuarioRecebimentoAtual(usuario)
                .AdicionarInteressado(interessado)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .Criar();
            var unidadeFederativa = UnidadeFederativaBuilder
                .CriarUmaNovaUnidadeFederativa()
                .ComUf(EUF.MS.Descricao())
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipio = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComNome("Município")
                .ComMunicipioID(10)
                .ComUnidadeFederativa(unidadeFederativa)
                .Criar();
            var enderecoAutuado = EnderecoFiscalizacaoBuilder
                .CriarUmNovoEndereco()
                .ComCep("79000000")
                .ComNumero("123")
                .ComBairro("Bairro")
                .ComLogradouro("Logradouro")
                .ComMunicipio(municipio)
                .ComEnderecoID(15788)
                .Criar();
            var dataAutuacao = Today.AddDays(-50);
            var dividaAtivaAI = DividaAtivaAIBuilder
                .CriarUmaNovaDividaAtivaAI()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtivaAI.ATIVA)
                .ComDataAutuacao(dataAutuacao)
                .ComValorOriginal(500)
                .ComValorDevido(1000)
                .ComDataPrescricao(dataAutuacao.AddYears(5))
                .ComDataTermoInicial(dataAutuacao.AddDays(60))
                .ComEnderecoAutuado(enderecoAutuado)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder.CriarUmaNovaDividaAtivaCobranca()
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Termo_de_Inscrição)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComDividaAtivaCobrancaID(1)
                .ComTemoInscricao(DividaAtivaTermoInscricaoBuilder
                    .CriarNovoTermo()
                    .ComDividaAtivaTermoInscricaoID(1)
                    .ComDataEmissao(Now.AddDays(-5))
                    .ComProtocoloID(1)
                    .Criar())
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(dividaAtivaAI.DividaAtivaID)
                .ComDividaAtivaAI(dividaAtivaAI)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacao(ESituacaoDividaAtiva.TERMO_DE_INSCRIÇÃO_GERADO)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .Criar();

            dividaAtivaAI.DividaAtiva = dividaAtiva;
            return dividaAtiva;
        }
        
        private Protocolo ProtocoloCDA()
        {
            return ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComTipoProtocolo(ETipoProtocolo.CDA)
                .ComNumeroProtocolo($"{Today.Year}123456")
                .Criar();
        }
    }
}