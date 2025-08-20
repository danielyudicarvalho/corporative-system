namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.AtualizarSituacaoAutomatica
{
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.DividaAtiva;
    using Builders.Financeiro.Anuidade.Empresa;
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
        [Test]
        public void Dada_Atualizar_Situação_Em_Que_A_Dívida_Ativa_De_Anuidade_De_Empresa_Tenha_Sua_Situação_De_Pagamento_Atualizada_Para_Pago_E_A_Anuidade_Da_Dívida_Não_Possua_Parcelas_As_Parcelas_Da_Anuidade_Devem_Ser_Baixadas_Manual()
        {
            var dividaAtiva = DividaAtivaAnuidadeEmpresaComBoletoQuitadoAutomatico();
            dividaAtiva.AnuidadesAtivas.ToList().ForEach(anuidade => anuidade.Parcelas.Clear());
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasPagasEmCartorioParaAtualizarAnuidade()).Returns(new List<DividaAtiva>().AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.All(a => a.AnuidadeEmpresa.ParcelasAtivas.All(p => p.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_MANUAL && p.ValorPago == _valorPago && p.DataPagamento == dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO))));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Atualizar_Situação_Em_Que_A_Dívida_Ativa_De_Anuidade_De_Empresa_Tenha_Sua_Situação_De_Pagamento_Atualizada_Para_Pago_As_Parcelas_Da_Anuidade_Devem_Ser_Baixadas_Manual()
        {
            var dividaAtiva = DividaAtivaAnuidadeEmpresaComBoletoQuitadoAutomatico();
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasPagasEmCartorioParaAtualizarAnuidade()).Returns(new List<DividaAtiva>().AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.All(a => a.ParcelasAtivas.All(p => p.AnuidadeEmpresaParcela.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_MANUAL && p.AnuidadeEmpresaParcela.ValorPago == _valorPago && p.AnuidadeEmpresaParcela.DataPagamento == dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO))));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Atualizar_Situação_Em_Que_A_Dívida_Ativa_De_Anuidade_De_Empresa_Tenha_Sua_Situação_De_Pagamento_Atualizada_Para_Pago_E_Possua_Parcelas_Baixadas_Automáticas_As_Parcelas_Em_Aberto_Da_Anuidade_Devem_Ser_Baixadas_Manual()
        {
            var dividaAtiva = DividaAtivaAnuidadeEmpresaComBoletoQuitadoAutomatico();
            dividaAtiva.AnuidadesAtivas.First().AnuidadeEmpresa.Parcelas.First().ValorPago = dividaAtiva.AnuidadesAtivas.First().AnuidadeEmpresa.Parcelas.First().ValorPago;
            dividaAtiva.AnuidadesAtivas.First().AnuidadeEmpresa.Parcelas.First().DataPagamento = Now;
            dividaAtiva.AnuidadesAtivas.First().AnuidadeEmpresa.Parcelas.First().SituacaoBaixaValorID = ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO;
            dividaAtiva.AnuidadesAtivas.Last().AnuidadeEmpresa.Parcelas.First().ValorPago = dividaAtiva.AnuidadesAtivas.First().AnuidadeEmpresa.Parcelas.First().ValorPago;
            dividaAtiva.AnuidadesAtivas.Last().AnuidadeEmpresa.Parcelas.First().DataPagamento = Now;
            dividaAtiva.AnuidadesAtivas.Last().AnuidadeEmpresa.Parcelas.First().SituacaoBaixaValorID = ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO;
            var anuidade1Parcela2 = AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComAnuidadeEmpresaParcelaID(10)
                .ComNumeroParcela(2)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            dividaAtiva.AnuidadesAtivas.First().AnuidadeEmpresa.Parcelas.Add(anuidade1Parcela2);
            var parcelaRescindida1 = DividaAtivaParcelaRescindidaBuilder
                .CriarUmaNovaDividaAtivaTcRescindidoParcela()
                .ComAnuidadeEmpresaParcela(anuidade1Parcela2)
                .ComSituacaoValorID(ESituacaoDividaAtivaParcelaRescindida.ATIVO)
                .ComValor(dividaAtiva.AnuidadesAtivas.First().ValorCorrigido)
                .Criar();
            dividaAtiva.AnuidadesAtivas.First().Parcelas.Add(parcelaRescindida1);
            var anuidade2Parcela2 = AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComAnuidadeEmpresaParcelaID(11)
                .ComNumeroParcela(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            dividaAtiva.AnuidadesAtivas.Last().AnuidadeEmpresa.Parcelas.Add(anuidade1Parcela2);
            var parcelaRescindida2 = DividaAtivaParcelaRescindidaBuilder
                .CriarUmaNovaDividaAtivaTcRescindidoParcela()
                .ComAnuidadeEmpresaParcela(anuidade2Parcela2)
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
                Assert.False(dividaAtivaAtualizada.AnuidadesAtivas.Any(a => a.ParcelasAtivas.Any(p => !p.AnuidadeEmpresaParcela.SituacaoBaixaValorID.HasValue)));
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.Any(a => a.ParcelasAtivas.Any(p => p.AnuidadeEmpresaParcela.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO)));
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.Any(a => a.ParcelasAtivas.Any(p => p.AnuidadeEmpresaParcela.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_MANUAL && p.AnuidadeEmpresaParcela.ValorPago == _valorPago && p.AnuidadeEmpresaParcela.DataPagamento == dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO))));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Atualizar_Situação_Em_Que_A_Dívida_Ativa_De_Anuidade_De_Empresa_Tenha_Sua_Situação_De_Pagamento_Atualizada_Para_Pago_O_Total_e_Parcelas_Pagas_Deve_Ser_O_Total_De_Parcelas()
        {
            var dividaAtiva = DividaAtivaAnuidadeEmpresaComBoletoQuitadoAutomatico();
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasPagasEmCartorioParaAtualizarAnuidade()).Returns(new List<DividaAtiva>().AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.Any(a => a.AnuidadeEmpresa.TotalParcelasPagas == a.AnuidadeEmpresa.TotalParcelas));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Atualizar_Situação_Em_Que_A_Dívida_Ativa_De_Anuidade_De_Empresa_Tenha_Sua_Situação_De_Pagamento_Atualizada_Para_Pago_A_Última_Data_De_Pagamento_Deve_Ser_A_Data_De_Pagamento_Do_Título()
        {
            var dividaAtiva = DividaAtivaAnuidadeEmpresaComBoletoQuitadoAutomatico();
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasPagasEmCartorioParaAtualizarAnuidade()).Returns(new List<DividaAtiva>().AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());

            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.Any(a => a.AnuidadeEmpresa.DataPagamento == dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Atualizar_Situação_Em_Que_A_Dívida_Ativa_De_Anuidade_De_Empresa_Tenha_Sua_Situação_De_Pagamento_Como_Paga_Em_Cartório_E_A_Anuidade_Da_Dívida_Não_Possua_Parcelas_As_Parcelas_Da_Anuidade_Devem_Ser_Baixadas_Manual()
        {
            var dividaAtiva = DividaAtivaAnuidadeEmpresaPagaEmCartorio();
            dividaAtiva.AnuidadesAtivas.ToList().ForEach(anuidade => anuidade.Parcelas.Clear());
            _repository.Setup(_ => _.ObterDividasPagasEmCartorioParaAtualizarAnuidade()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva>().AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.All(a => a.AnuidadeEmpresa.ParcelasAtivas.All(p => p.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_MANUAL && p.ValorPago == _valorPago && p.DataPagamento == dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataPagamentoCartorio)));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Atualizar_Situação_Em_Que_A_Dívida_Ativa_De_Anuidade_De_Empresa_Tenha_Sua_Situação_De_Pagamento_Como_Paga_Em_Cartório_As_Parcelas_Da_Anuidade_Devem_Ser_Baixadas_Manual()
        {
            var dividaAtiva = DividaAtivaAnuidadeEmpresaPagaEmCartorio();
            _repository.Setup(_ => _.ObterDividasPagasEmCartorioParaAtualizarAnuidade()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva>().AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.All(a => a.ParcelasAtivas.All(p => p.AnuidadeEmpresaParcela.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_MANUAL && p.AnuidadeEmpresaParcela.ValorPago == _valorPago && p.AnuidadeEmpresaParcela.DataPagamento == dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataPagamentoCartorio)));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Atualizar_Situação_Em_Que_A_Dívida_Ativa_De_Anuidade_De_Empresa_Tenha_Sua_Situação_De_Pagamento_Como_Paga_Em_Cartório_E_Possua_Parcelas_Baixadas_Automáticas_As_Parcelas_Em_Aberto_Da_Anuidade_Devem_Ser_Baixadas_Manual()
        {
            var dividaAtiva = DividaAtivaAnuidadeEmpresaPagaEmCartorio();
            dividaAtiva.AnuidadesAtivas.First().AnuidadeEmpresa.Parcelas.First().ValorPago = dividaAtiva.AnuidadesAtivas.First().AnuidadeEmpresa.Parcelas.First().ValorPago;
            dividaAtiva.AnuidadesAtivas.First().AnuidadeEmpresa.Parcelas.First().DataPagamento = Now;
            dividaAtiva.AnuidadesAtivas.First().AnuidadeEmpresa.Parcelas.First().SituacaoBaixaValorID = ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO;
            dividaAtiva.AnuidadesAtivas.Last().AnuidadeEmpresa.Parcelas.First().ValorPago = dividaAtiva.AnuidadesAtivas.First().AnuidadeEmpresa.Parcelas.First().ValorPago;
            dividaAtiva.AnuidadesAtivas.Last().AnuidadeEmpresa.Parcelas.First().DataPagamento = Now;
            dividaAtiva.AnuidadesAtivas.Last().AnuidadeEmpresa.Parcelas.First().SituacaoBaixaValorID = ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO;
            var anuidade1Parcela2 = AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComAnuidadeEmpresaParcelaID(10)
                .ComNumeroParcela(2)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            dividaAtiva.AnuidadesAtivas.First().AnuidadeEmpresa.Parcelas.Add(anuidade1Parcela2);
            var parcelaRescindida1 = DividaAtivaParcelaRescindidaBuilder
                .CriarUmaNovaDividaAtivaTcRescindidoParcela()
                .ComAnuidadeEmpresaParcela(anuidade1Parcela2)
                .ComSituacaoValorID(ESituacaoDividaAtivaParcelaRescindida.ATIVO)
                .ComValor(dividaAtiva.AnuidadesAtivas.First().ValorCorrigido)
                .Criar();
            dividaAtiva.AnuidadesAtivas.First().Parcelas.Add(parcelaRescindida1);
            var anuidade2Parcela2 = AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComAnuidadeEmpresaParcelaID(11)
                .ComNumeroParcela(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            dividaAtiva.AnuidadesAtivas.Last().AnuidadeEmpresa.Parcelas.Add(anuidade1Parcela2);
            var parcelaRescindida2 = DividaAtivaParcelaRescindidaBuilder
                .CriarUmaNovaDividaAtivaTcRescindidoParcela()
                .ComAnuidadeEmpresaParcela(anuidade2Parcela2)
                .ComSituacaoValorID(ESituacaoDividaAtivaParcelaRescindida.ATIVO)
                .ComValor(dividaAtiva.AnuidadesAtivas.Last().ValorCorrigido)
                .Criar();
            dividaAtiva.AnuidadesAtivas.Last().Parcelas.Add(parcelaRescindida2);
            _repository.Setup(_ => _.ObterDividasPagasEmCartorioParaAtualizarAnuidade()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva>().AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.False(dividaAtivaAtualizada.AnuidadesAtivas.Any(a => a.ParcelasAtivas.Any(p => !p.AnuidadeEmpresaParcela.SituacaoBaixaValorID.HasValue)));
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.Any(a => a.ParcelasAtivas.Any(p => p.AnuidadeEmpresaParcela.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO)));
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.Any(a => a.ParcelasAtivas.Any(p => p.AnuidadeEmpresaParcela.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_MANUAL && p.AnuidadeEmpresaParcela.ValorPago == _valorPago && p.AnuidadeEmpresaParcela.DataPagamento == dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataPagamentoCartorio)));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Atualizar_Situação_Em_Que_A_Dívida_Ativa_De_Anuidade_De_Empresa_Tenha_Sua_Situação_De_Pagamento_Como_Paga_Em_Cartório_O_Total_e_Parcelas_Pagas_Deve_Ser_O_Total_De_Parcelas()
        {
            var dividaAtiva = DividaAtivaAnuidadeEmpresaPagaEmCartorio();
            _repository.Setup(_ => _.ObterDividasPagasEmCartorioParaAtualizarAnuidade()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva>().AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.Any(a => a.AnuidadeEmpresa.TotalParcelasPagas == a.AnuidadeEmpresa.TotalParcelas));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Atualizar_Situação_Em_Que_A_Dívida_Ativa_De_Anuidade_De_Empresa_Tenha_Sua_Situação_De_Pagamento_Como_Paga_Em_Cartório_A_Última_Data_De_Pagamento_Deve_Ser_A_Data_De_Pagamento_Do_Título()
        {
            var dividaAtiva = DividaAtivaAnuidadeEmpresaPagaEmCartorio();
            _repository.Setup(_ => _.ObterDividasPagasEmCartorioParaAtualizarAnuidade()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva>().AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.Any(a => a.AnuidadeEmpresa.DataPagamento == dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataPagamentoCartorio));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        private DividaAtiva DividaAtivaAnuidadeEmpresaComBoletoQuitadoAutomatico()
        {
            var dividaAtiva = DividaAtivaComBoletoQuitadoAutomatico();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Empresa")
                .ComCnpj("99915975312587")
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();
            var anuidade1Parcela1 = AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComAnuidadeEmpresaParcelaID(10)
                .ComNumeroParcela(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            var anuidadeEmpresa1 = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComEmpresaSistema(empresaSistema)
                .AdicionarParcela(anuidade1Parcela1)
                .Criar();
            var anuidade2Parcela1 = AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComAnuidadeEmpresaParcelaID(11)
                .ComNumeroParcela(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            var anuidadeEmpresa2 = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(dividaAtiva.DataRecebimento.Year - 1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComEmpresaSistema(empresaSistema)
                .AdicionarParcela(anuidade2Parcela1)
                .Criar();
            empresaSistema.AnuidadesEmpresa.Add(anuidadeEmpresa1);
            empresaSistema.AnuidadesEmpresa.Add(anuidadeEmpresa2);
            var parcelaRescindida1 = DividaAtivaParcelaRescindidaBuilder
                .CriarUmaNovaDividaAtivaTcRescindidoParcela()
                .ComAnuidadeEmpresaParcela(anuidade1Parcela1)
                .ComSituacaoValorID(ESituacaoDividaAtivaParcelaRescindida.ATIVO)
                .ComValor(501)
                .Criar();
            var anuidade1 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(10)
                .ComExercicio(anuidadeEmpresa1.Ano)
                .ComValorOriginal(parcelaRescindida1.Valor)
                .ComValorDevido(parcelaRescindida1.Valor)
                .ComValorCorrigido(parcelaRescindida1.Valor)
                .ComDataPrescricao(dividaAtiva.DataRecebimento.AddYears(5))
                .ComAnuidadeEmpresaID(50)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .AdicionarParcela(parcelaRescindida1)
                .ComAnuidadeEmpresa(anuidadeEmpresa1)
                .Criar();
            var parcelaRescindida2 = DividaAtivaParcelaRescindidaBuilder
                .CriarUmaNovaDividaAtivaTcRescindidoParcela()
                .ComAnuidadeEmpresaParcela(anuidade2Parcela1)
                .ComSituacaoValorID(ESituacaoDividaAtivaParcelaRescindida.ATIVO)
                .ComValor(601)
                .Criar();
            var anuidade2 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(20)
                .ComExercicio(anuidadeEmpresa2.Ano)
                .ComDataPrescricao(dividaAtiva.DataRecebimento.AddYears(6))
                .ComAnuidadeEmpresaID(60)
                .ComValorOriginal(parcelaRescindida2.Valor)
                .ComValorDevido(parcelaRescindida2.Valor)
                .ComValorCorrigido(parcelaRescindida2.Valor)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .AdicionarParcela(parcelaRescindida2)
                .ComAnuidadeEmpresa(anuidadeEmpresa2)
                .Criar();
            anuidade1.DividaAtiva = dividaAtiva;
            anuidade2.DividaAtiva = dividaAtiva;
            dividaAtiva.Anuidades = new List<DividaAtivaAnuidade> { anuidade1, anuidade2 };
            dividaAtiva.ProcessoAdministrativo.Interessados.First().Pessoa = empresaSistema;
            return dividaAtiva;
        }
        private DividaAtiva DividaAtivaAnuidadeEmpresaPagaEmCartorio()
        {
            var dividaAtiva = DividaAtivaComBoletoQuitadoAutomatico();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido = null;
            dividaAtiva.DividaAtivaCobrancaValida.TipoCobrancaValorID = ETipoCobrancaDividaAtiva.Protesto;
            dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataPagamentoCartorio = Today.AddDays(-2);
            dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.PAGO_EM_CARTÓRIO;
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Empresa")
                .ComCnpj("99915975312587")
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();
            var anuidade1Parcela1 = AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComAnuidadeEmpresaParcelaID(10)
                .ComNumeroParcela(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            var anuidadeEmpresa1 = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComEmpresaSistema(empresaSistema)
                .AdicionarParcela(anuidade1Parcela1)
                .Criar();
            var anuidade2Parcela1 = AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComAnuidadeEmpresaParcelaID(11)
                .ComNumeroParcela(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            var anuidadeEmpresa2 = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(dividaAtiva.DataRecebimento.Year - 1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComEmpresaSistema(empresaSistema)
                .AdicionarParcela(anuidade2Parcela1)
                .Criar();
            empresaSistema.AnuidadesEmpresa.Add(anuidadeEmpresa1);
            empresaSistema.AnuidadesEmpresa.Add(anuidadeEmpresa2);
            var parcelaRescindida1 = DividaAtivaParcelaRescindidaBuilder
                .CriarUmaNovaDividaAtivaTcRescindidoParcela()
                .ComAnuidadeEmpresaParcela(anuidade1Parcela1)
                .ComSituacaoValorID(ESituacaoDividaAtivaParcelaRescindida.ATIVO)
                .ComValor(501)
                .Criar();
            var anuidade1 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(10)
                .ComExercicio(anuidadeEmpresa1.Ano)
                .ComValorOriginal(parcelaRescindida1.Valor)
                .ComValorDevido(parcelaRescindida1.Valor)
                .ComValorCorrigido(parcelaRescindida1.Valor)
                .ComDataPrescricao(dividaAtiva.DataRecebimento.AddYears(5))
                .ComAnuidadeEmpresaID(50)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .AdicionarParcela(parcelaRescindida1)
                .ComAnuidadeEmpresa(anuidadeEmpresa1)
                .Criar();
            var parcelaRescindida2 = DividaAtivaParcelaRescindidaBuilder
                .CriarUmaNovaDividaAtivaTcRescindidoParcela()
                .ComAnuidadeEmpresaParcela(anuidade2Parcela1)
                .ComSituacaoValorID(ESituacaoDividaAtivaParcelaRescindida.ATIVO)
                .ComValor(601)
                .Criar();
            var anuidade2 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(20)
                .ComExercicio(anuidadeEmpresa2.Ano)
                .ComDataPrescricao(dividaAtiva.DataRecebimento.AddYears(6))
                .ComAnuidadeEmpresaID(60)
                .ComValorOriginal(parcelaRescindida2.Valor)
                .ComValorDevido(parcelaRescindida2.Valor)
                .ComValorCorrigido(parcelaRescindida2.Valor)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .AdicionarParcela(parcelaRescindida2)
                .ComAnuidadeEmpresa(anuidadeEmpresa2)
                .Criar();
            anuidade1.DividaAtiva = dividaAtiva;
            anuidade2.DividaAtiva = dividaAtiva;
            dividaAtiva.Anuidades = new List<DividaAtivaAnuidade> { anuidade1, anuidade2 };
            dividaAtiva.ProcessoAdministrativo.Interessados.First().Pessoa = empresaSistema;
            return dividaAtiva;
        }
    }
}