namespace Test.Logic.Modules.Domain.RecuperacaoCredito
{
    using Builders.Financeiro;
    using Builders.Financeiro.Anuidade.Empresa;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Builders.Financeiro.Boleto;
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class RecuperacaoCreditoTest
    {
        [Test]
        public void Dado_Cancelar_De_Uma_Recuperação_De_Crédito_Que_Já_Esteja_Cancelada_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaCancelamento();
            recuperacaoCredito.SituacaoValorID = ESituacaoRecuperacaoCredito.CANCELADA;

            recuperacaoCredito.Cancelar(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_De_Uma_Recuperação_De_Crédito_Que_Possua_Título_Com_Pagamento_Realizado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaCancelamentoComTituloFinanceiro();
            var tituloMovimento = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComValor(recuperacaoCredito.Titulo.Valor)
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .Criar();
            recuperacaoCredito.Titulo.Movimentos.Add(tituloMovimento);

            recuperacaoCredito.Cancelar(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_De_Uma_Recuperação_De_Crédito_Que_Possua_Baixa_Manual_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaCancelamento();
            recuperacaoCredito.Parcelas.ToList().ForEach(p =>
            {
                p.ValorPago = p.Valor;
                p.DataPagamento = Today;
                p.DataValidadeBaixaManual = Today;
                p.DataBaixaManual = Today;
                p.SituacaoBaixaValorID = ESituacaoBaixaRecuperacaoCredito.BAIXADO_MANUAL;
            });

            recuperacaoCredito.Cancelar(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Realizado_O_Campo_SituaçãoValorID_Da_Recuperação_De_Crédito_Deve_Ser_Cancelada()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaCancelamento();

            recuperacaoCredito.Cancelar(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoRecuperacaoCredito.CANCELADA, recuperacaoCredito.SituacaoValorID);
        }

        [Test]
        public void Dado_Cancelar_Realizado_A_Recuperação_De_Crédito_Não_Deve_Possuir_Parcelas_Ativas()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaCancelamento();

            recuperacaoCredito.Cancelar(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.False(recuperacaoCredito.ParcelasAtivas.Any());
        }

        [Test]
        public void Dado_Cancelar_Realizado_A_Recuperação_De_Crédito_Não_Deve_Possuir_Dívidas_Ativas_Validas()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaCancelamento();

            recuperacaoCredito.Cancelar(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.False(recuperacaoCredito.DividasAtivasValidas.Any());
        }

        [Test]
        public void Dado_Cancelar_Realizado_A_Recuperação_De_Crédito_Não_Deve_Possuir_Anuidaades_Ativas()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaCancelamento();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;
            var anuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .Criar();
            recuperacaoCredito.Anuidades.Add(anuidade);

            recuperacaoCredito.Cancelar(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.False(recuperacaoCredito.AnuidadesAtivas.Any());
        }

        [Test]
        public void Dado_Cancelar_Realizado_Os_Campos_UsuarioAtualizacaoID_E_DataAtualizacao_Devem_Estar_Preenchidos_E_Validos()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaCancelamento();

            recuperacaoCredito.Cancelar(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.DataAtualizacao.HasValue);
            Assert.True(recuperacaoCredito.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, recuperacaoCredito.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, recuperacaoCredito.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Cancelar_Realizado_O_Título_Deve_Ser_Cancelado()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaCancelamentoComTituloFinanceiro();

            recuperacaoCredito.Cancelar(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoTitulo.CANCELADO, recuperacaoCredito.Titulo.SituacaoValorID);
        }

        [Test]
        public void Dado_Cancelar_Realizado_As_Guias_Do_Título_Devem_Ser_Canceladas()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaCancelamentoComTituloFinanceiro();

            recuperacaoCredito.Cancelar(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.Titulo.Guias.All(g => g.SituacaoValorID == ESituacaoGuia.CANCELADO));
        }

        [Test]
        public void Dado_Cancelar_Realizado_Os_Boletos_Das_Guias_Do_Título_Devem_Ser_Cancelados()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaCancelamentoComTituloFinanceiro();

            recuperacaoCredito.Cancelar(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.Titulo.Guias.All(g => g.Boleto.SituacaoValorID == ESituacaoBoleto.CANCELADO));
        }

        [Test]
        public void Dado_Cancelar_Realizado_As_Anuidades_Do_Profissional_Devem_Ser_Ativadas()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaCancelamento();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;
            var anuidadeProfissional = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComSituacao(ESituacaoAnuidade.EM_RECUPERAÇÃO_DE_CRÉDITO)
                .Criar();
            var anuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComAnuidadeProfissional(anuidadeProfissional)
                .Criar();
            recuperacaoCredito.Anuidades.Add(anuidade);

            recuperacaoCredito.Cancelar(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.Anuidades.All(a => a.AnuidadeProfissional.SituacaoValorID == ESituacaoAnuidade.ATIVA));
        }

        [Test]
        public void Dado_Cancelar_Realizado_As_Parcelas_Das_Anuidades_Do_Profissional_Devem_Ser_Ativadas()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaCancelamento();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;
            var anuidadeProfissional = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComSituacao(ESituacaoAnuidade.EM_RECUPERAÇÃO_DE_CRÉDITO)
                .EmAberto(500, _dataLimiteDebito.Year)
                .Criar();
            anuidadeProfissional.ParcelasValidas.ToList().ForEach(p => p.SituacaoValorID = ESituacaoAnuidade.EM_RECUPERAÇÃO_DE_CRÉDITO);
            var anuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComAnuidadeProfissional(anuidadeProfissional)
                .Criar();
            recuperacaoCredito.Anuidades.Add(anuidade);

            recuperacaoCredito.Cancelar(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.Anuidades.All(a => a.AnuidadeProfissional.Parcelas.Any(p => p.SituacaoValorID == ESituacaoAnuidade.ATIVA)));
        }

        [Test]
        public void Dado_Cancelar_Realizado_As_Anuidades_Da_Empresa_Devem_Ser_Ativadas()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaCancelamento();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;
            var anuidadeEmpresa = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComSituacao(ESituacaoAnuidade.EM_RECUPERAÇÃO_DE_CRÉDITO)
                .Criar();
            var anuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComAnuidadeEmpresa(anuidadeEmpresa)
                .Criar();
            recuperacaoCredito.Anuidades.Add(anuidade);

            recuperacaoCredito.Cancelar(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.Anuidades.All(a => a.AnuidadeEmpresa.SituacaoValorID == ESituacaoAnuidade.ATIVA));
        }

        [Test]
        public void Dado_Cancelar_Realizado_As_Parcelas_Das_Anuidades_Da_Empresa_Devem_Ser_Ativadas()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaCancelamento();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;
            var anuidadeEmpresa = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComSituacao(ESituacaoAnuidade.EM_RECUPERAÇÃO_DE_CRÉDITO)
                .EmAberto(500, Today.Year)
                .Criar();
            anuidadeEmpresa.ParcelasAtivas.ToList().ForEach(p => p.SituacaoValorID = ESituacaoAnuidade.EM_RECUPERAÇÃO_DE_CRÉDITO);
            var anuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComAnuidadeEmpresa(anuidadeEmpresa)
                .Criar();
            recuperacaoCredito.Anuidades.Add(anuidade);

            recuperacaoCredito.Cancelar(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.Anuidades.All(a => a.AnuidadeEmpresa.Parcelas.Any(p => p.SituacaoValorID == ESituacaoAnuidade.ATIVA)));
        }

        private RecuperacaoCredito RecuperacaoCreditoValidaParaCancelamentoComTituloFinanceiro()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComDataVencimento(Today.AddDays(10))
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComDataVencimento(boleto.DataVencimento)
                .ComExercicio(Today.Year)
                .ComValor(100)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(10)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .AdicionarGuia(guia)
                .ComValor(guia.Valor)
                .ComSaldo(guia.Valor)
                .Criar();
            var recuperacaoCredito = RecuperacaoCreditoValidaParaCancelamento();
            recuperacaoCredito.Titulo = titulo;
            recuperacaoCredito.TituloID = titulo.TituloID;
            return recuperacaoCredito;
        }
        private RecuperacaoCredito RecuperacaoCreditoValidaParaCancelamento()
        {
            var parcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComValor(100)
                .Criar();
            var dividaAtiva = RecuperacaoCreditoDividaAtivaBuilder
                .CriarUmaNovaRecuperacaoCreditoDividaAtiva()
                .ComSituacao(ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA)
                .Criar();
            return RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.PENDENTE)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Dívida_Ativa)
                .AdicionarParcela(parcela)
                .AdicionarDividaAtiva(dividaAtiva)
                .Criar();
        }
    }
}