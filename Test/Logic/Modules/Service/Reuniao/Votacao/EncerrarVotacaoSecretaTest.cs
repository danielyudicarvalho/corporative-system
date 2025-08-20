namespace Test.Logic.Modules.Service.Reuniao.Votacao
{
    using global::Domain.Logic.ConstantTypes.Reuniao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;
    public partial class ReuniaoServiceTest
    {
        [Test]
        public void Ao_Encerrar_Votacao_Do_Tipo_Secreta_E_A_Quantidade_De_Votos_Favoravel_For_Maior_O_Resultado_Deve_Ser_Aprovado_E_O_Resultado_Final_Aprovado()
        {
            var reuiniaoBD = ReuniaoValidaParaEncerrarVotacao();
            reuiniaoBD.Votacoes.Last().TipoVotacaoValorID = ETipoVotacaoReuniao.Secreta;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(EResultadoVotacao.Aprovado, reuniao.Votacoes.Last().ResultadoVotacaoValorID);
            Assert.AreEqual(EResultadoVotacao.Aprovado, reuniao.Votacoes.Last().ResultadoFinalVotacaoValorID);
            Assert.AreEqual(ETipoVotacaoReuniao.Secreta, reuniao.Votacoes.Last().TipoVotacaoValorID);
        }

        [Test]
        public void Ao_Encerrar_Votacao_Do_Tipo_Secreta_E_O_Resultado_For_Empate_O_Campo_Resultado_Deve_Ser_Empate_E_O_Campo_Resultado_Final_Deve_Estar_Nulo()
        {
            var reuiniaoBD = ReuniaoValidaParaEncerrarVotacao();
            reuiniaoBD.Votacoes.Last().ParticipantesVotacao.First(x => x.VotoValorID == ETipoOpcaoVotoReuniao.Abster___se).VotoValorID = ETipoOpcaoVotoReuniao.Contrário;
            reuiniaoBD.Votacoes.Last().TipoVotacaoValorID = ETipoVotacaoReuniao.Secreta;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(EResultadoVotacao.Empate, reuniao.Votacoes.Last().ResultadoVotacaoValorID);
            Assert.AreEqual(null, reuniao.Votacoes.Last().ResultadoFinalVotacaoValorID);
            Assert.AreEqual(ETipoVotacaoReuniao.Secreta, reuniao.Votacoes.Last().TipoVotacaoValorID);
        }

        [Test]
        public void Ao_Encerrar_Votacao_Do_Tipo_Secreta_E_A_Quantidade_De_Votos_Contrario_For_Maior_O_Campo_Resultado_Deve_Ser_Rejeitado_E_O_Campo_Resultado_Final_Deve_Estar_Rejeitado()
        {
            var reuiniaoBD = ReuniaoValidaParaEncerrarVotacao();
            reuiniaoBD.Votacoes.Last().ParticipantesVotacao.First(x => x.VotoValorID == ETipoOpcaoVotoReuniao.Abster___se).VotoValorID = ETipoOpcaoVotoReuniao.Contrário;
            reuiniaoBD.Votacoes.Last().ParticipantesVotacao.First(x => !x.VotoValorID.HasValue).DataVoto = Now;
            reuiniaoBD.Votacoes.Last().ParticipantesVotacao.First(x => !x.VotoValorID.HasValue).VotoValorID = ETipoOpcaoVotoReuniao.Contrário;
            reuiniaoBD.Votacoes.Last().TipoVotacaoValorID = ETipoVotacaoReuniao.Secreta;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(EResultadoVotacao.Rejeitado, reuniao.Votacoes.Last().ResultadoVotacaoValorID);
            Assert.AreEqual(EResultadoVotacao.Rejeitado, reuniao.Votacoes.Last().ResultadoFinalVotacaoValorID);
            Assert.AreEqual(ETipoVotacaoReuniao.Secreta, reuniao.Votacoes.Last().TipoVotacaoValorID);
        }
    }
}