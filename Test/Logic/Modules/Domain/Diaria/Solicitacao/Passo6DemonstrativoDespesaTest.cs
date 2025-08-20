namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
{
    using Builders.Diaria;
    using Builders.Reuniao.Agenda;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoTest
    {
        [Test]
        public void Dado_Estado_Valido_Demonstrativo_De_Despesa_Em_Que_O_Roteiro_Da_Solicitação_De_Diária_Não_Possua_Cálculo_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.RoteirosAtivos.ToList().ForEach(roteiro => roteiro.Calculos.Clear());

            solicitacao.EstadoValido();

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Demonstrativo_De_Despesa_Em_Que_O_Protocolo_Da_Solicitação_De_Diária_Não_Tenha_Sido_Gerado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.Protocolo = null;

            solicitacao.EstadoValido();

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Demonstrativo_De_Despesa_Em_Que_A_Ordem_Do_Aprovador_Atual_Da_Solicitação_De_Diária_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.OrdemAprovadorAtual = null;

            solicitacao.EstadoValido();

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Demonstrativo_De_Despesa_Em_Que_A_Ordem_Do_Aprovador_Atual_Da_Solicitação_De_Diária_Não_Seja_A_Menor_Ordem_Da_Alçada_De_Aprovação_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.OrdemAprovadorAtual = solicitacao.AlcadaAprovacao.Aprovadores.Min(a => a.Ordem) + 1;

            solicitacao.EstadoValido();

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Demonstrativo_De_Despesa_Em_Que_A_Situação_Da_Solicitação_De_Diária_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.CANCELADA;

            solicitacao.InformarDemonstrativoDespesa(_usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Demonstrativo_De_Despesa_Em_Que_O_Roteiro_Tenha_Informado_Deslocamento_Terrestre_E_O_Deslocamento_Terrestre_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.RoteirosAtivos.First().ComDeslocamentoTerrestre = true;
            var deslocamentoTerrestre = DiariaDeslocamentoTerrestreBuilder
                .CriarUmaNovaDiariaDeslocamentoTerrestre()
                .ComQuilometro(50)
                .ComDiariaDeslocamentoTerrestreID(1)
                .ComSituacao(ESituacaoDiariaDeslocamentoTerrestre.CANCELADO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            solicitacao.RoteirosAtivos.First().DiariaDeslocamentoTerrestreID = deslocamentoTerrestre.DiariaDeslocamentoTerrestreID;
            solicitacao.RoteirosAtivos.First().DeslocamentoTerrestre = deslocamentoTerrestre;

            solicitacao.InformarDemonstrativoDespesa(_usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Demonstrativo_De_Despesa_Em_Que_A_Espécie_De_Pagamento_Do_Cálculo_Do_Roteiro_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.RoteirosAtivos.First().CalculosAtivos.First().EspeciePagamento.SituacaoValorID = ESituacaoDiariaEspeciePagamento.CANCELADO;

            solicitacao.InformarDemonstrativoDespesa(_usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Demonstrativo_De_Despesa_Em_Que_A_Alçada_De_Aprovação_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.AlcadaAprovacao.SituacaoValorID = ESituacaoDiariaAlcadaAprovacao.CANCELADA;

            solicitacao.InformarDemonstrativoDespesa(_usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Demonstrativo_De_Despesa_Em_Que_A_Agenda_De_Reunião_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            var agendaReuniao = AgendaReuniaoBuilder
                .CriarUmaNovaAgendaReuniao()
                .ComAgendaReuniaoID(1)
                .ComSituacaoValorID(ESituacaoAgendaReuniao.ATIVO)
                .Criar();
            solicitacao.AgendaReuniao = agendaReuniao;
            solicitacao.AgendaReuniaoID = agendaReuniao.AgendaReuniaoID;

            solicitacao.InformarDemonstrativoDespesa(_usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Demonstrativo_De_Despesa_Realizado_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Aguardando_Aprovação()
        {
            var solicitacao = DiariaSolicitacaoValida();

            solicitacao.InformarDemonstrativoDespesa(_usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_APROVAÇÃO, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Ao_Informar_Demonstrativo_De_Despesa_A_Data_Da_Conclusao_Deve_Ser_A_Atual()
        {
            var solicitacao = DiariaSolicitacaoValida();

            solicitacao.InformarDemonstrativoDespesa(_usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, solicitacao.DataConclusao.Value.Date);
        }

        [Test]
        public void Dado_Informar_Demonstrativo_De_Despesa_Realizado_A_Ordem_Do_Aprovador_Atual_Da_Solicitação_De_Diária_Deve_Ser_A_Primeira_Ordem_Da_Alçada_De_Aprovação()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.OrdemAprovadorAtual = null;

            solicitacao.InformarDemonstrativoDespesa(_usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(solicitacao.AlcadaAprovacao.AprovadoresAtivos.Min(a => a.Ordem), solicitacao.OrdemAprovadorAtual);
        }

        [Test]
        public void Dado_Informar_Demonstrativo_De_Despesa_Realizado_A_Última_Ação_Da_Solicitação_De_Diária_Deve_Ser_Passo_6()
        {
            var solicitacao = DiariaSolicitacaoValida();

            solicitacao.InformarDemonstrativoDespesa(_usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDiariaSolicitacao.Passo_6________Demonstrativo_da_Despesa, solicitacao.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Informar_Demonstrativo_De_Despesa_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Do_Passo_6()
        {
            var solicitacao = DiariaSolicitacaoValida();

            solicitacao.InformarDemonstrativoDespesa(_usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Passo_6________Demonstrativo_da_Despesa && h.SituacaoValorID == ESituacaoDiariaSolicitacao.AGUARDANDO_APROVAÇÃO));
        }

        [Test]
        public void Dado_Informar_Demonstrativo_De_Despesa_Realizado_Os_Campos_De_Atualização_Da_Solicitação_De_Diária_Devem_Estar_Preenchidos_E_Devem_Ser_Válidos()
        {
            var solicitacao = DiariaSolicitacaoValida();

            solicitacao.InformarDemonstrativoDespesa(_usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.UsuarioAtualizacaoID.HasValue);
            Assert.True(solicitacao.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, solicitacao.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacao.UsuarioAtualizacaoID);
        }
    }
}