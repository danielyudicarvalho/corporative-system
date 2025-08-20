namespace Test.Logic.Modules.Service.Anuidade.Profissional
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Anuidade;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Anuidade.Profissional;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade.Profissional;
    using global::Domain.Logic.Services.Anuidade.Profissional;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class BaixaAnuidadeAutomaticaTest : BaseServiceTest
    {
        private readonly IAnuidadeProfissionalService _service;
        private readonly Mock<IAnuidadeProfissionalRepository> _repository;
        private readonly Mock<ITituloFinanceiroRepository> _tituloFinanceiroRepository;
        private readonly Mock<IFeriadoRepository> _feriadoRepository;
        private readonly Mock<ICriterioCobrancaRepository> _criterioCobrancaRepository;
        private readonly Mock<IAnuidadeProfissionalParcelaRepository> _anuidadeProfissionalParcelaRepository;
        private readonly Mock<IConfiguracaoModuloRepository> _configuracaoModuloRepository;
        private readonly Mock<IProfissionalSistemaRepository> _profissionalRepository;
        private readonly int _numeroParcela;

        public BaixaAnuidadeAutomaticaTest()
        {
            _repository = new Mock<IAnuidadeProfissionalRepository>();
            _tituloFinanceiroRepository = new Mock<ITituloFinanceiroRepository>();
            _feriadoRepository = new Mock<IFeriadoRepository>();
            _criterioCobrancaRepository = new Mock<ICriterioCobrancaRepository>();
            _anuidadeProfissionalParcelaRepository = new Mock<IAnuidadeProfissionalParcelaRepository>();
            _configuracaoModuloRepository = new Mock<IConfiguracaoModuloRepository>();
            _profissionalRepository = new Mock<IProfissionalSistemaRepository>();

            _numeroParcela = 1;

            _repository.Setup(x => x.AtualizarTodos(It.IsAny<List<AnuidadeProfissional>>())).Returns(true);
            _anuidadeProfissionalParcelaRepository.Setup(x => x.Atualizar(It.IsAny<AnuidadeProfissionalParcela>())).Returns(true);

            _service = new AnuidadeProfissionalService(_repository.Object, _tituloFinanceiroRepository.Object, _feriadoRepository.Object, _criterioCobrancaRepository.Object, _anuidadeProfissionalParcelaRepository.Object, _configuracaoModuloRepository.Object, _profissionalRepository.Object);
        }

        [Test]
        public void Ao_Realizar_Baixa_Automatica_Da_Parcela_E_Nao_For_Possivel_Obter_O_Profissional_Retornar_Quebra_De_Regra()
        {
            _profissionalRepository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(0, _usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Baixa_Automatica_Da_Parcela_E_O_Profissional_Nao_Possuir_Pagamento_Que_Ainda_Nao_Foi_Processado()
        {
            var profissionalBD = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(1)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioQuitada(Today.Year, 600, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            profissionalBD.AnuidadesProfissionalValidas.ToList().ForEach(a => a.ParcelasValidas.ToList().ForEach(p => p.AnuidadeProfissional = a));
            _profissionalRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissionalBD);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(1, _usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Baixa_Automatica_Da_Parcela_A_Sitaucao_Do_Pagamento_Deve_Ser_Baixado_Automatico()
        {
            var profissionalBD = ObterEmpresaSistema();
            _profissionalRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissionalBD);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(1, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO, profissionalBD.AnuidadesProfissionalValidas.First().ParcelasValidas.First().SituacaoBaixaValorID);
        }

        [Test]
        public void Ao_Realizar_Baixa_Automatica_Da_Parcela_A_Data_Do_Pagamento_Deve_Corresponder_A_Maior_Data_De_Pagamento_Da_Guias_Do_Exercicio_E_Numero_Data_Parcela()
        {
            var profissionalBD = ObterEmpresaSistema();
            _profissionalRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissionalBD);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(1, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(profissionalBD.AnuidadesProfissionalValidas.First().Titulo.GuiasAtivas.Where(x => x.Exercicio == profissionalBD.AnuidadesProfissionalValidas.First().Ano && x.NumeroParcela == _numeroParcela).Max(g => g.DataPagamentoArquivoDeRetorno), profissionalBD.AnuidadesProfissionalValidas.First().ParcelasValidas.First().DataPagamento);
            Assert.AreEqual(profissionalBD.AnuidadesProfissionalValidas.First().Titulo.GuiasAtivas.Where(x => x.Exercicio == profissionalBD.AnuidadesProfissionalValidas.First().Ano && x.NumeroParcela == _numeroParcela).Max(g => g.DataPagamentoArquivoDeRetorno), profissionalBD.AnuidadesProfissionalValidas.First().DataPagamento);
        }

        [Test]
        public void Ao_Realizar_Baixa_Automatica_Da_Parcela_A_Valor_Do_Pagamento_Deve_Corresponder_A_Soma_Dos_Valores_Pagos_Das_Guias_Do_Exercicio_E_Numero_Data_Parcela()
        {
            var profissionalBD = ObterEmpresaSistema();
            _profissionalRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissionalBD);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(1, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(profissionalBD.AnuidadesProfissionalValidas.First().Titulo.GuiasAtivas.Where(x => x.Exercicio == profissionalBD.AnuidadesProfissionalValidas.First().Ano && x.NumeroParcela == _numeroParcela).Sum(g => g.ValorPagoComArquivoDeRetornoSemDesconto), profissionalBD.AnuidadesProfissionalValidas.First().ParcelasValidas.First().ValorPago);
        }

        [Test]
        public void Ao_Realizar_Baixa_Automatica_Da_Parcela_O_Usuario_De_Atualizacao_Deve_Ser_O_Logado()
        {
            var profissionalBD = ObterEmpresaSistema();
            _profissionalRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissionalBD);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(1, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, profissionalBD.AnuidadesProfissionalValidas.First().UsuarioAtualizacaoID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, profissionalBD.AnuidadesProfissionalValidas.First().ParcelasValidas.First().UsuarioAtualizacaoID);
        }

        [Test]
        public void Ao_Realizar_Baixa_Automatica_Da_Parcela_A_Date_De_Atualizacao_Deve_Ser_Hoje()
        {
            var profissionalBD = ObterEmpresaSistema();
            _profissionalRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissionalBD);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(1, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, profissionalBD.AnuidadesProfissionalValidas.First().DataAtualizacao.Value.Date);
            Assert.AreEqual(Today, profissionalBD.AnuidadesProfissionalValidas.First().ParcelasValidas.First().DataAtualizacao.Value.Date);
        }

        [Test]
        public void Ao_Realizar_Baixa_Automatica_Da_Parcela_A_Quantidade_De_Parcelas_Pagas_Deve_Coresponder_A_Quantidade_De_Das_Parcelas_Ativas_Com_Pagamento()
        {
            var profissionalBD = ObterEmpresaSistema();
            _profissionalRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissionalBD);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(1, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(profissionalBD.AnuidadesProfissionalValidas.First().ParcelasValidas.Count(t => t.ParcelaEstaPaga), profissionalBD.AnuidadesProfissionalValidas.First().TotalParcelasPagas);
            Assert.AreEqual(Today, profissionalBD.AnuidadesProfissionalValidas.First().ParcelasValidas.First().DataAtualizacao.Value.Date);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_Em_Que_O_Tipo_Da_Anuidade_Não_Seja_Primeira_Anuidade_Ou_Proporcional_De_Reabilitação_A_Situação_Do_Profissional_Não_Deve_Sofrer_Alteração()
        {
            var profissionalSistema = ObterEmpresaSistema();
            profissionalSistema.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;
            profissionalSistema.MotivoSituacaoValorID = EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE;
            profissionalSistema.AnuidadesProfissional.First().TipoAnuidadeValorID = ETipoAnuidade.Integral;
            _profissionalRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(1, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProfissionalSistema.INATIVO, profissionalSistema.SituacaoProfissionalValorID);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_Em_Que_O_Tipo_Da_Anuidade_Seja_Primeira_Anuidade_A_Situação_Do_Profissional_Deve_Ser_Ativo()
        {
            var profissionalSistema = ObterEmpresaSistema();
            profissionalSistema.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;
            profissionalSistema.MotivoSituacaoValorID = EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE;
            profissionalSistema.AnuidadesProfissional.First().TipoAnuidadeValorID = ETipoAnuidade.Primeira_Anuidade;
            _profissionalRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(1, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProfissionalSistema.ATIVO, profissionalSistema.SituacaoProfissionalValorID);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_Em_Que_O_Tipo_Da_Anuidade_Seja_Proporcional_De_Reabilitação_A_Situação_Do_Profissional_Deve_Ser_Ativo()
        {
            var profissionalSistema = ObterEmpresaSistema();
            profissionalSistema.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;
            profissionalSistema.MotivoSituacaoValorID = EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO;
            profissionalSistema.AnuidadesProfissional.First().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;
            _profissionalRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(1, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProfissionalSistema.ATIVO, profissionalSistema.SituacaoProfissionalValorID);
        }

        //[Test]
        //public void Ao_Realizar_Baixa_Manual_Em_Que_A_Anuidade_Seja_De_Renegociação_E_A_Mesma_Não_Possua_Título_De_Origem_Com_Anuidade_Do_Tipo_Primeira_Anuidade_Ou_Proporcional_De_Reabilitação_A_Situação_Do_Profissional_Não_Deve_Sofrer_Alteração()
        //{
        //    //var profissionalSistema = ProfissionalSistemaValidoParaSerAtivado();
        //    //var boleto = BoletoBuilder
        //    //    .CriarUmNovoBoleto()
        //    //    .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
        //    //    .Criar();
        //    //var movimento = TituloMovimentoBuilder
        //    //    .CriarUmNovoTituloMovimento()
        //    //    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
        //    //    .ComValor(150)
        //    //    .Criar();
        //    //var guia = GuiaBuilder
        //    //    .CriarUmaGuia()
        //    //    .ComSituacao(ESituacaoGuia.ATIVO)
        //    //    .ComValor(150)
        //    //    .ComNumeroDeParcela(1)
        //    //    .AdicionarMovimento(movimento)
        //    //    .ComBoleto(boleto)
        //    //    .Criar();
        //    //var titulo = TituloBuilder
        //    //    .CriarUmTitulo()
        //    //    .ComTipoCriterioCobrancaID(ETipoCriterioCobranca.Renegociação_Anuidade_PJ)
        //    //    .ComDuasAnuidadesRenegociadasDeProfissional(Today.Year, 1000)
        //    //    .ComValor(150)
        //    //    .ComTotalDeParcelas(1)
        //    //    .ComPagamento(150)
        //    //    .AdicionarGuia(guia)
        //    //    .ComSituacao(ESituacaoTitulo.ATIVO)
        //    //    .Criar();
        //    //titulo.AnuidadesProfissionalAtivas.ToList().ForEach(anuidade => anuidade.TipoAnuidadeValorID = ETipoAnuidade.Integral);
        //    //profissionalSistema.AnuidadesProfissional = titulo.AnuidadesProfissional;
        //    //profissionalSistema.TitulosFinanceiro.Clear();
        //    //profissionalSistema.TitulosFinanceiro.Add(titulo);
        //    //profissionalSistema.Solicitacoes.First().Titulos.Clear();
        //    //profissionalSistema.Solicitacoes.First().Titulos.Add(titulo);
        //    //_repository.Setup(x => x.ObterSolicitacoesComPagamentoQueNaoExecutouRotina()).Returns(new List<Solicitacao> { profissionalSistema.Solicitacoes.First() }.AsQueryable());
        //    var anuidade = AnuidadesValidasParaBaixa().First();
        //    anuidade.Parcelas.First(x => x.NumeroParcela == numeroParcela).BoletoID = 5;
        //    anuidade.Parcelas.First(x => x.NumeroParcela == numeroParcela).Guias.Add(GuiaBuilder
        //        .CriarUmaGuia()
        //        .ComSituacao(ESituacaoGuia.ATIVO)
        //        .ComValor(anuidade.Titulo.Valor)
        //        .ComNumeroDeParcela(numeroParcela)
        //        .ComBoletoID(5)
        //        .Criar());
        //    repository.Setup(x => x.ObterAnuidadesAtivaPorTituloID(It.IsAny<int>())).Returns(new List<AnuidadeProfissional> { anuidade }.AsQueryable());

        //    var retorno = service.BaixarManual(anuidade.TituloID ?? 0, numeroParcela, Today, 1, usuarioLogado);

        //    Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        //    Assert.AreEqual(ESituacaoProfissionalSistema.INATIVO, anuidade.ProfissionalSistema.SituacaoProfissionalValorID);
        //}

        [Test]
        public void Ao_Realizar_Baixa_Manual_Em_Que_O_Motivo_Da_Inativação_Seja_Interrupção_De_Registro_E_O_Tipo_Da_Anuidade_Seja_Diferente_De_Proporcional_De_Reabilitação_A_Situação_Do_Profissional_Não_Deve_Sofrer_Alteração()
        {
            var profissionalSistema = ObterEmpresaSistema();
            profissionalSistema.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;
            profissionalSistema.MotivoSituacaoValorID = EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO;
            profissionalSistema.AnuidadesProfissional.First().TipoAnuidadeValorID = ETipoAnuidade.Primeira_Anuidade;
            _profissionalRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(1, _usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProfissionalSistema.INATIVO, profissionalSistema.SituacaoProfissionalValorID);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_Em_Que_O_Motivo_Da_Inativação_Seja_Interrupção_De_Registro_E_O_Tipo_Da_Anuidade_Seja_Proporcional_De_Reabilitação_A_Situação_Do_Profissional_Deve_Ser_Ativo()
        {
            var profissionalSistema = ObterEmpresaSistema();
            profissionalSistema.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;
            profissionalSistema.MotivoSituacaoValorID = EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO;
            profissionalSistema.AnuidadesProfissional.First().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;
            _profissionalRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(1, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProfissionalSistema.ATIVO, profissionalSistema.SituacaoProfissionalValorID);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_Em_Que_O_Motivo_Da_Inativação_Seja_Interrupção_De_Registro_Por_Falta_De_Pagamento_E_O_Tipo_Da_Anuidade_Seja_Diferente_De_Proporcional_De_Reabilitação_A_Situação_Do_Profissional_Não_Deve_Sofrer_Alteração()
        {
            var profissionalSistema = ObterEmpresaSistema();
            profissionalSistema.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;
            profissionalSistema.MotivoSituacaoValorID = EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO;
            profissionalSistema.AnuidadesProfissional.First().TipoAnuidadeValorID = ETipoAnuidade.Primeira_Anuidade;
            _profissionalRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(1, _usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProfissionalSistema.INATIVO, profissionalSistema.SituacaoProfissionalValorID);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_Em_Que_O_Motivo_Da_Inativação_Seja_Interrupção_De_Registro_Por_Falta_De_Pagamento_E_O_Tipo_Da_Anuidade_Seja_Proporcional_De_Reabilitação_A_Situação_Do_Profissional_Deve_Ser_Ativo()
        {
            var profissionalSistema = ObterEmpresaSistema();
            profissionalSistema.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;
            profissionalSistema.MotivoSituacaoValorID = EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO;
            profissionalSistema.AnuidadesProfissional.First().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;
            _profissionalRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(1, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProfissionalSistema.ATIVO, profissionalSistema.SituacaoProfissionalValorID);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_Em_Que_O_Motivo_Da_Inativação_Seja_Aguardando_Primeira_Anuidade_E_O_Tipo_Da_Anuidade_Seja_Diferente_De_Primeira_Anuidade_A_Situação_Do_Profissional_Não_Deve_Sofrer_Alteração()
        {
            var profissionalSistema = ObterEmpresaSistema();
            profissionalSistema.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;
            profissionalSistema.MotivoSituacaoValorID = EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE;
            profissionalSistema.AnuidadesProfissional.First().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;
            _profissionalRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(1, _usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProfissionalSistema.INATIVO, profissionalSistema.SituacaoProfissionalValorID);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_Em_Que_O_Motivo_Da_Inativação_Seja_Aguardando_Primeira_Anuidade_E_O_Tipo_Da_Anuidade_Seja_Primeira_Anuidade_A_Situação_Do_Profissional_Deve_Ser_Ativo()
        {
            var profissionalSistema = ObterEmpresaSistema();
            profissionalSistema.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;
            profissionalSistema.MotivoSituacaoValorID = EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE;
            profissionalSistema.AnuidadesProfissional.First().TipoAnuidadeValorID = ETipoAnuidade.Primeira_Anuidade;
            _profissionalRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(1, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProfissionalSistema.ATIVO, profissionalSistema.SituacaoProfissionalValorID);
        }

        private ProfissionalSistema ObterEmpresaSistema()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()

                .ComPessoaID(1)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioEmAberto(500, Today.Year, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            foreach (var anuidade in profissional.AnuidadesProfissionalValidas)
            {
                anuidade.Titulo = TituloBuilder.CriarUmTitulo()
                    .ComSituacao(ESituacaoTitulo.ATIVO)
                    .AdicionarGuia(GuiaBuilder
                        .CriarUmaGuia()
                        .ComValor(1000)
                        .ComNumeroDeParcela(_numeroParcela)
                        .ComSituacao(ESituacaoGuia.ATIVO)
                        .ComPagamento(1000)
                        .ComExercicio(anuidade.Ano)
                        .ComBoleto(BoletoBuilder.CriarUmNovoBoleto()
                            .ComValor(1000)
                            .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                            .Criar())
                        .Criar())
                    .AdicionarGuia(GuiaBuilder
                        .CriarUmaGuia()
                        .ComValor(556)
                        .ComNumeroDeParcela(2)
                        .ComSituacao(ESituacaoGuia.ATIVO)
                        .ComPagamento(556)
                        .ComExercicio(anuidade.Ano)
                        .ComBoleto(BoletoBuilder.CriarUmNovoBoleto()
                            .ComValor(556)
                            .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                            .Criar())
                        .Criar())
                    .Criar();

                anuidade.ParcelasValidas.ToList().ForEach(p => p.AnuidadeProfissional = anuidade);

            }

            return profissional;
        }
    }
}