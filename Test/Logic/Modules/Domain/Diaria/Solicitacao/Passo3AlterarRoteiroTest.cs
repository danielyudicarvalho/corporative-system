namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
{
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class DiariaSolicitacaoTest
    {
        [Test]
        public void Dado_Alterar_Roteiro_Em_Que_A_Situação_Da_Solicitação_De_Diária_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_CORREÇÃO;
            var roteiro = solicitacao.Roteiros.First();
            roteiro.DataHoraInicio = roteiro.DataHoraInicio.AddMinutes(10);
            roteiro.DataHoraFim = roteiro.DataHoraFim.AddMinutes(10);
            roteiro.MunicipioOrigemID = roteiro.MunicipioDestinoID;
            roteiro.MunicipioDestinoID = roteiro.MunicipioOrigemID + 10;
            roteiro.MeioTransporteValorID = EMeioTransporte.Ônibus;
            solicitacao.Roteiros.Remove(solicitacao.Roteiros.Last());

            solicitacao.AlterarRoteiro(roteiro, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Roteiro_Em_Que_O_Roteiro_Não_Exista_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            var roteiro = solicitacao.Roteiros.First();
            roteiro.DataHoraInicio = roteiro.DataHoraInicio.AddMinutes(10);
            roteiro.DataHoraFim = roteiro.DataHoraFim.AddMinutes(10);
            roteiro.MunicipioOrigemID = roteiro.MunicipioDestinoID;
            roteiro.MunicipioDestinoID = roteiro.MunicipioOrigemID + 10;
            roteiro.MeioTransporteValorID = EMeioTransporte.Ônibus;
            solicitacao.Roteiros.Clear();

            solicitacao.AlterarRoteiro(roteiro, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Roteiro_Em_Que_O_Roteiro_Não_Esteja_Válido_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            var roteiro = solicitacao.Roteiros.First();
            roteiro.DataHoraInicio = roteiro.DataHoraInicio.AddMinutes(10);
            roteiro.DataHoraFim = roteiro.DataHoraFim.AddMinutes(10);
            roteiro.MunicipioOrigemID = roteiro.MunicipioDestinoID;
            roteiro.MunicipioDestinoID = roteiro.MunicipioOrigemID + 10;
            roteiro.MeioTransporteValorID = EMeioTransporte.Ônibus;
            solicitacao.Roteiros.First().Cancelado = true;

            solicitacao.AlterarRoteiro(roteiro, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Roteiro_Realizado_A_Situação_Do_Roteiro_Da_Solicitação_De_Diária_Deve_Ser_Pendente()
        {
            var solicitacao = DiariaSolicitacaoValida();
            var roteiro = solicitacao.Roteiros.First();
            roteiro.DataHoraInicio = roteiro.DataHoraInicio.AddMinutes(10);
            roteiro.DataHoraFim = roteiro.DataHoraFim.AddMinutes(10);
            roteiro.MunicipioOrigemID = roteiro.MunicipioDestinoID;
            roteiro.MunicipioDestinoID = roteiro.MunicipioOrigemID + 10;
            roteiro.MeioTransporteValorID = EMeioTransporte.Ônibus;
            solicitacao.Roteiros.Remove(solicitacao.Roteiros.Last());

            solicitacao.AlterarRoteiro(roteiro, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacaoRoteiro.PENDENTE, solicitacao.Roteiros.First().SituacaoValorID);
        }

        [Test]
        public void Dado_Alterar_Roteiro_Realizado_Os_Roteiros_Ativos_Da_Solicitação_De_Diária_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var solicitacao = DiariaSolicitacaoValida();
            var roteiro = solicitacao.Roteiros.First();
            roteiro.DataHoraInicio = roteiro.DataHoraInicio.AddMinutes(10);
            roteiro.DataHoraFim = roteiro.DataHoraFim.AddMinutes(10);
            roteiro.MunicipioOrigemID = roteiro.MunicipioDestinoID;
            roteiro.MunicipioDestinoID = roteiro.MunicipioOrigemID + 10;
            roteiro.MeioTransporteValorID = EMeioTransporte.Ônibus;
            solicitacao.Roteiros.Remove(solicitacao.Roteiros.Last());

            solicitacao.AlterarRoteiro(roteiro, _usuarioLogado.UsuarioID);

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
    }
}