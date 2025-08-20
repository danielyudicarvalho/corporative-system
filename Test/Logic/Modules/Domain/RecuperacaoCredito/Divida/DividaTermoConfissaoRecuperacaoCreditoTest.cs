namespace Test.Logic.Modules.Domain.RecuperacaoCredito
{
    using Builders.Fiscalizacao.Ficha;
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class RecuperacaoCreditoTest
    {
        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Em_Que_O_Número_Do_Termo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.NumeroTermo = null;

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Em_Que_O_Valor_Do_Termo_Celebrado_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ValorTermoCelebrado = 0;

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Em_Que_O_Valor_Do_Termo_Celebrado_Tenha_Sido_Informado_Com_O_Valor_Menor_Que_O_Valor_Devido_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ValorTermoCelebrado = recuperacaoCredito.DividasAtivas.Sum(d => d.ValorTotalDevido) - 1;

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Em_Que_A_Data_Da_Celebração_Do_Termo_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.DataCelebracaoTermo = null;

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Em_Que_A_Data_Da_Celebração_Do_Termo_Seja_Maior_Que_A_Data_De_Hoje_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.DataCelebracaoTermo = Today.AddDays(1);

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Em_Que_A_Quantidade_De_Parcelas_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.QuantidadeTotalParcelasTermo = null;

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Em_Que_A_Quantidade_Total_De_Parcelas_Pagas_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.QuantidadeTotalParcelasPagasTermo = null;

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Em_Que_A_Quantidade_Total_De_Parcelas_Pagas_Seja_Maior_Que_A_Quantidade_Total_De_Parcelas_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.QuantidadeTotalParcelasPagasTermo = (recuperacaoCreditoTela.QuantidadeTotalParcelasTermo ?? 0) + 1;

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Em_Que_A_Quantidade_Total_De_Parcelas_Pagas_Seja_Igual_A_Quantidade_Total_De_Parcelas_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.QuantidadeTotalParcelasPagasTermo = recuperacaoCreditoTela.QuantidadeTotalParcelasTermo ?? 0;

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Em_Que_O_Valor_Da_Parcela_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ValorParcelaTermo = null;

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Em_Que_O_Valor_Da_Parcela_Seja_Menor_Do_Valor_Celebrado_Dividido_Pelo_Total_De_Parcelas_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ValorParcelaTermo = decimal.Round((recuperacaoCreditoTela.ValorTermoCelebrado ?? 0) / (recuperacaoCreditoTela.QuantidadeTotalParcelasTermo ?? 0) - 1, 2);

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Em_Que_O_Valor_Da_Parcela_Multiplicado_Pelo_Total_De_Parcelas_Seja_Diferente_Do_Valor_Celebrado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ValorParcelaTermo += recuperacaoCreditoTela.ValorParcelaTermo;

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Em_Que_Nenuma_Parcela_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ParcelasTermoConfissao.Clear();

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Em_Que_A_Data_De_Vencimento_Da_Parcela_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ParcelasTermoConfissao.Last().DataVencimento = MinValue;

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Em_Que_A_Data_De_Vencimento_Da_Parcela_Seja_Menor_Que_A_Data_Da_Celebração_Do_Termo_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ParcelasTermoConfissao.OrderBy(p => p.Numero).First().DataVencimento = (recuperacaoCreditoTela.DataCelebracaoTermo ?? MinValue).AddDays(-1);

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Em_Que_A_Data_De_Vencimento_Da_Parcela_Seja_Menor_Que_O_Vencimento_Da_Parcela_Anterior_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ParcelasTermoConfissao.OrderBy(p => p.Numero).Last().DataVencimento = recuperacaoCreditoTela.ParcelasTermoConfissao.OrderBy(p => p.Numero).First().DataVencimento.AddDays(-1);

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Em_Que_O_Número_Da_Parcela_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ParcelasTermoConfissao.Last().Numero = 0;

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Em_Que_O_Número_Da_Parcela_Já_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ParcelasTermoConfissao.Last().Numero = recuperacaoCreditoTela.ParcelasTermoConfissao.First().Numero;

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Em_Que_A_Data_De_Vencimento_Seja_Menor_Que_Hoje_E_O_Valor_De_Juros_De_Mora_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ParcelasTermoConfissao.First().DataVencimento = Today.AddDays(-2);
            recuperacaoCreditoTela.ParcelasTermoConfissao.First().ValorJurosMora = 0;

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Em_Que_O_Valor_Atual_Devido_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ParcelasTermoConfissao.Last().ValorAtualDevido = 0;

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Em_Que_O_Valor_Atual_Devido_Não_Seja_A_Somatoria_Do_Valor_Da_Parcela_Do_Termo_Com_O_Valor_De_Juros_Com_O_Valor_De_INPC_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ParcelasTermoConfissao.Last().ValorAtualDevido += recuperacaoCreditoTela.ParcelasTermoConfissao.Last().ValorINPC + 10 + recuperacaoCreditoTela.ParcelasTermoConfissao.Last().ValorJurosMora + 10;

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Em_Que_O_Total_De_Parcelas_Do_Termo_Seja_Diferente_Do_Total_De_Parcelas_Em_Aberto_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            var parcela3 = RecuperacaoCreditoParcelaTermoBuilder
                .CriarUmaNovaRecuperacaoCreditoParcelaTermo()
                .ComDataVencimento(recuperacaoCreditoTela.ParcelasTermoConfissao.Last().DataVencimento.AddDays(30))
                .ComNumero(recuperacaoCreditoTela.ParcelasTermoConfissao.Last().Numero + 1)
                .ComValorINPC(1)
                .ComValorJurosMora(5)
                .ComValorAtualDevido((recuperacaoCreditoTela.ValorParcelaTermo ?? 0) + 1 + 5)
                .Criar();
            recuperacaoCreditoTela.ParcelasTermoConfissao.Add(parcela3);

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_De_Uma_Recuperação_De_Crédito_De_Processo_AI_Em_Que_O_Campo_Número_Do_Processo_AI_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ProcessoAINumero = null;

            recuperacaoCredito.PreencherCamposProcessoAI(recuperacaoCreditoTela);
            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_De_Uma_Recuperação_De_Crédito_De_Processo_AI_Em_Que_O_Campo_Data_Do_Último_Julgamento_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ProcessoAIDataUltimoJulgamento = null;

            recuperacaoCredito.PreencherCamposProcessoAI(recuperacaoCreditoTela);
            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_De_Uma_Recuperação_De_Crédito_De_Processo_AI_Em_Que_O_Campo_Data_Do_Último_Julgamento_Seja_Maior_Que_A_Data_Limite_Do_Débito_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ProcessoAIDataUltimoJulgamento = recuperacaoCredito.Calendario.DataLimiteDebito.AddDays(1);

            recuperacaoCredito.PreencherCamposProcessoAI(recuperacaoCreditoTela);
            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_De_Uma_Recuperação_De_Crédito_De_Processo_AI_Em_Que_O_Campo_Ano_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ProcessoAIAno = null;

            recuperacaoCredito.PreencherCamposProcessoAI(recuperacaoCreditoTela);
            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_De_Uma_Recuperação_De_Crédito_De_Processo_AI_Em_Que_O_Campo_Valor_Devido_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ValorDevido = null;

            recuperacaoCredito.PreencherCamposProcessoAI(recuperacaoCreditoTela);
            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_De_Uma_Recuperação_De_Crédito_De_Processo_AI_Em_Que_O_Campo_Valor_Do_Termo_Celebrado_Tenha_Sido_Informado_Com_O_Valor_Menor_Que_O_Valor_Devido_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ValorTermoCelebrado = recuperacaoCreditoTela.ValorDevido - 1;

            recuperacaoCredito.PreencherCamposProcessoAI(recuperacaoCreditoTela);
            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_De_Uma_Recuperação_De_Crédito_De_Processo_AI_Em_Que_O_Campo_Ano_Seja_Maior_Que_O_Exercício_Da_Data_Limite_Do_Débito_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ProcessoAIAno = recuperacaoCredito.Calendario.DataLimiteDebito.Year + 1;

            recuperacaoCredito.PreencherCamposProcessoAI(recuperacaoCreditoTela);
            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_De_Uma_Recuperação_De_Crédito_De_Processo_AI_Em_Que_O_Campo_PenalidadeID_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ProcessoAIPenalidadeID = null;

            recuperacaoCredito.PreencherCamposProcessoAI(recuperacaoCreditoTela);
            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_De_Uma_Recuperação_De_Crédito_De_Processo_AI_Em_Que_O_Campo_SituaçãoPenalidadeValorID_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ProcessoAISituacaoPenalidadeValorID = null;

            recuperacaoCredito.PreencherCamposProcessoAI(recuperacaoCreditoTela);
            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_De_Uma_Recuperação_De_Crédito_De_Processo_AI_Em_Que_A_Penalidade_Informada_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ProcessoAIPenalidade = null;

            recuperacaoCredito.PreencherCamposProcessoAI(recuperacaoCreditoTela);
            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Realizado_A_Recuperação_De_Crédito_Deve_Possuir_Parcelas_De_Termo_De_Confissão_Ativas()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ParcelasTermoConfissaoAtivas.Any());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Realizado_Em_Que_A_Recuperação_De_Crédito_Possua_Parcelas_De_Termo_De_Confissão_Com_Vencimento_Maior_Que_Hoje_Os_Valor_De_Juros_De_Mora_Deve_Ser_Zero()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();
            recuperacaoCreditoTela.ParcelasTermoConfissao.Last().DataVencimento = Today.AddDays(2);
            recuperacaoCreditoTela.ParcelasTermoConfissao.Last().ValorAtualDevido -= recuperacaoCreditoTela.ParcelasTermoConfissao.Last().ValorJurosMora;
            recuperacaoCreditoTela.ParcelasTermoConfissao.Last().ValorJurosMora = 0;

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ParcelasTermoConfissaoAtivas.Any(p => p.DataVencimento.Date > Today));
            Assert.True(recuperacaoCredito.ParcelasTermoConfissaoAtivas.Where(p => p.DataVencimento.Date > Today).All(p => p.ValorJurosMora == 0));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Realizado_Os_Campos_Informados_Pelo_Usuário_Devem_Corresponder_Aos_Salvos_No_Banco()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(recuperacaoCreditoTela.NumeroTermo, recuperacaoCredito.NumeroTermo);
            Assert.AreEqual(recuperacaoCreditoTela.ValorTermoCelebrado, recuperacaoCredito.ValorTermoCelebrado);
            Assert.AreEqual(recuperacaoCreditoTela.DataCelebracaoTermo, recuperacaoCredito.DataCelebracaoTermo);
            Assert.AreEqual(recuperacaoCreditoTela.QuantidadeTotalParcelasPagasTermo, recuperacaoCredito.QuantidadeTotalParcelasPagasTermo);
            Assert.AreEqual(recuperacaoCreditoTela.QuantidadeTotalParcelasTermo, recuperacaoCredito.QuantidadeTotalParcelasTermo);
            Assert.AreEqual(recuperacaoCreditoTela.ValorParcelaTermo, recuperacaoCredito.ValorParcelaTermo);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Realizado_O_Campo_ValorDevido_Deve_Estar_Preenchido_E_Deve_Ser_A_Soma_Do_Valor_Devido_Das_Parcelas()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ValorDevido.HasValue);
            Assert.AreNotEqual(0, recuperacaoCredito.ValorDevido);
            Assert.AreEqual(decimal.Round((recuperacaoCredito.ValorParcelaTermo.Value * recuperacaoCredito.ParcelasTermoConfissaoAtivas.Count()) + recuperacaoCredito.ParcelasTermoConfissaoAtivas.Sum(p => p.ValorINPC), 2), recuperacaoCredito.ValorDevido);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Realizado_O_Campo_ValorTotalJurosTermo_Deve_Estar_Preenchido_E_Deve_Ser_A_Soma_Do_Valor_De_Juros_De_Mora_Das_Parcelas()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2TermoConfissaoTela();

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ValorTotalJurosTermo.HasValue);
            Assert.AreNotEqual(0, recuperacaoCredito.ValorTotalJurosTermo);
            Assert.AreEqual(decimal.Round(recuperacaoCredito.ParcelasTermoConfissaoAtivas.Sum(p => p.ValorJurosMora), 2), recuperacaoCredito.ValorTotalJurosTermo);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Realizado_O_Campo_PassoValorID_Deve_Ser_O_Passo_3_Parcelamento()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();

            recuperacaoCredito.PreencherCamposTermoConfissao(RecuperacaoCreditoPasso2TermoConfissaoTela(), _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(EPassoRecuperacaoCredito.Passo_3________Parcelamento, recuperacaoCredito.PassoValorID);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Termo_Confissão_Realizado_Os_Campos_UsuarioAtualizacaoID_E_DataAtualizacao_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();

            recuperacaoCredito.PreencherCamposTermoConfissao(RecuperacaoCreditoPasso2TermoConfissaoTela(), _usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.UsuarioAtualizacaoID.HasValue);
            Assert.True(recuperacaoCredito.DataAtualizacao.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, recuperacaoCredito.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, recuperacaoCredito.DataAtualizacao.Value.Date);
        }

        private RecuperacaoCredito RecuperacaoCreditoPasso2TermoConfissaoTela()
        {
            var penalidade = PenalidadeBuilder
                .CriarUmaNovaPenalidade()
                .ComPenalidadeID(Guid.NewGuid().GetHashCode())
                .ComNome("Penalidade")
                .ComSituacao(ESituacao.ATIVO)
                .ComTipoCriterioCobrancaMaximoPessoaFisica(ETipoCriterioCobrancaAutoInfracaoPF.Multa________PF________Alínea_A________Grau_Máximo)
                .ComTipoCriterioCobrancaMaximoPessoaJuridica(ETipoCriterioCobrancaAutoInfracaoPJ.Multa________PJ________Alínea_A________Grau_Máximo)
                .ComTipoCriterioCobrancaMinimoPessoaFisica(ETipoCriterioCobrancaAutoInfracaoPF.Multa________PF________Alínea_A________Grau_Mínimo)
                .ComTipoCriterioCobrancaMinimoPessoaJuridica(ETipoCriterioCobrancaAutoInfracaoPJ.Multa________PJ________Alínea_A________Grau_Mínimo)
                .Criar();
            var dataCelebracao = _dataLimiteDebito.AddDays(-30);
            var valorParcelaTermo = 100;
            var parcela1 = RecuperacaoCreditoParcelaTermoBuilder
                .CriarUmaNovaRecuperacaoCreditoParcelaTermo()
                .ComDataVencimento(dataCelebracao.AddDays(30))
                .ComNumero(11)
                .ComValorINPC(10)
                .ComValorJurosMora(20)
                .ComValorAtualDevido(valorParcelaTermo + 10 + 20)
                .Criar();
            var parcela2 = RecuperacaoCreditoParcelaTermoBuilder
                .CriarUmaNovaRecuperacaoCreditoParcelaTermo()
                .ComDataVencimento(dataCelebracao.AddDays(60))
                .ComNumero(12)
                .ComValorINPC(5)
                .ComValorJurosMora(10)
                .ComValorAtualDevido(valorParcelaTermo + 5 + 10)
                .Criar();
            return RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComRecuperacaoCreditoID(1)
                .ComNumeroTermo($"{Today.Year}{Guid.NewGuid().GetHashCode()}")
                .ComValorTermoCelebrado(1200)
                .ComDataCelebracaoTermo(_dataLimiteDebito.AddDays(-30))
                .ComQuantidadeTotalParcelasPagasTermo(10)
                .ComQuantidadeTotalParcelasTermo(12)
                .ComValorParcelaTermo(valorParcelaTermo)
                .ComProcessoAINumero($"{Today.Year}{Guid.NewGuid().GetHashCode()}")
                .ComProcessoAIDataUltimoJulgamento(_dataLimiteDebito.AddDays(-10))
                .ComProcessoAIAno(_dataLimiteDebito.Year)
                .ComProcessoAIPenalidade(penalidade)
                .ComProcessoAISituacaoPenalidade(ESituacaoPenalidadeRecuperacaoCreditoProcessoAI.Manter_em_grau_mínimo)
                .ComValorDevido(1200)
                .AdicionarParcelaTermoConfissao(parcela1)
                .AdicionarParcelaTermoConfissao(parcela2)
                .Criar();
        }
    }
}