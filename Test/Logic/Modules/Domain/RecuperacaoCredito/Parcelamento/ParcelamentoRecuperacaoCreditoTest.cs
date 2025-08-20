namespace Test.Logic.Modules.Domain.RecuperacaoCredito
{
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaJuridica;
    using Builders.Financeiro;
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class RecuperacaoCreditoTest
    {
        private const int QuantidadeDeParcelas = 3;

        [Test]
        public void Dado_Verifica_Se_Pode_Salvar_Dados_Passo_3_Em_Que_A_Recuperação_De_Crédito_Não_Esteja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();
            recuperacaoCredito.SituacaoValorID = ESituacaoRecuperacaoCredito.CANCELADA;

            recuperacaoCredito.VerificaSePodeSalvarDadosDoPasso(EPassoRecuperacaoCredito.Passo_3________Parcelamento);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Salvar_Dados_Passo_3_Em_Que_O_Último_Passo_Da_Recuperação_De_Crédito_Não_Seja_Parcelamento_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();
            recuperacaoCredito.PassoValorID = EPassoRecuperacaoCredito.Passo_4________Assinatura;

            recuperacaoCredito.VerificaSePodeSalvarDadosDoPasso(EPassoRecuperacaoCredito.Passo_3________Parcelamento);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Em_Que_O_Último_Passo_Da_Recuperação_De_Crédito_Não_Seja_Parcelamento_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();
            recuperacaoCredito.PassoValorID = EPassoRecuperacaoCredito.Passo_4________Assinatura;

            recuperacaoCredito.SalvarDadosPasso3(TituloParcelado(QuantidadeDeParcelas, recuperacaoCredito.ValorDevido ?? 0, recuperacaoCredito.ValorTotalJuros ?? 0), _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Em_Que_A_Recuperação_De_Crédito_Não_Esteja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();
            recuperacaoCredito.SituacaoValorID = ESituacaoRecuperacaoCredito.CANCELADA;

            recuperacaoCredito.SalvarDadosPasso3(TituloParcelado(QuantidadeDeParcelas, recuperacaoCredito.ValorDevido ?? 0, recuperacaoCredito.ValorTotalJuros ?? 0), _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Em_Que_O_Devedor_Seja_Pessoa_Física_E_O_Valor_De_Cada_Parcela_Seja_Menor_Que_Cem_Reais_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();
            recuperacaoCredito.ValorDevido = 1500;
            var titulo = TituloParcelado(recuperacaoCredito.Calendario.QuantidadeMaximaParcelas, recuperacaoCredito.ValorDevido ?? 0, recuperacaoCredito.ValorTotalJuros ?? 0);

            recuperacaoCredito.SalvarDadosPasso3(titulo, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Em_Que_O_Devedor_Seja_Pessoa_Jurídica_E_O_Valor_De_Cada_Parcela_Seja_Menor_Que_Cento_E_Cinquenta_Reais_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();
            var pessoaJuridica = PessoaJuridicaBuilder
               .CriarUmaNovaPessoaJuridica()
                .ComCnpj("99999999999999")
                .ComNome("Devedor Teste")
                .ComPessoaID(66)
                .ComEnderecoDeCorrespondecia()
                .Criar();
            recuperacaoCredito.ValorDevido = 3000;
            recuperacaoCredito.Pessoa = pessoaJuridica;
            var titulo = TituloParcelado(recuperacaoCredito.Calendario.QuantidadeMaximaParcelas, recuperacaoCredito.ValorDevido ?? 0, recuperacaoCredito.ValorTotalJuros ?? 0);

            recuperacaoCredito.SalvarDadosPasso3(titulo, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Em_Cota_Única_Em_Que_O_Devedor_Seja_Pessoa_Física_E_O_Valor_Da_Parcela_Seja_Menor_Que_Cem_Reais_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();
            recuperacaoCredito.ValorDevido = 99;
            var titulo = TituloParcelado(1, recuperacaoCredito.ValorDevido ?? 0, recuperacaoCredito.ValorTotalJuros ?? 0);

            recuperacaoCredito.SalvarDadosPasso3(titulo, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Em_Cota_Única_Em_Que_O_Devedor_Seja_Pessoa_Jurídica_E_O_Valor_Da_Parcela_Seja_Menor_Que_Cento_E_Cinquenta_Reais_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();
            var pessoaJuridica = PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComCnpj("99999999999999")
                .ComNome("Devedor Teste")
                .ComPessoaID(66)
                .ComEnderecoDeCorrespondecia()
                .Criar();
            recuperacaoCredito.ValorDevido = 149;
            recuperacaoCredito.Pessoa = pessoaJuridica;
            var titulo = TituloParcelado(1, recuperacaoCredito.ValorDevido ?? 0, recuperacaoCredito.ValorTotalJuros ?? 0);

            recuperacaoCredito.SalvarDadosPasso3(titulo, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_A_Recuperação_De_Crédito_Deve_Possuir_Parcelas_Ativas()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();

            recuperacaoCredito.SalvarDadosPasso3(TituloParcelado(QuantidadeDeParcelas, recuperacaoCredito.ValorDevido ?? 0, recuperacaoCredito.ValorTotalJuros ?? 0), _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ParcelasAtivas.Any());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_O_Total_De_Parcelas_Ativas_Deve_Ser_O_Total_De_Parcelas_Do_Título()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();
            var titulo = TituloParcelado(QuantidadeDeParcelas, recuperacaoCredito.ValorDevido ?? 0, recuperacaoCredito.ValorTotalJuros ?? 0);

            recuperacaoCredito.SalvarDadosPasso3(titulo, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ParcelasAtivas.Any());
            Assert.AreEqual(titulo.TotalParcelas, recuperacaoCredito.ParcelasAtivas.Count());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_Em_Que_O_Parcelamento_Seja_Realizado_Em_Uma_Vez_O_Valor_Da_Parcela_Deve_Ser_O_Valor_Devido_Mais_O_Valor_De_Juros_Subtraido_De_90_Por_Cento()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();
            var valorDevido = recuperacaoCredito.ValorDevido ?? 0;
            var valorJurosMora = recuperacaoCredito.ValorTotalJuros ?? 0;
            var valorParcela = decimal.Round(valorDevido + (valorJurosMora - valorJurosMora / 100 * RecuperacaoCredito.PorcetagemDescontoJurosMoraCotaUnica), 2);

            recuperacaoCredito.SalvarDadosPasso3(TituloParcelado(1, valorDevido, valorJurosMora), _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(valorParcela, recuperacaoCredito.ParcelasAtivas.First().Valor);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Uma_Recuperação_De_Crédito_Que_Seja_De_Anuidade_O_Campo_PorcentagemDescontoJuros_Não_Deve_Estar_Preenchido()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeValidaParaSalvarPasso3();

            recuperacaoCredito.SalvarDadosPasso3(TituloParcelado(QuantidadeDeParcelas, recuperacaoCredito.ValorDevido ?? 0, recuperacaoCredito.ValorTotalJuros ?? 0), _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.False(recuperacaoCredito.PorcentagemDescontoJuros.HasValue);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Um_Parcelamento_Que_Não_Possua_Juros_De_Mora_O_Campo_PorcentagemDescontoJuros_Não_Deve_Estar_Preenchido()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();
            recuperacaoCredito.ValorTotalJuros = null;

            recuperacaoCredito.SalvarDadosPasso3(TituloParcelado(1, recuperacaoCredito.ValorDevido ?? 0, recuperacaoCredito.ValorTotalJuros ?? 0), _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.False(recuperacaoCredito.PorcentagemDescontoJuros.HasValue);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_O_Campo_Titulo_Deve_Estar_Preenchido()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();

            recuperacaoCredito.SalvarDadosPasso3(TituloParcelado(1, recuperacaoCredito.ValorDevido ?? 0, recuperacaoCredito.ValorTotalJuros ?? 0), _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, recuperacaoCredito.Titulo);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Um_Parcelamento_Em_Conta_Única_O_Campo_PorcentagemDescontoJuros_Deve_Estar_Preenchido_E_Deve_Corresponder_A_90_Por_Cento()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();
            var titulo = TituloParcelado(1, recuperacaoCredito.ValorDevido ?? 0, recuperacaoCredito.ValorTotalJuros ?? 0);

            recuperacaoCredito.SalvarDadosPasso3(titulo, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.PorcentagemDescontoJuros.HasValue);
            Assert.AreEqual(RecuperacaoCredito.PorcetagemDescontoJurosMoraCotaUnica, recuperacaoCredito.PorcentagemDescontoJuros);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Um_Parcelamento_Em_Até_6_Vezes_O_Campo_PorcentagemDescontoJuros_Deve_Estar_Preenchido_E_Deve_Corresponder_A_60_Por_Cento()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();
            var titulo = TituloParcelado(6, recuperacaoCredito.ValorDevido ?? 0, recuperacaoCredito.ValorTotalJuros ?? 0);

            recuperacaoCredito.SalvarDadosPasso3(titulo, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.PorcentagemDescontoJuros.HasValue);
            Assert.AreEqual(RecuperacaoCredito.PorcetagemDescontoJurosMoraEmAte6X, recuperacaoCredito.PorcentagemDescontoJuros);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Um_Parcelamento_Em_Até_12_Vezes_O_Campo_PorcentagemDescontoJuros_Deve_Estar_Preenchido_E_Deve_Corresponder_A_40_Por_Cento()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();
            var titulo = TituloParcelado(7, recuperacaoCredito.ValorDevido ?? 0, recuperacaoCredito.ValorTotalJuros ?? 0);

            recuperacaoCredito.SalvarDadosPasso3(titulo, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.PorcentagemDescontoJuros.HasValue);
            Assert.AreEqual(RecuperacaoCredito.PorcetagemDescontoJurosMoraEmAte12X, recuperacaoCredito.PorcentagemDescontoJuros);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Um_Parcelamento_Em_Até_24_Vezes_O_Campo_PorcentagemDescontoJuros_Deve_Estar_Preenchido_E_Deve_Corresponder_A_30_Por_Cento()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();
            var titulo = TituloParcelado(13, recuperacaoCredito.ValorDevido ?? 0, recuperacaoCredito.ValorTotalJuros ?? 0);

            recuperacaoCredito.SalvarDadosPasso3(titulo, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.PorcentagemDescontoJuros.HasValue);
            Assert.AreEqual(RecuperacaoCredito.PorcetagemDescontoJurosMoraEmAte24X, recuperacaoCredito.PorcentagemDescontoJuros);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_O_Valor_De_Cada_Parcela_Deve_Corresponder_A_Somatória_Das_Guias()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();
            var titulo = TituloParcelado(QuantidadeDeParcelas, recuperacaoCredito.ValorDevido ?? 0, recuperacaoCredito.ValorTotalJuros ?? 0);

            recuperacaoCredito.SalvarDadosPasso3(titulo, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ParcelasAtivas.All(p => p.Valor == p.Guias.Sum(g => g.Valor - (g.ValorDesconto ?? 0))));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_A_Data_De_Vencimento_De_Cada_Parcela_Deve_Corresponder_A_Data_De_Vencimento_Da_Guia()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();
            var titulo = TituloParcelado(QuantidadeDeParcelas, recuperacaoCredito.ValorDevido ?? 0, recuperacaoCredito.ValorTotalJuros ?? 0);

            recuperacaoCredito.SalvarDadosPasso3(titulo, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ParcelasAtivas.All(p => p.DataVencimento == p.Guias.First().DataVencimento));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_O_Campo_TotalParcelas_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Total_De_Parcelas_Do_Título()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();
            var titulo = TituloParcelado(QuantidadeDeParcelas, recuperacaoCredito.ValorDevido ?? 0, recuperacaoCredito.ValorTotalJuros ?? 0);

            recuperacaoCredito.SalvarDadosPasso3(titulo, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.TotalParcelas.HasValue);
            Assert.AreEqual(titulo.TotalParcelas, recuperacaoCredito.TotalParcelas);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_O_Campo_ValorTotalDevido_Deve_Estar_Preenchido_E_Deve_Corresponder_A_Soma_Do_Valor_Devido_Com_O_Valor_Total_De_Juros()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();
            var titulo = TituloParcelado(QuantidadeDeParcelas, recuperacaoCredito.ValorDevido ?? 0, recuperacaoCredito.ValorTotalJuros ?? 0);
            var valorEsperado = decimal.Round((recuperacaoCredito.ValorDevido ?? 0) + (recuperacaoCredito.ValorTotalJuros ?? 0), 2);

            recuperacaoCredito.SalvarDadosPasso3(titulo, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ValorTotalDevido.HasValue);
            Assert.AreEqual(valorEsperado, recuperacaoCredito.ValorTotalDevido);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_O_Campo_ValorTotalJurosComDesconto_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Valor_Total_De_Juros_Descontando_A_Portencagem()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();
            var titulo = TituloParcelado(QuantidadeDeParcelas, recuperacaoCredito.ValorDevido ?? 0, recuperacaoCredito.ValorTotalJuros ?? 0);
            var valorEsperado = decimal.Round((recuperacaoCredito.ValorTotalJuros ?? 0) - ((recuperacaoCredito.ValorTotalJuros ?? 0) / 100 * new RecuperacaoCredito().ObterPorcetagemDescontoJurosMoraPorQuantidadeDeParcelas(QuantidadeDeParcelas)), 2);

            recuperacaoCredito.SalvarDadosPasso3(titulo, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ValorTotalJurosComDesconto.HasValue);
            Assert.AreEqual(valorEsperado, recuperacaoCredito.ValorTotalJurosComDesconto);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_O_Campo_ValorTotalDevidoComDesconto_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_ValorTotalDevido_Menos_O_Valor_Total_De_Juros_Descontando_A_Portencagem()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();
            var titulo = TituloParcelado(QuantidadeDeParcelas, recuperacaoCredito.ValorDevido ?? 0, recuperacaoCredito.ValorTotalJuros ?? 0);
            recuperacaoCredito.ValorTotalJurosComDesconto = decimal.Round((recuperacaoCredito.ValorTotalJuros ?? 0) - ((recuperacaoCredito.ValorTotalJuros ?? 0) / 100 * new RecuperacaoCredito().ObterPorcetagemDescontoJurosMoraPorQuantidadeDeParcelas(QuantidadeDeParcelas)), 2);
            var valorEsperado = decimal.Round((recuperacaoCredito.ValorDevido ?? 0) + (recuperacaoCredito.ValorTotalJurosComDesconto ?? 0), 2);

            recuperacaoCredito.SalvarDadosPasso3(titulo, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ValorTotalDevidoComDesconto.HasValue);
            Assert.AreEqual(valorEsperado, recuperacaoCredito.ValorTotalDevidoComDesconto);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_O_Campo_PassoValorID_Deve_Ser_O_Passo_4_Assinatura()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();

            recuperacaoCredito.SalvarDadosPasso3(TituloParcelado(QuantidadeDeParcelas, recuperacaoCredito.ValorDevido ?? 0, recuperacaoCredito.ValorTotalJuros ?? 0), _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(EPassoRecuperacaoCredito.Passo_4________Assinatura, recuperacaoCredito.PassoValorID);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_Os_Campos_UsuarioAtualizacaoID_E_DataAtualizacao_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();

            recuperacaoCredito.SalvarDadosPasso3(TituloParcelado(QuantidadeDeParcelas, recuperacaoCredito.ValorDevido ?? 0, recuperacaoCredito.ValorTotalJuros ?? 0), _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.UsuarioAtualizacaoID.HasValue);
            Assert.True(recuperacaoCredito.DataAtualizacao.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, recuperacaoCredito.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, recuperacaoCredito.DataAtualizacao.Value.Date);
        }

        private RecuperacaoCredito RecuperacaoCreditoAnuidadeValidaParaSalvarPasso3()
        {
            var anuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComRecuperacaoCreditoAnuidadeID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComValorDevido(600)
                .ComValorMulta(120)
                .Criar();
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso3();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;
            recuperacaoCredito.Anuidades.Add(anuidade);
            return recuperacaoCredito;
        }
        private RecuperacaoCredito RecuperacaoCreditoValidaParaSalvarPasso3()
        {
            var calendario = RecuperacaoCreditoCalendarioBuilder
                .CriarUmaNovaRecuperacaoCreditoCalendarioBuilder()
                .ComDataLimiteDebito(_dataLimiteDebito)
                .ComQuantidadeMaximaParcelas(24)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("37794615879")
                .ComNome("Devedor Teste")
                .ComPessoaID(66)
                .ComEnderecoDeCorrespondecia()
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .ComUsuario()
                .Criar();
            return RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.PENDENTE)
                .ComPasso(EPassoRecuperacaoCredito.Passo_3________Parcelamento)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Dívida_Ativa)
                .ComRecuperacaoCreditoID(1)
                .ComRecuperacaoCreditoCalendario(calendario)
                .ComValorDevido(5000)
                .ComValorTotalJuros(100)
                .ComPessoa(pessoaFisica)
                .Criar();
        }
        private Titulo TituloParcelado(int quantidadeParcelas, decimal valorDevido, decimal valorJurosMora)
        {
            var valorTitulo = decimal.Round(valorDevido + valorJurosMora, 2);
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTotalDeParcelas(quantidadeParcelas)
                .ComValor(valorTitulo)
                .ComSaldo(valorTitulo)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();

            var valorDevidoParcela = decimal.Round(valorDevido / quantidadeParcelas, 2);
            var valorDescontoJurosMora = decimal.Round(valorJurosMora / 100 * new RecuperacaoCredito().ObterPorcetagemDescontoJurosMoraPorQuantidadeDeParcelas(quantidadeParcelas), 2);
            var valorJurosMoraParcela = decimal.Round(valorJurosMora / quantidadeParcelas, 2);
            var valorDescontoJurosMoraParcela = decimal.Round(valorDescontoJurosMora / quantidadeParcelas, 2);

            for (var numeroParcela = 1; numeroParcela <= quantidadeParcelas; numeroParcela++)
            {
                var guia = GuiaBuilder
                    .CriarUmaGuia()
                    .ComNumeroDeParcela(numeroParcela)
                    .ComValor(valorDevidoParcela)
                    .ComDataVencimento(Today.AddMonths(numeroParcela))
                    .ComSituacao(ESituacaoGuia.ATIVO)
                    .Criar();
                titulo.Guias.Add(guia);

                if (valorJurosMoraParcela <= 0) continue;

                var guiaJurosMora = GuiaBuilder
                    .CriarUmaGuia()
                    .ComNumeroDeParcela(numeroParcela)
                    .ComValor(valorJurosMoraParcela)
                    .ComValorDeDesconto(valorDescontoJurosMoraParcela)
                    .ComSituacao(ESituacaoGuia.ATIVO)
                    .ComDataVencimento(Today.AddMonths(numeroParcela))
                    .Criar();
                titulo.Guias.Add(guiaJurosMora);
            }

            return titulo;
        }
    }
}