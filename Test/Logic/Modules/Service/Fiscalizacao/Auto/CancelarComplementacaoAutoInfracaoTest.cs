namespace Test.Logic.Modules.Service.Fiscalizacao.Auto
{
    using System;
    using System.Linq;
    using Moq;
    using NUnit.Framework;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Fiscalizacao.Auto;
    using Test.Logic.Builders.Fiscalizacao.Auto;
    public partial class AutoInfracaoServiceTest
    {
        [Test]
        public void Ao_Cancelar_Uma_Complementacao_Do_Auto_De_Infração_Que_Não_Exista_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var autoInfracao = _service.CancelarComplementacao(1,1, _usuarioLogado);

            Assert.False(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Uma_Complementacao_Do_Auto_De_Infração_Que_A_Mesma_Nao_For_Encontrada_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AutoComplementacao());

            var autoInfracao = _service.CancelarComplementacao(1, 2, _usuarioLogado);

            Assert.False(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Uma_Complementacao_Do_Auto_De_Infração_Que_A_Mesma_Nao_Estiver_Ativa_Retornar_Quebra_De_Regra()
        {
            var aiBD = AutoComplementacao();
            aiBD.Complementacoes.First().SituacaoValorID = ESituacaoAIComplementacaoDefesaInstrucao.CANCELADO;

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(aiBD);

            var autoInfracao = _service.CancelarComplementacao(1, 1, _usuarioLogado);

            Assert.False(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Uma_Complementacao_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var aiBD = AutoComplementacao();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(aiBD);

            var autoInfracao = _service.CancelarComplementacao(1, 1, _usuarioLogado);

            Assert.True(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Uma_Complementacao_A_Situacao_Da_Mesma_Deve_Ser_Cancelada()
        {
            var aiBD = AutoComplementacao();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(aiBD);

            var autoInfracao = _service.CancelarComplementacao(1, 1, _usuarioLogado);

            Assert.True(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoAIComplementacaoDefesaInstrucao.CANCELADO, autoInfracao.Complementacoes.First().SituacaoValorID);


        }


        [Test]
        public void Ao_Cancelar_Uma_Complementacao_O_Usuario_De_Atualizacao_Da_Mesma_Deve_Ser_O_Logado()
        {
            var aiBD = AutoComplementacao();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(aiBD);

            var autoInfracao = _service.CancelarComplementacao(1, 1, _usuarioLogado);

            Assert.True(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, autoInfracao.Complementacoes.First().UsuarioAtualizacaoID);
        }

        [Test]
        public void Ao_Cancelar_Uma_Complementacao_A_Data_De_Atualizacao_Da_Mesma_Deve_Ser_O_Hoje()
        {
            var aiBD = AutoComplementacao();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(aiBD);

            var autoInfracao = _service.CancelarComplementacao(1, 1, _usuarioLogado);

            Assert.True(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(DateTime.Today, autoInfracao.Complementacoes.First().DataAtualizacao.Value.Date);
        }



        private AutoInfracao AutoComplementacao()
        {
            return AutoInfracaoBuilder
                .CriarUmNovoAutoInfracao()
                .ComSituacaoValorID(ESituacaoAutoInfracao.GERADO)
                .ComAutoInfracaoID(1)
                .ComComplementacao(AutoInfracaoComplementacaoBuilder
                    .CriarNovaComplementacaoBuilder()
                    .ComAutoInfracaoComplementacaoID(1)
                    .ComSituacaoValorID(ESituacaoAIComplementacaoDefesaInstrucao.ATIVO)
                    .ComProfissionalPessoaID(98)
                    .ComArtID(158)
                    .Criar())
                .ComInstrucao(AutoInfracaoInstrucaoBuilder.CriarUmaNovaInstrucao()
                    .ComAutoInfracaoID(1)
                    .ComDescricao("Teste teste")
                    .ComAutoInfracaoInstrucaoID(1)
                    .ComSituacaoValorID(ESituacaoInstrucaoAI.ATIVO)
                    .ComDataCadastro(DateTime.Today)
                    .ComUsuarioCadastroID(989)
                    .Criar())
                .Criar();
        }

    }
}
