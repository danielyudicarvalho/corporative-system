namespace Test.Logic.Modules.Service.Financeiro.DividaAtiva.Executiva
{
    using Test.Logic.Builders.DividaAtiva;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using static System.DateTime;

    [TestFixture]
    public partial class GerarBoletoDividaAtivaCobrancaExecucaoFiscalTest
    {
        [Test]
        public void Ao_Gerar_Boleto_De_Honorarios_E_Não_Encontrar_A_Dívida_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            const int id = 0;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var dividaExecutiva = service.GerarBoletoHonorariosSucumbencia(id, dataVencimento, usuarioLogado);

            Assert.False(dividaExecutiva.EhValido, dividaExecutiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Boleto_De_Honorarios_E_A_Dívida_Não_Esta_Execucao_Fiscal_Retornar_Quebra_De_Regra()
        {
            const int id = 5;
            var dividaBD = ObterDivida();
            dividaBD.SituacaoValorID = ESituacaoDividaAtivaExecutiva.AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var dividaExecutiva = service.GerarBoletoHonorariosSucumbencia(id, dataVencimento, usuarioLogado);

            Assert.False(dividaExecutiva.EhValido, dividaExecutiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Boleto_De_Honorarios_E_A_Dívida_Não_Possuir_Controle_De_Pagamento_Ativo_Retornar_Quebra_De_Regra()
        {
            const int id = 5;
            var dividaBD = ObterDivida();
            dividaBD.DividaAtivaCobranca.ControlePagamentoValido = null;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var dividaExecutiva = service.GerarBoletoHonorariosSucumbencia(id, dataVencimento, usuarioLogado);

            Assert.False(dividaExecutiva.EhValido, dividaExecutiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Boleto_De_Honorarios_E_A_Dívida_Ja_Possuir_Titulo_De_Honorarios_Dia_Retornar_Quebra_De_Regra()
        {
            const int id = 5;
            var dividaBD = ObterDivida();
            dividaBD.DividaAtivaCobranca.ControlePagamentoValido = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .ComPagamento(DividaAtivaCobrancaPagamentoBuilder.CriarUmaNovaDividaAtivaCobrancaPagamento()
                    .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                    .ComTituloHonorariosSucumbenciaID(5)
                    .Criar())
                .Criar();
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var dividaExecutiva = service.GerarBoletoHonorariosSucumbencia(id, dataVencimento, usuarioLogado);

            Assert.False(dividaExecutiva.EhValido, dividaExecutiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Boleto_De_Honorarios_E_Não_Foi_Possível_Obter_Critério_Cobranca_Retornar_Quebra_De_Regra()
        {
            const int id = 5;
            var dividaBD = ObterDivida();
            dividaBD.DividaAtivaCobranca.ControlePagamentoValido = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .ComPagamento(DividaAtivaCobrancaPagamentoBuilder.CriarUmaNovaDividaAtivaCobrancaPagamento()
                    .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                    .Criar())
                .Criar();
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);
            criterioCobrancaRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()));


            var dividaExecutiva = service.GerarBoletoHonorariosSucumbencia(id, dataVencimento, usuarioLogado);

            Assert.False(dividaExecutiva.EhValido, dividaExecutiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Boleto_De_Honorarios_E_A_Data_De_Vencimento_For_Invalida_Retornar_Quebra_De_Regra()
        {
            const int id = 5;
            var dividaBD = ObterDivida();


            dividaBD.DividaAtivaCobranca.ControlePagamentoValido = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .ComPagamento(DividaAtivaCobrancaPagamentoBuilder.CriarUmaNovaDividaAtivaCobrancaPagamento()
                    .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                    .Criar())
                .Criar();
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            criterioCobrancaRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaHonorariosDeSucumbencia);
            
            feriadoRepository.Setup(x => x.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(-5));


            var dividaExecutiva = service.GerarBoletoHonorariosSucumbencia(id, Today.AddDays(-5), usuarioLogado);

            Assert.False(dividaExecutiva.EhValido, dividaExecutiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_De_Honorarios_Boleto_Retornar_Sucesso()
        {
            const int id = 5;
            var dividaBD = ObterDivida();


            dividaBD.DividaAtivaCobranca.ControlePagamentoValido = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .ComPagamento(DividaAtivaCobrancaPagamentoBuilder.CriarUmaNovaDividaAtivaCobrancaPagamento()
                    .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                    .Criar())
                .Criar();
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            criterioCobrancaRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaHonorariosDeSucumbencia);

            feriadoRepository.Setup(x => x.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(15));
            boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<IEnumerable<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(new Boleto());

            var dividaExecutiva = service.GerarBoletoHonorariosSucumbencia(id, dataVencimento, usuarioLogado);

            Assert.True(dividaExecutiva.EhValido, dividaExecutiva.ObterMensagensPorExtenso());
            Assert.True(dividaExecutiva.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.TituloHonorariosSucumbencia != null, dividaExecutiva.ObterMensagensPorExtenso());

        }
    }
}