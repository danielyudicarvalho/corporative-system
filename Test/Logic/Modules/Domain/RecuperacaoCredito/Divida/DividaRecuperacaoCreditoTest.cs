namespace Test.Logic.Modules.Domain.RecuperacaoCredito
{
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class RecuperacaoCreditoTest
    {
        [Test]
        public void Dado_Verifica_Se_Pode_Salvar_Dados_Passo_2_Em_Que_A_Recuperação_De_Crédito_Não_Esteja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso2();
            recuperacaoCredito.SituacaoValorID = ESituacaoRecuperacaoCredito.CANCELADA;

            recuperacaoCredito.VerificaSePodeSalvarDadosDoPasso(EPassoRecuperacaoCredito.Passo_2________Dívida);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Salvar_Dados_Passo_2_Em_Que_O_Último_Passo_Da_Recuperação_De_Crédito_Não_Seja_Dívida_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso2();
            recuperacaoCredito.PassoValorID = EPassoRecuperacaoCredito.Passo_3________Parcelamento;

            recuperacaoCredito.VerificaSePodeSalvarDadosDoPasso(EPassoRecuperacaoCredito.Passo_2________Dívida);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Em_Que_O_Último_Passo_Da_Recuperação_De_Crédito_Não_Seja_Dívida_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso2();
            recuperacaoCredito.PassoValorID = EPassoRecuperacaoCredito.Passo_3________Parcelamento;

            recuperacaoCredito.SalvarDadosPasso2(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Em_Que_A_Recuperação_De_Crédito_Não_Esteja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso2();
            recuperacaoCredito.SituacaoValorID = ESituacaoRecuperacaoCredito.CANCELADA;

            recuperacaoCredito.SalvarDadosPasso2(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_De_Uma_Recuperação_De_Crédito_De_Dívida_Ativa_Em_Que_Não_Tenha_Sifo_Informada_Nenhuma_Dívida_Ativa()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.Clear();

            recuperacaoCredito.SalvarDadosPasso2(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Realizado_De_Uma_Recuperação_De_Crédito_De_Dívida_Ativa_O_Campo_ValorDevido_Deve_Estar_Preenchido_E_Deve_Ser_A_Somatória_Dos_Valor_Das_Dívidas()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var valorDevido = recuperacaoCredito.DividasAtivasValidas.Sum(d => d.ValorAtualizado);

            recuperacaoCredito.SalvarDadosPasso2( _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ValorDevido.HasValue);
            Assert.AreNotEqual(0, recuperacaoCredito.ValorDevido);
            Assert.AreEqual(valorDevido, recuperacaoCredito.ValorDevido);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Realizado_De_Uma_Recuperação_De_Crédito_De_Dívida_Ativa_O_Campo_ValorTotalJuros_Deve_Estar_Preenchido_E_Deve_Ser_A_Somatótria_Dos_Juros_Das_Dívidas()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var valorTotalJuros = recuperacaoCredito.DividasAtivasValidas.Sum(d => d.ValorJurosMora);

            recuperacaoCredito.SalvarDadosPasso2( _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ValorTotalJuros.HasValue);
            Assert.AreEqual(valorTotalJuros, recuperacaoCredito.ValorTotalJuros);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Realizado_O_Campo_PassoValorID_Deve_Ser_O_Passo_3_Parcelamento()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeValidaParaSalvarPasso2();

            recuperacaoCredito.SalvarDadosPasso2( _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(EPassoRecuperacaoCredito.Passo_3________Parcelamento, recuperacaoCredito.PassoValorID);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Realizado_Os_Campos_UsuarioAtualizacaoID_E_DataAtualizacao_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeValidaParaSalvarPasso2();

            recuperacaoCredito.SalvarDadosPasso2( _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.UsuarioAtualizacaoID.HasValue);
            Assert.True(recuperacaoCredito.DataAtualizacao.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, recuperacaoCredito.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, recuperacaoCredito.DataAtualizacao.Value.Date);
        }

        private RecuperacaoCredito RecuperacaoCreditoPasso2Tela()
        {
            return RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComRecuperacaoCreditoID(1)
                .ComProcessoAINumero($"{Today.Year}{Guid.NewGuid().GetHashCode()}")
                .ComValorDevido(500)
                .ComProcessoAIDataUltimoJulgamento(_dataLimiteDebito.AddDays(-30))
                .Criar();
        }
        private RecuperacaoCredito RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2()
        {
            var dividaAtiva = RecuperacaoCreditoDividaAtivaBuilder
                .CriarUmaNovaRecuperacaoCreditoDividaAtiva()
                .ComRecuperacaoCreditoDividaAtivaID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA)
                .ComTipoProcessoDividaAtiva(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComFaseDividaAtiva(EFaseDividaAtiva.Administrativa)
                .ComTipoCobrancaDividaAtiva(ETipoCobrancaDividaAtivaRecuperacaoCredito.Carta_de_Cobrança)
                .ComNumeroProcesso($"{Today.Year}{Guid.NewGuid().GetHashCode()}")
                .ComValorInicialDevido(500)
                .ComAno(_dataLimiteDebito.Year -1)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(9)
                .ComValorAtualizado(600)
                .ComValorJurosMora(100)
                .ComValorTotalDevido(700)
                .Criar();
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso2();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Dívida_Ativa;
            dividaAtiva.RecuperacaoCreditoID = recuperacaoCredito.RecuperacaoCreditoID;
            dividaAtiva.RecuperacaoCredito = recuperacaoCredito;
            recuperacaoCredito.DividasAtivas.Add(dividaAtiva);
            return recuperacaoCredito;
        }
        private RecuperacaoCredito RecuperacaoCreditoValidaParaSalvarPasso2()
        {
            var calendario = RecuperacaoCreditoCalendarioBuilder
                .CriarUmaNovaRecuperacaoCreditoCalendarioBuilder()
                .ComDataLimiteDebito(_dataLimiteDebito)
                .Criar();
            return RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.PENDENTE)
                .ComPasso(EPassoRecuperacaoCredito.Passo_2________Dívida)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Dívida_Ativa)
                .ComRecuperacaoCreditoID(1)
                .ComRecuperacaoCreditoCalendario(calendario)
                .Criar();
        }
    }
}