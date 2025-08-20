namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
{
    using Builders.Diaria;
    using global::Domain.Logic.ConstantTypes;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoTest
    {
        [Test]
        public void Dado_Adicionar_Roteiro_Em_Que_A_Situação_Da_Solicitação_De_Diária_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_CORREÇÃO;
            var roteiro = solicitacao.Roteiros.First();
            roteiro.Numero = 0;
            solicitacao.Roteiros.Clear();

            solicitacao.AdicionarRoteiro(roteiro, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Roteiro_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Roteiro_Pendente()
        {
            var solicitacao = DiariaSolicitacaoValida();
            var roteiro = solicitacao.Roteiros.First();
            roteiro.Numero = 0;
            solicitacao.Roteiros.Clear();

            solicitacao.AdicionarRoteiro(roteiro, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacaoRoteiro.PENDENTE, solicitacao.Roteiros.First().SituacaoValorID);
        }

        [Test]
        public void Dado_Adicionar_Roteiro_Realizado_O_Número_Do_Roteiro_Da_Solicitação_De_Diária_Deve_Ser_O_Último_Número_Do_Roteiro_Mais_Um()
        {
            var solicitacao = DiariaSolicitacaoValida();
            var roteiro = solicitacao.Roteiros.Last();
            roteiro.Numero = 0;
            solicitacao.Roteiros.Remove(roteiro);
            var numero = solicitacao.Roteiros.First().Numero + 1;

            solicitacao.AdicionarRoteiro(roteiro, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(numero, solicitacao.Roteiros.Last().Numero);
        }

        [Test]
        public void Dado_Adicionar_Roteiro_Realizado_O_Roteiro_Da_Solicitação_De_Diária_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var solicitacao = DiariaSolicitacaoValida();
            var roteiro = solicitacao.Roteiros.First();
            solicitacao.Roteiros.Clear();

            solicitacao.AdicionarRoteiro(roteiro, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(roteiro.DataHoraInicio, solicitacao.Roteiros.First().DataHoraInicio);
            Assert.AreEqual(roteiro.MunicipioOrigemID, solicitacao.Roteiros.First().MunicipioOrigemID);
            Assert.AreEqual(roteiro.DataHoraFim, solicitacao.Roteiros.First().DataHoraFim);
            Assert.AreEqual(roteiro.MunicipioDestinoID, solicitacao.Roteiros.First().MunicipioDestinoID);
            Assert.AreEqual(roteiro.MeioTransporteValorID, solicitacao.Roteiros.First().MeioTransporteValorID);
            Assert.AreEqual(roteiro.DataPrevisaoVoo, solicitacao.Roteiros.First().DataPrevisaoVoo);
            Assert.AreEqual(roteiro.ComDeslocamentoTerrestre, solicitacao.Roteiros.First().ComDeslocamentoTerrestre);
            Assert.AreEqual(roteiro.DiariaDeslocamentoTerrestreID, solicitacao.Roteiros.First().DiariaDeslocamentoTerrestreID);
            Assert.AreEqual(roteiro.Retorno, solicitacao.Roteiros.First().Retorno);
            Assert.AreEqual(roteiro.Justificativa, solicitacao.Roteiros.First().Justificativa);
        }

        [Test]
        public void Dado_Adicionar_Roteiro_Realizado_Em_Que_O_Roteiro_Possua_Deslocamento_Terrestre_O_Roteiro_Da_Solicitação_De_Diária_Deve_Possuir_Deslocamento_Terrestre_Preenchido()
        {
            var solicitacao = DiariaSolicitacaoValida();
            var roteiro = solicitacao.Roteiros.First();
            roteiro.ComDeslocamentoTerrestre = true;
            solicitacao.Roteiros.Clear();
            var deslocamentoTerrestre = DiariaDeslocamentoTerrestreBuilder
                .CriarUmaNovaDiariaDeslocamentoTerrestre()
                .ComDiariaDeslocamentoTerrestreID(1)
                .ComQuilometro(10)
                .ComSituacao(ESituacaoDiariaDeslocamentoTerrestre.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            roteiro.DeslocamentoTerrestre = deslocamentoTerrestre;
            roteiro.DiariaDeslocamentoTerrestreID = deslocamentoTerrestre.DiariaDeslocamentoTerrestreID;

            solicitacao.AdicionarRoteiro(roteiro, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, solicitacao.Roteiros.First().DeslocamentoTerrestre);
            Assert.AreEqual(deslocamentoTerrestre.DiariaDeslocamentoTerrestreID, solicitacao.Roteiros.First().DiariaDeslocamentoTerrestreID);
        }
    }
}