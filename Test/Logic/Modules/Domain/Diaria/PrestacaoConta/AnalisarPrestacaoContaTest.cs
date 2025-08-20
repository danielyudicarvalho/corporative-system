namespace Test.Logic.Modules.Domain.Diaria.PrestacaoConta
{
    using Builders.Diaria.DevolucaoValor;
    using Builders.Diaria.Prestacao;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria;
    using global::Domain.Logic.Entities.Diaria.PrestacaoConta;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using NUnit.Framework;
    using System.Linq;
    using Commons.Util;
    using Test.Logic.Builders.Diaria;

    [TestFixture]
    public partial class DiariaPrestacaoContaTest
    {
        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Em_Que_A_Situação_Da_Solicitação_De_Diária_Não_Esteja_Aguardando_Análise_De_Prestação_De_Contas_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_APROVAÇÃO;

            solicitacao.AnalisarPrestacaoConta(AnaliseDeferidaTela(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Em_Que_A_Solicitação_De_Diária_Não_Possua_Prestação_De_Conta_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            solicitacao.PrestacaoContaValida = null;

            solicitacao.AnalisarPrestacaoConta(AnaliseDeferidaTela(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Em_Que_A_Solicitação_De_Diária_Não_Possua_Prestação_De_Conta_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            solicitacao.PrestacaoContaValida.SituacaoValorID = ESituacaoDiariaPrestacaoConta.CANCELADA;

            solicitacao.AnalisarPrestacaoConta(AnaliseDeferidaTela(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Em_Que_A_Situação_Informada_Não_Seja_Deferida_Ou_Rejeitada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            var analise = AnaliseDeferidaTela();
            analise.SituacaoValorID = 0;

            solicitacao.AnalisarPrestacaoConta(analise, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Em_Que_A_Situação_Seja_Rejeitada_E_Os_Motivos_Não_Tenham_Sido_Informados_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            var analise = AnaliseRejeitadaTela();
            analise.Motivos.Clear();

            solicitacao.AnalisarPrestacaoConta(analise, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Em_Que_A_Situação_Informada_Seja_Rejeitada_E_A_Solicitação_De_Diária_Possua_Solicitação_De_Devolução_De_Valores_Ativa_E_O_Motivo_De_Devolução_De_Valores_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            var devolucaoValor = DiariaDevolucaoValorBuilder
                .CriarUmaNovaDiariaDevolucaoSolicitacao()
                .ComSituacao(ESituacaoDiariaDevolucaoValor.PENDENTE)
                .Criar();
            solicitacao.DevolucaoDeValores.Add(devolucaoValor);

            solicitacao.AnalisarPrestacaoConta(AnaliseRejeitadaTela(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Em_Que_A_Situação_Seja_Rejeitada_E_A_Justificativa_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            var analise = AnaliseRejeitadaTela();
            analise.Justificativa = null;

            solicitacao.AnalisarPrestacaoConta(analise, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Deferida_A_Prestação_De_Conta_Da_Solicitação_De_Diária_Deve_Possuir_Análise()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();

            solicitacao.AnalisarPrestacaoConta(AnaliseDeferidaTela(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.PrestacaoContaValida.Analises.Any());
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Deferida_A_Prestação_De_Conta_Da_Solicitação_De_Diária_Deve_Possuir_Análise_Válida()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();

            solicitacao.AnalisarPrestacaoConta(AnaliseDeferidaTela(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, solicitacao.PrestacaoContaValida.AnaliseValida);
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Deferida_A_Prestação_De_Conta_Da_Solicitação_De_Diária_Deve_Possuir_Análise_Válida_Com_As_Informações_Informada_Pelo_Usuário()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            var analise = AnaliseDeferidaTela();

            solicitacao.AnalisarPrestacaoConta(analise, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaPrestacaoContaAnalise.DEFERIDA, solicitacao.PrestacaoContaValida.AnaliseValida.SituacaoValorID);
            Assert.AreEqual(analise.Observacao, solicitacao.PrestacaoContaValida.AnaliseValida.Observacao);
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Deferida_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Finalizada()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();

            solicitacao.AnalisarPrestacaoConta(AnaliseDeferidaTela(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.FINALIZADA, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Deferida_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Com_Situação_Finalizada()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();

            solicitacao.AnalisarPrestacaoConta(AnaliseDeferidaTela(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação && h.SituacaoValorID == ESituacaoDiariaSolicitacao.FINALIZADA));
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Deferida_E_A_Solicitação_De_Diária_Possua_Devolução_A_Situação_Da_Solicitação_Deve_Ser_DEVOLUÇÃO_DE_VALORES()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();

            var analise = AnaliseDeferidaTela();
            analise.Motivos.Add(DiariaMotivoBuilder.CriarUmaNovaDiariaMotivo()
                .ComDiariaMotivoID(EDiariaMotivo.SOLICITAR_DEVOLUÇÃO_DE_VALORES.ToInt32())
                .ComDescricao(EDiariaMotivo.SOLICITAR_DEVOLUÇÃO_DE_VALORES.Descricao())
                .ComSituacao(ESituacaoDiariaMotivo.ATIVO)
                                        .Criar());

            solicitacao.AnalisarPrestacaoConta(analise, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.DEVOLUÇÃO_DE_VALORES, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Deferida_E_A_Solicitação_De_Diária_Possua_Bloqueio_Ativo_De_Prestação_De_Contas_O_Mesmo_Deve_Ser_Finalizado()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            var bloqueio = DiariaSolicitacaoBloqueioBuilder
                .CriarUmaNovaDiariaSolicitacaoBloqueio()
                .ComMotivoBloqueio(EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_prestação_de_contas)
                .ComSituacao(ESituacaoDiariaSolicitacaoBloqueio.ATIVO)
                .Criar();
            solicitacao.Bloqueios.Add(bloqueio);

            solicitacao.AnalisarPrestacaoConta(AnaliseDeferidaTela(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Bloqueios.Any(b => b.SituacaoValorID == ESituacaoDiariaSolicitacaoBloqueio.FINALIZADO && b.MotivoBloqueioValorID == EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_prestação_de_contas));
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Rejeitada_A_Prestação_De_Conta_Da_Solicitação_De_Diária_Deve_Possuir_Análise()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();

            solicitacao.AnalisarPrestacaoConta(AnaliseRejeitadaTela(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.PrestacaoContaValida.Analises.Any());
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Rejeitada_A_Prestação_De_Conta_Da_Solicitação_De_Diária_Deve_Possuir_Análise_Válida()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();

            solicitacao.AnalisarPrestacaoConta(AnaliseRejeitadaTela(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, solicitacao.PrestacaoContaValida.AnaliseValida);
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Rejeitada_Sem_Motivo_De_Devolução_De_Valor_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Prestação_De_Contas_Rejeitada()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();

            solicitacao.AnalisarPrestacaoConta(AnaliseRejeitadaTela(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Rejeitada_Sem_Motivo_De_Devolução_De_Valor_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Com_Situação_Prestação_De_Contas_Rejeitada()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();

            solicitacao.AnalisarPrestacaoConta(AnaliseRejeitadaTela(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação && h.SituacaoValorID == ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA));
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Rejeitada_Com_Motivo_De_Devolução_De_Valor_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Prestação_De_Contas_Rejeitada_Com_Devolução_De_Valores()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            var analise = AnaliseRejeitadaTela();
            analise.Motivos.Add(new DiariaMotivo { DiariaMotivoID = (int)EDiariaMotivo.SOLICITAR_DEVOLUÇÃO_DE_VALORES });

            solicitacao.AnalisarPrestacaoConta(analise, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA_COM_DEVOLUÇÃO_DE_VALORES, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Rejeitada_Com_Motivo_De_Devolução_De_Valor_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Com_Situação_Prestação_De_Contas_Rejeitada_Com_Devolução_De_Valores()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            var analise = AnaliseRejeitadaTela();
            analise.Motivos.Add(new DiariaMotivo { DiariaMotivoID = (int)EDiariaMotivo.SOLICITAR_DEVOLUÇÃO_DE_VALORES });

            solicitacao.AnalisarPrestacaoConta(analise, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação && h.SituacaoValorID == ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA_COM_DEVOLUÇÃO_DE_VALORES));
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Rejeitada_A_Prestação_De_Conta_Da_Solicitação_De_Diária_Deve_Possuir_Análise_Válida_Com_As_Informações_Informada_Pelo_Usuário()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            var analise = AnaliseRejeitadaTela();

            solicitacao.AnalisarPrestacaoConta(analise, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaPrestacaoContaAnalise.REJEITADA, solicitacao.PrestacaoContaValida.AnaliseValida.SituacaoValorID);
            Assert.AreEqual(analise.Observacao, solicitacao.PrestacaoContaValida.AnaliseValida.Observacao);
            Assert.AreEqual(analise.Justificativa, solicitacao.PrestacaoContaValida.AnaliseValida.Justificativa);
            Assert.True(analise.Motivos.All(m => solicitacao.PrestacaoContaValida.AnaliseValida.Motivos.Any(motivo => motivo.DiariaMotivoID == m.DiariaMotivoID)));
        }

        private DiariaPrestacaoContaAnalise AnaliseDeferidaTela()
        {
            return DiariaPrestacaoContaAnaliseBuilder
                .CriarUmaNovaDiariaPrestacaoContaAnalise()
                .ComSituacao(ESituacaoDiariaPrestacaoContaAnalise.DEFERIDA)
                .ComObservacao("Observação")
                .Criar();
        }
        private DiariaPrestacaoContaAnalise AnaliseRejeitadaTela()
        {
            return DiariaPrestacaoContaAnaliseBuilder
                .CriarUmaNovaDiariaPrestacaoContaAnalise()
                .ComJustificativa("Justificativa")
                .ComObservacao("Observação")
                .ComSituacao(ESituacaoDiariaPrestacaoContaAnalise.REJEITADA)
                .AdicionarMotivo(new DiariaMotivo { DiariaMotivoID = 1 })
                .Criar();
        }
        private DiariaSolicitacao SolicitacaoValidaParaAnalisarPrestacaoConta()
        {
            var prestacaoConta = DiariaPrestacaoContaBuilder
                .CriarUmaNovaPrestacaoDeContas()
                .ComDiariaPrestacaoContaID(1)
                .ComSituacaoValorID(ESituacaoDiariaPrestacaoConta.ATIVA)
                .Criar();
            var solicitacao = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_ANÁLISE_DA_PRESTAÇÃO_DE_CONTAS)
                .AdicionarPrestacaoConta(prestacaoConta)
                .ComPrestacaoContaValida(prestacaoConta)
                .Criar();

            prestacaoConta.Solicitacao = solicitacao;
            return solicitacao;
        }
    }
}