namespace Test.Logic.Modules.Service.RecuperacaoCredito
{
    using Builders.Cadastro.Arquivo.Documento;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.Processo.Administrativo;
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.RecuperacaoCredito;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.RecuperacaoCredito;
    using global::Domain.Logic.Services.RecuperacaoCredito;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class BaixaParcelaMaualRecuperacaoCreditoServiceTest
    {
        private IRecuperacaoCreditoService service;
        private readonly Mock<IRecuperacaoCreditoRepository> repository;
        private readonly Mock<IRecuperacaoCreditoCalendarioRepository> calendarioRepository;
        private readonly Mock<IPessoaRepository> pessoaRepository;
        private readonly Mock<INovoProcessoAdministrativoService> processoAdmService;
        private readonly Mock<IDocumentoProcessoAdministrativoService> documentoProcessoAdmService;
        private readonly Mock<IDocumentoService> documentoService;
        private readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { PessoaID = 3, UsuarioID = 6 };

        public BaixaParcelaMaualRecuperacaoCreditoServiceTest()
        {
            repository = new Mock<IRecuperacaoCreditoRepository>();
            calendarioRepository = new Mock<IRecuperacaoCreditoCalendarioRepository>();
            pessoaRepository = new Mock<IPessoaRepository>();
            repository.Setup(x => x.Atualizar(It.IsAny<RecuperacaoCredito>())).Returns(true);
            processoAdmService = new Mock<INovoProcessoAdministrativoService>();
            documentoProcessoAdmService = new Mock<IDocumentoProcessoAdministrativoService>();

            documentoService = new Mock<IDocumentoService>();
            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoBuilder.CriarUmNovoDocumento().ComDocumentoID(5).Criar());

            documentoProcessoAdmService.Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()))
                .Returns(ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                    .AdicionarDocumento(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(5).ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Criar())
                    .ComProcessoAdministrativoID(5).Criar());

            documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>()))
                .Returns(ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                    .AdicionarDocumento(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(5).ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Criar())
                    .ComProcessoAdministrativoID(5).Criar());

            service = new RecuperacaoCreditoService(repository.Object, calendarioRepository.Object,
                pessoaRepository.Object, processoAdmService.Object, documentoProcessoAdmService.Object,
                documentoService.Object,null);

        }

        [Test]
        public void Ao_Realizar_A_Baixa_Manual_E_Não_Encontrar_A_Recuperação_De_Crédito_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var recuperacaoCredito = service.BaixarParcelaManual(0, 1, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_A_Baixa_Manual_E_A_Situação_Não_For_Ativa_Retornar_Quebra_De_Regra()
        {
            var recuperacaoBD = RecuperacaoCreditoValida();
            recuperacaoBD.SituacaoValorID = ESituacaoRecuperacaoCredito.AGUARDANDO_ASSINATURA;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(recuperacaoBD);


            var recuperacaoCredito = service.BaixarParcelaManual(1, 1, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_A_Baixa_Manual_E_A_Situação_Do_Pagamento_Não_Estiver_Preenchida_Retornar_Quebra_De_Regra()
        {
            var recuperacaoBD = RecuperacaoCreditoValida();
            recuperacaoBD.SituacaoPagamentoValorID = null;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(recuperacaoBD);


            var recuperacaoCredito = service.BaixarParcelaManual(0, 1, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_A_Baixa_Manual_E_A_Situação_Do_Pagamento_Não_For_Em_Pagamento_Ou_Inadimplente_Retornar_Quebra_De_Regra()
        {
            var recuperacaoBD = RecuperacaoCreditoValida();
            recuperacaoBD.SituacaoPagamentoValorID = ESituacaoPagamentoRecuperacaoCredito.PAGO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(recuperacaoBD);


            var recuperacaoCredito = service.BaixarParcelaManual(0, 1, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_A_Baixa_Manual_E_Não_Existir_Parcela_Ativa_Com_Numero_Informada_Retornar_Quebra_De_Regra()
        {
            var recuperacaoBD = RecuperacaoCreditoValida();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(recuperacaoBD);


            var recuperacaoCredito = service.BaixarParcelaManual(1, 5, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_A_Baixa_Manual_E_Exitir_Parcela_Em_Atraso_Retornar_Quebra_De_Regra()
        {
            var recuperacaoBD = RecuperacaoCreditoValida();

            recuperacaoBD.ParcelasAtivas.First().DataVencimento = Today.AddDays(-1);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(recuperacaoBD);


            var recuperacaoCredito = service.BaixarParcelaManual(1, 1, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_A_Baixa_Manual_E_A_Parcela_Anterior_Não_Estiver_Paga_Retornar_Quebra_De_Regra()
        {
            var recuperacaoBD = RecuperacaoCreditoValida();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(recuperacaoBD);


            var recuperacaoCredito = service.BaixarParcelaManual(1, 2, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_A_Baixa_Manual_E_A_Parcela_Ja_Foi_Baixada_Manual_Retornar_Quebra_De_Regra()
        {
            var recuperacaoBD = RecuperacaoCreditoValida();
            int numeroParacela = 1;

            recuperacaoBD.ParcelasAtivas.First(x => x.NumeroParcela == numeroParacela).DataBaixaManual = Today.AddDays(-1);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(recuperacaoBD);


            var recuperacaoCredito = service.BaixarParcelaManual(1, numeroParacela, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_A_Baixa_Manual_E_A_Parcela_Ja_Foi_Paga_Retornar_Quebra_De_Regra()
        {
            var recuperacaoBD = RecuperacaoCreditoValida();
            int numeroParacela = 1;

            var parcela = recuperacaoBD.ParcelasAtivas.First(x => x.NumeroParcela == numeroParacela);
            parcela.DataPagamento = Today;
            parcela.ValorPago = 1;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(recuperacaoBD);

            var recuperacaoCredito = service.BaixarParcelaManual(1, numeroParacela, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_A_Baixa_Manual_E_A_Parcela_Não_Possuir_Boleto_Gerado_Quebra_De_Regra()
        {
            var recuperacaoBD = RecuperacaoCreditoValida();
            int numeroParacela = 1;

            var parcela = recuperacaoBD.ParcelasAtivas.First(x => x.NumeroParcela == numeroParacela);
            parcela.Guias.Clear();
            parcela.Boleto = null;
            parcela.BoletoID = null;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(recuperacaoBD);

            var recuperacaoCredito = service.BaixarParcelaManual(1, numeroParacela, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_A_Baixa_Manual_A_Situação_Da_Baixa_Deve_Ser_Baixado_Manual()
        {
            int numeroParacela = 1;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(RecuperacaoCreditoValida());

            var recuperacaoCredito = service.BaixarParcelaManual(1, numeroParacela, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ParcelasAtivas.Any(x => x.NumeroParcela == numeroParacela && x.SituacaoBaixaValorID == ESituacaoBaixaRecuperacaoCredito.BAIXADO_MANUAL));
        }

        [Test]
        public void Ao_Realizar_A_Baixa_Manual_A_Data_Da_Baixa_Deve_Ser_Hoje()
        {
            int numeroParacela = 1;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(RecuperacaoCreditoValida());

            var recuperacaoCredito = service.BaixarParcelaManual(1, numeroParacela, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ParcelasAtivas.Any(x => x.NumeroParcela == numeroParacela && x.DataBaixaManual.Value.Date == Today));
        }

        [Test]
        public void Ao_Realizar_A_Baixa_Manual_A_Data_De_Validade_Baixa_Deve_Ser_A_Data_Da_Baixa_Acrescida_De_5_Dias()
        {
            int numeroParacela = 1;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(RecuperacaoCreditoValida());

            var recuperacaoCredito = service.BaixarParcelaManual(1, numeroParacela, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ParcelasAtivas.Any(x => x.NumeroParcela == numeroParacela && x.DataValidadeBaixaManual == x.DataBaixaManual.Value.Date.AddDays(5)));
        }

        [Test]
        public void Ao_Realizar_A_Baixa_Manual_A_Data_Do_Pagamento_Deve_Ser_Hoje()
        {
            int numeroParacela = 1;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(RecuperacaoCreditoValida());

            var recuperacaoCredito = service.BaixarParcelaManual(1, numeroParacela, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ParcelasAtivas.Any(x => x.NumeroParcela == numeroParacela && x.DataPagamento.Value.Date == Today));
        }

        [Test]
        public void Ao_Realizar_A_Baixa_Manual_O_Valor_PAgo_Deve_Ser_Igual_Ao_Valor_Da_Parcela()
        {
            int numeroParacela = 1;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(RecuperacaoCreditoValida());

            var recuperacaoCredito = service.BaixarParcelaManual(1, numeroParacela, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ParcelasAtivas.Any(x => x.NumeroParcela == numeroParacela && x.ValorPago == x.Valor));
        }

        [Test]
        public void Ao_Realizar_A_Baixa_Manual_O_Usuario_Da_Baixa_Manual_Deve_Estar_Preenchido()
        {
            int numeroParacela = 1;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(RecuperacaoCreditoValida());

            var recuperacaoCredito = service.BaixarParcelaManual(1, numeroParacela, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ParcelasAtivas.Any(x => x.NumeroParcela == numeroParacela && x.UsuarioBaixaManualID == _usuarioLogado.UsuarioID));
        }

        private RecuperacaoCredito RecuperacaoCreditoValida()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComValor(100)
                .ComBoletoID(9)
                .Criar();

            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(100)
                .ComBoleto(boleto)
                .Criar();

            var parcela1 = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComNumeroParcela(1)
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddDays(15))
                .AdicionarGuia(guia)
                .ComBoleto(boleto)
                .ComValor(100)
                .Criar();

            var parcela2 = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComNumeroParcela(2)
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddDays(30))
                .ComValor(100)
                .Criar();

            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(10)
                .ComTotalDeParcelas(2)
                .Criar();
            return RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComSituacaoPagamento(ESituacaoPagamentoRecuperacaoCredito.EM_PAGAMENTO)
                .ComPasso(EPassoRecuperacaoCredito.Passo_5________Finalizar)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Dívida_Ativa)
                .ComUsuarioDevedorID(66)
                .ComTotalParcelas(2)
                .ComPessoaID(555)
                .ComNome("Teste")
                .ComCpfCnpj("63126241450")
                .ComUsuarioColaboradorCREAID(4)
                .ComUsuarioPrimeiraTestemunhaID(6)
                .ComUsuarioSegundaTestemunhaID(9)
                .ComRecuperacaoCreditoID(1)
                .ComUsuarioCadastroID(12)
                .ComDataCadastro(Now)
                .ComTitulo(titulo)
                .AdicionarParcela(parcela1)
                .AdicionarParcela(parcela2)
                .Criar();
        }
    }
}