namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
{
    using Builders.Diaria;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoTest
    {
        [Test]
        public void Dado_Rejeitar_Solicitação_De_Diária_Em_Que_A_Justificativa_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao();
            var solicitacaoCorrecaoTela = SolicitacaoRejeicaoTela();
            solicitacaoCorrecaoTela.JustificativaRejeicaoCorrecao = null;

            solicitacao.Rejeitar(solicitacaoCorrecaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Rejeitar_Solicitação_De_Diária_Em_Que_O_Motivo_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao();
            var solicitacaoCorrecaoTela = SolicitacaoRejeicaoTela();
            solicitacaoCorrecaoTela.MotivoRejeicao = null;

            solicitacao.Rejeitar(solicitacaoCorrecaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Rejeitar_Solicitação_De_Diária_Em_Que_O_Motivo_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao();
            var solicitacaoCorrecaoTela = SolicitacaoRejeicaoTela();
            solicitacaoCorrecaoTela.MotivoRejeicao.SituacaoValorID = ESituacaoDiariaMotivo.CANCELADO;

            solicitacao.Rejeitar(solicitacaoCorrecaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Rejeitar_Solicitação_De_Diária_Em_Que_O_Tipo_Do_Motivo_Não_Seja_Rejeitar_Solicitação_De_Diária_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao();
            var solicitacaoCorrecaoTela = SolicitacaoRejeicaoTela();
            solicitacaoCorrecaoTela.MotivoRejeicao.TipoMotivoValorID = ETipoDiariaMotivo.Rejeitar_disponibilidade_orçamentária;

            solicitacao.Rejeitar(solicitacaoCorrecaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Rejeitar_Solicitação_De_Diária_Em_Que_A_Situação_Não_Esteja_Aguardando_Aprovação_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.CANCELADA;

            solicitacao.Rejeitar(SolicitacaoRejeicaoTela(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Rejeitar_Solicitação_De_Diária_Em_Que_A_Alçada_De_Aprovação_Não_Possua_Aprovador_Ativo_Para_A_Ordem_Atual_Da_Solicitação_De_Diária_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao();
            solicitacao.OrdemAprovadorAtual = solicitacao.AlcadaAprovacao.AprovadoresAtivos.First().Ordem + 10;

            solicitacao.Rejeitar(SolicitacaoRejeicaoTela(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Rejeitar_Solicitação_De_Diária_Em_Que_O_Usuário_Logado_Não_Possua_Cargo_E_Área_Para_A_Aprovação_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao();
            solicitacao.AlcadaAprovacao.AprovadoresAtivos.First().AreaID++;
            solicitacao.AlcadaAprovacao.AprovadoresAtivos.First().CargoID++;

            solicitacao.Rejeitar(SolicitacaoRejeicaoTela(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Rejeitar_Solicitação_De_Diária_Realizada_A_Solicitação_De_Diária_Deve_Possuir_Aprovação_Válida()
        {
            var solicitacao = DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao();
            var solicitacaoCorrecaoTela = SolicitacaoRejeicaoTela();

            solicitacao.Rejeitar(solicitacaoCorrecaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Aprovacoes.Any(a => a.SituacaoDecisaoValorID == ESituacaoDiariaSolicitacaoAprovacao.REJEITADA
                && a.DataDecisao.Date == Today
                && a.UsuarioDecisaoID == _usuarioLogado.UsuarioID
                && a.DiariaMotivoRejeicaoID == solicitacaoCorrecaoTela.DiariaMotivoRejeicaoID
                && a.JustificativaRejeicaoCorrecao == solicitacaoCorrecaoTela.JustificativaRejeicaoCorrecao));
        }

        [Test]
        public void Dado_Rejeitar_Solicitação_De_Diária_Realizada_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var solicitacao = DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao();

            solicitacao.Rejeitar(SolicitacaoRejeicaoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DataAtualizacao.HasValue);
            Assert.True(solicitacao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacao.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, solicitacao.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Rejeitar_Solicitação_De_Diária_Realizada_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Rejeitada()
        {
            var solicitacao = DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao();

            solicitacao.Rejeitar(SolicitacaoRejeicaoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.REJEITADA, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Rejeitar_Solicitação_De_Diária_Realizada_Os_Campos_De_Rejeição_Da_Solicitação_De_Diária_Devem_Estar_Preenchidos_E_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var solicitacao = DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao();
            var solicitacaoRejeicaoTela = SolicitacaoRejeicaoTela();

            solicitacao.Rejeitar(solicitacaoRejeicaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(solicitacaoRejeicaoTela.DiariaMotivoRejeicaoID, solicitacao.DiariaMotivoID);
            Assert.AreEqual(solicitacaoRejeicaoTela.JustificativaRejeicaoCorrecao, solicitacao.JustificativaRejeicaoCorrecao);
        }

        [Test]
        public void Dado_Rejeitar_Solicitação_De_Diária_Realizada_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Valido()
        {
            var solicitacao = DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao();
            var solicitacaoRejeicaoTela = SolicitacaoRejeicaoTela();

            solicitacao.Rejeitar(solicitacaoRejeicaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação
                && h.SituacaoValorID == ESituacaoDiariaSolicitacao.REJEITADA
                && h.Motivo == solicitacaoRejeicaoTela.MotivoRejeicao
                && h.DiariaMotivoID == solicitacaoRejeicaoTela.DiariaMotivoRejeicaoID
                && h.JustificativaRejeicaoCorrecao == solicitacaoRejeicaoTela.JustificativaRejeicaoCorrecao));
        }

        private DiariaSolicitacaoAprovacao SolicitacaoRejeicaoTela()
        {
            var motivo = DiariaMotivoBuilder
                .CriarUmaNovaDiariaMotivo()
                .ComDiariaMotivoID(1)
                .ComDescricao("Motivo Rejeição")
                .ComSituacao(ESituacaoDiariaMotivo.ATIVO)
                .ComTipoMotivo(ETipoDiariaMotivo.Rejeitar_solicitação_diária)
                .Criar();
            return DiariaSolicitacaoAprovacaoBuilder
                .CriarUmaNovaDiariaSolicitacaoAprovacao()
                .ComDiariaMotivoRejeicaoID(1)
                .ComMotivoRejeicao(motivo)
                .ComJustificativaRejeicaoCorrecao("Justificativa rejeição")
                .Criar();
        }
    }
}