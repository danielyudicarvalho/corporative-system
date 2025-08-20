namespace Test.Logic.Modules.Domain.Diaria.Reembolso
{
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Diaria.Reembolso;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.Reembolso;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaReembolsoTest
    {
        [Test]
        public void Dado_Solicitar_Reembolso_Em_Que_A_Situação_Da_Solicitação_De_Diária_Não_Esteja_Com_A_Situação_Valida_Para_Solicitar_O_Reembolso_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaSolicitarReembolso();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_APROVAÇÃO;

            solicitacao.SolicitarReembolso(SolicitacaoReembolsoTela(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Reembolso_Em_Que_O_Valor_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaSolicitarReembolso();
            var solicitacaoReembolso = SolicitacaoReembolsoTela();
            solicitacaoReembolso.Valor = 0;

            solicitacao.SolicitarReembolso(solicitacaoReembolso, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Reembolso_Em_Que_A_Justificativa_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaSolicitarReembolso();
            var solicitacaoReembolso = SolicitacaoReembolsoTela();
            solicitacaoReembolso.Justificativa = null;

            solicitacao.SolicitarReembolso(solicitacaoReembolso, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Reembolso_Em_Que_Nenhum_Anexo_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaSolicitarReembolso();
            var solicitacaoReembolso = SolicitacaoReembolsoTela();
            solicitacaoReembolso.Anexos.Clear();

            solicitacao.SolicitarReembolso(solicitacaoReembolso, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Reembolso_Em_Que_O_Protocolo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaSolicitarReembolso();
            var solicitacaoReembolso = SolicitacaoReembolsoTela();
            solicitacaoReembolso.Protocolo = null;

            solicitacao.SolicitarReembolso(solicitacaoReembolso, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Reembolso_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Reembolso()
        {
            var solicitacao = SolicitacaoValidaParaSolicitarReembolso();

            solicitacao.SolicitarReembolso(SolicitacaoReembolsoTela(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Reembolsos.Any());
        }

        [Test]
        public void Dado_Solicitar_Reembolso_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Reembolso_Aguardando_Análise_Com_As_Informações_Informadas_Pelo_Usuário()
        {
            var solicitacao = SolicitacaoValidaParaSolicitarReembolso();
            var solicitacaoReembolso = SolicitacaoReembolsoTela();

            solicitacao.SolicitarReembolso(solicitacaoReembolso, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Reembolsos.Any(r => r.SituacaoValorID == ESituacaoDiariaReembolso.AGUARDANDO_ANÁLISE && r.Justificativa == solicitacaoReembolso.Justificativa && r.Valor == solicitacaoReembolso.Valor));
        }

        [Test]
        public void Dado_Solicitar_Reembolso_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Reembolso_Com_Histórico_Valido()
        {
            var solicitacao = SolicitacaoValidaParaSolicitarReembolso();

            solicitacao.SolicitarReembolso(SolicitacaoReembolsoTela(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Reembolsos.Any(r => r.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaReembolso.Solicitação_de_Reembolso && h.SituacaoValorID == r.SituacaoValorID)));
        }

        private DiariaReembolso SolicitacaoReembolsoTela()
        {
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[10])
                .ComNomeArquivo("Arquivo.pdf")
                .Criar();
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComProtocoloID(new Random().Next(500))
                .ComNumeroProtocolo($"{Today}123456")
                .Criar();
            return DiariaReembolsoBuilder
                .CriarUmaNovaDiariaReembolso()
                .ComValor(100)
                .ComJustificativa("Justificativa")
                .ComProtocolo(protocolo)
                .AdicionarAnexo(anexo)
                .Criar();
        }
        private DiariaSolicitacao SolicitacaoValidaParaSolicitarReembolso()
        {
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComProtocoloID(new Random().Next(500))
                .ComNumeroProtocolo($"{Today}{new Random().Next(500)}")
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_PRESTAÇÃO_DE_CONTAS)
                .ComProtocolo(protocolo)
                .Criar();
        }
    }
}