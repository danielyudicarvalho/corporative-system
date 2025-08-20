namespace Test.Logic.Modules.Service.Diaria.Cotacao
{
    using Builders.Diaria;
    using Builders.Diaria.Cotacao;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.Cotacao;
    using global::Domain.Logic.Entities.Diaria.EspeciePagamento;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaCotarPassagemTest
    {
        [Test]
        public void Dado_Analisar_Passagem_Em_Que_A_Solicitação_De_Diária_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaPorEspecie(It.IsAny<EEspeciePagamento>())).Returns(EspeciePagamento());

            var solicitacao = _service.AnalisarPassagem(Guid.NewGuid(), null, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Passagem_Realizada_A_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Possuir_Passagens_Ativas_Para_Os_Roteiros()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaReanalisarAnalise();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaPorEspecie(It.IsAny<EEspeciePagamento>())).Returns(EspeciePagamento());

            solicitacao = _service.AnalisarPassagem(solicitacao.Id, AnaliseTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DiariaCotacaoValida.PassagensAtivas.Any());
            Assert.True(solicitacao.RoteirosPassagensAtivos.All(r => solicitacao.DiariaCotacaoValida.PassagensAtivas.Any(p => p.DiariaSolicitacaoRoteiroID == r.DiariaSolicitacaoRoteiroID)));
        }

        [Test]
        public void Dado_Analisar_Passagem_Realizada_A_Situação_Da_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Ser_Passagem_Analisada()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaReanalisarAnalise();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaPorEspecie(It.IsAny<EEspeciePagamento>())).Returns(EspeciePagamento());

            solicitacao = _service.AnalisarPassagem(solicitacao.Id, AnaliseTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaCotacao.PASSAGEM_ANALISADA, solicitacao.DiariaCotacaoValida.SituacaoValorID);
        }

        [Test]
        public void Dado_Analisar_Passagem_Realizada_Em_Que_O_Roteiro_Possua_Passagem_Aérea_E_O_Valor_Da_Passagem_Ultrapasse_O_Valor_Da_Espécie_De_Pagamento_A_Situação_Da_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Ser_Aguardando_Autorização()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaReanalisarAnalise();
            var analise = AnaliseTela();
            var especiePagamento = EspeciePagamento();
            analise.Passagens.First().ValorPassagem += especiePagamento.Valor;
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaPorEspecie(It.IsAny<EEspeciePagamento>())).Returns(especiePagamento);

            solicitacao = _service.AnalisarPassagem(solicitacao.Id, analise, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaCotacao.AGUARDANDO_AUTORIZAÇÃO, solicitacao.DiariaCotacaoValida.SituacaoValorID);
        }

        [Test]
        public void Dado_Analisar_Passagem_Realizada_A_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Possuir_Histórico_Valido()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaReanalisarAnalise();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaPorEspecie(It.IsAny<EEspeciePagamento>())).Returns(EspeciePagamento());

            solicitacao = _service.AnalisarPassagem(solicitacao.Id, AnaliseTela(), _usuarioLogado);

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
                    .ComDiariaSolicitacaoRoteiroID(roteiro.DiariaSolicitacaoRoteiroID)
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