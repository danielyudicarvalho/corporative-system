namespace Test.Logic.Modules.Service.Financeiro.Anuidade
{
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using Test.Logic.Builders.Financeiro;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Financeiro;
    using Test.Logic.Builders.Financeiro.Anuidade.Empresa;
    using static System.DateTime;

    [TestFixture]
    public partial class GerarBoletoAnuidadeTest
    {

        [Test]
        public void Ao_Gerar_Boleto_Anuidade_PJ_Por_Parcela_E_Nao_Encontrar_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));


            var anuidade = service.GerarBoletoPorParcela(1, 1, usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Boleto_Anuidade_PJ_Por_Parcela_E_E_O_Titulo_Nao_For_De_Anuidade_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloPJValido();
            tituloBD.AnuidadesEmpresa.Clear();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);
            var anuidade = service.GerarBoletoPorParcela(1, 1, usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Boleto_Anuidade_PJ_Por_Parcela_E_Nao_Possuir_Guia_Ativa_Para_Parcela_Informada_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloPJValido();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);
            var anuidade = service.GerarBoletoPorParcela(1, 10, usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Boleto_Anuidade_PJ_Por_Parcela_E_As_Guias_Da_Parcela_Ja_Possuir_BoletoID_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloPJValido();
            tituloBD.Guias.ToList().ForEach(g => g.BoletoID = 10);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);
            var anuidade = service.GerarBoletoPorParcela(1, 1, usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Boleto_Anuidade_PJ_Por_Parcela_E_As_Guias_Da_Parcela_Ja_Estiverem_Vencidas_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloPJValido();
            tituloBD.Guias.ToList().ForEach(g => g.DataVencimento = Today.AddDays(-1));

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);
            var anuidade = service.GerarBoletoPorParcela(1, 1, usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Boleto_Anuidade_PJ_Por_Parcela_E_A_Anuidade_Nao_Estiver_Ativa_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloPJValido();
            tituloBD.AnuidadesEmpresaAtivas.First().SituacaoValorID = ESituacaoAnuidade.CANCELADA;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);
            var anuidade = service.GerarBoletoPorParcela(1, 1, usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Boleto_Anuidade_PJ_Por_Parcela_E_A_Anuidade_Ja_Estiver_Paga_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloPJValido();
            foreach (var anuidadeParcela in tituloBD.AnuidadesEmpresaAtivas.First().ParcelasAtivas)
            {
                anuidadeParcela.DataPagamento = Now;
                anuidadeParcela.ValorPago = 250;
            }

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);
            var anuidade = service.GerarBoletoPorParcela(1, 1, usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Boleto_Anuidade_PJ_Por_Parcela_E_A_Parcela_Da_Anuidade_Nao_Estiver_Ativa_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloPJValido();
            foreach (var anuidadeParcela in tituloBD.AnuidadesEmpresaAtivas.First().ParcelasAtivas)
            {
                anuidadeParcela.SituacaoValorID = ESituacaoAnuidade.CANCELADA;
            }

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);
            var anuidade = service.GerarBoletoPorParcela(1, 1, usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Boleto_Anuidade_PJ_Por_Parcela_E_A_Parcela_Anterior_Nao_Estiver_Paga_Retornar_Quebra_De_Regra()
        {
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(100)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(100)
                .ComNumeroDeParcela(2)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                .Criar();

            var parcela = AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComNumeroParcela(2)
                .AdicionarGuia(guia)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComAnuidadeEmpresa(TituloPJValido().AnuidadesEmpresaAtivas.First())
                .Criar();

            var tituloBD = TituloPJValido();
            tituloBD.Guias.Add(guia);
            tituloBD.AnuidadesEmpresaAtivas.First().Parcelas.Add(parcela);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);
            var anuidade = service.GerarBoletoPorParcela(1, 2, usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Boleto_Anuidade_PJ_Por_Parcela_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var tituloBD = TituloPJValido();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);
            var anuidade = service.GerarBoletoPorParcela(1, 1, usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Gerar_Boleto_Anuidade_PJ_Por_Parcela_O_Boleto_Deve_Permitir_A_Impressao_Na_Manutencao()
        {
            var tituloBD = TituloPJValido();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);
            var anuidade = service.GerarBoletoPorParcela(1, 1, usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.False(anuidade.AnuidadesEmpresaAtivas.First().ParcelasAtivas.First().Boleto.BloqueiaImpressaoManutencao);

        }

        [Test]
        public void Ao_Gerar_Boleto_Anuidade_PJ_Por_Parcela_O_Boleto_Deve_Permitir_Gerar_2_Via_Na_Manutencao()
        {
            var tituloBD = TituloPJValido();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);
            var anuidade = service.GerarBoletoPorParcela(1, 1, usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.False(anuidade.AnuidadesEmpresaAtivas.First().ParcelasAtivas.First().Boleto.BloqueiaSegundaViaManutencao);

        }

        private Titulo TituloPJValido()
        {
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(100)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(100)
                .ComNumeroDeParcela(1)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                .Criar();
            var guia2 = GuiaBuilder
                .CriarUmaGuia()
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(valorAnuidae - 100)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComNumeroDeParcela(1)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                .ComExercicio(Today.Year)
                .Criar();

            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(1)
                .AdicionarGuia(guia)
                .AdicionarGuia(guia2)
                .ComAnuidadeEmpresaDoExercicioComUmaParcela(valorAnuidae, Today.Year)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();


            foreach (var parcela in titulo.AnuidadesEmpresaAtivas.First().ParcelasAtivas)
            {
                parcela.Guias.Add(guia);
                parcela.Guias.Add(guia2);
            }

            return titulo;
        }
    }
}
