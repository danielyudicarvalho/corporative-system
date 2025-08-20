namespace Test.Logic.Modules.Service.Financeiro.Boleto.BancoBrasil
{
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaJuridica;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.Financeiro.Boleto.BancoBrasil;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Financeiro.BancoBrasil;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using global::Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Services.Financeiro.Boleto;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class BaixarBoletoPorRetornoBancarioBancoBrasilTest : BaseServiceTest
    {
        private readonly IBaixarBoletoPorRetornoBancarioService _service;
        private readonly Mock<IBoletoRepository> _repository;
        private readonly Mock<IBoletoBancoBrasilListaRepository> _boletoBancoBrasilListaRepository;
        private const string _nossoNumero = "000465465465456465465465";
        private const int _boletoBancoBrasilListaID = 157;
        private const int _boletoID = 157;

        public BaixarBoletoPorRetornoBancarioBancoBrasilTest()
        {
            _repository = new Mock<IBoletoRepository>();
            _boletoBancoBrasilListaRepository = new Mock<IBoletoBancoBrasilListaRepository>();
            var arquivoRetornoCaixaRepository = new Mock<IArquivoRetornoCaixaRepository>();

            _repository.Setup(_ => _.Atualizar(It.IsAny<Boleto>())).Returns(true);

            _service = new BaixarBoletoPorRetornoBancarioService(_repository.Object, arquivoRetornoCaixaRepository.Object, _boletoBancoBrasilListaRepository.Object);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Em_Que_O_Retorno_Do_Detalhe_Do_Boleto_Não_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoValidoParaSerBaixado());
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            var boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(_nossoNumero, null, _usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Em_Que_O_Código_Do_Estado_Do_Titulo_De_Cobrança_Do_Detalhe_Do_Boleto_Seja_Zero_Deve_Retornar_Quebra_De_Regra()
        {
            var boletoDetalhe = BoletoBancoBrasilDetalheValido();
            boletoDetalhe.CodigoEstadoTituloCobranca = 0;
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoValidoParaSerBaixado());
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            var boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(_nossoNumero, boletoDetalhe, _usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Em_Que_O_Código_Do_Estado_Do_Titulo_De_Cobrança_Do_Detalhe_Do_Boleto_Não_Seja_Agendado_Ou_Liquidado_Deve_Retornar_Quebra_De_Regra()
        {
            var boletoDetalhe = BoletoBancoBrasilDetalheValido();
            boletoDetalhe.CodigoEstadoTituloCobranca = EEstadoTituloCobrancaBancoBrasil.BAIXADO;
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoValidoParaSerBaixado());
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            var boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(_nossoNumero, boletoDetalhe, _usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Em_Que_A_Data_Do_Recebimento_Do_Título_Do_Detalhe_Do_Boleto_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var boletoDetalhe = BoletoBancoBrasilDetalheValido();
            boletoDetalhe.DataRecebimentoTituloConvertida = null;
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoValidoParaSerBaixado());
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            var boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(_nossoNumero, boletoDetalhe, _usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_De_Um_Boleto_Liquidado_Em_Que_O_Valor_Pago_Pelo_Sacado_Do_Detalhe_Do_Boleto_Seja_Menor_ou_Igual_A_Zero_Deve_Retornar_Quebra_De_Regra()
        {
            var boletoDetalhe = BoletoBancoBrasilDetalheValido();
            boletoDetalhe.ValorPagoSacado = 0;
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoValidoParaSerBaixado());
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            var boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(_nossoNumero, boletoDetalhe, _usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Em_Que_O_Boleto_Já_Tenha_Sido_Baixado_Automático_Com_A_Mesma_Data_De_Crédito_Deve_Retornar_Quebra_De_Regra()
        {
            var boletoDetalhe = BoletoBancoBrasilDetalheValido();
            var boleto = BoletoValidoParaSerBaixado();
            boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_AUTOMÁTICO;
            boleto.Guias.ToList().ForEach(guia =>
            {
                var movimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComTitulo(guia.Titulo)
                    .ComGuia(guia)
                    .ComValor(guia.Valor)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                    .ComDataCredito(boletoDetalhe.ObterDataCredito())
                    .Criar();
                guia.Movimentos.Add(movimento);
            });
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(boleto.NossoNumero, boletoDetalhe, _usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Online_Em_Que_O_Boleto_Já_Tenha_Sido_Baixado_Automático_Com_A_Mesma_Data_De_Crédito_Deve_Retornar_Quebra_De_Regra()
        {
            var boletoDetalhe = BoletoBancoBrasilDetalheValido();
            boletoDetalhe.CodigoTipoLiquidacao = ETipoLiquidacaoBancoBrasil.CAIXA;
            var boleto = BoletoValidoParaSerBaixado();
            boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_AUTOMÁTICO;
            boleto.Guias.ToList().ForEach(guia =>
            {
                var movimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComTitulo(guia.Titulo)
                    .ComGuia(guia)
                    .ComValor(guia.Valor)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                    .ComDataCredito(boletoDetalhe.ObterDataCredito())
                    .Criar();
                guia.Movimentos.Add(movimento);
            });
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(boleto.NossoNumero, boletoDetalhe, _usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Em_Que_O_Boleto_Já_Tenha_Sido_Baixado_Por_Retorno_Online_Deve_Retornar_Quebra_De_Regra()
        {
            var boletoDetalhe = BoletoBancoBrasilDetalheValido();
            boletoDetalhe.CodigoTipoLiquidacao = ETipoLiquidacaoBancoBrasil.CAIXA;
            var boleto = BoletoValidoParaSerBaixado();
            boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
            boleto.Guias.ToList().ForEach(guia =>
            {
                var movimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComTitulo(guia.Titulo)
                    .ComGuia(guia)
                    .ComValor(guia.Valor)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)
                    .ComDataCredito(boletoDetalhe.ObterDataCredito())
                    .Criar();
                guia.Movimentos.Add(movimento);
            });
            boletoDetalhe.DataCreditoLiquidacaoConvertida = boleto.DataDocumento.AddDays(2);
            boletoDetalhe.DataRecebimentoTituloConvertida = boleto.DataDocumento.AddDays(2);
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(boleto.NossoNumero, boletoDetalhe, _usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Em_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoValidoParaSerBaixado());
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            var boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(_nossoNumero, BoletoBancoBrasilDetalheValido(), _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Realizado_O_Boleto_Lista_Do_Boleto_Detalhe_Deve_Estar_Marcado_Como_Processado_E_Liquidado()
        {
            var boletoDetalhe = BoletoBancoBrasilDetalheValido();
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoValidoParaSerBaixado());
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            var boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(_nossoNumero, boletoDetalhe, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.True(boletoDetalhe.BoletoBB.Processado);
            Assert.True(boletoDetalhe.BoletoBB.FoiLiquidado);
            Assert.True(boletoDetalhe.BoletoBB.UsuarioProcessamentoID.HasValue);
            Assert.True(boletoDetalhe.BoletoBB.DataProcessamento.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, boletoDetalhe.BoletoBB.UsuarioProcessamentoID);
            Assert.AreEqual(Today, boletoDetalhe.BoletoBB.DataProcessamento.Value.Date);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Realizado_De_Um_Boleto_Que_Estava_Cancelado_O_Título_E_As_Guias_Devem_Estar_Ativos()
        {
            var boletoDetalhe = BoletoBancoBrasilDetalheValido();
            boletoDetalhe.CodigoTipoLiquidacao = ETipoLiquidacaoBancoBrasil.CAIXA;
            var boleto = BoletoValidoParaSerBaixado();
            boleto.SituacaoValorID = ESituacaoBoleto.CANCELADO;
            boleto.Guias.ToList().ForEach(guia => guia.SituacaoValorID = ESituacaoGuia.CANCELADO);
            boleto.Guias.First().Titulo.SituacaoValorID = ESituacaoTitulo.CANCELADO;
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(boleto.NossoNumero, boletoDetalhe, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.True(boleto.Guias.All(g => g.SituacaoValorID == ESituacaoGuia.ATIVO));
            Assert.AreEqual(ESituacaoTitulo.ATIVO, boleto.Guias.First().Titulo.SituacaoValorID);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Realizado_De_Um_Boleto_Que_Estava_Substituído_As_Guias_Devem_Estar_Ativas_E_As_Guias_E_Boleto_Substitutos_Devem_Ser_Cancelados()
        {
            var boletoDetalhe = BoletoBancoBrasilDetalheValido();
            boletoDetalhe.CodigoTipoLiquidacao = ETipoLiquidacaoBancoBrasil.CAIXA;
            var boleto = BoletoValidoParaSerBaixado();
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
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(boleto.NossoNumero, boletoDetalhe, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.True(boleto.Guias.All(g => g.SituacaoValorID == ESituacaoGuia.ATIVO));
            Assert.True(boleto.Guias.All(g => g.BoletoSubstituto.SituacaoValorID == ESituacaoBoleto.CANCELADO));
            Assert.True(boleto.Guias.All(g => g.GuiaSubstituida.SituacaoValorID == ESituacaoGuia.CANCELADO));
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Realizado_O_Campo_ExecutouRotinaAposBaixa_Deve_Ser_Falso_E_O_Campo_ExecutouRotinaAposBaixa_Do_Último_Histórico_Do_Boleto_Não_Deve_Estar_Preenchido()
        {
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoValidoParaSerBaixado());
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            var boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(_nossoNumero, BoletoBancoBrasilDetalheValido(), _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.False(boleto.ExecutouRotinaAposBaixa);
            Assert.AreEqual(null, boleto.Historicos.Last().ExecutouRotinaAposBaixa);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Realizado_O_Campo_SituaçãoValorID_Do_Último_Histórico_Do_Boleto_Deve_Corresponder_A_Situação_Do_Boleto()
        {
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoValidoParaSerBaixado());
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            var boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(_nossoNumero, BoletoBancoBrasilDetalheValido(), _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.True(boleto.Historicos.Last().SituacaoValorID.HasValue);
            Assert.AreEqual(boleto.SituacaoValorID, boleto.Historicos.Last().SituacaoValorID);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Realizado_As_Guias_Devem_Possuir_Movimento_Válido()
        {
            var boletoDetalhe = BoletoBancoBrasilDetalheValido();
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoValidoParaSerBaixado());
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            var boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(_nossoNumero, boletoDetalhe, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.True(boleto.Guias.Any(g => g.Movimentos.Any(m => m.SituacaoValorID == boletoDetalhe.ObterSituacaoTituloMovimento()
                && m.DataCredito == boletoDetalhe.ObterDataCredito()
                && m.DataPagamento == boletoDetalhe.ObterDataPagamento()
                && !m.Tarifa.HasValue
                && m.Descricao == boletoDetalhe.ObterSituacaoTituloMovimento().Descricao()
                && m.TipoMovimentoTituloValorID == ETipoMovimentoTitulo.Crédito
                && m.FormaPagamentoValorID == EFormaPagamento.Boleto_Bancário
                && m.Valor == g.Valor - (g.ValorDesconto ?? 0)
                && m.ValorParticionadoCrea == m.CalcularValorParticionadoCrea()
                && m.BoletoBancoBrasilDetalheID.HasValue)));
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Realizado_Em_Que_As_Guias_Possuam_Valor_De_Desconto_As_Guias_Devem_Possuir_Movimento_De_Desconto_Válido()
        {
            var boletoDetalhe = BoletoBancoBrasilDetalheValido();
            var boleto = BoletoValidoParaSerBaixado();
            boleto.Guias.ToList().ForEach(guia =>
            {
                guia.ValorDesconto = 10;
                boletoDetalhe.ValorPagoSacado -= guia.ValorDesconto.Value;
            });
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(boleto.NossoNumero, boletoDetalhe, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.True(boleto.Guias.Any(g => g.Movimentos.Any(m => m.SituacaoValorID == boletoDetalhe.ObterSituacaoTituloMovimento()
                && m.DataCredito == boletoDetalhe.ObterDataCredito()
                && m.DataPagamento == boletoDetalhe.ObterDataPagamento()
                && m.Descricao == $"{ETipoBaixaTitulo.Desconto.Descricao().ToUpper()} - {boletoDetalhe.ObterSituacaoTituloMovimento().Descricao()}"
                && m.TipoMovimentoTituloValorID == ETipoMovimentoTitulo.Crédito
                && m.FormaPagamentoValorID == EFormaPagamento.Boleto_Bancário
                && m.TipoBaixaValorID == ETipoBaixaTitulo.Desconto
                && m.Valor == g.ValorDesconto
                && m.BoletoBancoBrasilDetalheID.HasValue)));
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Realizado_Em_Que_O_Valor_Pago_Seja_Maior_Que_O_Valor_Do_Boleto_A_Última_Guia_Deve_Possuir_Movimento_Residual_Válido()
        {
            var boletoDetalhe = BoletoBancoBrasilDetalheValido();
            boletoDetalhe.ValorPagoSacado += 10;
            var boleto = BoletoValidoParaSerBaixado();
            var valorResidual = boletoDetalhe.ValorPagoSacado - boleto.Valor;
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(boleto.NossoNumero, boletoDetalhe, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.True(boleto.Guias.Last(g => g.Movimentos.Any(m => m.DataCredito == boletoDetalhe.ObterDataCredito() && m.SituacaoValorID == boletoDetalhe.ObterSituacaoTituloMovimento())).Movimentos.Any(m => m.SituacaoValorID == boletoDetalhe.ObterSituacaoTituloMovimento()
                && m.DataCredito == boletoDetalhe.ObterDataCredito()
                && m.DataPagamento == boletoDetalhe.ObterDataPagamento()
                && m.Descricao == $"{ETipoBaixaTitulo.Residual.Descricao().ToUpper()} - {boletoDetalhe.ObterSituacaoTituloMovimento().Descricao()}"
                && m.TipoMovimentoTituloValorID == ETipoMovimentoTitulo.Crédito
                && m.FormaPagamentoValorID == EFormaPagamento.Boleto_Bancário
                && m.Valor == valorResidual
                && m.ValorParticionadoCrea == m.CalcularValorParticionadoCrea()
                && m.BoletoBancoBrasilDetalheID.HasValue));
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Realizado_Em_Que_O_Valor_Pago_Seja_Igual_O_Valor_Do_Boleto_A_Nova_Situação_Do_Boleto_Deve_Corresponder_A_Situação_Do_Retorno_Boleto_Detalhe_Banco_Do_Brasil()
        {
            var boletoDetalhe = BoletoBancoBrasilDetalheValido();
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoValidoParaSerBaixado());
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            var boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(_nossoNumero, boletoDetalhe, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreEqual((ESituacaoBoleto)boletoDetalhe.ObterSituacaoTituloMovimento(), boleto.SituacaoValorID);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Realizado_Em_Que_O_Valor_Pago_Seja_Maior_Que_O_Valor_Do_Boleto_A_Nova_Situação_Do_Boleto_Deve_Corresponder_A_Situação_Do_Retorno_Boleto_Detalhe_Banco_Do_Brasil()
        {
            var boletoDetalhe = BoletoBancoBrasilDetalheValido();
            boletoDetalhe.ValorPagoSacado += 10;
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoValidoParaSerBaixado());
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            var boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(_nossoNumero, boletoDetalhe, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreEqual((ESituacaoBoleto)boletoDetalhe.ObterSituacaoTituloMovimento(), boleto.SituacaoValorID);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Realizado_Em_Que_O_Valor_Pago_Seja_Menor_Que_O_Valor_Do_Boleto_A_Situação_Do_Boleto_Deve_Ser_Pendente()
        {
            var boletoDetalhe = BoletoBancoBrasilDetalheValido();
            boletoDetalhe.ValorPagoSacado -= 10;
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoValidoParaSerBaixado());
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            var boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(_nossoNumero, boletoDetalhe, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoBoleto.PENDENTE, boleto.SituacaoValorID);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Realizado_Em_Que_O_Valor_Pago_Seja_Igual_Ao_Valor_Do_Boleto_O_Saldo_Do_Título_Deve_Ser_Zero()
        {
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoValidoParaSerBaixado());
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            var boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(_nossoNumero, BoletoBancoBrasilDetalheValido(), _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreEqual(0, boleto.Guias.First().Titulo.Saldo);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Realizado_Em_Que_O_Valor_Pago_Seja_Maior_Que_O_Valor_Do_Boleto_O_Saldo_Do_Título_Deve_Ser_Negativo_E_Deve_Corresponder_Ao_Saldo_Remanescente()
        {
            var boletoDetalhe = BoletoBancoBrasilDetalheValido();
            const int valorAcrescido = 10;
            boletoDetalhe.ValorPagoSacado += valorAcrescido;
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoValidoParaSerBaixado());
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            var boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(_nossoNumero, boletoDetalhe, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreEqual(-valorAcrescido, boleto.Guias.First().Titulo.Saldo);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Realizado_Em_Que_O_Valor_Pago_Seja_Menor_Que_O_Valor_Do_Boleto_O_Saldo_Do_Título_Deve_Ser_Positivo_E_Deve_Corresponder_Ao_Saldo_Remanescente()
        {
            var boletoDetalhe = BoletoBancoBrasilDetalheValido();
            const int valorDescrescido = 10;
            boletoDetalhe.ValorPagoSacado -= valorDescrescido;
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoValidoParaSerBaixado());
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            var boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(_nossoNumero, boletoDetalhe, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreEqual(valorDescrescido, boleto.Guias.First().Titulo.Saldo);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Realizado_Em_Que_O_Boleto_Já_Tenha_Sido_Baixado_Por_Retorno_Online_E_A_Baixa_Seja_Automática_A_Nova_Situação_Do_Boleto_Deve_Ser_Baixado_Automático()
        {
            var boleto = BoletoValidoParaSerBaixado();
            boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(boleto.NossoNumero, BoletoBancoBrasilDetalheValido(), _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoBoleto.BAIXADO_AUTOMÁTICO, boleto.SituacaoValorID);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Realizado_Em_Que_O_Boleto_Já_Tenha_Sido_Baixado_Por_Retorno_Online_E_A_Baixa_Seja_Automática_E_O_Valor_Pago_Seja_Menor_Que_O_Valor_Do_Boleto_A_Nova_Situação_Do_Boleto_Deve_Ser_Pendente()
        {
            var boletoDetalhe = BoletoBancoBrasilDetalheValido();
            boletoDetalhe.ValorPagoSacado -= 10;
            var boleto = BoletoValidoParaSerBaixado();
            boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(boleto.NossoNumero, boletoDetalhe, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoBoleto.PENDENTE, boleto.SituacaoValorID);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Realizado_Em_Que_O_Boleto_Já_Tenha_Sido_Baixado_Por_Retorno_Online_E_A_Baixa_Seja_Automática_O_Boleto_Deve_Possuir_Baixa_De_Estorno_Do_Retorno_Online()
        {
            var boletoDetalhe = BoletoBancoBrasilDetalheValido();
            var boleto = BoletoValidoParaSerBaixado();
            boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
            boleto.Guias.ToList().ForEach(guia =>
            {
                var movimentoRetornoOnline = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComTitulo(guia.Titulo)
                    .ComGuia(guia)
                    .ComValor(guia.Valor)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)
                    .ComDataCredito(boletoDetalhe.ObterDataCredito())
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
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(boleto.NossoNumero, boletoDetalhe, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.True(boleto.GuiasComSituacao(ESituacaoGuia.ATIVO).All(g => g.Movimentos.Any(m => m.Descricao.Equals(descricaoMovimento))), boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Realizado_Em_Que_O_Boleto_Já_Tenha_Sido_Baixado_Por_Retorno_Online_E_A_Baixa_Seja_Automática_O_Saldo_Do_Título_Deve_Ser_Zero()
        {
            var boletoDetalhe = BoletoBancoBrasilDetalheValido();
            var boleto = BoletoValidoParaSerBaixado();
            boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
            boleto.Guias.ToList().ForEach(guia =>
            {
                var movimentoRetornoOnline = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComTitulo(guia.Titulo)
                    .ComGuia(guia)
                    .ComValor(guia.Valor)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)
                    .ComDataCredito(boletoDetalhe.ObterDataCredito())
                    .ComDataPagamento(Now)
                    .ComDescricao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE.Descricao())
                    .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                    .ComTipoMovimentoTitulo(ETipoMovimentoTitulo.Crédito)
                    .Criar();
                guia.Titulo.Saldo -= movimentoRetornoOnline.Valor;
                guia.Movimentos.Add(movimentoRetornoOnline);
            });
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto);
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(boleto.NossoNumero, boletoDetalhe, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreEqual(0, boleto.GuiasComSituacao(ESituacaoGuia.ATIVO).First().Titulo.Saldo);
        }

        [Test]
        public void Dado_Baixar_Boleto_Por_Retorno_Do_Detalhe_Do_Banco_Do_Brasil_Realizado_O_Título_Deve_Possuir_Informações_De_Atualização_Preenchidas()
        {
            var boletoDetalhe = BoletoBancoBrasilDetalheValido();
            const int valorDescrescido = 10;
            boletoDetalhe.ValorPagoSacado -= valorDescrescido;
            _repository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoValidoParaSerBaixado());
            _boletoBancoBrasilListaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(BoletoBancoBrasilLista());

            var boleto = _service.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(_nossoNumero, boletoDetalhe, _usuarioLogado);

            var guia = boleto.Guias.First();
            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.True(guia.Titulo.DataAtualizacao.HasValue);
            Assert.True(guia.Titulo.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, guia.Titulo.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, guia.Titulo.UsuarioAtualizacaoID);
        }

        private Boleto BoletoValidoParaSerBaixado()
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
                .ComNossoNumero(_nossoNumero)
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
        private BoletoBancoBrasilDetalhe BoletoBancoBrasilDetalheValido()
        {
            return BoletoBancoBrasilDetalheBuilder
                .CriarUmNovoBoletoDetalhe()
                .ComBoletoBancoBrasilListaID(_boletoBancoBrasilListaID)
                .ComCodigoTipoLiquidacao(ETipoLiquidacaoBancoBrasil.TITULO_EM_LIQUIDACAO________PGT)
                .ComCodigoEstadoTituloCobranca(EEstadoTituloCobrancaBancoBrasil.LIQUIDADO)
                .ComValorPagoSacado(BoletoValidoParaSerBaixado().Valor)
                .ComValorOriginalTituloCobranca(BoletoValidoParaSerBaixado().Valor)
                .ComDataRecebimentoTituloConvertida(Today)
                .ComDataCreditoLiquidacaoConvertida(Today)
                .ComBoletoID(_boletoID)
                .ComBoletoBancoBrasilLogApiID(_boletoID)
                .Criar();
        }
        private BoletoBancoBrasilLista BoletoBancoBrasilLista()
        {
            return BoletoBancoBrasilListaBuilder
                .CriarUmNovoBoleto()
                .ComBoletoBancoBrasilListaID(_boletoBancoBrasilListaID)
                .Criar();
        }
    }
}