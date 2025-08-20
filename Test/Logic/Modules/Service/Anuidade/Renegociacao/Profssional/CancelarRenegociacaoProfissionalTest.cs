namespace Test.Logic.Modules.Service.Anuidade.Renegociacao.Profssional
{
    using Test.Logic.Builders.Anuidade.Cobranca;
    using Test.Logic.Builders.DividaAtiva;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Anuidade;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public class CancelarRenegociacaoProfissionalTest : BaseRenegociacaoProfissionalTest
    {
        [Test]
        public void Dado_Cancelar_Renegociação_Em_Que_O_Título_Financeiro_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var anuidade = AnuidadeProfissionalValidaParaCancelarRenegociacao();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var titulo = RenegociacaoAnuidadeService.CancelarRenegociacao(anuidade.Titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Renegociação_Em_Que_A_Anuidade_Não_Seja_De_Renegociação_Deve_Retornar_Quebra_De_Regra()
        {
            var anuidade = AnuidadeProfissionalValidaParaCancelarRenegociacao();
            anuidade.Titulo.TipoCriterioCobrancaID = (int)ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior;
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade.Titulo);

            var titulo = RenegociacaoAnuidadeService.CancelarRenegociacao(anuidade.Titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Renegociação_Em_Que_O_Título_Da_Anuidade_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var anuidade = AnuidadeProfissionalValidaParaCancelarRenegociacao();
            anuidade.Titulo.SituacaoValorID = ESituacaoTitulo.CANCELADO;
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade.Titulo);

            var titulo = RenegociacaoAnuidadeService.CancelarRenegociacao(anuidade.Titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }



        [Test]
        public void Ao_Cancelar_Renegociação_Em_Que_A_Mesma_Esteja_Na_Divida_Retornar_Quebra_De_Regra()
        {
            var anuidade = AnuidadeProfissionalValidaParaCancelarRenegociacao();
            ((ProfissionalSistema) anuidade.Titulo.Pessoa).AnuidadesProfissional.First().DividasAtiva.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(anuidade.Titulo.AnuidadesProfissionalAtivas.First().Ano)
                .ComDividaAtiva(DividaAtivaBuilder
                    .CriarUmaNovaDividaAtiva()
                    .ComSituacao(ESituacaoDividaAtiva.CDA_GERADA)
                    .Criar())
                .Criar());
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade.Titulo);

            var titulo = RenegociacaoAnuidadeService.CancelarRenegociacao(anuidade.Titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Cancelar_Renegociação_Em_Que_A_Mesma_Possua_Cobrança_De_Anuidade_Com_Situacao_Encaminhar_Para_Divida_Retornar_Quebra_De_Regra()
        {
            var anuidade = AnuidadeProfissionalValidaParaCancelarRenegociacao();
            ((ProfissionalSistema)anuidade.Titulo.Pessoa).AnuidadeCobrancas.Add(
                AnuidadeCobrancaBuilder.CriarUmaNovaAnuidadeCobranca()
                    .ComSituacaoValorID(ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                    .AdicionarExercicio(AnuidadeCobrancaExercicioBuilder
                        .CriarUmaNovaAnuidadeCobrancaExercicio()
                        .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                        .ComExercicio(anuidade.Ano)
                        .Criar())
                    .Criar());
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade.Titulo);

            var titulo = RenegociacaoAnuidadeService.CancelarRenegociacao(anuidade.Titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }



        [Test]
        public void Dado_Cancelar_Renegociação_Realizada_As_Anuidades_Do_Título_Devem_Estar_Canceladas()
        {
            var anuidade = AnuidadeProfissionalValidaParaCancelarRenegociacao();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade.Titulo);

            var titulo = RenegociacaoAnuidadeService.CancelarRenegociacao(anuidade.Titulo.TituloID, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.AnuidadesProfissional.All(a => a.SituacaoValorID == ESituacaoAnuidade.CANCELADA));
        }

        [Test]
        public void Dado_Cancelar_Renegociação_Realizada_Os_Títulos_De_Origem_Devem_Estar_Ativos()
        {
            var anuidade = AnuidadeProfissionalValidaParaCancelarRenegociacao();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade.Titulo);

            var titulo = RenegociacaoAnuidadeService.CancelarRenegociacao(anuidade.Titulo.TituloID, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.TodosOsTitulosDeOrigemEstaoComASituacao(ESituacaoTitulo.ATIVO));
        }

        [Test]
        public void Dado_Cancelar_Renegociação_Realizada_O_Título_Deve_Estar_Cancelado()
        {
            var anuidade = AnuidadeProfissionalValidaParaCancelarRenegociacao();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade.Titulo);

            var titulo = RenegociacaoAnuidadeService.CancelarRenegociacao(anuidade.Titulo.TituloID, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoTitulo.CANCELADO, titulo.SituacaoValorID);
        }

        [Test]
        public void Dado_Cancelar_Renegociação_Realizada_As_Guias_Do_Título_Devem_Estar_Canceladas()
        {
            var anuidade = AnuidadeProfissionalValidaParaCancelarRenegociacao();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade.Titulo);

            var titulo = RenegociacaoAnuidadeService.CancelarRenegociacao(anuidade.Titulo.TituloID, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(guia => guia.SituacaoValorID == ESituacaoGuia.CANCELADO));
        }

        [Test]
        public void Dado_Cancelar_Renegociação_Realizada_Os_Boletos_Das_Guias_Devem_Estar_Cancelados()
        {
            var anuidade = AnuidadeProfissionalValidaParaCancelarRenegociacao();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade.Titulo);

            var titulo = RenegociacaoAnuidadeService.CancelarRenegociacao(anuidade.Titulo.TituloID, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(guia => guia.Boleto.SituacaoValorID == ESituacaoBoleto.CANCELADO));
        }

        [Test]
        public void Dado_Cancelar_Renegociação_Realizada_Os_Títulos_De_Origem_Devem_Possuir_Anuidades_Ativas_Validas()
        {
            var anuidade = AnuidadeProfissionalValidaParaCancelarRenegociacao();
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade.Titulo);

            var titulo = RenegociacaoAnuidadeService.CancelarRenegociacao(anuidade.Titulo.TituloID, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.TitulosOrigem.All(t => t.AnuidadesProfissionalAtivas.Any(a => a.Ano == t.ObterExercicioDaDataDeVencimentoDoTitulo())));
        }

        [Test]
        public void Dado_Cancelar_Renegociação_Realizada_Em_Que_A_Mesma_Possua_Primeira_Anuidade_Emitida_Em_Janeiro_O_Título_De_Origem_Da_Primeira_Anuidade_Deve_Possuir_Anuidade_Ativa_Valida()
        {
            var anuidade = AnuidadeProfissionalValidaParaCancelarRenegociacao();
            const ETipoAnuidade tipoAnuidade = ETipoAnuidade.Primeira_Anuidade;
            const int quantidadeDeDuodecimos = 12;
            var dataDaSolicitacao = new DateTime(anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().Ano, (int)EMes.JANEIRO, 1);
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().TipoAnuidadeValorID = tipoAnuidade;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().QuantidadeDuodecimo = quantidadeDeDuodecimos;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().DataSolicitacao = dataDaSolicitacao;
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade.Titulo);

            var titulo = RenegociacaoAnuidadeService.CancelarRenegociacao(anuidade.Titulo.TituloID, UsuarioLogado);

            var tituloOrigem = titulo.TitulosOrigem.First(t => titulo.AnuidadesProfissional.Any(a => a.TipoAnuidadeValorID == tipoAnuidade && a.Ano == t.ObterExercicioDaDataDeVencimentoDoTitulo()));
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(tituloOrigem.AnuidadesProfissionalAtivas.Any(a => a.Ano == tituloOrigem.ObterExercicioDaDataDeVencimentoDoTitulo() && a.QuantidadeDuodecimo == quantidadeDeDuodecimos && a.DataSolicitacao == dataDaSolicitacao));
        }

        [Test]
        public void Dado_Cancelar_Renegociação_Realizada_Em_Que_A_Mesma_Possua_Primeira_Anuidade_Emitida_Em_Fevereiro_O_Título_De_Origem_Da_Primeira_Anuidade_Deve_Possuir_Anuidade_Ativa_Valida()
        {
            var anuidade = AnuidadeProfissionalValidaParaCancelarRenegociacao();
            const ETipoAnuidade tipoAnuidade = ETipoAnuidade.Primeira_Anuidade;
            const int quantidadeDeDuodecimos = 11;
            var dataDaSolicitacao = new DateTime(anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().Ano, (int)EMes.FEVEREIRO, 1);
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().TipoAnuidadeValorID = tipoAnuidade;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().QuantidadeDuodecimo = quantidadeDeDuodecimos;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().DataSolicitacao = dataDaSolicitacao;
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade.Titulo);

            var titulo = RenegociacaoAnuidadeService.CancelarRenegociacao(anuidade.Titulo.TituloID, UsuarioLogado);

            var tituloOrigem = titulo.TitulosOrigem.First(t => titulo.AnuidadesProfissional.Any(a => a.TipoAnuidadeValorID == tipoAnuidade && a.Ano == t.ObterExercicioDaDataDeVencimentoDoTitulo()));
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(tituloOrigem.AnuidadesProfissionalAtivas.Any(a => a.Ano == tituloOrigem.ObterExercicioDaDataDeVencimentoDoTitulo() && a.QuantidadeDuodecimo == quantidadeDeDuodecimos && a.DataSolicitacao == dataDaSolicitacao));
        }

        [Test]
        public void Dado_Cancelar_Renegociação_Realizada_Em_Que_A_Mesma_Possua_Primeira_Anuidade_Emitida_Em_Março_O_Título_De_Origem_Da_Primeira_Anuidade_Deve_Possuir_Anuidade_Ativa_Valida()
        {
            var anuidade = AnuidadeProfissionalValidaParaCancelarRenegociacao();
            const ETipoAnuidade tipoAnuidade = ETipoAnuidade.Primeira_Anuidade;
            const int quantidadeDeDuodecimos = 10;
            var dataDaSolicitacao = new DateTime(anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().Ano, (int)EMes.MARÇO, 1);
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().TipoAnuidadeValorID = tipoAnuidade;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().QuantidadeDuodecimo = quantidadeDeDuodecimos;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().DataSolicitacao = dataDaSolicitacao;
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade.Titulo);

            var titulo = RenegociacaoAnuidadeService.CancelarRenegociacao(anuidade.Titulo.TituloID, UsuarioLogado);

            var tituloOrigem = titulo.TitulosOrigem.First(t => titulo.AnuidadesProfissional.Any(a => a.TipoAnuidadeValorID == tipoAnuidade && a.Ano == t.ObterExercicioDaDataDeVencimentoDoTitulo()));
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(tituloOrigem.AnuidadesProfissionalAtivas.Any(a => a.Ano == tituloOrigem.ObterExercicioDaDataDeVencimentoDoTitulo() && a.QuantidadeDuodecimo == quantidadeDeDuodecimos && a.DataSolicitacao == dataDaSolicitacao));
        }

        [Test]
        public void Dado_Cancelar_Renegociação_Realizada_Em_Que_A_Mesma_Possua_Primeira_Anuidade_Emitida_Em_Abril_O_Título_De_Origem_Da_Primeira_Anuidade_Deve_Possuir_Anuidade_Ativa_Valida()
        {
            var anuidade = AnuidadeProfissionalValidaParaCancelarRenegociacao();
            const ETipoAnuidade tipoAnuidade = ETipoAnuidade.Primeira_Anuidade;
            const int quantidadeDeDuodecimos = 9;
            var dataDaSolicitacao = new DateTime(anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().Ano, (int)EMes.ABRIL, 1);
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().TipoAnuidadeValorID = tipoAnuidade;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().QuantidadeDuodecimo = quantidadeDeDuodecimos;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().DataSolicitacao = dataDaSolicitacao;
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade.Titulo);

            var titulo = RenegociacaoAnuidadeService.CancelarRenegociacao(anuidade.Titulo.TituloID, UsuarioLogado);

            var tituloOrigem = titulo.TitulosOrigem.First(t => titulo.AnuidadesProfissional.Any(a => a.TipoAnuidadeValorID == tipoAnuidade && a.Ano == t.ObterExercicioDaDataDeVencimentoDoTitulo()));
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(tituloOrigem.AnuidadesProfissionalAtivas.Any(a => a.Ano == tituloOrigem.ObterExercicioDaDataDeVencimentoDoTitulo() && a.QuantidadeDuodecimo == quantidadeDeDuodecimos && a.DataSolicitacao == dataDaSolicitacao));
        }

        [Test]
        public void Dado_Cancelar_Renegociação_Realizada_Em_Que_A_Mesma_Possua_Primeira_Anuidade_Emitida_Em_Maio_O_Título_De_Origem_Da_Primeira_Anuidade_Deve_Possuir_Anuidade_Ativa_Valida()
        {
            var anuidade = AnuidadeProfissionalValidaParaCancelarRenegociacao();
            const ETipoAnuidade tipoAnuidade = ETipoAnuidade.Primeira_Anuidade;
            const int quantidadeDeDuodecimos = 8;
            var dataDaSolicitacao = new DateTime(anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().Ano, (int)EMes.MAIO, 1);
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().TipoAnuidadeValorID = tipoAnuidade;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().QuantidadeDuodecimo = quantidadeDeDuodecimos;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().DataSolicitacao = dataDaSolicitacao;
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade.Titulo);

            var titulo = RenegociacaoAnuidadeService.CancelarRenegociacao(anuidade.Titulo.TituloID, UsuarioLogado);

            var tituloOrigem = titulo.TitulosOrigem.First(t => titulo.AnuidadesProfissional.Any(a => a.TipoAnuidadeValorID == tipoAnuidade && a.Ano == t.ObterExercicioDaDataDeVencimentoDoTitulo()));
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(tituloOrigem.AnuidadesProfissionalAtivas.Any(a => a.Ano == tituloOrigem.ObterExercicioDaDataDeVencimentoDoTitulo() && a.QuantidadeDuodecimo == quantidadeDeDuodecimos && a.DataSolicitacao == dataDaSolicitacao));
        }

        [Test]
        public void Dado_Cancelar_Renegociação_Realizada_Em_Que_A_Mesma_Possua_Primeira_Anuidade_Emitida_Em_Junho_O_Título_De_Origem_Da_Primeira_Anuidade_Deve_Possuir_Anuidade_Ativa_Valida()
        {
            var anuidade = AnuidadeProfissionalValidaParaCancelarRenegociacao();
            const ETipoAnuidade tipoAnuidade = ETipoAnuidade.Primeira_Anuidade;
            const int quantidadeDeDuodecimos = 7;
            var dataDaSolicitacao = new DateTime(anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().Ano, (int)EMes.JUNHO, 1);
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().TipoAnuidadeValorID = tipoAnuidade;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().QuantidadeDuodecimo = quantidadeDeDuodecimos;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().DataSolicitacao = dataDaSolicitacao;
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade.Titulo);

            var titulo = RenegociacaoAnuidadeService.CancelarRenegociacao(anuidade.Titulo.TituloID, UsuarioLogado);

            var tituloOrigem = titulo.TitulosOrigem.First(t => titulo.AnuidadesProfissional.Any(a => a.TipoAnuidadeValorID == tipoAnuidade && a.Ano == t.ObterExercicioDaDataDeVencimentoDoTitulo()));
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(tituloOrigem.AnuidadesProfissionalAtivas.Any(a => a.Ano == tituloOrigem.ObterExercicioDaDataDeVencimentoDoTitulo() && a.QuantidadeDuodecimo == quantidadeDeDuodecimos && a.DataSolicitacao == dataDaSolicitacao));
        }

        [Test]
        public void Dado_Cancelar_Renegociação_Realizada_Em_Que_A_Mesma_Possua_Primeira_Anuidade_Emitida_Em_Julho_O_Título_De_Origem_Da_Primeira_Anuidade_Deve_Possuir_Anuidade_Ativa_Valida()
        {
            var anuidade = AnuidadeProfissionalValidaParaCancelarRenegociacao();
            const ETipoAnuidade tipoAnuidade = ETipoAnuidade.Primeira_Anuidade;
            const int quantidadeDeDuodecimos = 6;
            var dataDaSolicitacao = new DateTime(anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().Ano, (int)EMes.JULHO, 1);
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().TipoAnuidadeValorID = tipoAnuidade;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().QuantidadeDuodecimo = quantidadeDeDuodecimos;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().DataSolicitacao = dataDaSolicitacao;
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade.Titulo);

            var titulo = RenegociacaoAnuidadeService.CancelarRenegociacao(anuidade.Titulo.TituloID, UsuarioLogado);

            var tituloOrigem = titulo.TitulosOrigem.First(t => titulo.AnuidadesProfissional.Any(a => a.TipoAnuidadeValorID == tipoAnuidade && a.Ano == t.ObterExercicioDaDataDeVencimentoDoTitulo()));
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(tituloOrigem.AnuidadesProfissionalAtivas.Any(a => a.Ano == tituloOrigem.ObterExercicioDaDataDeVencimentoDoTitulo() && a.QuantidadeDuodecimo == quantidadeDeDuodecimos && a.DataSolicitacao == dataDaSolicitacao));
        }

        [Test]
        public void Dado_Cancelar_Renegociação_Realizada_Em_Que_A_Mesma_Possua_Primeira_Anuidade_Emitida_Em_Agosto_O_Título_De_Origem_Da_Primeira_Anuidade_Deve_Possuir_Anuidade_Ativa_Valida()
        {
            var anuidade = AnuidadeProfissionalValidaParaCancelarRenegociacao();
            const ETipoAnuidade tipoAnuidade = ETipoAnuidade.Primeira_Anuidade;
            const int quantidadeDeDuodecimos = 5;
            var dataDaSolicitacao = new DateTime(anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().Ano, (int)EMes.AGOSTO, 1);
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().TipoAnuidadeValorID = tipoAnuidade;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().QuantidadeDuodecimo = quantidadeDeDuodecimos;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().DataSolicitacao = dataDaSolicitacao;
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade.Titulo);

            var titulo = RenegociacaoAnuidadeService.CancelarRenegociacao(anuidade.Titulo.TituloID, UsuarioLogado);

            var tituloOrigem = titulo.TitulosOrigem.First(t => titulo.AnuidadesProfissional.Any(a => a.TipoAnuidadeValorID == tipoAnuidade && a.Ano == t.ObterExercicioDaDataDeVencimentoDoTitulo()));
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(tituloOrigem.AnuidadesProfissionalAtivas.Any(a => a.Ano == tituloOrigem.ObterExercicioDaDataDeVencimentoDoTitulo() && a.QuantidadeDuodecimo == quantidadeDeDuodecimos && a.DataSolicitacao == dataDaSolicitacao));
        }

        [Test]
        public void Dado_Cancelar_Renegociação_Realizada_Em_Que_A_Mesma_Possua_Primeira_Anuidade_Emitida_Em_Setembro_O_Título_De_Origem_Da_Primeira_Anuidade_Deve_Possuir_Anuidade_Ativa_Valida()
        {
            var anuidade = AnuidadeProfissionalValidaParaCancelarRenegociacao();
            const ETipoAnuidade tipoAnuidade = ETipoAnuidade.Primeira_Anuidade;
            const int quantidadeDeDuodecimos = 4;
            var dataDaSolicitacao = new DateTime(anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().Ano, (int)EMes.SETEMBRO, 1);
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().TipoAnuidadeValorID = tipoAnuidade;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().QuantidadeDuodecimo = quantidadeDeDuodecimos;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().DataSolicitacao = dataDaSolicitacao;
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade.Titulo);

            var titulo = RenegociacaoAnuidadeService.CancelarRenegociacao(anuidade.Titulo.TituloID, UsuarioLogado);

            var tituloOrigem = titulo.TitulosOrigem.First(t => titulo.AnuidadesProfissional.Any(a => a.TipoAnuidadeValorID == tipoAnuidade && a.Ano == t.ObterExercicioDaDataDeVencimentoDoTitulo()));
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(tituloOrigem.AnuidadesProfissionalAtivas.Any(a => a.Ano == tituloOrigem.ObterExercicioDaDataDeVencimentoDoTitulo() && a.QuantidadeDuodecimo == quantidadeDeDuodecimos && a.DataSolicitacao == dataDaSolicitacao));
        }

        [Test]
        public void Dado_Cancelar_Renegociação_Realizada_Em_Que_A_Mesma_Possua_Primeira_Anuidade_Emitida_Em_Outubro_O_Título_De_Origem_Da_Primeira_Anuidade_Deve_Possuir_Anuidade_Ativa_Valida()
        {
            var anuidade = AnuidadeProfissionalValidaParaCancelarRenegociacao();
            const ETipoAnuidade tipoAnuidade = ETipoAnuidade.Primeira_Anuidade;
            const int quantidadeDeDuodecimos = 3;
            var dataDaSolicitacao = new DateTime(anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().Ano, (int)EMes.OUTUBRO, 1);
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().TipoAnuidadeValorID = tipoAnuidade;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().QuantidadeDuodecimo = quantidadeDeDuodecimos;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().DataSolicitacao = dataDaSolicitacao;
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade.Titulo);

            var titulo = RenegociacaoAnuidadeService.CancelarRenegociacao(anuidade.Titulo.TituloID, UsuarioLogado);

            var tituloOrigem = titulo.TitulosOrigem.First(t => titulo.AnuidadesProfissional.Any(a => a.TipoAnuidadeValorID == tipoAnuidade && a.Ano == t.ObterExercicioDaDataDeVencimentoDoTitulo()));
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(tituloOrigem.AnuidadesProfissionalAtivas.Any(a => a.Ano == tituloOrigem.ObterExercicioDaDataDeVencimentoDoTitulo() && a.QuantidadeDuodecimo == quantidadeDeDuodecimos && a.DataSolicitacao == dataDaSolicitacao));
        }

        [Test]
        public void Dado_Cancelar_Renegociação_Realizada_Em_Que_A_Mesma_Possua_Primeira_Anuidade_Emitida_Em_Novembro_O_Título_De_Origem_Da_Primeira_Anuidade_Deve_Possuir_Anuidade_Ativa_Valida()
        {
            var anuidade = AnuidadeProfissionalValidaParaCancelarRenegociacao();
            const ETipoAnuidade tipoAnuidade = ETipoAnuidade.Primeira_Anuidade;
            const int quantidadeDeDuodecimos = 2;
            var dataDaSolicitacao = new DateTime(anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().Ano, (int)EMes.NOVEMBRO, 1);
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().TipoAnuidadeValorID = tipoAnuidade;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().QuantidadeDuodecimo = quantidadeDeDuodecimos;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().DataSolicitacao = dataDaSolicitacao;
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade.Titulo);

            var titulo = RenegociacaoAnuidadeService.CancelarRenegociacao(anuidade.Titulo.TituloID, UsuarioLogado);

            var tituloOrigem = titulo.TitulosOrigem.First(t => titulo.AnuidadesProfissional.Any(a => a.TipoAnuidadeValorID == tipoAnuidade && a.Ano == t.ObterExercicioDaDataDeVencimentoDoTitulo()));
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(tituloOrigem.AnuidadesProfissionalAtivas.Any(a => a.Ano == tituloOrigem.ObterExercicioDaDataDeVencimentoDoTitulo() && a.QuantidadeDuodecimo == quantidadeDeDuodecimos && a.DataSolicitacao == dataDaSolicitacao));
        }

        [Test]
        public void Dado_Cancelar_Renegociação_Realizada_Em_Que_A_Mesma_Possua_Primeira_Anuidade_Emitida_Em_Dezembro_O_Título_De_Origem_Da_Primeira_Anuidade_Deve_Possuir_Anuidade_Ativa_Valida()
        {
            var anuidade = AnuidadeProfissionalValidaParaCancelarRenegociacao();
            const ETipoAnuidade tipoAnuidade = ETipoAnuidade.Primeira_Anuidade;
            const int quantidadeDeDuodecimos = 1;
            var dataDaSolicitacao = new DateTime(anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().Ano, (int)EMes.DEZEMBRO, 1);
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().TipoAnuidadeValorID = tipoAnuidade;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().QuantidadeDuodecimo = quantidadeDeDuodecimos;
            anuidade.Titulo.AnuidadesProfissionalAtivas.OrderBy(a => a.Ano).First().DataSolicitacao = dataDaSolicitacao;
            RepositorioTituloFinanceiro.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidade.Titulo);

            var titulo = RenegociacaoAnuidadeService.CancelarRenegociacao(anuidade.Titulo.TituloID, UsuarioLogado);

            var tituloOrigem = titulo.TitulosOrigem.First(t => titulo.AnuidadesProfissional.Any(a => a.TipoAnuidadeValorID == tipoAnuidade && a.Ano == t.ObterExercicioDaDataDeVencimentoDoTitulo()));
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(tituloOrigem.AnuidadesProfissionalAtivas.Any(a => a.Ano == tituloOrigem.ObterExercicioDaDataDeVencimentoDoTitulo() && a.QuantidadeDuodecimo == quantidadeDeDuodecimos && a.DataSolicitacao == dataDaSolicitacao));
        }

        private AnuidadeProfissional AnuidadeProfissionalValidaParaCancelarRenegociacao()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .Criar();
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComProfissionalSistema(profissional)
                .ComAno(ExercicioCorrente)
                .DeRenegociacaoNivelSuperiorComDuasAnuidadesRenegociadas(ExercicioCorrente, ValorAnuidadeSuperior)
                .EmAberto(ValorAnuidadeSuperior, ExercicioCorrente)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            anuidade.Titulo.Pessoa = profissional;
            anuidade.Titulo.TitulosOrigem.ToList().ForEach(to => to.Pessoa = profissional);
            profissional.AnuidadesProfissional.Add(anuidade);

            return anuidade;
        }
    }
}