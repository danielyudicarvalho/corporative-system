namespace Test.Logic.Modules.Service.Financeiro.Boleto
{
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaJuridica;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Services.Financeiro.Boleto;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class BaixarBoletoPorArquivoRetornoServiceTest : BaseServiceTest
    {
        private readonly IBaixarBoletoPorRetornoBancarioService _service;
        private readonly Mock<IBoletoRepository> _repository;

        public BaixarBoletoPorArquivoRetornoServiceTest()
        {
            _repository = new Mock<IBoletoRepository>();
            var boletoBancoBrasilListaRepository = new Mock<IBoletoBancoBrasilListaRepository>();
            var arquivoRetornoCaixaRepository = new Mock<IArquivoRetornoCaixaRepository>();

            _repository.Setup(_ => _.Atualizar(It.IsAny<Boleto>())).Returns(true);
            arquivoRetornoCaixaRepository.Setup(_ => _.Inserir(It.IsAny<ArquivoRetornoCaixa>())).Returns(true);

            _service = new BaixarBoletoPorRetornoBancarioService(_repository.Object, arquivoRetornoCaixaRepository.Object, boletoBancoBrasilListaRepository.Object);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Em_Que_O_Campo_SegmentoUCodigoOcorrencia_Não_Possua_Valor_Não_Deve_Permitir_Baixar_Boleto()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            arquivoRetornoCaixa.SegmentoUCodigoOcorrencia = null;

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boleto) =>
            {
                Assert.AreEqual(1, qtdProcessados);
                Assert.AreEqual(0, qtdBaixada);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Em_Que_O_Campo_SegmentoUCodigoOcorrencia_Não_Seja_Automático_Ou_Online_Não_Deve_Permitir_Baixar_Boleto()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            arquivoRetornoCaixa.SegmentoUCodigoOcorrencia = ((int)ECodigoOcorrenciaArquivoRetorno.Online).ToString() + (int)ECodigoOcorrenciaArquivoRetorno.Automático;

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boleto) =>
            {
                Assert.AreEqual(1, qtdProcessados);
                Assert.AreEqual(0, qtdBaixada);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Em_Que_O_Campo_SegmentoUValorPagoPeloSacado_Não_Possua_Valor_Não_Deve_Permitir_Baixar_Boleto()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            arquivoRetornoCaixa.SegmentoUValorPagoPeloSacado = null;

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boleto) =>
            {
                Assert.AreEqual(1, qtdProcessados);
                Assert.AreEqual(0, qtdBaixada);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Em_Que_O_Campo_SegmentoUValorPagoPeloSacado_Seja_Menor_Que_Zero_Não_Deve_Permitir_Baixar_Boleto()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            arquivoRetornoCaixa.SegmentoUValorPagoPeloSacado = -1;

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boleto) =>
            {
                Assert.AreEqual(1, qtdProcessados);
                Assert.AreEqual(0, qtdBaixada);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Em_Que_O_Campo_SegmentoUValorPagoPeloSacado_Seja_Zero_Não_Deve_Permitir_Baixar_Boleto()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            arquivoRetornoCaixa.SegmentoUValorPagoPeloSacado = 0;

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boleto) =>
            {
                Assert.AreEqual(1, qtdProcessados);
                Assert.AreEqual(0, qtdBaixada);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Em_Que_O_Campo_SegmentoTNossoNumeroDigitoModulo11_Não_Possua_Valor_Não_Deve_Permitir_Baixar_Boleto()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            arquivoRetornoCaixa.SegmentoTNossoNumeroDigitoModulo11 = null;

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boleto) =>
            {
                Assert.AreEqual(1, qtdProcessados);
                Assert.AreEqual(0, qtdBaixada);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Em_Que_O_Campo_SegmentoUDataCredito_Não_Possua_Valor_Não_Deve_Permitir_Baixar_Boleto()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            arquivoRetornoCaixa.SegmentoUDataCredito = null;

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boleto) =>
            {
                Assert.AreEqual(1, qtdProcessados);
                Assert.AreEqual(0, qtdBaixada);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Em_Que_O_Campo_SegmentoUDataCredito_Seja_Uma_Data_Inválida_Não_Deve_Permitir_Baixar_Boleto()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            arquivoRetornoCaixa.SegmentoUDataCredito = MinValue;

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boleto) =>
            {
                Assert.AreEqual(1, qtdProcessados);
                Assert.AreEqual(0, qtdBaixada);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Em_Que_O_Campo_SegmentoUDataOcorrencia_Não_Possua_Valor_Não_Deve_Permitir_Baixar_Boleto()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            arquivoRetornoCaixa.SegmentoUDataOcorrencia = null;

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boleto) =>
            {
                Assert.AreEqual(1, qtdProcessados);
                Assert.AreEqual(0, qtdBaixada);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Em_Que_O_Campo_SegmentoUDataOcorrencia_Seja_Uma_Data_Inválida_Não_Deve_Permitir_Baixar_Boleto()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            arquivoRetornoCaixa.SegmentoUDataOcorrencia = MinValue;

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boleto) =>
            {
                Assert.AreEqual(1, qtdProcessados);
                Assert.AreEqual(0, qtdBaixada);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Em_Que_O_Boleto_Não_Exista_Na_Base_De_Dados_Pelo_NossoNumero_Não_Deve_Permitir_Baixar_Boleto()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>()));

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boleto) =>
            {
                Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Em_Que_O_Boleto_Não_Exista_Na_Base_De_Dados_Pelo_NossoNumero_E_BoletoID_Não_Deve_Permitir_Baixar_Boleto()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            arquivoRetornoCaixa.SegmentoTNumeroDocumento = "480629";
            _repository.Setup(_ => _.ObterPorNossoNumeroComBoletoID(It.IsAny<string>(), It.IsAny<int>()));

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boleto) =>
            {
                Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Em_Que_O_Boleto_Já_Tenha_Sido_Baixado_Automático_Com_A_Mesma_Data_De_Crédito_Não_Deve_Permitir_Baixar_Boleto()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            var boleto = BoletoValido();
            boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_AUTOMÁTICO;
            boleto.Guias.ToList().ForEach(guia =>
            {
                var movimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComTitulo(guia.Titulo)
                    .ComGuia(guia)
                    .ComValor(guia.Valor)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                    .ComDataCredito(arquivoRetornoCaixa.ObterDataDeCredito())
                    .Criar();
                guia.Movimentos.Add(movimento);
            });
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boletoRetorno) =>
            {
                Assert.False(boletoRetorno.EhValido, boletoRetorno.ObterMensagensPorExtenso());
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Online_Em_Que_O_Boleto_Já_Tenha_Sido_Baixado_Automático_Com_A_Mesma_Data_De_Crédito_Não_Deve_Permitir_Baixar_Boleto()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            arquivoRetornoCaixa.SegmentoUCodigoOcorrencia = ((int)ECodigoOcorrenciaArquivoRetorno.Online).ToString();
            var boleto = BoletoValido();
            boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_AUTOMÁTICO;
            boleto.Guias.ToList().ForEach(guia =>
            {
                var movimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComTitulo(guia.Titulo)
                    .ComGuia(guia)
                    .ComValor(guia.Valor)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                    .ComDataCredito(arquivoRetornoCaixa.ObterDataDeCredito())
                    .Criar();
                guia.Movimentos.Add(movimento);
            });
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boletoRetorno) =>
            {
                Assert.False(boletoRetorno.EhValido, boletoRetorno.ObterMensagensPorExtenso());
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado__Baixar_Boleto_Por_Arquivo_De_Retorno_Em_Que_O_Boleto_Já_Tenha_Sido_Baixado_Por_Retorno_Online_Não_Deve_Permitir_Baixar_Boleto()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            arquivoRetornoCaixa.SegmentoUCodigoOcorrencia = ((int)ECodigoOcorrenciaArquivoRetorno.Online).ToString();
            var boleto = BoletoValido();
            boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
            boleto.Guias.ToList().ForEach(guia =>
            {
                var movimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComTitulo(guia.Titulo)
                    .ComGuia(guia)
                    .ComValor(guia.Valor)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)
                    .ComDataCredito(arquivoRetornoCaixa.ObterDataDeCredito())
                    .Criar();
                guia.Movimentos.Add(movimento);
            });
            arquivoRetornoCaixa.SegmentoUDataCredito = boleto.DataDocumento.AddDays(2);
            arquivoRetornoCaixa.SegmentoUDataOcorrencia = boleto.DataDocumento.AddDays(2);
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boletoRetorno) =>
            {
                Assert.False(boletoRetorno.EhValido, boletoRetorno.ObterMensagensPorExtenso());
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Realizado_De_Um_Boleto_Que_Estava_Cancelado_O_Título_E_As_Guias_Devem_Estar_Ativos()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            arquivoRetornoCaixa.SegmentoUCodigoOcorrencia = ((int)ECodigoOcorrenciaArquivoRetorno.Online).ToString();
            var boleto = BoletoValido();
            boleto.SituacaoValorID = ESituacaoBoleto.CANCELADO;
            boleto.Guias.ToList().ForEach(guia => guia.SituacaoValorID = ESituacaoGuia.CANCELADO);
            boleto.Guias.First().Titulo.SituacaoValorID = ESituacaoTitulo.CANCELADO;
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boletoRetorno) =>
            {
                Assert.True(boletoRetorno.EhValido, boletoRetorno.ObterMensagensPorExtenso());
                Assert.True(boletoRetorno.Guias.All(g => g.SituacaoValorID == ESituacaoGuia.ATIVO));
                Assert.AreEqual(ESituacaoTitulo.ATIVO, boletoRetorno.Guias.First().Titulo.SituacaoValorID);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Realizado_De_Um_Boleto_Que_Estava_Cancelado_E_O_Título_Seja_De_Renegociação_Os_Títulos_De_Origem_Devem_Ser_Substituidos()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            arquivoRetornoCaixa.SegmentoUCodigoOcorrencia = ((int)ECodigoOcorrenciaArquivoRetorno.Online).ToString();
            var boleto = BoletoValido();
            boleto.SituacaoValorID = ESituacaoBoleto.CANCELADO;
            boleto.Guias.ToList().ForEach(guia => guia.SituacaoValorID = ESituacaoGuia.CANCELADO);
            boleto.Guias.First().Titulo.SituacaoValorID = ESituacaoTitulo.CANCELADO;
            var tituloOrigem = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            boleto.Guias.First().Titulo.TitulosOrigem.Add(tituloOrigem);
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boletoRetorno) =>
            {
                Assert.True(boletoRetorno.EhValido, boletoRetorno.ObterMensagensPorExtenso());
                Assert.True(boletoRetorno.Guias.All(g => g.SituacaoValorID == ESituacaoGuia.ATIVO));
                Assert.AreEqual(ESituacaoTitulo.ATIVO, boletoRetorno.Guias.First().Titulo.SituacaoValorID);
                Assert.AreEqual(ESituacaoTitulo.SUBSTITUÍDO, boletoRetorno.Guias.First().Titulo.TitulosOrigem.First().SituacaoValorID);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Realizado_De_Um_Boleto_Que_Estava_Substituído_As_Guias_Devem_Estar_Ativas_E_As_Guias_E_Boleto_Substitutos_Devem_Ser_Cancelados()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            arquivoRetornoCaixa.SegmentoUCodigoOcorrencia = ((int)ECodigoOcorrenciaArquivoRetorno.Online).ToString();
            var boleto = BoletoValido();
            boleto.SituacaoValorID = ESituacaoBoleto.SUBSTITUÍDO;
            var boletoSubstituto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(boleto.BoletoID + 158)
                .ComDataVencimento(Today.AddMonths(1))
                .ComValor(boleto.Valor)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("140000000005180282")
                .ComPagadorPessoa(boleto.PagadorPessoa)
                .Criar();
            boleto.Guias.ToList().ForEach(guia =>
            {
                guia.SituacaoValorID = ESituacaoGuia.SUBSTITUIDO;
                var guiaSubstituta = GuiaBuilder
                    .CriarUmaGuia()
                    .ComGuiaID(guia.GuiaID + 15)
                    .ComBoleto(boletoSubstituto)
                    .ComNumeroDeParcela(guia.NumeroParcela)
                    .ComSituacao(ESituacaoGuia.ATIVO)
                    .ComValor(guia.Valor)
                    .ComTitulo(guia.Titulo)
                    .Criar();
                boletoSubstituto.Guias.Add(guiaSubstituta);
                guia.GuiaSubstituida = guiaSubstituta;
                guia.GuiaSubstituidaID = guiaSubstituta.GuiaID;
                guia.BoletoSubstituto = boletoSubstituto;
                guia.BoletoSubstitutoID = boletoSubstituto.BoletoID;
            });
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boletoRetorno) =>
            {
                Assert.True(boletoRetorno.EhValido, boletoRetorno.ObterMensagensPorExtenso());
                Assert.True(boletoRetorno.Guias.All(g => g.SituacaoValorID == ESituacaoGuia.ATIVO));
                Assert.True(boletoRetorno.Guias.All(g => g.BoletoSubstituto.SituacaoValorID == ESituacaoBoleto.CANCELADO));
                Assert.True(boletoRetorno.Guias.All(g => g.GuiaSubstituida.SituacaoValorID == ESituacaoGuia.CANCELADO));
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Realizado_O_Campo_ExecutouRotinaAposBaixa_Deve_Ser_Falso_E_O_Campo_ExecutouRotinaAposBaixa_Do_Último_Histórico_Do_Boleto_Não_Deve_Estar_Preenchido()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            var boleto = BoletoValido();
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boletoRetorno) =>
            {
                Assert.True(boletoRetorno.EhValido, boletoRetorno.ObterMensagensPorExtenso());
                Assert.False(boletoRetorno.ExecutouRotinaAposBaixa);
                Assert.AreEqual(null, boletoRetorno.Historicos.Last().ExecutouRotinaAposBaixa);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Realizado_O_Campo_SituaçãoValorID_Do_Último_Histórico_Do_Boleto_Deve_Corresponder_A_Situação_Do_Boleto()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            var boleto = BoletoValido();
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boletoRetorno) =>
            {
                Assert.True(boletoRetorno.EhValido, boletoRetorno.ObterMensagensPorExtenso());
                Assert.True(boletoRetorno.Historicos.Last().SituacaoValorID.HasValue);
                Assert.AreEqual(boletoRetorno.SituacaoValorID, boletoRetorno.Historicos.Last().SituacaoValorID);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Realizado_As_Guias_Devem_Possuir_Movimento_Válido()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            var boleto = BoletoValido();
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boletoRetorno) =>
            {
                Assert.True(boletoRetorno.EhValido, boletoRetorno.ObterMensagensPorExtenso());
                Assert.True(boletoRetorno.Guias.Any(g => g.Movimentos.Any(m => m.SituacaoValorID == arquivoRetornoCaixa.ObterSituacaoTituloMovimento()
                    && m.DataCredito == arquivoRetornoCaixa.ObterDataDeCredito()
                    && m.DataPagamento == arquivoRetornoCaixa.ObterDataPagamento()
                    && m.Tarifa == arquivoRetornoCaixa.SegmentoTValorTarifas
                    && m.Descricao == arquivoRetornoCaixa.ObterSituacaoTituloMovimento().Descricao()
                    && m.TipoMovimentoTituloValorID == ETipoMovimentoTitulo.Crédito
                    && m.FormaPagamentoValorID == EFormaPagamento.Boleto_Bancário
                    && m.Valor == g.Valor - (g.ValorDesconto ?? 0)
                    && m.ValorParticionadoCrea == m.CalcularValorParticionadoCrea()
                    && m.ArquivosRetorno.Any())));
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Realizado_Em_Que_As_Guias_Possuam_Valor_De_Desconto_As_Guias_Devem_Possuir_Movimento_De_Desconto_Válido()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            var boleto = BoletoValido();
            boleto.Guias.ToList().ForEach(guia =>
            {
                guia.ValorDesconto = 10;
                arquivoRetornoCaixa.SegmentoUValorPagoPeloSacado -= guia.ValorDesconto;
            });
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boletoRetorno) =>
            {
                Assert.True(boletoRetorno.EhValido, boletoRetorno.ObterMensagensPorExtenso());
                Assert.True(boletoRetorno.Guias.Any(g => g.Movimentos.Any(m => m.SituacaoValorID == arquivoRetornoCaixa.ObterSituacaoTituloMovimento()
                    && m.DataCredito == arquivoRetornoCaixa.ObterDataDeCredito()
                    && m.DataPagamento == arquivoRetornoCaixa.ObterDataPagamento()
                    && m.Descricao == $"{ETipoBaixaTitulo.Desconto.Descricao().ToUpper()} - {arquivoRetornoCaixa.ObterSituacaoTituloMovimento().Descricao()}"
                    && m.TipoMovimentoTituloValorID == ETipoMovimentoTitulo.Crédito
                    && m.FormaPagamentoValorID == EFormaPagamento.Boleto_Bancário
                    && m.TipoBaixaValorID == ETipoBaixaTitulo.Desconto
                    && m.Valor == g.ValorDesconto
                    && m.ArquivosRetorno.Any())));
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Realizado_Em_Que_O_Valor_Pago_Seja_Maior_Que_O_Valor_Do_Boleto_A_Última_Guia_Deve_Possuir_Movimento_Residual_Válido()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            arquivoRetornoCaixa.SegmentoUValorPagoPeloSacado += 10;
            var boleto = BoletoValido();
            var valorResidual = arquivoRetornoCaixa.ObterValorPago() - boleto.Valor;
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boletoRetorno) =>
            {
                Assert.True(boletoRetorno.EhValido, boletoRetorno.ObterMensagensPorExtenso());
                Assert.True(boletoRetorno.Guias.Last(g => g.Movimentos.Any(m => m.DataCredito == arquivoRetornoCaixa.ObterDataDeCredito() && m.SituacaoValorID == arquivoRetornoCaixa.ObterSituacaoTituloMovimento())).Movimentos.Any(m => m.SituacaoValorID == arquivoRetornoCaixa.ObterSituacaoTituloMovimento()
                    && m.DataCredito == arquivoRetornoCaixa.ObterDataDeCredito()
                    && m.DataPagamento == arquivoRetornoCaixa.ObterDataPagamento()
                    && m.Descricao == $"{ETipoBaixaTitulo.Residual.Descricao().ToUpper()} - {arquivoRetornoCaixa.ObterSituacaoTituloMovimento().Descricao()}"
                    && m.TipoMovimentoTituloValorID == ETipoMovimentoTitulo.Crédito
                    && m.FormaPagamentoValorID == EFormaPagamento.Boleto_Bancário
                    && m.Valor == valorResidual
                    && m.ValorParticionadoCrea == m.CalcularValorParticionadoCrea()
                    && m.ArquivosRetorno.Any()));
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Realizado_Em_Que_O_Valor_Pago_Seja_Igual_O_Valor_Do_Boleto_A_Nova_Situação_Do_Boleto_Deve_Corresponder_A_Situação_Do_Arquivo_De_Retorno()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            var boleto = BoletoValido();
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boletoRetorno) =>
            {
                Assert.True(boletoRetorno.EhValido, boletoRetorno.ObterMensagensPorExtenso());
                Assert.AreEqual((ESituacaoBoleto)arquivoRetornoCaixa.ObterSituacaoTituloMovimento(), boletoRetorno.SituacaoValorID);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Realizado_Em_Que_O_Valor_Pago_Seja_Maior_Que_O_Valor_Do_Boleto_A_Nova_Situação_Do_Boleto_Deve_Corresponder_A_Situação_Do_Arquivo_De_Retorno()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            arquivoRetornoCaixa.SegmentoUValorPagoPeloSacado += 10;
            var boleto = BoletoValido();
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boletoRetorno) =>
            {
                Assert.True(boletoRetorno.EhValido, boletoRetorno.ObterMensagensPorExtenso());
                Assert.AreEqual((ESituacaoBoleto)arquivoRetornoCaixa.ObterSituacaoTituloMovimento(), boletoRetorno.SituacaoValorID);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Realizado_Em_Que_O_Valor_Pago_Seja_Menor_Que_O_Valor_Do_Boleto_A_Situação_Do_Boleto_Deve_Ser_Pendente()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            arquivoRetornoCaixa.SegmentoUValorPagoPeloSacado -= 10;
            var boleto = BoletoValido();
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boletoRetorno) =>
            {
                Assert.True(boletoRetorno.EhValido, boletoRetorno.ObterMensagensPorExtenso());
                Assert.AreEqual(ESituacaoBoleto.PENDENTE, boletoRetorno.SituacaoValorID);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Realizado_Em_Que_O_Valor_Pago_Seja_Igual_Ao_Valor_Do_Boleto_O_Saldo_Do_Título_Deve_Ser_Zero()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            var boleto = BoletoValido();
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boletoRetorno) =>
            {
                Assert.True(boletoRetorno.EhValido, boletoRetorno.ObterMensagensPorExtenso());
                Assert.AreEqual(0, boletoRetorno.Guias.First().Titulo.Saldo);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Realizado_Em_Que_O_Valor_Pago_Seja_Maior_Que_O_Valor_Do_Boleto_O_Saldo_Do_Título_Deve_Ser_Negativo_E_Deve_Corresponder_Ao_Saldo_Remanescente()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            const int valorAcrescido = 10;
            arquivoRetornoCaixa.SegmentoUValorPagoPeloSacado += valorAcrescido;
            var boleto = BoletoValido();
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boletoRetorno) =>
            {
                Assert.True(boletoRetorno.EhValido, boletoRetorno.ObterMensagensPorExtenso());
                Assert.AreEqual(-valorAcrescido, boletoRetorno.Guias.First().Titulo.Saldo);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Realizado_Em_Que_O_Valor_Pago_Seja_Menor_Que_O_Valor_Do_Boleto_O_Saldo_Do_Título_Deve_Ser_Positivo_E_Deve_Corresponder_Ao_Saldo_Remanescente()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            const int valorDescrescido = 10;
            arquivoRetornoCaixa.SegmentoUValorPagoPeloSacado -= valorDescrescido;
            var boleto = BoletoValido();
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boletoRetorno) =>
            {
                Assert.True(boletoRetorno.EhValido, boletoRetorno.ObterMensagensPorExtenso());
                Assert.AreEqual(valorDescrescido, boletoRetorno.Guias.First().Titulo.Saldo);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Realizado_Em_Que_O_Boleto_Já_Tenha_Sido_Baixado_Por_Retorno_Online_E_A_Baixa_Seja_Automática_A_Nova_Situação_Do_Boleto_Deve_Ser_Baixado_Automático()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            var boleto = BoletoValido();
            boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boletoRetorno) =>
            {
                Assert.True(boletoRetorno.EhValido, boletoRetorno.ObterMensagensPorExtenso());
                Assert.AreEqual(ESituacaoBoleto.BAIXADO_AUTOMÁTICO, boletoRetorno.SituacaoValorID);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Realizado_Em_Que_O_Boleto_Já_Tenha_Sido_Baixado_Por_Retorno_Online_E_A_Baixa_Seja_Automática_E_O_Valor_Pago_Seja_Menor_Que_O_Valor_Do_Boleto_A_Nova_Situação_Do_Boleto_Deve_Ser_Pendente()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            var boleto = BoletoValido();
            arquivoRetornoCaixa.SegmentoUValorPagoPeloSacado -= 10;
            boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boletoRetorno) =>
            {
                Assert.True(boletoRetorno.EhValido, boletoRetorno.ObterMensagensPorExtenso());
                Assert.AreEqual(ESituacaoBoleto.PENDENTE, boletoRetorno.SituacaoValorID);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Realizado_Em_Que_O_Boleto_Já_Tenha_Sido_Baixado_Por_Retorno_Online_E_A_Baixa_Seja_Automática_O_Boleto_Deve_Possuir_Baixa_De_Estorno_Do_Retorno_Online()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            var boleto = BoletoValido();
            boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
            boleto.Guias.ToList().ForEach(guia =>
            {
                var movimentoRetornoOnline = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComTitulo(guia.Titulo)
                    .ComGuia(guia)
                    .ComValor(guia.Valor)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)
                    .ComDataCredito(arquivoRetornoCaixa.ObterDataDeCredito())
                    .ComDataPagamento(Now)
                    .ComDescricao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE.Descricao())
                    .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                    .ComTipoMovimentoTitulo(ETipoMovimentoTitulo.Crédito)
                    .Criar();
                guia.Titulo.Saldo -= movimentoRetornoOnline.Valor;
                guia.Movimentos.Add(movimentoRetornoOnline);
            });
            var descricaoMovimento = $"{ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE.Descricao()} (Cancelamento)";
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boletoRetorno) =>
            {
                Assert.True(boletoRetorno.EhValido, boletoRetorno.ObterMensagensPorExtenso());
                Assert.True(boletoRetorno.GuiasComSituacao(ESituacaoGuia.ATIVO).All(g => g.Movimentos.Any(m => m.Descricao.Equals(descricaoMovimento))), boletoRetorno.ObterMensagensPorExtenso());
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Realizado_Em_Que_O_Boleto_Já_Tenha_Sido_Baixado_Por_Retorno_Online_E_A_Baixa_Seja_Automática_O_Saldo_Do_Título_Deve_Ser_Zero()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            var boleto = BoletoValido();
            boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
            boleto.Guias.ToList().ForEach(guia =>
            {
                var movimentoRetornoOnline = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComTitulo(guia.Titulo)
                    .ComGuia(guia)
                    .ComValor(guia.Valor)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)
                    .ComDataCredito(arquivoRetornoCaixa.ObterDataDeCredito())
                    .ComDataPagamento(Now)
                    .ComDescricao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE.Descricao())
                    .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                    .ComTipoMovimentoTitulo(ETipoMovimentoTitulo.Crédito)
                    .Criar();
                guia.Titulo.Saldo -= movimentoRetornoOnline.Valor;
                guia.Movimentos.Add(movimentoRetornoOnline);
            });
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boletoRetorno) =>
            {
                Assert.True(boletoRetorno.EhValido, boletoRetorno.ObterMensagensPorExtenso());
                Assert.AreEqual(0, boletoRetorno.GuiasComSituacao(ESituacaoGuia.ATIVO).First().Titulo.Saldo);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Arquivo_De_Retorno_Realizado_O_Título_Deve_Possuir_Informações_De_Atualização_Preenchidas()
        {
            var arquivoRetornoCaixa = ArquivoRetornoCaixaValido();
            const int valorDescrescido = 10;
            arquivoRetornoCaixa.SegmentoUValorPagoPeloSacado -= valorDescrescido;
            var boleto = BoletoValido();
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);

            _service.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, erros, boletoRetorno) =>
            {
                var guia = boletoRetorno.Guias.First();
                Assert.True(boletoRetorno.EhValido, boleto.ObterMensagensPorExtenso());
                Assert.True(guia.Titulo.DataAtualizacao.HasValue);
                Assert.True(guia.Titulo.UsuarioAtualizacaoID.HasValue);
                Assert.AreEqual(Today, guia.Titulo.DataAtualizacao.Value.Date);
                Assert.AreEqual(_usuarioLogado.UsuarioID, guia.Titulo.UsuarioAtualizacaoID);
            }, new List<ArquivoRetornoCaixa> { arquivoRetornoCaixa }, _usuarioLogado);
        }

        private ArquivoRetornoCaixa ArquivoRetornoCaixaValido()
        {
            var boleto = BoletoValido();
            return ArquivoRetornoCaixaBuilder
                .CriarUmNovoArquivoRetornoCaixa()
                .ComSegmentoTValorTarifas(new decimal(1.50))
                .ComSegmentoTNossoNumeroDigitoModulo11(boleto.NossoNumero)
                .ComSegmentoUDataCredito(boleto.DataDocumento.AddDays(1))
                .ComSegmentoUDataOcorrencia(boleto.DataDocumento.AddDays(1))
                .ComSegmentoUValorPagoPeloSacado(boleto.Valor)
                .ComNomeArquivo($"Arquivo de Retorno {Today.Year}")
                .ComSegmentoUCodigoOcorrencia(((int)ECodigoOcorrenciaArquivoRetorno.Automático).ToString())
                .Criar();
        }
        private Boleto BoletoValido()
        {
            var pagador = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(10)
                .ComNome("Pagador")
                .ComCpfCnpj("15786315479")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(10)
                .ComDataVencimento(Today.AddMonths(1))
                .ComDataDocumento(Today.AddDays(-10))
                .ComValor(new decimal(157.58))
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("140000000005180282")
                .ComPagadorPessoa(pagador)
                .Criar();
            var pessoaJuridicaCrea = PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComPessoaID((int)EPessoaJuridicaGrupoParticionamento.CREA_MS)
                .ComNome(EPessoaJuridicaGrupoParticionamento.CREA_MS.Descricao())
                .Criar();
            var itemGrupoParticionamento = ItemGrupoParticionamentoBuilder
                .CriarUmNovoItemGrupoParticionamento()
                .ComPorcentagem(85)
                .ComSituacao(ESituacao.ATIVO)
                .ComItemGrupoParticionamentoID(157)
                .ComPessoaJuridica(pessoaJuridicaCrea)
                .Criar();
            var grupoParticionamento = GrupoParticionamentoBuilder
                .CriarUmNovoGrupoParticionamento()
                .ComGrupoParticionamentoID(159)
                .ComNome("Grupo")
                .AdicionarItemGrupoParticionamento(itemGrupoParticionamento)
                .Criar();
            var naturezaFinanceira = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComGrupoParticionamento(grupoParticionamento)
                .ComNaturezaFinanceiraID(1574)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var guia1 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(10)
                .ComBoleto(boleto)
                .ComNumeroDeParcela(1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComValor(100)
                .Criar();
            var guia2 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(20)
                .ComBoleto(boleto)
                .ComNumeroDeParcela(1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(new decimal(57.58))
                .ComNaturezaFinanceira(naturezaFinanceira)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComPessoa(pagador)
                .ComTotalDeParcelas(1)
                .ComValor(boleto.Valor)
                .ComSaldo(boleto.Valor)
                .Criar();
            guia1.Titulo = titulo;
            guia1.TituloID = titulo.TituloID;
            boleto.Guias.Add(guia1);
            titulo.Guias.Add(guia1);
            guia2.Titulo = titulo;
            guia2.TituloID = titulo.TituloID;
            boleto.Guias.Add(guia2);
            titulo.Guias.Add(guia2);
            return boleto;
        }
    }
}