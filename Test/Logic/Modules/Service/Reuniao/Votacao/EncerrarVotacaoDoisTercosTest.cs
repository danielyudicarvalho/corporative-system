namespace Test.Logic.Modules.Service.Reuniao.Votacao
{
    using global::Domain.Logic.ConstantTypes.Reuniao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    public partial class ReuniaoServiceTest
    {
        [Test]
        public void Ao_Encerrar_Votacao_Do_Tipo_Dois_Tercos_E_O_Resultado_For_Empate_O_Campo_Resultado_Deve_Ser_Rejeitado_E_O_Campo_Resultado_Final_Deve_Ser_Rejeitado()
        {
            var reuiniaoBD = ReuniaoValidaParaEncerrarVotacao();
            reuiniaoBD.Votacoes.Last().ParticipantesVotacao.First(x => x.VotoValorID == ETipoOpcaoVotoReuniao.Abster___se).VotoValorID = ETipoOpcaoVotoReuniao.Contrário;
            reuiniaoBD.Votacoes.Last().TipoVotacaoValorID = ETipoVotacaoReuniao.______________2__3;
            reuiniaoBD.Votacoes.Last().Reuniao = reuiniaoBD;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(EResultadoVotacao.Rejeitado, reuniao.Votacoes.Last().ResultadoVotacaoValorID);
            Assert.AreEqual(EResultadoVotacao.Rejeitado, reuniao.Votacoes.Last().ResultadoFinalVotacaoValorID);
            Assert.AreEqual(ETipoVotacaoReuniao.______________2__3, reuniao.Votacoes.Last().TipoVotacaoValorID);
        }

        [Test]
        public void Ao_Encerrar_Votacao_Do_Tipo_Dois_Tercos_E_E_A_Maioria_For_Favoravel_Mas_For_Menor_Que_Dois_Tercos_Dos_Participantes_O_Campo_Resultado_Deve_Ser_Rejeitado_E_O_Campo_Resultado_Final_Deve_Ser_Rejeitado()
        {
            var reuiniaoBD = ReuniaoValidaParaEncerrarVotacao();
            reuiniaoBD.Votacoes.Last().TipoVotacaoValorID = ETipoVotacaoReuniao.______________2__3;
            reuiniaoBD.Votacoes.Last().Reuniao = reuiniaoBD;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(EResultadoVotacao.Rejeitado, reuniao.Votacoes.Last().ResultadoVotacaoValorID);
            Assert.AreEqual(EResultadoVotacao.Rejeitado, reuniao.Votacoes.Last().ResultadoFinalVotacaoValorID);
            Assert.AreEqual(ETipoVotacaoReuniao.______________2__3, reuniao.Votacoes.Last().TipoVotacaoValorID);
        }

        [Test]
        public void Ao_Encerrar_Votacao_Do_Tipo_Dois_Tercos_E_O_Resultado_For_Maioria_Aprovado_O_Campo_Resultado_Deve_Ser_Aprovado_E_O_Campo_Resultado_Final_Deve_Ser_Aprovado()
        {
            var reuiniaoBD = ReuniaoValidaParaEncerrarVotacao();
            reuiniaoBD.Votacoes.Last().TipoVotacaoValorID = ETipoVotacaoReuniao.______________2__3;
            reuiniaoBD.Votacoes.Last().ParticipantesVotacao.First(x => x.VotoValorID == ETipoOpcaoVotoReuniao.Abster___se).VotoValorID = ETipoOpcaoVotoReuniao.Favorável;
            reuiniaoBD.Votacoes.Last().Reuniao = reuiniaoBD;

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(EResultadoVotacao.Aprovado, reuniao.Votacoes.Last().ResultadoVotacaoValorID);
            Assert.AreEqual(EResultadoVotacao.Aprovado, reuniao.Votacoes.Last().ResultadoFinalVotacaoValorID);
            Assert.AreEqual(ETipoVotacaoReuniao.______________2__3, reuniao.Votacoes.Last().TipoVotacaoValorID);
        }
    }
}