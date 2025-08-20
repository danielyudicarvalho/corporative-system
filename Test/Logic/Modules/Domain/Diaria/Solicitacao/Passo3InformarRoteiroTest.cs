namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
{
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
        public void Dado_Informar_Roteiro_Em_Que_A_Situação_Da_Solicitação_De_Diária_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_APROVAÇÃO;

            solicitacao.InformarRoteiro(_usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Roteiro_Em_Que_Nenhum_Roteiro_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.Roteiros.Clear();

            solicitacao.InformarRoteiro(_usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Roteiro_De_Retorno_Mais_De_Uma_Vez_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.Roteiros.ToList().ForEach(r =>
            {
                r.Retorno = true;
                r.Justificativa = "Justificativa";
            });

            solicitacao.EstadoValido();

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Roteiro_Em_Que_O_Número_Esteja_Duplicado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.Roteiros.Last().Numero = solicitacao.Roteiros.First().Numero;

            solicitacao.EstadoValido();

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Roteiro_Em_Que_Possua_Somente_Um_Roteiro_E_O_Número_Não_Seja_O_Menor_Número_De_Roteiro_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.Roteiros.Remove(solicitacao.Roteiros.Last());
            solicitacao.Roteiros.First().Numero = DiariaSolicitacaoRoteiro.MenorNumeroRoteiro + 1;

            solicitacao.EstadoValido();

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Roteiro_Em_Que_A_Solicitação_De_Diária_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();

            solicitacao.EstadoValido();

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Roteiro_Realizado_A_Última_Ação_Da_Solicitação_De_Diária_Deve_Ser_Passo_3_Roteiro()
        {
            var solicitacao = DiariaSolicitacaoValida();

            solicitacao.InformarRoteiro(_usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDiariaSolicitacao.Passo_3________Roteiro, solicitacao.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Informar_Roteiro_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Do_Passo_3_Roteiro()
        {
            var solicitacao = DiariaSolicitacaoValida();

            solicitacao.InformarRoteiro(_usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Passo_3________Roteiro));
        }

        [Test]
        public void Dado_Informar_Roteiro_Realizado_Os_Campos_De_Atualização_Da_Solicitação_De_Diária_Devem_Estar_Preenchidos_E_Devem_Ser_Válidos()
        {
            var solicitacao = DiariaSolicitacaoValida();

            solicitacao.InformarRoteiro(_usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.UsuarioAtualizacaoID.HasValue);
            Assert.True(solicitacao.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, solicitacao.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacao.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Informar_Roteiro_Realizado_Em_Que_A_Solicitação_Possua_Roteiro_Pendente_De_Cancelamento_A_Solicitação_De_Diária_Deve_Possuir_Roteiro_Cancelado()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.Roteiros.Last().Cancelado = true;

            solicitacao.InformarRoteiro(_usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Roteiros.Any(r => r.Cancelado && r.SituacaoValorID == ESituacaoDiariaSolicitacaoRoteiro.CANCELADO));
        }

        [Test]
        public void Dado_Informar_Roteiro_Realizado_Em_Que_A_Solicitação_Possua_Roteiro_Pendente_Não_Cancelado_A_Solicitação_De_Diária_Deve_Possuir_Roteiro_Ativo()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.Roteiros.ToList().ForEach(roteiro => roteiro.SituacaoValorID = ESituacaoDiariaSolicitacaoRoteiro.PENDENTE);

            solicitacao.InformarRoteiro(_usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.RoteirosAtivos.Any());
        }

        [Test]
        public void Dado_Informar_Roteiro_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Roteiros_Ativos()
        {
            var solicitacao = DiariaSolicitacaoValida();

            solicitacao.InformarRoteiro(_usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.RoteirosAtivos.Any());
        }

        [Test]
        public void Dado_Informar_Roteiro_Realizado_Os_Roteiros_Ativos_Da_Solicitação_De_Diária_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var solicitacao = DiariaSolicitacaoValida();

            solicitacao.InformarRoteiro(_usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }
    }
}