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
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_A_Recuperação_De_Crédito_Não_Esteja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaTela();
            recuperacaoCredito.SituacaoValorID = ESituacaoRecuperacaoCredito.CANCELADA;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_O_Último_Passo_Da_Recuperação_De_Crédito_Não_Seja_Dívida_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaTela();
            recuperacaoCredito.PassoValorID = EPassoRecuperacaoCredito.Passo_3________Parcelamento;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_O_Ano_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaTela();
            recuperacaoCreditoDividaAtiva.Ano = 0;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_O_Ano_Tenha_Sido_Informado_E_Seja_Maior_Que_O_Exercício_Limite_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaTela();
            recuperacaoCreditoDividaAtiva.Ano = _dataLimiteDebito.Year + 1;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_O_Número_Do_Processo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaTela();
            recuperacaoCreditoDividaAtiva.NumeroProcesso = null;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_O_Tipo_Do_Processo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaTela();
            recuperacaoCreditoDividaAtiva.TipoProcessoValorID = 0;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_O_Tipo_Do_Processo_Seja_De_Anuidade_E_A_Primeira_Anuidade_Tenha_Sido_Informada_Com_Valor_Zerado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.Clear();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaAnuidadeTela();
            recuperacaoCreditoDividaAtiva.PrimeiraAnuidade = 0;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_O_Tipo_Do_Processo_Seja_De_Anuidade_E_A_Primeira_Anuidade_Seja_Maior_Que_O_Exercício_Limite_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.Clear();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaAnuidadeTela();
            recuperacaoCreditoDividaAtiva.PrimeiraAnuidade = _dataLimiteDebito.Year + 1;
            recuperacaoCreditoDividaAtiva.SegundaAnuidade = recuperacaoCreditoDividaAtiva.PrimeiraAnuidade + 1;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_O_Tipo_Do_Processo_Seja_De_Anuidade_E_A_Segunda_Anuidade_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.Clear();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaAnuidadeTela();
            recuperacaoCreditoDividaAtiva.SegundaAnuidade = null;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_O_Tipo_Do_Processo_Seja_De_Anuidade_E_A_Segunda_Anuidade_Seja_Maior_Que_O_Exercício_Limite_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.Clear();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaAnuidadeTela();
            recuperacaoCreditoDividaAtiva.SegundaAnuidade = _dataLimiteDebito.Year + 1;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_O_Tipo_Do_Processo_Seja_De_Anuidade_E_A_Segunda_Anuidade_Seja_Igual_A_Primeira_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.Clear();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaAnuidadeTela();
            recuperacaoCreditoDividaAtiva.SegundaAnuidade = recuperacaoCreditoDividaAtiva.PrimeiraAnuidade;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_O_Tipo_Do_Processo_Seja_De_Anuidade_E_A_Segunda_Anuidade_Seja_Menor_Que_A_Primeira_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.Clear();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaAnuidadeTela();
            recuperacaoCreditoDividaAtiva.SegundaAnuidade = recuperacaoCreditoDividaAtiva.PrimeiraAnuidade - 1;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_O_Valor_Inicial_Devido_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaTela();
            recuperacaoCreditoDividaAtiva.ValorInicialDevido = 0;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_O_Valor_Atualizado_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaTela();
            recuperacaoCreditoDividaAtiva.ValorAtualizado = 0;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_O_Valor_Atualizado_Tenha_Sido_Informado_Com_Valor_Menor_Que_O_Valor_Inicial_Devido_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaTela();
            recuperacaoCreditoDividaAtiva.ValorAtualizado = recuperacaoCreditoDividaAtiva.ValorInicialDevido - 1;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_O_Valor_De_Juros_De_Mora_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaTela();
            recuperacaoCreditoDividaAtiva.ValorJurosMora = 0;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_A_Fase_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaTela();
            recuperacaoCreditoDividaAtiva.FaseValorID = 0;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_A_Fase_Seja_Administrativa_E_O_Tipo_Da_Cobrança_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaTela();
            recuperacaoCreditoDividaAtiva.TipoCobrancaValorID = null;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_A_Fase_Seja_Administrativa_E_O_Tipo_Da_Cobrança_Seja_CDA_E_O_Número_Da_CDA_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaTela();
            recuperacaoCreditoDividaAtiva.TipoCobrancaValorID = ETipoCobrancaDividaAtivaRecuperacaoCredito.CDA;
            recuperacaoCreditoDividaAtiva.NumeroCDA = null;
            recuperacaoCreditoDividaAtiva.DataEmissaoCDA = recuperacaoCredito.Calendario.DataLimiteDebito.AddDays(-30);

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_A_Fase_Seja_Administrativa_E_O_Tipo_Da_Cobrança_Seja_CDA_E_A_Data_De_Emissão_Da_CDA_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaTela();
            recuperacaoCreditoDividaAtiva.TipoCobrancaValorID = ETipoCobrancaDividaAtivaRecuperacaoCredito.CDA;
            recuperacaoCreditoDividaAtiva.DataEmissaoCDA = null;
            recuperacaoCreditoDividaAtiva.NumeroCDA = $"{Today.Year}{Guid.NewGuid().GetHashCode()}";

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_A_Fase_Seja_Administrativa_E_O_Tipo_Da_Cobrança_Seja_CDA_E_A_Data_De_Emissão_Da_CDA_Seja_Maior_Que_A_Data_Limite_De_Débito_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaTela();
            recuperacaoCreditoDividaAtiva.TipoCobrancaValorID = ETipoCobrancaDividaAtivaRecuperacaoCredito.CDA;
            recuperacaoCreditoDividaAtiva.DataEmissaoCDA = recuperacaoCredito.Calendario.DataLimiteDebito.AddDays(1);
            recuperacaoCreditoDividaAtiva.NumeroCDA = $"{Today.Year}{Guid.NewGuid().GetHashCode()}";

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_A_Fase_Seja_Administrativa_E_O_Tipo_Da_Cobrança_Seja_Protesto_E_O_Número_Da_CDA_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaTela();
            recuperacaoCreditoDividaAtiva.TipoCobrancaValorID = ETipoCobrancaDividaAtivaRecuperacaoCredito.Protesto;
            recuperacaoCreditoDividaAtiva.DataEmissaoCDA = recuperacaoCredito.Calendario.DataLimiteDebito.AddDays(-30);
            recuperacaoCreditoDividaAtiva.NumeroCDA = null;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_A_Fase_Seja_Administrativa_E_O_Tipo_Da_Cobrança_Seja_Protesto_E_A_Data_De_Emissão_Da_CDA_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaTela();
            recuperacaoCreditoDividaAtiva.TipoCobrancaValorID = ETipoCobrancaDividaAtivaRecuperacaoCredito.Protesto;
            recuperacaoCreditoDividaAtiva.DataEmissaoCDA = null;
            recuperacaoCreditoDividaAtiva.NumeroCDA = $"{Today.Year}{Guid.NewGuid().GetHashCode()}";

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_A_Fase_Seja_Administrativa_E_O_Tipo_Da_Cobrança_Seja_Protesto_E_A_Data_De_Emissão_Da_CDA_Seja_Maior_Que_A_Data_Limite_De_Débito_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaTela();
            recuperacaoCreditoDividaAtiva.TipoCobrancaValorID = ETipoCobrancaDividaAtivaRecuperacaoCredito.Protesto;
            recuperacaoCreditoDividaAtiva.DataEmissaoCDA = recuperacaoCredito.Calendario.DataLimiteDebito.AddDays(1);
            recuperacaoCreditoDividaAtiva.NumeroCDA = $"{Today.Year}{Guid.NewGuid().GetHashCode()}";

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_A_Fase_Seja_Executiva_E_O_Número_Da_Ação_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaExecutivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaExecutivaTela();
            recuperacaoCreditoDividaAtiva.NumeroAcaoExecucaoFiscal = null;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_A_Fase_Seja_Executiva_E_O_Tipo_Da_Cobrança_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaExecutivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaExecutivaTela();
            recuperacaoCreditoDividaAtiva.TipoCobrancaValorID = ETipoCobrancaDividaAtivaRecuperacaoCredito.CADIN;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_A_Fase_Seja_Executiva_E_O_Número_Da_CDA_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaExecutivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaExecutivaTela();
            recuperacaoCreditoDividaAtiva.NumeroCDA = "123456";

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_A_Fase_Seja_Executiva_E_A_Data_De_Emissão_Da_CDA_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaExecutivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaExecutivaTela();
            recuperacaoCreditoDividaAtiva.DataEmissaoCDA = Today;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_Os_Tipos_De_Processos_Sejam_Diferentes_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.Add(RecuperacaoCreditoDividaAtivaAdministrativaTela());
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaExecutivaTela();
            recuperacaoCreditoDividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_A_Fase_Seja_Executiva_E_Já_Tenha_Sido_Adicionada_Uma_Dívida_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaExecutivaValidaParaSalvarPasso2();
            var dividaAtiva = RecuperacaoCreditoDividaAtivaExecutivaTela();
            dividaAtiva.SituacaoValorID = ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA;
            dividaAtiva.RecuperacaoCreditoDividaAtivaID = 10;
            recuperacaoCredito.DividasAtivas.Add(dividaAtiva);
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaExecutivaTela();

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_O_Número_Do_Processo_Já_Tenha_Sido_Utilizado_Pela_Mesma_Recuperação_De_Crédito_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaTela();
            recuperacaoCreditoDividaAtiva.RecuperacaoCreditoDividaAtivaID = Guid.NewGuid().GetHashCode();
            recuperacaoCredito.DividasAtivas.Add(recuperacaoCreditoDividaAtiva);
            var recuperacaoCreditoDividaAtivaDuplicada = RecuperacaoCreditoDividaAtivaAdministrativaTela();
            recuperacaoCreditoDividaAtivaDuplicada.NumeroProcesso = recuperacaoCreditoDividaAtiva.NumeroProcesso;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtivaDuplicada, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Realizado_O_Campo_Valor_Total_Devido_Da_Última_Dívida_Ativa_Deve_Ser_O_Valor_Total_Atualizado_Com_O_Valor_Total_De_Juros_De_Mora()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaTela();
            var valorTotalDevido = decimal.Round(recuperacaoCreditoDividaAtiva.ValorAtualizado + recuperacaoCreditoDividaAtiva.ValorJurosMora, 2);

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(valorTotalDevido, recuperacaoCredito.DividasAtivas.Last().ValorTotalDevido);
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Realizado_A_Situação_Da_Última_Dívida_Ativa_Deve_Ser_Ativa()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaTela();

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA, recuperacaoCredito.DividasAtivas.Last().SituacaoValorID);
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Realizado_Os_Campos_UsuarioCadastroID_E_DataCadastro_Devem_Ser_Válidos()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaAdministrativaTela();

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, recuperacaoCredito.DividasAtivas.Last().UsuarioCadastroID);
            Assert.AreEqual(Today, recuperacaoCredito.DividasAtivas.Last().DataCadastro.Date);
        }

        private RecuperacaoCreditoDividaAtiva RecuperacaoCreditoDividaAtivaExecutivaTela()
        {
            return RecuperacaoCreditoDividaAtivaBuilder
                .CriarUmaNovaRecuperacaoCreditoDividaAtiva()
                .ComNumeroProcesso($"{Today.Year}{Guid.NewGuid().GetHashCode()}")
                .ComTipoProcessoDividaAtiva(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComValorInicialDevido(100)
                .ComValorAtualizado(150)
                .ComValorJurosMora(20)
                .ComFaseDividaAtiva(EFaseDividaAtiva.Executiva)
                .ComNumeroAcaoExecucaoFiscal($"{Today.Year}{Guid.NewGuid().GetHashCode()}")
                .ComAno(_dataLimiteDebito.Year)
                .ComPrimeiraAnuidade(_dataLimiteDebito.Year - 1)
                .ComSegundaAnuidade(_dataLimiteDebito.Year)
                .Criar();
        }
        private RecuperacaoCreditoDividaAtiva RecuperacaoCreditoDividaAtivaAdministrativaTela()
        {
            return RecuperacaoCreditoDividaAtivaBuilder
                .CriarUmaNovaRecuperacaoCreditoDividaAtiva()
                .ComNumeroProcesso($"{Today.Year}{Guid.NewGuid().GetHashCode()}")
                .ComTipoProcessoDividaAtiva(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComValorInicialDevido(100)
                .ComValorAtualizado(150)
                .ComValorJurosMora(20)
                .ComFaseDividaAtiva(EFaseDividaAtiva.Administrativa)
                .ComTipoCobrancaDividaAtiva(ETipoCobrancaDividaAtivaRecuperacaoCredito.Carta_de_Cobrança)
                .ComAno(_dataLimiteDebito.Year)
                .ComSituacao(ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA)
                .Criar();
        }
        private RecuperacaoCreditoDividaAtiva RecuperacaoCreditoDividaAtivaAdministrativaAnuidadeTela()
        {
            return RecuperacaoCreditoDividaAtivaBuilder
                .CriarUmaNovaRecuperacaoCreditoDividaAtiva()
                .ComNumeroProcesso($"{Today.Year}{Guid.NewGuid().GetHashCode()}")
                .ComTipoProcessoDividaAtiva(ETipoProcessoDividaAtiva.Anuidade)
                .ComValorInicialDevido(100)
                .ComValorAtualizado(150)
                .ComValorJurosMora(20)
                .ComFaseDividaAtiva(EFaseDividaAtiva.Administrativa)
                .ComTipoCobrancaDividaAtiva(ETipoCobrancaDividaAtivaRecuperacaoCredito.Carta_de_Cobrança)
                .ComAno(_dataLimiteDebito.Year)
                .ComSituacao(ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA)
                .ComPrimeiraAnuidade(_dataLimiteDebito.Year - 1)
                .ComSegundaAnuidade(_dataLimiteDebito.Year)
                .Criar();
        }
        private RecuperacaoCredito RecuperacaoCreditoDividaAtivaExecutivaValidaParaSalvarPasso2()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.Clear();
            return recuperacaoCredito;
        }
    }
}