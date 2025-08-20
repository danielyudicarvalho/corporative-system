namespace Test.Logic.Modules.Domain.RecuperacaoCredito
{
    using Builders.Financeiro;
    using Builders.Financeiro.Anuidade.Empresa;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Builders.Processo.Administrativo;
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class RecuperacaoCreditoTest
    {
        [Test]
        public void Dado_Atualizar_Situação_Em_Que_A_Recuperação_De_Crédito_Não_Esteja_Aguardando_Assinatura_O_Campo_SituaçãoValorID_Não_Deve_Sofrer_Alteração()
        {
            var recuperacaoCredito = RecuperacaoCreditoAguardandoAssinatura();
            recuperacaoCredito.SituacaoValorID = ESituacaoRecuperacaoCredito.PENDENTE;
            var situacaoOriginal = recuperacaoCredito.SituacaoValorID;

            recuperacaoCredito.AtualizarSituacao(_usuarioLogado.UsuarioID);

            Assert.AreEqual(situacaoOriginal, recuperacaoCredito.SituacaoValorID);
        }

        [Test]
        public void Dado_Atualizar_Situação_Em_Que_O_Documento_Da_Recuperação_De_Crédito_Não_Esteja_Assinado_O_Campo_SituaçãoValorID_Não_Deve_Sofrer_Alteração()
        {
            var recuperacaoCredito = RecuperacaoCreditoAguardandoAssinatura();
            recuperacaoCredito.ProcessoAdmDocumento.AssinaturasAtivas.ToList().ForEach(assinatura => assinatura.DataAssinatura = null);
            var situacaoOriginal = recuperacaoCredito.SituacaoValorID;

            recuperacaoCredito.AtualizarSituacao(_usuarioLogado.UsuarioID);

            Assert.AreEqual(situacaoOriginal, recuperacaoCredito.SituacaoValorID);
        }

        [Test]
        public void Dado_Atualizar_Situação_Em_Que_A_Recuperação_De_Crédito_Seja_De_Anuidade_Profissional_A_Situação_Da_Anuidade_Deve_Ser_EM_RECUPERAÇÃO_DE_CRÉDITO()
        {
            var recuperacaoCredito = RecuperacaoCreditoAguardandoAssinatura();
            var anuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(Today.Year)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(500, Today.Year)
                .Criar();
            var recuperacaoAnuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComRecuperacaoCredito(recuperacaoCredito)
                .ComAnuidadeProfissional(anuidadeEmAberto)
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .Criar();
            anuidadeEmAberto.RecuperacoesCredito.Add(recuperacaoAnuidade);
            recuperacaoCredito.Anuidades.Add(recuperacaoAnuidade);
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;

            recuperacaoCredito.AtualizarSituacao(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.Anuidades.All(x => x.AnuidadeProfissional.SituacaoValorID == ESituacaoAnuidade.EM_RECUPERAÇÃO_DE_CRÉDITO));
        }

        [Test]
        public void Dado_Atualizar_Situação_Em_Que_A_Recuperação_De_Crédito_Seja_De_Anuidade_Empresa_A_Situação_Da_Anuidade_Deve_Ser_EM_RECUPERAÇÃO_DE_CRÉDITO()
        {
            var recuperacaoCredito = RecuperacaoCreditoAguardandoAssinatura();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            var anuidadeEmAberto = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComEmpresaSistemaID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(Today.Year)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTitulo(titulo)
                .EmAberto(500, Today.Year)
                .Criar();
            var recuperacaoAnuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComRecuperacaoCredito(recuperacaoCredito)
                .ComAnuidadeEmpresa(anuidadeEmAberto)
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .Criar();
            anuidadeEmAberto.RecuperacoesCredito.Add(recuperacaoAnuidade);
            recuperacaoCredito.Anuidades.Add(recuperacaoAnuidade);
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;

            recuperacaoCredito.AtualizarSituacao(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.Anuidades.All(x => x.AnuidadeEmpresa.SituacaoValorID == ESituacaoAnuidade.EM_RECUPERAÇÃO_DE_CRÉDITO));
        }

        [Test]
        public void Dado_Atualizar_Situação_Em_Que_A_Recuperação_De_Crédito_Seja_De_Anuidade_Profissional_A_Situação_Das_Parcelas_Em_Aberto_Da_Anuidade_Deve_Ser_Em_Recuperação_De_Crédito()
        {
            var recuperacaoCredito = RecuperacaoCreditoAguardandoAssinatura();
            var anuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(Today.Year)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(500, Today.Year)
                .Criar();
            var recuperacaoAnuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComRecuperacaoCredito(recuperacaoCredito)
                .ComAnuidadeProfissional(anuidadeEmAberto)
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .Criar();
            anuidadeEmAberto.RecuperacoesCredito.Add(recuperacaoAnuidade);
            recuperacaoCredito.Anuidades.Add(recuperacaoAnuidade);
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;

            recuperacaoCredito.AtualizarSituacao(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.Anuidades.All(x => x.AnuidadeProfissional.Parcelas.All(p => p.SituacaoValorID == ESituacaoAnuidade.EM_RECUPERAÇÃO_DE_CRÉDITO)));
        }

        [Test]
        public void Dado_Atualizar_Situação_Em_Que_A_Recuperação_De_Crédito_Seja_De_Anuidade_Empresa_A_Situação_Das_Parcelas_Em_Aberto_Da_Anuidade_Deve_Ser_Em_Recuperação_De_Crédito()
        {
            var recuperacaoCredito = RecuperacaoCreditoAguardandoAssinatura();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            var anuidadeEmAberto = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComEmpresaSistemaID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(Today.Year)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTitulo(titulo)
                .EmAberto(500, Today.Year)
                .Criar();
            var recuperacaoAnuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComRecuperacaoCredito(recuperacaoCredito)
                .ComAnuidadeEmpresa(anuidadeEmAberto)
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .Criar();
            anuidadeEmAberto.RecuperacoesCredito.Add(recuperacaoAnuidade);
            recuperacaoCredito.Anuidades.Add(recuperacaoAnuidade);
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;

            recuperacaoCredito.AtualizarSituacao(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.Anuidades.All(x => x.AnuidadeEmpresa.Parcelas.All(p => p.SituacaoValorID == ESituacaoAnuidade.EM_RECUPERAÇÃO_DE_CRÉDITO)));
        }

        [Test]
        public void Dado_Atualizar_Situação_Em_Que_A_Recuperação_De_Crédito_Seja_De_Anuidade_Empresa_O_Título_Deve_Ser_Cancelado()
        {
            var recuperacaoCredito = RecuperacaoCreditoAguardandoAssinatura();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            var anuidadeEmAberto = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComEmpresaSistemaID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(Today.Year)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(500, Today.Year)
                .ComTitulo(titulo)
                .Criar();
            var recuperacaoAnuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComRecuperacaoCredito(recuperacaoCredito)
                .ComAnuidadeEmpresa(anuidadeEmAberto)
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .Criar();
            anuidadeEmAberto.RecuperacoesCredito.Add(recuperacaoAnuidade);
            recuperacaoCredito.Anuidades.Add(recuperacaoAnuidade);
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;

            recuperacaoCredito.AtualizarSituacao(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.Anuidades.All(x => x.AnuidadeEmpresa.Titulo.SituacaoValorID == ESituacaoTitulo.CANCELADO));
        }

        [Test]
        public void Dado_Atualizar_Situação_Em_Que_A_Recuperação_De_Crédito_Seja_De_Anuidade_Profissional_O_Título_Deve_Ser_Cancelado()
        {
            var recuperacaoCredito = RecuperacaoCreditoAguardandoAssinatura();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            var anuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(Today.Year)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(500, Today.Year)
                .ComTitulo(titulo)
                .Criar();
            var recuperacaoAnuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComRecuperacaoCredito(recuperacaoCredito)
                .ComAnuidadeProfissional(anuidadeEmAberto)
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .Criar();
            anuidadeEmAberto.RecuperacoesCredito.Add(recuperacaoAnuidade);
            recuperacaoCredito.Anuidades.Add(recuperacaoAnuidade);
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;

            recuperacaoCredito.AtualizarSituacao(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.Anuidades.All(x => x.AnuidadeProfissional.Titulo.SituacaoValorID == ESituacaoTitulo.CANCELADO));
        }

        [Test]
        public void Dado_Atualizar_Situação_Em_Que_A_Situação_Da_Recuperação_De_Crédito_Seja_Aguardando_Assinatura_E_O_Documento_Da_Recuperação_De_Crédito_Esteja_Assinado_O_Campo_SituaçãoValorID_Deve_Ser_Ativa()
        {
            var recuperacaoCredito = RecuperacaoCreditoAguardandoAssinatura();

            recuperacaoCredito.AtualizarSituacao(_usuarioLogado.UsuarioID);

            Assert.AreEqual(ESituacaoRecuperacaoCredito.ATIVA, recuperacaoCredito.SituacaoValorID);
        }

        [Test]
        public void Dado_Atualizar_Situação_Em_Que_A_Situação_Da_Recuperação_De_Crédito_Seja_Aguardando_Assinatura_E_O_Documento_Da_Recuperação_De_Crédito_Esteja_Assinado_A_Última_Situação_Da_Lista_De_Situações_Deve_Ser_Ativa()
        {
            var recuperacaoCredito = RecuperacaoCreditoAguardandoAssinatura();

            recuperacaoCredito.AtualizarSituacao(_usuarioLogado.UsuarioID);

            Assert.AreEqual(ESituacaoRecuperacaoCredito.ATIVA, recuperacaoCredito.Situacoes.Last().SituacaoValorID);
        }

        [Test]
        public void Dado_Atualizar_Situação_Em_Que_A_Situação_Da_Recuperação_De_Crédito_Seja_Aguardando_Assinatura_E_O_Documento_Da_Recuperação_De_Crédito_Esteja_Assinado_A_Situação_Do_Pagamento_Deve_Ser_Em_Pagamento()
        {
            var recuperacaoCredito = RecuperacaoCreditoAguardandoAssinatura();

            recuperacaoCredito.AtualizarSituacao(_usuarioLogado.UsuarioID);

            Assert.AreEqual(ESituacaoPagamentoRecuperacaoCredito.EM_PAGAMENTO, recuperacaoCredito.SituacaoPagamentoValorID);
        }

        private RecuperacaoCredito RecuperacaoCreditoAguardandoAssinatura()
        {
            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComProcessoAdmControleAssinaturaID(Guid.NewGuid().GetHashCode())
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.LOGIN__SENHA)
                .ComDataAssinatura(Today)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(Guid.NewGuid().GetHashCode())
                .ComDataAssinatura(Today)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();
            return RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.AGUARDANDO_ASSINATURA)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Dívida_Ativa)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .Criar();
        }
    }
}