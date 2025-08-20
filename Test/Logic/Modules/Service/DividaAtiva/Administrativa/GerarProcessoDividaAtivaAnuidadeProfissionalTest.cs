namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa
{
    using Builders.Administracao;
    using Builders.Anuidade.Cobranca;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Processo.Administrativo;
    using FluentDateTime;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Anuidade.Cobranca;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using Test.Logic.Builders.Financeiro;
    using Test.Logic.Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using static System.DateTime;

    [TestFixture]
    public partial class GerarProcessoDividaAtivaAnuidadeTest
    {
        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_Em_Que_A_Profissional_Tenha_Quitado_Ao_Menos_Um_Exercício_Em_Cobranca_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();
            foreach (var parcela in cobranca.ProfissionalSistema.AnuidadesProfissional.First().ParcelasValidas)
            {
                parcela.DataPagamento = Today;
                parcela.ValorPago = 1;
            }
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_Em_Que_A_Profissional_Não_Possua_Anuidade_Ativa_Para_O_Exercício_Informado_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();
            cobranca.ProfissionalSistema.AnuidadesProfissional.First().SituacaoValorID = ESituacaoAnuidade.CANCELADA;
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_Em_Que_A_Profissional_Possua_Restrição_Decisão_Judicial_Impede_Inscrição_Cobrança_Em_Dívida_Ativa_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();
            var restricao = RestricaoBuilder
                .CriarUmaNovaRestricao()
                .ComDataFinal(Today.AddYears(1))
                .ComDataInicio(Today.AddYears(-1))
                .ComRestricaoID(10)
                .ComSituacao(ESituacaoRestricao.ATIVO)
                .ComTipoRestricao(ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa)
                .Criar();
            cobranca.ProfissionalSistema.Restricoes.Add(restricao);
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_De_Profissional_A_Situação_Das_Guias_Sem_Pagamento_Deve_Ser_Cancelado()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();
            foreach (var anuidade in cobranca.ProfissionalSistema.AnuidadesProfissional)
            {
                anuidade.Titulo.Valor = 500;
                anuidade.Titulo.Saldo = 500;
            }
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Anuidades.Any(x => x.AnuidadeProfissional.Titulo.Guias.All(t => t.SituacaoValorID == ESituacaoGuia.CANCELADO)));
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_De_Profissional_Parcelada_Que_Exista_Segunda_Via_Emitida_E_Nao_Pago_O_Valor_Inscrito_Nao_Deve_Contemplar_As_Guias_De_Segunda_Via()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();

            var anuidade = cobranca.ProfissionalSistema.AnuidadesProfissionalValidas.First();

            anuidade.TotalParcelasPagas = 1;
            anuidade.TotalParcelas = 2;
            anuidade.Parcelas.First().DataPagamento = Today.AddHours(-5);
            anuidade.Parcelas.First().ValorPago = 300;
            anuidade.Parcelas.Add(AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComDataVencimento(new DateTime(anuidade.Ano, (int)EMes.FEVEREIRO, 1).LastDayOfMonth())
                .ComNumeroParcela(2)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar());


            anuidade.Titulo = ObterTitulo2Via(cobranca.ProfissionalSistema,anuidade.Ano);

            var valorEsperado = anuidade.Titulo.GuiasAtivas.Where(x=>x.AcrescimoDecrescimo == null && !x.PossuiBaixaComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)).Sum(x => x.Valor);
            var valorTotal  = anuidade.Titulo.GuiasAtivas.Where(x => x.AcrescimoDecrescimo == null).Sum(x => x.Valor);
            var valorpago = anuidade.Titulo.GuiasAtivas.Where(x => x.PossuiBaixaComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)).Sum(x => x.Valor);


            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Anuidades.Any(x => x.AnuidadeProfissional.Titulo.Guias.All(t => t.SituacaoValorID == ESituacaoGuia.CANCELADO)));
            Assert.AreEqual(valorEsperado, dividaAtiva.Anuidades.First(x => x.Exercicio == anuidade.Ano).ValorDevido);
            Assert.AreEqual(valorTotal, dividaAtiva.Anuidades.First(x => x.Exercicio == anuidade.Ano).ValorOriginal);
            Assert.AreEqual(valorpago, dividaAtiva.Anuidades.First(x => x.Exercicio == anuidade.Ano).ValorPago);

        }
        private AnuidadeCobranca AnuidadeCobrancaProfissionalValida()
        {
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComCpfCnpj("57987653772")
                .ComNome("Profissional")
                .ComPessoaID(105)
                .ComSituacao(ESituacao.ATIVO)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro(Today)
                .ComPessoaID(5)
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(interessado.PessoaID ?? 0)
                .ComNome(interessado.Nome)
                .ComCpf(interessado.CpfCnpj)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComDuasAnuidadesEmAberto(500, Today.Year - 1, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var atribuidoAoUsuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome(_usuarioLogado.Nome)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComServico(new Servico { ServicoID = (int)EServico.Processo_de_Cobrança_de_Anuidade, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Digital)
                .ComAreaAtual(areaAtual)
                .ComAreaOrigem(areaAtual)
                .AdicionarInteressado(interessado)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .ComAtribuidoAoUsuario(atribuidoAoUsuario)
                .ComUsuarioRecebimentoAtual(atribuidoAoUsuario)
                .Criar();
            var anuidadeCobrancaExercicio1 = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComAnuidadeCobrancaExercicioID(147)
                .ComAnuidadeCobrancaID(10)
                .ComExercicio(Today.Year - 2)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .Criar();
            var anuidadeCobrancaExercicio2 = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComAnuidadeCobrancaExercicioID(148)
                .ComAnuidadeCobrancaID(10)
                .ComExercicio(Today.Year - 1)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .Criar();
            var anuidadeCobranca = AnuidadeCobrancaBuilder
                .CriarUmaNovaAnuidadeCobranca()
                .ComAnuidadeCobrancaID(10)
                .ComSituacaoValorID(ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .ComProfissionalSistema(profissionalSistema)
                .ComProcessoAdministrativo(processoAdministrativo)
                .AdicionarExercicio(anuidadeCobrancaExercicio1)
                .AdicionarExercicio(anuidadeCobrancaExercicio2)
                .Criar();
            anuidadeCobrancaExercicio1.AnuidadeCobranca = anuidadeCobranca;
            anuidadeCobrancaExercicio2.AnuidadeCobranca = anuidadeCobranca;
            return anuidadeCobranca;
        }


        private Titulo ObterTitulo2Via(Pessoa pessoa, int exercicio)
        {

            var tipoCriterio = pessoa is ProfissionalSistema ? ETipoCriterioCobranca.Anuidade_PF________Nível_Superior : ETipoCriterioCobranca.Anuidade_PJ;

            var criterioCobranca = CriterioCobrancaBuilder
              .CriarUmNovoCriterio()
              .ComTipoCriterioCobranca(tipoCriterio)
              .ComCriterioCobrancaID(1)
              .ComSituacao(ESituacao.ATIVO)
              .ComAnoReferencia(exercicio)
              .ComQuantidadeDiasAVencer(10)
              .ComQuantidadeMaximaParcelamento(6)
              .ComValor(600)
              .Criar();

            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(1)
                .ComCriterioCobranca(criterioCobranca)
                .ComValor(300)                
                .ComExercicio(exercicio)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComNumeroDeParcela(1)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                .Criar();

            var tituloMovimento = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComTituloID(65)
                .ComGuiaID(1)
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .ComValor(300)  
                .ComGuia(guia)
                .Criar();

            guia.Movimentos.Add(tituloMovimento);

            var titulo = TituloBuilder
              .CriarUmTitulo()
              .ComTituloID(65)
              .ComValor(600)
              .ComTotalDeParcelas(2)
              .ComSaldo(300)
              .ComTotalDeParcelas(1)
              .ComPessoa(pessoa)
              .ComSituacao(ESituacaoTitulo.ATIVO)
              .AdicionarMovimento(tituloMovimento)
              .Criar();

            guia.Titulo = titulo;

          
            var guia2 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(2)
                .ComCriterioCobranca(criterioCobranca)
                .ComValor(300)
                .ComTitulo(titulo)
                .ComExercicio(exercicio)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComNumeroDeParcela(2)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                .Criar();


            var guia3 = GuiaBuilder
               .CriarUmaGuia()
               .ComNumeroDeParcela(2)
               .ComCriterioCobranca(criterioCobranca)
               .ComGuiaID(3)
               .ComValor(10)
               .ComTitulo(titulo)
               .ComExercicio(exercicio)
               .ComSituacao(ESituacaoGuia.ATIVO)
               .ComNumeroDeParcela(2)
               .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
               .ComAcrescimoDecrescimo(AcrescimoDecrescimoBuilder
                    .CriarUmNovoAcrescimoDecrescimo()
                    .ComAcrescimoDecrescimoID(1)
                    .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros_Mora_2ª_Via)
                    .Criar())
               .Criar();


            var guia4 = GuiaBuilder
            .CriarUmaGuia()
            .ComNumeroDeParcela(2)
            .ComGuiaID(4)
            .ComValor(15)
            .ComTitulo(titulo)
            .ComCriterioCobranca(criterioCobranca)
            .ComExercicio(exercicio)
            .ComSituacao(ESituacaoGuia.ATIVO)
            .ComNumeroDeParcela(2)
            .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
            .ComAcrescimoDecrescimo(AcrescimoDecrescimoBuilder
                 .CriarUmNovoAcrescimoDecrescimo()
                 .ComAcrescimoDecrescimoID(2)
                 .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa_Moratória_2ª_Via)
                 .Criar())
            .Criar();

            var guia5 = GuiaBuilder
                 .CriarUmaGuia()
                 .ComNumeroDeParcela(2)
                 .ComCriterioCobranca(criterioCobranca)
                 .ComGuiaID(6)
                     .ComValor(6)
                     .ComTitulo(titulo)
                     .ComExercicio(exercicio)
                     .ComSituacao(ESituacaoGuia.ATIVO)
                     .ComNumeroDeParcela(2)
                     .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                     .ComAcrescimoDecrescimo(AcrescimoDecrescimoBuilder
                          .CriarUmNovoAcrescimoDecrescimo()
                          .ComAcrescimoDecrescimoID(2)
                          .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC)
                          .Criar())
                     .Criar();


            titulo.Guias.Add(guia);
            titulo.Guias.Add(guia2);
            titulo.Guias.Add(guia3);
            titulo.Guias.Add(guia4);
            titulo.Guias.Add(guia5);

            return titulo;
        }
    }
}