namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.AtualizarSituacaoAutomatica
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.DividaAtiva;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.DividaAtiva;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class AtualizarSituacaoAutomaticaDividaAtivaAdmServiceTest
    {
        private readonly decimal _valorPago = new decimal(0.01);

        [Test]
        public void Dada_Atualizar_Situação_Em_Que_A_Dívida_Ativa_De_Anuidade_De_Profissional_Tenha_Sua_Situação_De_Pagamento_Atualizada_Para_Pago_E_A_Anuidade_Da_Dívida_Não_Possua_Parcelas_As_Parcelas_Da_Anuidade_Devem_Ser_Baixadas_Manual()
        {
            var dividaAtiva = DividaAtivaAnuidadeProfissionalComBoletoQuitadoAutomatico();
            dividaAtiva.AnuidadesAtivas.ToList().ForEach(anuidade => anuidade.Parcelas.Clear());
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasPagasEmCartorioParaAtualizarAnuidade()).Returns(new List<DividaAtiva>().AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.All(a => a.AnuidadeProfissional.ParcelasValidas.All(p => p.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_MANUAL && p.ValorPago == _valorPago && p.DataPagamento == dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO))));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Atualizar_Situação_Em_Que_A_Dívida_Ativa_De_Anuidade_De_Profissional_Tenha_Sua_Situação_De_Pagamento_Atualizada_Para_Pago_As_Parcelas_Da_Anuidade_Devem_Ser_Baixadas_Manual()
        {
            var dividaAtiva = DividaAtivaAnuidadeProfissionalComBoletoQuitadoAutomatico();
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasPagasEmCartorioParaAtualizarAnuidade()).Returns(new List<DividaAtiva>().AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.All(a => a.ParcelasAtivas.All(p => p.AnuidadeProfissionalParcela.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_MANUAL && p.AnuidadeProfissionalParcela.ValorPago == _valorPago && p.AnuidadeProfissionalParcela.DataPagamento == dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO))));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Atualizar_Situação_Em_Que_A_Dívida_Ativa_De_Anuidade_De_Profissional_Tenha_Sua_Situação_De_Pagamento_Atualizada_Para_Pago_E_Possua_Parcelas_Baixadas_Automáticas_As_Parcelas_Em_Aberto_Da_Anuidade_Devem_Ser_Baixadas_Manual()
        {
            var dividaAtiva = DividaAtivaAnuidadeProfissionalComBoletoQuitadoAutomatico();
            dividaAtiva.AnuidadesAtivas.First().AnuidadeProfissional.Parcelas.First().ValorPago = dividaAtiva.AnuidadesAtivas.First().AnuidadeProfissional.Parcelas.First().ValorPago;
            dividaAtiva.AnuidadesAtivas.First().AnuidadeProfissional.Parcelas.First().DataPagamento = Now;
            dividaAtiva.AnuidadesAtivas.First().AnuidadeProfissional.Parcelas.First().SituacaoBaixaValorID = ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO;
            dividaAtiva.AnuidadesAtivas.First().AnuidadeProfissional.TotalParcelas = 2;
            dividaAtiva.AnuidadesAtivas.First().AnuidadeProfissional.TotalParcelasPagas = 1;
            dividaAtiva.AnuidadesAtivas.Last().AnuidadeProfissional.Parcelas.First().ValorPago = dividaAtiva.AnuidadesAtivas.First().AnuidadeProfissional.Parcelas.First().ValorPago;
            dividaAtiva.AnuidadesAtivas.Last().AnuidadeProfissional.Parcelas.First().DataPagamento = Now;
            dividaAtiva.AnuidadesAtivas.Last().AnuidadeProfissional.Parcelas.First().SituacaoBaixaValorID = ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO;
            dividaAtiva.AnuidadesAtivas.Last().AnuidadeProfissional.TotalParcelas = 2;
            dividaAtiva.AnuidadesAtivas.Last().AnuidadeProfissional.TotalParcelasPagas = 1;
            var anuidade1Parcela2 = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComAnuidadeProfissionalParcelaID(10)
                .ComNumeroParcela(2)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            dividaAtiva.AnuidadesAtivas.First().AnuidadeProfissional.Parcelas.Add(anuidade1Parcela2);
            var parcelaRescindida1 = DividaAtivaParcelaRescindidaBuilder
                .CriarUmaNovaDividaAtivaTcRescindidoParcela()
                .ComAnuidadeProfissionalParcela(anuidade1Parcela2)
                .ComSituacaoValorID(ESituacaoDividaAtivaParcelaRescindida.ATIVO)
                .ComValor(dividaAtiva.AnuidadesAtivas.First().ValorCorrigido)
                .Criar();
            dividaAtiva.AnuidadesAtivas.First().Parcelas.Add(parcelaRescindida1);
            var anuidade2Parcela2 = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComAnuidadeProfissionalParcelaID(11)
                .ComNumeroParcela(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            dividaAtiva.AnuidadesAtivas.Last().AnuidadeProfissional.Parcelas.Add(anuidade1Parcela2);
            var parcelaRescindida2 = DividaAtivaParcelaRescindidaBuilder
                .CriarUmaNovaDividaAtivaTcRescindidoParcela()
                .ComAnuidadeProfissionalParcela(anuidade2Parcela2)
                .ComSituacaoValorID(ESituacaoDividaAtivaParcelaRescindida.ATIVO)
                .ComValor(dividaAtiva.AnuidadesAtivas.Last().ValorCorrigido)
                .Criar();
            dividaAtiva.AnuidadesAtivas.Last().Parcelas.Add(parcelaRescindida2);
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasPagasEmCartorioParaAtualizarAnuidade()).Returns(new List<DividaAtiva>().AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.False(dividaAtivaAtualizada.AnuidadesAtivas.Any(a => a.ParcelasAtivas.Any(p => !p.AnuidadeProfissionalParcela.SituacaoBaixaValorID.HasValue)));
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.Any(a => a.ParcelasAtivas.Any(p => p.AnuidadeProfissionalParcela.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO)));
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.Any(a => a.ParcelasAtivas.Any(p => p.AnuidadeProfissionalParcela.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_MANUAL && p.AnuidadeProfissionalParcela.ValorPago == _valorPago && p.AnuidadeProfissionalParcela.DataPagamento == dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO))));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Atualizar_Situação_Em_Que_A_Dívida_Ativa_De_Anuidade_De_Profissional_Tenha_Sua_Situação_De_Pagamento_Atualizada_Para_Pago_O_Total_e_Parcelas_Pagas_Deve_Ser_O_Total_De_Parcelas()
        {
            var dividaAtiva = DividaAtivaAnuidadeProfissionalComBoletoQuitadoAutomatico();
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasPagasEmCartorioParaAtualizarAnuidade()).Returns(new List<DividaAtiva>().AsQueryable());

            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.Any(a => a.AnuidadeProfissional.TotalParcelasPagas == a.AnuidadeProfissional.TotalParcelas));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Ao_Atualizar_Situação_Em_Que_A_Dívida_Ativa_De_Anuidade_De_Profissional_Tenha_Sua_Situação_De_Pagamento_Atualizada_Para_Pago_E_A_O_Profissional_Esteja_Aguardando_Primeira_Anuidade_O_Profissional_Deve_Ser_Ativado()
        {
            var dividaAtiva = DividaAtivaAnuidadeProfissionalComBoletoQuitadoAutomatico();            

            dividaAtiva.AnuidadesAtivas.First().AnuidadeProfissional.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.PENDENTE)
                .ComMotivoDaSituacao(EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                .ComNome("Teste")
                .ComPessoaID(345)
                .Criar();
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasPagasEmCartorioParaAtualizarAnuidade()).Returns(new List<DividaAtiva>().AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida()).Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());

            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(ESituacaoProfissionalSistema.ATIVO, dividaAtivaAtualizada.AnuidadesAtivas.First().AnuidadeProfissional.ProfissionalSistema.SituacaoProfissionalValorID); 
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Atualizar_Situação_Em_Que_A_Dívida_Ativa_De_Anuidade_De_Profissional_Tenha_Sua_Situação_De_Pagamento_Atualizada_Para_Pago_A_Última_Data_De_Pagamento_Deve_Ser_A_Data_De_Pagamento_Do_Título()
        {
            var dividaAtiva = DividaAtivaAnuidadeProfissionalComBoletoQuitadoAutomatico();
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasPagasEmCartorioParaAtualizarAnuidade()).Returns(new List<DividaAtiva>().AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.Any(a => a.AnuidadeProfissional.DataPagamento == dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Atualizar_Situação_Em_Que_A_Dívida_Ativa_De_Anuidade_De_Profissional_Tenha_Sua_Situação_De_Pagamento_Atualizada_Para_Pago_A_Situação_De_Pagamento_Deve_Ser_Quite()
        {
            var dividaAtiva = DividaAtivaAnuidadeProfissionalComBoletoQuitadoAutomatico();
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasPagasEmCartorioParaAtualizarAnuidade()).Returns(new List<DividaAtiva>().AsQueryable());

            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.Any(a => a.AnuidadeProfissional.SituacaoPagamentoValorID == ESituacaoPagamento.Quite));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Atualizar_Situação_Em_Que_A_Dívida_Ativa_De_Anuidade_De_Profissional_Tenha_Sua_Situação_De_Pagamento_Como_Paga_Em_Cartório_E_A_Anuidade_Da_Dívida_Não_Possua_Parcelas_As_Parcelas_Da_Anuidade_Devem_Ser_Baixadas_Manual()
        {
            var dividaAtiva = DividaAtivaAnuidadeProfissionalPagaEmCartorio();
            dividaAtiva.AnuidadesAtivas.ToList().ForEach(anuidade => anuidade.Parcelas.Clear());
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva>().AsQueryable());
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.All(a => a.AnuidadeProfissional.ParcelasValidas.All(p => p.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_MANUAL && p.ValorPago == _valorPago && p.DataPagamento == dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataPagamentoCartorio)));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Atualizar_Situação_Em_Que_A_Dívida_Ativa_De_Anuidade_De_Profissional_Tenha_Sua_Situação_De_Pagamento_Como_Paga_Em_Cartório_As_Parcelas_Da_Anuidade_Devem_Ser_Baixadas_Manual()
        {
            var dividaAtiva = DividaAtivaAnuidadeProfissionalPagaEmCartorio();

            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.All(a => a.ParcelasAtivas.All(p => p.AnuidadeProfissionalParcela.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_MANUAL && p.AnuidadeProfissionalParcela.ValorPago == _valorPago && p.AnuidadeProfissionalParcela.DataPagamento == dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataPagamentoCartorio)));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Atualizar_Situação_Em_Que_A_Dívida_Ativa_De_Anuidade_De_Profissional_Tenha_Sua_Situação_De_Pagamento_Como_Paga_Em_Cartório_E_Possua_Parcelas_Baixadas_Automáticas_As_Parcelas_Em_Aberto_Da_Anuidade_Devem_Ser_Baixadas_Manual()
        {
            var dividaAtiva = DividaAtivaAnuidadeProfissionalPagaEmCartorio();
            dividaAtiva.AnuidadesAtivas.First().AnuidadeProfissional.Parcelas.First().ValorPago = dividaAtiva.AnuidadesAtivas.First().AnuidadeProfissional.Parcelas.First().ValorPago;
            dividaAtiva.AnuidadesAtivas.First().AnuidadeProfissional.Parcelas.First().DataPagamento = Now;
            dividaAtiva.AnuidadesAtivas.First().AnuidadeProfissional.Parcelas.First().SituacaoBaixaValorID = ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO;
            dividaAtiva.AnuidadesAtivas.First().AnuidadeProfissional.TotalParcelas = 2;
            dividaAtiva.AnuidadesAtivas.First().AnuidadeProfissional.TotalParcelasPagas = 1;
            dividaAtiva.AnuidadesAtivas.Last().AnuidadeProfissional.Parcelas.First().ValorPago = dividaAtiva.AnuidadesAtivas.First().AnuidadeProfissional.Parcelas.First().ValorPago;
            dividaAtiva.AnuidadesAtivas.Last().AnuidadeProfissional.Parcelas.First().DataPagamento = Now;
            dividaAtiva.AnuidadesAtivas.Last().AnuidadeProfissional.Parcelas.First().SituacaoBaixaValorID = ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO;
            dividaAtiva.AnuidadesAtivas.Last().AnuidadeProfissional.TotalParcelas = 2;
            dividaAtiva.AnuidadesAtivas.Last().AnuidadeProfissional.TotalParcelasPagas = 1;
            var anuidade1Parcela2 = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComAnuidadeProfissionalParcelaID(10)
                .ComNumeroParcela(2)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            dividaAtiva.AnuidadesAtivas.First().AnuidadeProfissional.Parcelas.Add(anuidade1Parcela2);
            var parcelaRescindida1 = DividaAtivaParcelaRescindidaBuilder
                .CriarUmaNovaDividaAtivaTcRescindidoParcela()
                .ComAnuidadeProfissionalParcela(anuidade1Parcela2)
                .ComSituacaoValorID(ESituacaoDividaAtivaParcelaRescindida.ATIVO)
                .ComValor(dividaAtiva.AnuidadesAtivas.First().ValorCorrigido)
                .Criar();
            dividaAtiva.AnuidadesAtivas.First().Parcelas.Add(parcelaRescindida1);
            var anuidade2Parcela2 = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComAnuidadeProfissionalParcelaID(11)
                .ComNumeroParcela(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            dividaAtiva.AnuidadesAtivas.Last().AnuidadeProfissional.Parcelas.Add(anuidade1Parcela2);
            var parcelaRescindida2 = DividaAtivaParcelaRescindidaBuilder
                .CriarUmaNovaDividaAtivaTcRescindidoParcela()
                .ComAnuidadeProfissionalParcela(anuidade2Parcela2)
                .ComSituacaoValorID(ESituacaoDividaAtivaParcelaRescindida.ATIVO)
                .ComValor(dividaAtiva.AnuidadesAtivas.Last().ValorCorrigido)
                .Criar();
            dividaAtiva.AnuidadesAtivas.Last().Parcelas.Add(parcelaRescindida2);
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.False(dividaAtivaAtualizada.AnuidadesAtivas.Any(a => a.ParcelasAtivas.Any(p => !p.AnuidadeProfissionalParcela.SituacaoBaixaValorID.HasValue)));
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.Any(a => a.ParcelasAtivas.Any(p => p.AnuidadeProfissionalParcela.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO)));
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.Any(a => a.ParcelasAtivas.Any(p => p.AnuidadeProfissionalParcela.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_MANUAL && p.AnuidadeProfissionalParcela.ValorPago == _valorPago && p.AnuidadeProfissionalParcela.DataPagamento == dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataPagamentoCartorio)));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Atualizar_Situação_Em_Que_A_Dívida_Ativa_De_Anuidade_De_Profissional_Tenha_Sua_Situação_De_Pagamento_Como_Paga_Em_Cartório_O_Total_e_Parcelas_Pagas_Deve_Ser_O_Total_De_Parcelas()
        {
            var dividaAtiva = DividaAtivaAnuidadeProfissionalPagaEmCartorio();
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.Any(a => a.AnuidadeProfissional.TotalParcelasPagas == a.AnuidadeProfissional.TotalParcelas));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Atualizar_Situação_Em_Que_A_Dívida_Ativa_De_Anuidade_De_Profissional_Tenha_Sua_Situação_De_Pagamento_Como_Paga_Em_Cartório_A_Última_Data_De_Pagamento_Deve_Ser_A_Data_De_Pagamento_Do_Título()
        {
            var dividaAtiva = DividaAtivaAnuidadeProfissionalPagaEmCartorio();
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.Any(a => a.AnuidadeProfissional.DataPagamento == dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataPagamentoCartorio));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Atualizar_Situação_Em_Que_A_Dívida_Ativa_De_Anuidade_De_Profissional_Tenha_Sua_Situação_De_Pagamento_Como_Paga_Em_Cartório_A_Situação_De_Pagamento_Deve_Ser_Quite()
        {
            var dividaAtiva = DividaAtivaAnuidadeProfissionalPagaEmCartorio();
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.Any(a => a.AnuidadeProfissional.SituacaoPagamentoValorID == ESituacaoPagamento.Quite));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        private DividaAtiva DividaAtivaAnuidadeProfissionalComBoletoQuitadoAutomatico()
        {
            var dividaAtiva = DividaAtivaComBoletoQuitadoAutomatico();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Profissional")
                .ComCpf(_usuarioLogado.CPF)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .Criar();
            var anuidade1Parcela1 = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComAnuidadeProfissionalParcelaID(10)
                .ComNumeroParcela(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            var anuidadeProfissional1 = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(dividaAtiva.DataRecebimento.Year - 2)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComProfissionalSistema(profissionalSistema)
                .AdicionarParcela(anuidade1Parcela1)
                .ComTotalDeParcelas(1)
                .Criar();
            var anuidade2Parcela1 = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComAnuidadeProfissionalParcelaID(11)
                .ComNumeroParcela(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            var anuidadeProfissional2 = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(dividaAtiva.DataRecebimento.Year - 1)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComProfissionalSistema(profissionalSistema)
                .AdicionarParcela(anuidade2Parcela1)
                .ComTotalDeParcelas(1)
                .Criar();
            profissionalSistema.AnuidadesProfissional.Add(anuidadeProfissional1);
            profissionalSistema.AnuidadesProfissional.Add(anuidadeProfissional2);
            var parcelaRescindida1 = DividaAtivaParcelaRescindidaBuilder
                .CriarUmaNovaDividaAtivaTcRescindidoParcela()
                .ComAnuidadeProfissionalParcela(anuidade1Parcela1)
                .ComSituacaoValorID(ESituacaoDividaAtivaParcelaRescindida.ATIVO)
                .ComValor(501)
                .Criar();
            var anuidade1 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(10)
                .ComExercicio(anuidadeProfissional1.Ano)
                .ComValorOriginal(parcelaRescindida1.Valor)
                .ComValorDevido(parcelaRescindida1.Valor)
                .ComValorCorrigido(parcelaRescindida1.Valor)
                .ComDataPrescricao(dividaAtiva.DataRecebimento.AddYears(5))
                .ComAnuidadeProfissionalID(50)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .AdicionarParcela(parcelaRescindida1)
                .ComAnuidadeProfissional(anuidadeProfissional1)
                .Criar();
            var parcelaRescindida2 = DividaAtivaParcelaRescindidaBuilder
                .CriarUmaNovaDividaAtivaTcRescindidoParcela()
                .ComAnuidadeProfissionalParcela(anuidade2Parcela1)
                .ComValor(601)
                .ComSituacaoValorID(ESituacaoDividaAtivaParcelaRescindida.ATIVO)
                .Criar();
            var anuidade2 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(20)
                .ComExercicio(anuidadeProfissional2.Ano)
                .ComDataPrescricao(dividaAtiva.DataRecebimento.AddYears(6))
                .ComAnuidadeProfissionalID(60)
                .ComValorOriginal(parcelaRescindida2.Valor)
                .ComValorDevido(parcelaRescindida2.Valor)
                .ComValorCorrigido(parcelaRescindida2.Valor)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .AdicionarParcela(parcelaRescindida2)
                .ComAnuidadeProfissional(anuidadeProfissional2)
                .Criar();
            anuidade1.DividaAtiva = dividaAtiva;
            anuidade2.DividaAtiva = dividaAtiva;
            dividaAtiva.Anuidades = new List<DividaAtivaAnuidade> { anuidade1, anuidade2 };
            dividaAtiva.ProcessoAdministrativo.Interessados.First().Pessoa = profissionalSistema;
            return dividaAtiva;
        }
        private DividaAtiva DividaAtivaAnuidadeProfissionalPagaEmCartorio()
        {
            var dividaAtiva = DividaAtivaComBoletoQuitadoAutomatico();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido = null;
            dividaAtiva.DividaAtivaCobrancaValida.TipoCobrancaValorID = ETipoCobrancaDividaAtiva.Protesto;
            dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataPagamentoCartorio = Today.AddDays(-2);
            dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.PAGO_EM_CARTÓRIO;
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Profissional")
                .ComCpf(_usuarioLogado.CPF)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .Criar();
            var anuidade1Parcela1 = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComAnuidadeProfissionalParcelaID(10)
                .ComNumeroParcela(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            var anuidadeProfissional1 = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(dividaAtiva.DataRecebimento.Year - 2)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComProfissionalSistema(profissionalSistema)
                .AdicionarParcela(anuidade1Parcela1)
                .ComTotalDeParcelas(1)
                .Criar();
            var anuidade2Parcela1 = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComAnuidadeProfissionalParcelaID(11)
                .ComNumeroParcela(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            var anuidadeProfissional2 = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(dividaAtiva.DataRecebimento.Year - 1)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComProfissionalSistema(profissionalSistema)
                .AdicionarParcela(anuidade2Parcela1)
                .ComTotalDeParcelas(1)
                .Criar();
            profissionalSistema.AnuidadesProfissional.Add(anuidadeProfissional1);
            profissionalSistema.AnuidadesProfissional.Add(anuidadeProfissional2);
            var parcelaRescindida1 = DividaAtivaParcelaRescindidaBuilder
                .CriarUmaNovaDividaAtivaTcRescindidoParcela()
                .ComAnuidadeProfissionalParcela(anuidade1Parcela1)
                .ComSituacaoValorID(ESituacaoDividaAtivaParcelaRescindida.ATIVO)
                .ComValor(501)
                .Criar();
            var anuidade1 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(10)
                .ComExercicio(anuidadeProfissional1.Ano)
                .ComValorOriginal(parcelaRescindida1.Valor)
                .ComValorDevido(parcelaRescindida1.Valor)
                .ComValorCorrigido(parcelaRescindida1.Valor)
                .ComDataPrescricao(dividaAtiva.DataRecebimento.AddYears(5))
                .ComAnuidadeProfissionalID(50)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .AdicionarParcela(parcelaRescindida1)
                .ComAnuidadeProfissional(anuidadeProfissional1)
                .Criar();
            var parcelaRescindida2 = DividaAtivaParcelaRescindidaBuilder
                .CriarUmaNovaDividaAtivaTcRescindidoParcela()
                .ComAnuidadeProfissionalParcela(anuidade2Parcela1)
                .ComValor(601)
                .ComSituacaoValorID(ESituacaoDividaAtivaParcelaRescindida.ATIVO)
                .Criar();
            var anuidade2 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(20)
                .ComExercicio(anuidadeProfissional2.Ano)
                .ComDataPrescricao(dividaAtiva.DataRecebimento.AddYears(6))
                .ComAnuidadeProfissionalID(60)
                .ComValorOriginal(parcelaRescindida2.Valor)
                .ComValorDevido(parcelaRescindida2.Valor)
                .ComValorCorrigido(parcelaRescindida2.Valor)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .AdicionarParcela(parcelaRescindida2)
                .ComAnuidadeProfissional(anuidadeProfissional2)
                .Criar();
            anuidade1.DividaAtiva = dividaAtiva;
            anuidade2.DividaAtiva = dividaAtiva;
            dividaAtiva.Anuidades = new List<DividaAtivaAnuidade> { anuidade1, anuidade2 };
            dividaAtiva.ProcessoAdministrativo.Interessados.First().Pessoa = profissionalSistema;
            return dividaAtiva;
        }
    }
}