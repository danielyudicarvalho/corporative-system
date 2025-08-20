namespace Test.Logic.Modules.Domain.Diaria.Cotacao
{
    using Builders.Diaria;
    using Builders.Diaria.Cotacao;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.Cotacao;
    using global::Domain.Logic.Entities.Diaria.EspeciePagamento;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaCotacaoTest
    {
        [Test]
        public void Dado_Analisar_Passagem_Em_Que_A_Solicitação_De_Diária_Não_Possua_Cotação_Válida_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaReanalisarAnalise();
            solicitacao.DiariaCotacaoValida = null;

            solicitacao.AnalisarPassagem(null, EspeciePagamento(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Passagem_Em_Que_A_Situação_Da_Cotação_Valida_Da_Solicitação_De_Diária_Não_Seja_Aguardando_Análise_Da_Passagem_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaReanalisarAnalise();
            solicitacao.DiariaCotacaoValida.SituacaoValorID = ESituacaoDiariaCotacao.PASSAGEM_ANALISADA;

            solicitacao.AnalisarPassagem(null, EspeciePagamento(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Passagem_Em_Que_As_Passagens_Não_Tenham_Sido_Informadas_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaReanalisarAnalise();
            var analiseTela = AnaliseTela();
            analiseTela.Passagens.Clear();

            solicitacao.AnalisarPassagem(analiseTela, EspeciePagamento(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Passagem_Em_Que_As_Passagens_Informadas_Não_Contenham_Todos_Os_Roteiros_Necessários_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaReanalisarAnalise();
            var analiseTela = AnaliseTela();
            analiseTela.Passagens.Remove(analiseTela.Passagens.Last());

            solicitacao.AnalisarPassagem(analiseTela, EspeciePagamento(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Passagem_Em_Que_O_Valor_Da_Passagem_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaReanalisarAnalise();
            var analiseTela = AnaliseTela();
            analiseTela.Passagens.First().ValorPassagem = 0;

            solicitacao.AnalisarPassagem(analiseTela, EspeciePagamento(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Passagem_Em_Que_A_Data_Da_Passagem_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaReanalisarAnalise();
            var analiseTela = AnaliseTela();
            analiseTela.Passagens.First().DataPassagem = MinValue;

            solicitacao.AnalisarPassagem(analiseTela, EspeciePagamento(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Passagem_Em_Que_O_Roteiro_Não_Possua_Previsão_De_Voo_E_A_Data_Da_Passagem_Seja_Diferente_Da_Data_De_Início_Do_Roteiro_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaReanalisarAnalise();
            var analiseTela = AnaliseTela();
            solicitacao.RoteirosPassagensAtivos.First().DataPrevisaoVoo = null;
            analiseTela.Passagens.First().Roteiro.DataPrevisaoVoo = null;
            analiseTela.Passagens.First().DataPassagem = analiseTela.Passagens.First().Roteiro.DataHoraInicio.AddDays(1);

            solicitacao.AnalisarPassagem(analiseTela, EspeciePagamento(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Passagem_Em_Que_O_Roteiro_Possua_Previsão_De_Voo_Preenchida_E_A_Data_Da_Passagem_Seja_Menor_Que_A_Data_De_Início_Do_Roteiro_Do_Roteiro_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaReanalisarAnalise();
            var analiseTela = AnaliseTela();
            analiseTela.Passagens.First().DataPassagem = analiseTela.Passagens.First().Roteiro.DataHoraInicio.AddDays(-1);

            solicitacao.AnalisarPassagem(analiseTela, EspeciePagamento(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Passagem_Em_Que_O_Roteiro_Possua_Previsão_De_Voo_Preenchida_E_A_Data_Da_Passagem_Seja_Maior_Que_A_Previsão_De_Voo_Do_Roteiro_Do_Roteiro_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaReanalisarAnalise();
            var analiseTela = AnaliseTela();
            analiseTela.Passagens.First().DataPassagem = analiseTela.Passagens.First().Roteiro.DataPrevisaoVoo.Value.AddDays(1);

            solicitacao.AnalisarPassagem(analiseTela, EspeciePagamento(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Passagem_Em_Que_O_Roteiro_Possua_Passagem_Aérea_E_A_Espécie_De_Pagamento_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaReanalisarAnalise();

            solicitacao.AnalisarPassagem(AnaliseTela(), null, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Passagem_Em_Que_O_Roteiro_Possua_Passagem_Aérea_E_A_Espécie_De_Pagamento_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaReanalisarAnalise();
            var especiePagamento = EspeciePagamento();
            especiePagamento.SituacaoValorID = ESituacaoDiariaEspeciePagamento.CANCELADO;

            solicitacao.AnalisarPassagem(AnaliseTela(), especiePagamento, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Passagem_Realizada_A_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Possuir_Passagens_Ativas_Para_Os_Roteiros()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaReanalisarAnalise();

            solicitacao.AnalisarPassagem(AnaliseTela(), EspeciePagamento(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DiariaCotacaoValida.PassagensAtivas.Any());
            Assert.True(solicitacao.RoteirosPassagensAtivos.All(r => solicitacao.DiariaCotacaoValida.PassagensAtivas.Any(p => p.DiariaSolicitacaoRoteiroID == r.DiariaSolicitacaoRoteiroID)));
        }

        [Test]
        public void Dado_Analisar_Passagem_Realizada_A_Situação_Da_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Ser_Passagem_Analisada()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaReanalisarAnalise();

            solicitacao.AnalisarPassagem(AnaliseTela(), EspeciePagamento(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaCotacao.PASSAGEM_ANALISADA, solicitacao.DiariaCotacaoValida.SituacaoValorID);
        }

        [Test]
        public void Dado_Analisar_Passagem_Realizada_Em_Que_O_Roteiro_Possua_Passagem_Aérea_E_O_Valor_Da_Passagem_Ultrapasse_O_Valor_Limite_Da_Espécie_De_Pagamento_A_Situação_Da_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Ser_Aguardando_Autorização()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaReanalisarAnalise();
            var analise = AnaliseTela();
            var especiePagamento = EspeciePagamento();
            analise.Passagens.First().ValorPassagem += especiePagamento.Valor;

            solicitacao.AnalisarPassagem(analise, especiePagamento, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaCotacao.AGUARDANDO_AUTORIZAÇÃO, solicitacao.DiariaCotacaoValida.SituacaoValorID);
        }

        [Test]
        public void Dado_Analisar_Passagem_Realizada_A_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Possuir_Histórico_Valido()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaReanalisarAnalise();

            solicitacao.AnalisarPassagem(AnaliseTela(), EspeciePagamento(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DiariaCotacaoValida.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaCotacao.Passagem_Analisada && h.SituacaoValorID == solicitacao.DiariaCotacaoValida.SituacaoValorID));
        }

        private DiariaCotacao AnaliseTela()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaReanalisarAnalise();
            var cotacao = DiariaCotacaoBuilder
                .CriarUmaNovaDiariaCotacao()
                .Criar();

            foreach (var roteiro in solicitacao.RoteirosAtivos)
            {
                var passagem = DiariaCotacaoPassagemBuilder
                    .CriarUmaNovaDiariaCotacaoPassagem()
                    .ComRoteiro(roteiro)
                    .ComDataPassagem(roteiro.DataHoraInicio)
                    .ComValorPassagem(100)
                    .Criar();
                cotacao.Passagens.Add(passagem);
            }

            return cotacao;
        }
        private DiariaSolicitacao SolicitacaoCotacaoValidaParaReanalisarAnalise()
        {
            var cotacao = DiariaCotacaoBuilder
                .CriarUmaNovaDiariaCotacao()
                .ComSituacao(ESituacaoDiariaCotacao.AGUARDANDO_ANÁLISE_DA_PASSAGEM)
                .Criar();
            var dataInicioPermanencia = Now.AddDays(20);
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComDiariaSolicitacaoRoteiroID(1)
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComDataHoraInicio(dataInicioPermanencia)
                .ComMeioTransporte(EMeioTransporte.Aéreo)
                .ComDataPrevisaoVoo(dataInicioPermanencia.AddDays(1))
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .Criar();
            var roteiroVolta = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComDiariaSolicitacaoRoteiroID(2)
                .ComNumero(roteiroIda.Numero + 1)
                .ComDataHoraInicio(dataInicioPermanencia.AddDays(2))
                .ComMeioTransporte(EMeioTransporte.Ônibus)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .Criar();
            var solicitacao = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComCotacaoValida(cotacao)
                .AdicionarRoteiro(roteiroIda)
                .AdicionarRoteiro(roteiroVolta)
                .Criar();

            cotacao.Solicitacao = solicitacao;
            return solicitacao;
        }
        private DiariaEspeciePagamento EspeciePagamento()
        {
            return DiariaEspeciePagamentoBuilder
                .CriarUmaNovaEspeciePagamento()
                .ComValor(500)
                .ComSituacao(ESituacaoDiariaEspeciePagamento.ATIVO)
                .Criar();
        }
    }
}