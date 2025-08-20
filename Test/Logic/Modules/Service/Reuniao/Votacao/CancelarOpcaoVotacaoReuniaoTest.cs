namespace Test.Logic.Modules.Service.Reuniao.Votacao
{
    using Builders.Reuniao.Votacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Reuniao;
    using global::Domain.Logic.Entities.Reuniao.Votacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    public partial class ReuniaoServiceTest
    {
        const int _reunicaoVotacaoOpcaoCancelarID = 123;

        [Test]
        public void Dado_Cancelar_Opção_Votação_Em_Que_A_Reunião_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));

            var reuniao = _service.CancelarOpcaoVotacao(Guid.NewGuid(), _reunicaoVotacaoOpcaoCancelarID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Opção_Votação_Em_Que_A_Reunião_Não_Esteja_Com_A_Situação_Em_Andamento_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaCancelarOpcaoVotacao();
            reuniao.SituacaoValorID = ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.CancelarOpcaoVotacao(reuniao.Codigo, _reunicaoVotacaoOpcaoCancelarID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Opção_Votação_Em_Que_A_Reunião_Não_Possua_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaCancelarOpcaoVotacao();
            reuniao.Votacoes.Clear();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.CancelarOpcaoVotacao(reuniao.Codigo, _reunicaoVotacaoOpcaoCancelarID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Opção_Votação_Em_Que_A_Votação_Não_Seja_Do_Tipo_Por_Opção_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaCancelarOpcaoVotacao();
            reuniao.Votacoes.Last().TipoVotacaoValorID = ETipoVotacaoReuniao.Maioria_Simples;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.CancelarOpcaoVotacao(reuniao.Codigo, _reunicaoVotacaoOpcaoCancelarID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Opção_Votação_Em_Que_A_Reunião_Não_Possua_Votação_Com_A_Situação_Aguardando_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaCancelarOpcaoVotacao();
            reuniao.Votacoes.First().SituacaoValorID = ESituacaoReuniaoVotacao.CANCELADA;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.CancelarOpcaoVotacao(reuniao.Codigo, _reunicaoVotacaoOpcaoCancelarID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Opção_Votação_Em_Que_A_Reunião_Possua_Votação_Com_A_Situação_Em_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaCancelarOpcaoVotacao();
            reuniao.Votacoes.First().SituacaoValorID = ESituacaoReuniaoVotacao.EM_VOTAÇÃO;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.CancelarOpcaoVotacao(reuniao.Codigo, _reunicaoVotacaoOpcaoCancelarID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Opção_Votação_Em_Que_Votação_Não_Possua_A_Opção_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaCancelarOpcaoVotacao());

            var reuniao = _service.CancelarOpcaoVotacao(Guid.NewGuid(), 1, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Opção_Votação_Em_Que_A_Opção_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaCancelarOpcaoVotacao();
            reuniao.Votacoes.First().Opcoes.First(o => o.ReuniaoVotacaoOpcaoID == _reunicaoVotacaoOpcaoCancelarID).SituacaoValorID = ESituacaoReuniaoVotacaoOpcao.CANCELADA;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.CancelarOpcaoVotacao(reuniao.Codigo, _reunicaoVotacaoOpcaoCancelarID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Opção_Votação_Em_Que_Todas_As_Regras_De_Negócio_Sejam_Atendidas_Não_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaCancelarOpcaoVotacao());

            var reuniao = _service.CancelarOpcaoVotacao(Guid.NewGuid(), _reunicaoVotacaoOpcaoCancelarID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Opção_Votação_Realizada_A_Situação_Da_Opção_Deve_Ser_Cancelada()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaCancelarOpcaoVotacao());

            var reuniao = _service.CancelarOpcaoVotacao(Guid.NewGuid(), _reunicaoVotacaoOpcaoCancelarID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoVotacaoOpcao.CANCELADA, reuniao.Votacoes.Last().Opcoes.First(o => o.ReuniaoVotacaoOpcaoID == _reunicaoVotacaoOpcaoCancelarID).SituacaoValorID);
        }

        [Test]
        public void Dado_Cancelar_Opção_Votação_Realizada_Os_Campos_De_Atualização_Da_Opção_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaCancelarOpcaoVotacao());

            var reuniao = _service.CancelarOpcaoVotacao(Guid.NewGuid(), _reunicaoVotacaoOpcaoCancelarID, _usuarioLogado);

            var opcaoCancelada = reuniao.Votacoes.Last().Opcoes.First(o => o.ReuniaoVotacaoOpcaoID == _reunicaoVotacaoOpcaoCancelarID);
            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, opcaoCancelada.DataAtualizacao?.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, opcaoCancelada.UsuarioAtualizacaoID);
        }

        private Reuniao ReuniaoValidaParaCancelarOpcaoVotacao()
        {
            var opcao = ReuniaoVotacaoOpcaoBuilder
                .CriarUmaNovaOpcao()
                .ComReuniaoVotacaoOpcaoID(_reunicaoVotacaoOpcaoCancelarID)
                .ComDescricao("Opção")
                .ComSituacao(ESituacaoReuniaoVotacaoOpcao.ATIVA)
                .Criar();
            var votacao = ReuniaoVotacaoBuilder
                .CriarUmaNovaVotacao()
                .ComSituacao(ESituacaoReuniaoVotacao.AGUARDANDO_VOTAÇÃO)
                .ComTipoVotacao(ETipoVotacaoReuniao.Por_Opção)
                .AdicionarOpcao(opcao)
                .Criar();
            var reuniao = ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.EM_ANDAMENTO)
                .AdicionarVotacao(votacao)
                .Criar();

            votacao.Reuniao = reuniao;
            return reuniao;
        }
    }
}