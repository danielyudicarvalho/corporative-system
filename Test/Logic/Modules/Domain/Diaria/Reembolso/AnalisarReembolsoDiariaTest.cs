namespace Test.Logic.Modules.Domain.Diaria.Reembolso
{
    using Builders.Diaria;
    using Builders.Diaria.Reembolso;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.Reembolso;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaReembolsoTest
    {
        [Test]
        public void Dado_Analisar_Reembolso_Em_Que_O_Reembolso_Informado_Não_Exista_Na_Solicitação_De_Diária_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();
            solicitacao.Reembolsos.Clear();

            solicitacao.AnalisarReembolso(ReembolsoDeferidoTela(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Reembolso_Em_Que_A_Situação_Não_Seja_Aguardando_Análise_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();
            solicitacao.Reembolsos.First().SituacaoValorID = ESituacaoDiariaReembolso.REJEITADO;

            solicitacao.AnalisarReembolso(ReembolsoDeferidoTela(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Reembolso_Em_Que_A_Situação_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();
            var analise = ReembolsoDeferidoTela();
            analise.SituacaoAnaliseValorID = null;

            solicitacao.AnalisarReembolso(analise, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Reembolso_Em_Que_A_Situação_Seja_Rejeitado_E_A_Justificativa_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();
            var analise = ReembolsoRejeitadoTela();
            analise.JustificativaAnalise = null;

            solicitacao.AnalisarReembolso(analise, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Reembolso_Em_Que_A_Situação_Seja_Rejeitado_E_Nenhum_Motivo_De_Rejeição_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();
            var analise = ReembolsoRejeitadoTela();
            analise.MotivosRejeicao.Clear();

            solicitacao.AnalisarReembolso(analise, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Reembolso_Em_Que_A_Situação_Seja_Rejeitado_E_O_Motivo_De_Rejeição_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();
            var analise = ReembolsoRejeitadoTela();
            analise.MotivosRejeicao.First().SituacaoValorID = ESituacaoDiariaMotivo.CANCELADO;

            solicitacao.AnalisarReembolso(analise, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Reembolso_Em_Que_A_Situação_Seja_Rejeitado_E_O_Motivo_De_Rejeição_Não_Seja_Do_Tipo_Rejeitar_Reembolso_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();
            var analise = ReembolsoRejeitadoTela();
            analise.MotivosRejeicao.First().TipoMotivoValorID = ETipoDiariaMotivo.Altera_situação___Solicitação_de_Cotação_de_Passagem;

            solicitacao.AnalisarReembolso(analise, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Reembolso_Realizado_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();

            solicitacao.AnalisarReembolso(ReembolsoDeferidoTela(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Reembolsos.Any(r => r.DataAtualizacao.HasValue && r.DataAtualizacao.Value.Date == Today && r.UsuarioAtualizacaoID.HasValue && r.UsuarioAtualizacaoID == _usuarioLogado.UsuarioID));
        }

        [Test]
        public void Dado_Analisar_Reembolso_Realizado_Os_Campos_Data_Análise_E_Usuário_Análise_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();

            solicitacao.AnalisarReembolso(ReembolsoDeferidoTela(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Reembolsos.Any(r => r.DataAnalise.HasValue && r.DataAnalise.Value.Date == Today && r.UsuarioAnaliseID.HasValue && r.UsuarioAnaliseID == _usuarioLogado.UsuarioID));
        }

        [Test]
        public void Dado_Analisar_Reembolso_Realizado_Em_Que_Tenha_Sido_Optado_Pelo_Deferimento_A_Solicitação_De_Diária_Deve_Possuir_Reembolso_Com_Situação_De_Análise_Deferida()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();

            solicitacao.AnalisarReembolso(ReembolsoDeferidoTela(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Reembolsos.Any(r => r.SituacaoAnaliseValorID == ESituacaoDiariaReembolsoAnalise.DEFERIDO));
        }

        [Test]
        public void Dado_Analisar_Reembolso_Realizado_Em_Que_Tenha_Sido_Optado_Pelo_Deferimento_A_Solicitação_De_Diária_Deve_Possuir_Reembolso_Aguardando_Autorização()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();

            solicitacao.AnalisarReembolso(ReembolsoDeferidoTela(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Reembolsos.Any(r => r.SituacaoValorID == ESituacaoDiariaReembolso.AGUARDANDO_AUTORIZAÇÃO));
        }

        [Test]
        public void Dado_Analisar_Reembolso_Realizado_Em_Que_Tenha_Sido_Optado_Pelo_Deferimento_A_Solicitação_De_Diária_Deve_Possuir_Reembolso_Aguardando_Autorização_Com_Histórico_Valido()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();

            solicitacao.AnalisarReembolso(ReembolsoDeferidoTela(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Reembolsos.Any(r => r.SituacaoAnaliseValorID == ESituacaoDiariaReembolsoAnalise.DEFERIDO && r.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaReembolso.Análise_de_Reembolso_Realizada && h.SituacaoValorID == ESituacaoDiariaReembolso.AGUARDANDO_AUTORIZAÇÃO)));
        }

        [Test]
        public void Dado_Analisar_Reembolso_Realizado_Em_Que_Tenha_Sido_Optado_Pela_Rejeição_A_Solicitação_De_Diária_Deve_Possuir_Reembolso_Com_Situação_De_Análise_Rejeitada()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();

            solicitacao.AnalisarReembolso(ReembolsoRejeitadoTela(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Reembolsos.Any(r => r.SituacaoAnaliseValorID == ESituacaoDiariaReembolsoAnalise.REJEITADO));
        }

        [Test]
        public void Dado_Analisar_Reembolso_Realizado_Em_Que_Tenha_Sido_Optado_Pela_Rejeição_A_Solicitação_De_Diária_Deve_Possuir_Reembolso_Rejeitado_Com_Histórico_Valido()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();

            solicitacao.AnalisarReembolso(ReembolsoRejeitadoTela(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Reembolsos.Any(r => r.SituacaoAnaliseValorID == ESituacaoDiariaReembolsoAnalise.REJEITADO && r.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaReembolso.Análise_de_Reembolso_Realizada && h.SituacaoValorID == r.SituacaoValorID)));
        }

        [Test]
        public void Dado_Analisar_Reembolso_Realizado_Em_Que_Tenha_Sido_Optado_Pela_Rejeição_A_Solicitação_De_Diária_Deve_Possuir_Reembolso_Rejeitado_Com_Os_Motivos_Informados_Pelo_Usuário()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();
            var analise = ReembolsoRejeitadoTela();

            solicitacao.AnalisarReembolso(analise, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Reembolsos.Any(r => r.SituacaoAnaliseValorID == ESituacaoDiariaReembolsoAnalise.REJEITADO && analise.MotivosRejeicao.All(motivo => r.MotivosRejeicao.Any(m => m.DiariaMotivoID == motivo.DiariaMotivoID))));
        }

        private DiariaReembolso ReembolsoDeferidoTela()
        {
            return DiariaReembolsoBuilder
                .CriarUmaNovaDiariaReembolso()
                .ComDiariaReembolsoID(1)
                .ComSituacaoAnalise(ESituacaoDiariaReembolsoAnalise.DEFERIDO)
                .Criar();
        }
        private DiariaReembolso ReembolsoRejeitadoTela()
        {
            var motivo = DiariaMotivoBuilder
                .CriarUmaNovaDiariaMotivo()
                .ComDiariaMotivoID(10)
                .ComSituacao(ESituacaoDiariaMotivo.ATIVO)
                .ComDescricao("Motivo")
                .ComTipoMotivo(ETipoDiariaMotivo.Rejeitar_solicitação_de_reembolso)
                .Criar();
            return DiariaReembolsoBuilder
                .CriarUmaNovaDiariaReembolso()
                .ComDiariaReembolsoID(1)
                .ComJustificativaAnalise("Justificativa")
                .ComSituacaoAnalise(ESituacaoDiariaReembolsoAnalise.REJEITADO)
                .AdicionarMotivoRejeicao(motivo)
                .Criar();
        }
        private DiariaSolicitacao SolicitacaoValidaParaAnalisarReembolso()
        {
            var reembolso = DiariaReembolsoBuilder
                .CriarUmaNovaDiariaReembolso()
                .ComSituacao(ESituacaoDiariaReembolso.AGUARDANDO_ANÁLISE)
                .ComDiariaReembolsoID(1)
                .Criar();
            var solicitacao = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_PRESTAÇÃO_DE_CONTAS)
                .AdicionarReembolso(reembolso)
                .Criar();

            reembolso.Solicitacao = solicitacao;
            return solicitacao;
        }
    }
}