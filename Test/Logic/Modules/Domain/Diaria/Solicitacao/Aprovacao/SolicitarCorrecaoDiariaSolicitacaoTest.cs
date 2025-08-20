namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
{
    using Builders.Cadastro;
    using Builders.Diaria.AlcadaAprovacao;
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
        public void Dado_Solicitar_Correção_De_Solicitação_De_Diária_Em_Que_Justificativa_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao();
            var solicitacaoCorrecaoTela = SolicitacaoCorrecaoTela();
            solicitacaoCorrecaoTela.JustificativaRejeicaoCorrecao = null;

            solicitacao.SolicitarCorrecao(solicitacaoCorrecaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Correção_De_Solicitação_De_Diária_Em_Que_A_Situação_Não_Esteja_Aguardando_Aprovação_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.CANCELADA;

            solicitacao.SolicitarCorrecao(SolicitacaoCorrecaoTela(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Correção_De_Solicitação_De_Diária_Em_Que_A_Alçada_De_Aprovação_Não_Possua_Aprovador_Ativo_Para_A_Ordem_Atual_Da_Solicitação_De_Diária_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao();
            solicitacao.OrdemAprovadorAtual = solicitacao.AlcadaAprovacao.AprovadoresAtivos.First().Ordem + 10;

            solicitacao.SolicitarCorrecao(SolicitacaoCorrecaoTela(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Correção_De_Solicitação_De_Diária_Em_Que_O_Usuário_Logado_Não_Possua_Cargo_E_Área_Para_A_Aprovação_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao();
            solicitacao.AlcadaAprovacao.AprovadoresAtivos.First().AreaID++;
            solicitacao.AlcadaAprovacao.AprovadoresAtivos.First().CargoID++;

            solicitacao.SolicitarCorrecao(SolicitacaoCorrecaoTela(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Correção_De_Solicitação_De_Diária_Realizada_A_Solicitação_De_Diária_Deve_Possuir_Aprovação_Válida()
        {
            var solicitacao = DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao();
            var solicitacaoCorrecaoTela = SolicitacaoCorrecaoTela();

            solicitacao.SolicitarCorrecao(solicitacaoCorrecaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Aprovacoes.Any(a => a.SituacaoDecisaoValorID == ESituacaoDiariaSolicitacaoAprovacao.AGUARDANDO_CORREÇÃO
                && a.DataDecisao.Date == Today
                && a.UsuarioDecisaoID == _usuarioLogado.UsuarioID
                && a.JustificativaRejeicaoCorrecao == solicitacaoCorrecaoTela.JustificativaRejeicaoCorrecao));
        }

        [Test]
        public void Dado_Solicitar_Correção_De_Solicitação_De_Diária_Realizada_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var solicitacao = DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao();

            solicitacao.SolicitarCorrecao(SolicitacaoCorrecaoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DataAtualizacao.HasValue);
            Assert.True(solicitacao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacao.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, solicitacao.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Solicitar_Correção_De_Solicitação_De_Diária_Realizada_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Aguardando_Correção()
        {
            var solicitacao = DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao();

            solicitacao.SolicitarCorrecao(SolicitacaoCorrecaoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_CORREÇÃO, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Solicitar_Correção_De_Solicitação_De_Diária_Realizada_O_Campo_Justificativa_Correção_Da_Solicitação_De_Diária_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var solicitacao = DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao();
            var solicitacaoCorrecaoTela = SolicitacaoCorrecaoTela();

            solicitacao.SolicitarCorrecao(solicitacaoCorrecaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(solicitacaoCorrecaoTela.JustificativaRejeicaoCorrecao, solicitacao.JustificativaRejeicaoCorrecao);
        }

        [Test]
        public void Dado_Solicitar_Correção_De_Solicitação_De_Diária_Realizada_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Valido()
        {
            var solicitacao = DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao();
            var solicitacaoCorrecaoTela = SolicitacaoCorrecaoTela();

            solicitacao.SolicitarCorrecao(solicitacaoCorrecaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação
                && h.SituacaoValorID == ESituacaoDiariaSolicitacao.AGUARDANDO_CORREÇÃO
                && h.JustificativaRejeicaoCorrecao == solicitacaoCorrecaoTela.JustificativaRejeicaoCorrecao));
        }

        private DiariaSolicitacaoAprovacao SolicitacaoCorrecaoTela()
        {
            return DiariaSolicitacaoAprovacaoBuilder
                .CriarUmaNovaDiariaSolicitacaoAprovacao()
                .ComJustificativaRejeicaoCorrecao("Justificativa correção")
                .Criar();
        }
        private DiariaSolicitacao DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao()
        {
            var aprovador = DiariaAlcadaAprovacaoAprovadorBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComDiariaAlcadaAprovacaoAprovadorID(1)
                .ComOrdem(1)
                .ComSituacao(ESituacaoDiariaAlcadaAprovacaoAprovador.ATIVO)
                .ComCargoID(_usuarioLogado.PessoaAreas.Last().CargoID ?? 0)
                .ComAreaID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .Criar();
            var alcadaAprovacao = DiariaAlcadaAprovacaoBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComDiariaAlcadaAprovacaoID(1)
                .AdicionarAprovador(aprovador)
                .Criar();
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComNumeroProtocolo($"{Today.Year}123456")
                .ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária)
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_APROVAÇÃO)
                .ComProtocolo(protocolo)
                .ComOrdemAprovadorAtual(aprovador.Ordem)
                .ComAlcadaAprovacao(alcadaAprovacao)
                .Criar();
        }
    }
}