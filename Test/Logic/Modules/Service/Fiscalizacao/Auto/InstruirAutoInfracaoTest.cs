namespace Test.Logic.Modules.Service.Fiscalizacao.Auto
{
    using System;
    using System.Linq;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Fiscalizacao.Auto;
    using Test.Logic.Builders.Fiscalizacao.Auto;
    public partial class AutoInfracaoServiceTest
    {
        [Test]
        public void Ao_Instruir_Um_Auto_De_Infração_Que_Não_Exista_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var autoInfracao = _service.Instruir(1,string.Empty,null,string.Empty, _usuarioLogado);

            Assert.False(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Instruir_Um_Auto_De_Infração_Cuja_Situacao_For_Arquivado_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AutoInstrucao(ESituacaoAutoInfracao.ARQUIVADO));

            var autoInfracao = _service.Instruir(1, string.Empty, null, string.Empty, _usuarioLogado);

            Assert.False(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Instruir_Um_Auto_De_Infração_Cuja_Situacao_For_REGULARIZADO_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AutoInstrucao(ESituacaoAutoInfracao.REGULARIZADO));

            var autoInfracao = _service.Instruir(1, string.Empty, null, string.Empty, _usuarioLogado);

            Assert.False(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Instruir_Um_Auto_De_Infração_Cuja_Situacao_For_SUBSTITUÍDO_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AutoInstrucao(ESituacaoAutoInfracao.SUBSTITUÍDO));

            var autoInfracao = _service.Instruir(1, string.Empty, null, string.Empty, _usuarioLogado);

            Assert.False(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Instruir_Um_Auto_De_Infração_Cuja_Situacao_For_PROCESSO_GERADO_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AutoInstrucao(ESituacaoAutoInfracao.PROCESSO_GERADO));

            var autoInfracao = _service.Instruir(1, string.Empty, null, string.Empty, _usuarioLogado);

            Assert.False(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Instruir_Um_Auto_De_Infração_E_Nao_Informar_A_Descricao_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AutoInstrucao(ESituacaoAutoInfracao.GERAR_PROCESSO));

            var autoInfracao = _service.Instruir(1, string.Empty, null, string.Empty, _usuarioLogado);

            Assert.False(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Instruir_Um_Auto_De_Infração_E_Nao_For_Possivel_Salvar_Os_Anexos_Da_Instrucao_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AutoInstrucao(ESituacaoAutoInfracao.GERAR_PROCESSO));

            anexoService.Setup(x => x.Inserir(It.IsAny<List<Anexo>>(),It.IsAny<string>(), It.IsAny<string>(),It.IsAny<int>(),It.IsAny<UsuarioLogado>())).Returns(new Anexo{EhValido =  false});

            var autoInfracao = _service.Instruir(1, "Teste", AnexosInstruir(), "bd", _usuarioLogado);

            Assert.False(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Instruir_Um_Auto_De_Infração_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AutoInstrucao(ESituacaoAutoInfracao.GERAR_PROCESSO));


            var autoInfracao = _service.Instruir(1, "Teste", new List<Anexo>(), "bd", _usuarioLogado);

            Assert.True(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Instruir_Um_Auto_De_Infração_Deve_Possuir_A_Ultima_Instrucao_Ativa()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AutoInstrucao(ESituacaoAutoInfracao.GERAR_PROCESSO));
            var texto = "Teste";

            var autoInfracao = _service.Instruir(1, texto, new List<Anexo>(), "bd", _usuarioLogado);

            Assert.True(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoInstrucaoAI.ATIVO,autoInfracao.Instrucoes.Last().SituacaoValorID);
            Assert.AreEqual(texto, autoInfracao.Instrucoes.Last().Descricao);
            Assert.AreEqual(_usuarioLogado.UsuarioID, autoInfracao.Instrucoes.Last().UsuarioCadastroID);
            Assert.AreEqual(DateTime.Today, autoInfracao.Instrucoes.Last().DataCadastro.Date);
        }

        private AutoInfracao AutoInstrucao(ESituacaoAutoInfracao situacao)
        {
            return AutoInfracaoBuilder
                .CriarUmNovoAutoInfracao()
                .ComSituacaoValorID(situacao)
                .ComAutoInfracaoID(1)
                .Criar();
        }

        private List<Anexo> AnexosInstruir()
        {
            return new List<Anexo> {new Anexo {Arquivo =  new byte[6]}};
        }

    }
}
