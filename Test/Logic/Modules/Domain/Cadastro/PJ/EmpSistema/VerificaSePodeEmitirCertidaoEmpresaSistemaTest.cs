namespace Test.Logic.Modules.Domain.Cadastro.PJ.EmpSistema
{
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Processo.Administrativo;
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class VerificaSePodeEmitirCertidaoEmpresaSistemaTest
    {
        [Test]
        public void Dado_Verifica_Se_Pode_Emitir_Certidão_De_Uma_Empresa_Que_Possua_Recuperação_De_Crédito_Ativa_Com_Todas_As_Parcelas_Em_Aberto_Deve_Retornar_Quebra_De_Regra()
        {
            var empresaSistema = EmpresaSistemaValida();
            empresaSistema.RecuperacoesCredito.ToList().ForEach(rc =>
            {
                rc.TotalParcelasPagas = 0;
                rc.Parcelas.ToList().ForEach(p =>
                {
                    p.DataPagamento = null;
                    p.ValorPago = null;
                });
            });

            empresaSistema.VerificaSePodeEmitirCertidao();

            Assert.False(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Emitir_Certidão_De_Uma_Empresa_Que_Possua_Recuperação_De_Crédito_Ativa_Com_Parcelas_Em_Atraso_Deve_Retornar_Quebra_De_Regra()
        {
            var empresaSistema = EmpresaSistemaValida();
            empresaSistema.RecuperacoesCredito.First().Parcelas.First(p => p.NumeroParcela == 1).DataVencimento = Today.AddDays(-1);
            empresaSistema.RecuperacoesCredito.First().Parcelas.First(p => p.NumeroParcela == 1).DataPagamento = null;
            empresaSistema.RecuperacoesCredito.First().Parcelas.First(p => p.NumeroParcela == 1).ValorPago = null;
            empresaSistema.RecuperacoesCredito.First().TotalParcelasPagas -= 1;

            empresaSistema.VerificaSePodeEmitirCertidao();

            Assert.False(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Emitir_Certidão_De_Uma_Empresa_Que_Esteja_Totalmente_Valida_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var empresaSistema = EmpresaSistemaValida();

            empresaSistema.VerificaSePodeEmitirCertidao();

            Assert.True(empresaSistema.EhValido);
        }

        private EmpresaSistema EmpresaSistemaValida()
        {
            var parcela1RecuperacaoCredito = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComRecuperacaoCreditoParcelaID(Guid.NewGuid().GetHashCode())
                .ComNumeroParcela(1)
                .ComDataVencimento(Today.AddMonths(-1))
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComValor(300)
                .ComValorPago(300)
                .ComDataPagamento(Today)
                .Criar();
            var parcela2RecuperacaoCredito = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComRecuperacaoCreditoParcelaID(Guid.NewGuid().GetHashCode())
                .ComNumeroParcela(2)
                .ComDataVencimento(Today.AddMonths(1))
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComValor(300)
                .ComValorPago(300)
                .ComDataPagamento(Today)
                .Criar();
            var parcela3RecuperacaoCredito = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComRecuperacaoCreditoParcelaID(Guid.NewGuid().GetHashCode())
                .ComNumeroParcela(3)
                .ComDataVencimento(Today.AddMonths(2))
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComValor(300)
                .ComValorPago(300)
                .ComDataPagamento(Today)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(5)
                .ComNumeroProtocolo($"{Today.Year}{Guid.NewGuid()}")
                .Criar();
            var recuperacaoCredito = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComRecuperacaoCreditoID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComValorDevido(900)
                .ComTotalParcelas(3)
                .ComTotalParcelasPagas(3)
                .AdicionarParcela(parcela1RecuperacaoCredito)
                .AdicionarParcela(parcela2RecuperacaoCredito)
                .AdicionarParcela(parcela3RecuperacaoCredito)
                .Criar();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComCnpj("31636767400")
                .ComNome("Pessoa")
                .ComPessoaID(10)
                .ComEmail("email@gmail.com")
                .ComTelefoneCelular()
                .ComEnderecoDeCorrespondencia()
                .Criar();
            recuperacaoCredito.Pessoa = empresaSistema;
            recuperacaoCredito.PessoaID = empresaSistema.PessoaID;
            empresaSistema.RecuperacoesCredito.Add(recuperacaoCredito);
            return empresaSistema;
        }
    }
}