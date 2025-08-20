namespace Test.Logic.Modules.Service.Anuidade.Empresa
{
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Anuidade;
    using global::Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using global::Domain.Logic.Interfaces.Repository.Modules.Anuidade.Empresa;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade.Empresa;
    using global::Domain.Logic.Services.Anuidade.Empresa;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class BaixaAnuidadeAutomaticaTest : BaseServiceTest
    {
        private readonly IAnuidadeEmpresaService _service;
        private readonly Mock<IAnuidadeEmpresaRepository> _repository;
        private readonly Mock<ITituloFinanceiroRepository> _tituloFinanceiroRepository;
        private readonly Mock<ICriterioCobrancaRepository> _criterioCobrancaRepository;
        private readonly Mock<IAnuidadeEmpresaParcelaRepository> _anuidadeParcelaRepository;
        private readonly Mock<IEmpresaSistemaRepository> _empresaRepository;
        private readonly int _numeroParcela;

        public BaixaAnuidadeAutomaticaTest()
        {
            _repository = new Mock<IAnuidadeEmpresaRepository>();
            _tituloFinanceiroRepository = new Mock<ITituloFinanceiroRepository>();
            _criterioCobrancaRepository = new Mock<ICriterioCobrancaRepository>();
            _anuidadeParcelaRepository = new Mock<IAnuidadeEmpresaParcelaRepository>();
            _empresaRepository = new Mock<IEmpresaSistemaRepository>();
            _numeroParcela = 1;

            _repository.Setup(x => x.AtualizarTodos(It.IsAny<List<AnuidadeEmpresa>>())).Returns(true);
            _anuidadeParcelaRepository.Setup(x => x.Atualizar(It.IsAny<AnuidadeEmpresaParcela>())).Returns(true);

            _service = new AnuidadeEmpresaService(_repository.Object, _criterioCobrancaRepository.Object, _empresaRepository.Object, _anuidadeParcelaRepository.Object, _tituloFinanceiroRepository.Object);
        }

        [Test]
        public void Ao_Realizar_Baixa_Automatica_Da_Parcela_E_Nao_For_Possivel_Obter_A_Empresa_Retornar_Quebra_De_Regra()
        {
            _empresaRepository.Setup(x => x.ObterEmpresaPorID(It.IsAny<int>()));

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(0, _usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Baixa_Automatica_Da_Parcela_E_A_Empresa_Nao_Possuir_Pagamento_Que_Ainda_Nao_Foi_Processado()
        {

            var empresaBD = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComPessoaID(1)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComAnuidadeDoExercicioQuitada(Today.Year, 1000)
                .Criar();

            empresaBD.AnuidadesEmpresaValidas.ToList().ForEach(a => a.ParcelasAtivas.ToList().ForEach(p => p.AnuidadeEmpresa = a));

            _empresaRepository.Setup(x => x.ObterEmpresaPorID(It.IsAny<int>())).Returns(empresaBD);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(1, _usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Baixa_Automatica_Da_Parcela_A_Sitaucao_Do_Pagamento_Deve_Ser_Baixado_Automatico()
        {
            var empresaBd = ObterEmpresaSistema();
            _empresaRepository.Setup(x => x.ObterEmpresaPorID(It.IsAny<int>())).Returns(empresaBd);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(1, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO, empresaBd.AnuidadesEmpresaValidas.First().ParcelasAtivas.First().SituacaoBaixaValorID);
        }

        [Test]
        public void Ao_Realizar_Baixa_Automatica_Da_Parcela_A_Data_Do_Pagamento_Deve_Corresponder_A_Maior_Data_De_Pagamento_Da_Guias_Do_Exercicio_E_Numero_Data_Parcela()
        {
            var empresaBd = ObterEmpresaSistema();
            _empresaRepository.Setup(x => x.ObterEmpresaPorID(It.IsAny<int>())).Returns(empresaBd);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(1, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(empresaBd.AnuidadesEmpresaValidas.First().Titulo.GuiasAtivas.Where(x => x.Exercicio == empresaBd.AnuidadesEmpresaValidas.First().Ano && x.NumeroParcela == _numeroParcela).Max(g => g.DataPagamentoArquivoDeRetorno), empresaBd.AnuidadesEmpresaValidas.First().ParcelasAtivas.First().DataPagamento);
            Assert.AreEqual(empresaBd.AnuidadesEmpresaValidas.First().Titulo.GuiasAtivas.Where(x => x.Exercicio == empresaBd.AnuidadesEmpresaValidas.First().Ano && x.NumeroParcela == _numeroParcela).Max(g => g.DataPagamentoArquivoDeRetorno), empresaBd.AnuidadesEmpresaValidas.First().DataPagamento);
        }

        [Test]
        public void Ao_Realizar_Baixa_Automatica_Da_Parcela_A_Valor_Do_Pagamento_Deve_Corresponder_A_Soma_Dos_Valores_Pagos_Das_Guias_Do_Exercicio_E_Numero_Data_Parcela()
        {
            var empresaBd = ObterEmpresaSistema();
            _empresaRepository.Setup(x => x.ObterEmpresaPorID(It.IsAny<int>())).Returns(empresaBd);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(1, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(empresaBd.AnuidadesEmpresaValidas.First().Titulo.GuiasAtivas.Where(x => x.Exercicio == empresaBd.AnuidadesEmpresaValidas.First().Ano && x.NumeroParcela == _numeroParcela).Sum(g => g.ValorPagoComArquivoDeRetornoSemDesconto), empresaBd.AnuidadesEmpresaValidas.First().ParcelasAtivas.First().ValorPago);
        }

        [Test]
        public void Ao_Realizar_Baixa_Automatica_Da_Parcela_O_Usuario_De_Atualizacao_Deve_Ser_O_Logado()
        {
            var empresaBd = ObterEmpresaSistema();
            _empresaRepository.Setup(x => x.ObterEmpresaPorID(It.IsAny<int>())).Returns(empresaBd);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(1, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, empresaBd.AnuidadesEmpresaValidas.First().UsuarioAtualizacaoID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, empresaBd.AnuidadesEmpresaValidas.First().ParcelasAtivas.First().UsuarioAtualizacaoID);
        }

        [Test]
        public void Ao_Realizar_Baixa_Automatica_Da_Parcela_A_Date_De_Atualizacao_Deve_Ser_Hoje()
        {
            var empresaBd = ObterEmpresaSistema();
            _empresaRepository.Setup(x => x.ObterEmpresaPorID(It.IsAny<int>())).Returns(empresaBd);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(1, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, empresaBd.AnuidadesEmpresaValidas.First().DataAtualizacao.Value.Date);
            Assert.AreEqual(Today, empresaBd.AnuidadesEmpresaValidas.First().ParcelasAtivas.First().DataAtualizacao.Value.Date);
        }

        [Test]
        public void Ao_Realizar_Baixa_Automatica_Da_Parcela_A_Quantidade_De_Parcelas_Pagas_Deve_Coresponder_A_Quantidade_De_Das_Parcelas_Ativas_Com_Pagamento()
        {
            var empresaBd = ObterEmpresaSistema();
            _empresaRepository.Setup(x => x.ObterEmpresaPorID(It.IsAny<int>())).Returns(empresaBd);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(1, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(empresaBd.AnuidadesEmpresaValidas.First().ParcelasAtivas.Count(t => t.ParcelaEstaPaga), empresaBd.AnuidadesEmpresaValidas.First().TotalParcelasPagas);
            Assert.AreEqual(Today, empresaBd.AnuidadesEmpresaValidas.First().ParcelasAtivas.First().DataAtualizacao.Value.Date);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_Em_Que_O_Tipo_Da_Anuidade_Não_Seja_Primeira_Anuidade_Ou_Proporcional_De_Reabilitação_A_Situação_Da_Empresa_Não_Deve_Sofrer_Alteração()
        {
            var empresaSistema = ObterEmpresaSistema();
            empresaSistema.SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.INATIVA;
            empresaSistema.AnuidadesEmpresa.First().TipoAnuidadeValorID = ETipoAnuidade.Integral;
            _empresaRepository.Setup(x => x.ObterEmpresaPorID(It.IsAny<int>())).Returns(empresaSistema);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(empresaSistema.PessoaID, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoEmpresaSistema.INATIVA, empresaSistema.SituacaoEmpresaSistemaValorID);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_Em_Que_O_Tipo_Da_Anuidade_Seja_Primeira_Anuidade_A_Situação_Da_Empresa_Deve_Ser_Ativa()
        {
            var empresaSistema = ObterEmpresaSistema();
            empresaSistema.SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.INATIVA;
            empresaSistema.AnuidadesEmpresa.First().TipoAnuidadeValorID = ETipoAnuidade.Primeira_Anuidade;
            _empresaRepository.Setup(x => x.ObterEmpresaPorID(It.IsAny<int>())).Returns(empresaSistema);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(empresaSistema.PessoaID, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoEmpresaSistema.ATIVA, empresaSistema.SituacaoEmpresaSistemaValorID);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_Em_Que_O_Tipo_Da_Anuidade_Seja_Proporcional_De_Reabilitação_A_Situação_Da_Empresa_Deve_Ser_Ativa()
        {
            var empresaSistema = ObterEmpresaSistema();
            empresaSistema.SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.INATIVA;
            empresaSistema.AnuidadesEmpresa.First().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;
            empresaSistema.MotivoSituacaoValorID = EMotivoSituacaoEmpresaSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO;
            _empresaRepository.Setup(x => x.ObterEmpresaPorID(It.IsAny<int>())).Returns(empresaSistema);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(empresaSistema.PessoaID, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoEmpresaSistema.ATIVA, empresaSistema.SituacaoEmpresaSistemaValorID);
        }

        //[Test]
        //public void Dado_Realizar_Ativação_Empresa_Em_Que_A_Anuidade_Seja_De_Renegociação_E_A_Mesma_Não_Possua_Título_De_Origem_Com_Anuidade_Do_Tipo_Primeira_Anuidade_Ou_Proporcional_De_Reabilitação_A_Situação_Da_Empresa_Não_Deve_Sofrer_Alteração()
        //{
        //    //var empresaSistema = EmpresaSistemaValidaParaSerAtivada();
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
        //    //    .ComDuasAnuidadesRenegociadasDeEmpresa(Today.Year, 1000)
        //    //    .ComValor(150)
        //    //    .ComTotalDeParcelas(1)
        //    //    .ComPagamento(150)
        //    //    .AdicionarGuia(guia)
        //    //    .ComSituacao(ESituacaoTitulo.ATIVO)
        //    //    .Criar();
        //    //titulo.AnuidadesEmpresaAtivas.ToList().ForEach(anuidade => anuidade.TipoAnuidadeValorID = ETipoAnuidade.Integral);
        //    //empresaSistema.AnuidadesEmpresa = titulo.AnuidadesEmpresa;
        //    //empresaSistema.TitulosFinanceiro.Clear();
        //    //empresaSistema.TitulosFinanceiro.Add(titulo);
        //    //empresaSistema.Solicitacoes.First().Titulos.Clear();
        //    //empresaSistema.Solicitacoes.First().Titulos.Add(titulo);
        //    //_repository.Setup(x => x.ObterSolicitacoesComPagamentoQueNaoExecutouRotina()).Returns(new List<Solicitacao> { empresaSistema.Solicitacoes.First() }.AsQueryable());
        //    var anuidade = AnuidadesValidasParaBaixa().First();
        //    anuidade.Parcelas.First(x => x.NumeroParcela == numeroParcela).BoletoID = 5;
        //    anuidade.Parcelas.First(x => x.NumeroParcela == numeroParcela).Guias.Add(GuiaBuilder
        //        .CriarUmaGuia()
        //        .ComSituacao(ESituacaoGuia.ATIVO)
        //        .ComValor(anuidade.Titulo.Valor)
        //        .ComNumeroDeParcela(numeroParcela)
        //        .ComBoletoID(5)
        //        .Criar());
        //    repository.Setup(x => x.ObterAnuidadesAtivaPorTituloID(It.IsAny<int>())).Returns(new List<AnuidadeEmpresa> { anuidade }.AsQueryable());

        //    var retorno = service.BaixarManual(anuidade.TituloID, numeroParcela, Today, 1, _usuarioLogado);

        //    Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        //    Assert.AreEqual(ESituacaoEmpresaSistema.INATIVA, anuidade.EmpresaSistema.SituacaoEmpresaSistemaValorID);
        //}

        [Test]
        public void Ao_Realizar_Baixa_Manual_Em_Que_O_Motivo_Da_Inativação_Seja_Cancelamento_De_Registro_E_O_Tipo_Da_Anuidade_Seja_Diferente_De_Proporcional_De_Reabilitação_A_Situação_Da_Empresa_Não_Deve_Sofrer_Alteração()
        {
            var empresaSistema = ObterEmpresaSistema();
            empresaSistema.SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.INATIVA;
            empresaSistema.MotivoSituacaoValorID = EMotivoSituacaoEmpresaSistema.CANCELAMENTO_DE_REGISTRO;
            empresaSistema.AnuidadesEmpresa.First().TipoAnuidadeValorID = ETipoAnuidade.Primeira_Anuidade;
            _empresaRepository.Setup(x => x.ObterEmpresaPorID(It.IsAny<int>())).Returns(empresaSistema);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(empresaSistema.PessoaID, _usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoEmpresaSistema.INATIVA, empresaSistema.SituacaoEmpresaSistemaValorID);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_Em_Que_O_Motivo_Da_Inativação_Seja_Cancelamento_De_Registro_E_O_Tipo_Da_Anuidade_Seja_Proporcional_De_Reabilitação_A_Situação_Da_Empresa_Deve_Ser_Ativa()
        {
            var empresaSistema = ObterEmpresaSistema();
            empresaSistema.SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.INATIVA;
            empresaSistema.AnuidadesEmpresa.First().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;
            empresaSistema.MotivoSituacaoValorID = EMotivoSituacaoEmpresaSistema.CANCELAMENTO_DE_REGISTRO;
            _empresaRepository.Setup(x => x.ObterEmpresaPorID(It.IsAny<int>())).Returns(empresaSistema);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(empresaSistema.PessoaID, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoEmpresaSistema.ATIVA, empresaSistema.SituacaoEmpresaSistemaValorID);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_Em_Que_O_Motivo_Da_Inativação_Seja_Interrupção_De_Registro_Por_Falta_De_Pagamento_E_O_Tipo_Da_Anuidade_Seja_Diferente_De_Proporcional_De_Reabilitação_A_Situação_Da_Empresa_Não_Deve_Sofrer_Alteração()
        {
            var empresaSistema = ObterEmpresaSistema();
            empresaSistema.SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.INATIVA;
            empresaSistema.AnuidadesEmpresa.First().TipoAnuidadeValorID = ETipoAnuidade.Primeira_Anuidade;
            empresaSistema.MotivoSituacaoValorID = EMotivoSituacaoEmpresaSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO;
            _empresaRepository.Setup(x => x.ObterEmpresaPorID(It.IsAny<int>())).Returns(empresaSistema);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(empresaSistema.PessoaID, _usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoEmpresaSistema.INATIVA, empresaSistema.SituacaoEmpresaSistemaValorID);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_Em_Que_O_Motivo_Da_Inativação_Seja_Interrupção_De_Registro_Por_Falta_De_Pagamento_E_O_Tipo_Da_Anuidade_Seja_Proporcional_De_Reabilitação_A_Situação_Da_Empresa_Deve_Ser_Ativa()
        {
            var empresaSistema = ObterEmpresaSistema();
            empresaSistema.SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.INATIVA;
            empresaSistema.AnuidadesEmpresa.First().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;
            empresaSistema.MotivoSituacaoValorID = EMotivoSituacaoEmpresaSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO;
            _empresaRepository.Setup(x => x.ObterEmpresaPorID(It.IsAny<int>())).Returns(empresaSistema);

            var anuidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(empresaSistema.PessoaID, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoEmpresaSistema.ATIVA, empresaSistema.SituacaoEmpresaSistemaValorID);
        }

        private EmpresaSistema ObterEmpresaSistema()
        {
            var empresaBD = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComPessoaID(1)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComAnuidadeDoExercicioEmAberto(1556, Today.Year)
                .Criar();

            foreach (var anuidade in empresaBD.AnuidadesEmpresaValidas)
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

                anuidade.ParcelasAtivas.ToList().ForEach(p => p.AnuidadeEmpresa = anuidade);

            }

            return empresaBD;
        }
    }
}