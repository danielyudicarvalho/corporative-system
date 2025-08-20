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
        public void Ao_Complementar_A_Instrucao_Do_Auto_De_Infração_Que_Não_Exista_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var autoInfracao = _service.ComplementarInstrucao(AutoInfracaoComplementacaoBuilder.CriarNovaComplementacaoBuilder().Criar(), _usuarioLogado);

            Assert.False(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Complementar_A_Instrucao_Do_Auto_De_Infração_E_O_Mesmo_Nao_Possuir_Instrucao_Retornar_Quebra_De_Regra()
        {
            var aiBD = AutoComplementacaoInstrucao();
            aiBD.Instrucoes.Clear();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(aiBD);

            var autoInfracao = _service.ComplementarInstrucao(AutoInfracaoComplementacaoBuilder.CriarNovaComplementacaoBuilder().ComArtID(1).Criar(), _usuarioLogado);

            Assert.False(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Complementar_A_Instrucao_Do_Auto_De_Infração_E_Nao_Informar_O_Profissional_Ou_A_Empresa_Retornar_Quebra_De_Regra()
        {
            var aiBD = AutoComplementacaoInstrucao();
            

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(aiBD);

            var autoInfracao = _service.ComplementarInstrucao(AutoInfracaoComplementacaoBuilder.CriarNovaComplementacaoBuilder().ComArtID(1).Criar(), _usuarioLogado);

            Assert.False(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Complementar_A_Instrucao_Do_Auto_De_Infração_E_Informar_O_Profissional_E_A_Empresa_Na_Mesma_Instrucao_Retornar_Quebra_De_Regra()
        {
            var aiBD = AutoComplementacaoInstrucao();


            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(aiBD);

            var autoInfracao = _service.ComplementarInstrucao(AutoInfracaoComplementacaoBuilder.CriarNovaComplementacaoBuilder()
                .ComArtID(1)
                .ComProfissionalPessoaID(5)
                .ComEmpresaPessoaID(6)
                .Criar(), _usuarioLogado);

            Assert.False(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Complementar_A_Instrucao_Do_Auto_De_Infração_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var aiBD = AutoComplementacaoInstrucao();


            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(aiBD);

            var autoInfracao = _service.ComplementarInstrucao(AutoInfracaoComplementacaoBuilder.CriarNovaComplementacaoBuilder()
                .ComArtID(1)
                .ComProfissionalPessoaID(5)
                .Criar(), _usuarioLogado);

            Assert.True(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Complementar_A_Instrucao_Do_Auto_De_Infração_A_Ultima_Isntruca_Deve_Possuir_Uma_Complementacao_Ativa()
        {
            var aiBD = AutoComplementacaoInstrucao();


            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(aiBD);

            var autoInfracao = _service.ComplementarInstrucao(AutoInfracaoComplementacaoBuilder.CriarNovaComplementacaoBuilder()
                .ComArtID(1)
                .ComProfissionalPessoaID(5)
                .Criar(), _usuarioLogado);

            Assert.True(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoAIComplementacaoDefesaInstrucao.ATIVO, autoInfracao.Instrucoes.Last().Complementacao.SituacaoValorID);
        }


        [Test]
        public void Ao_Complementar_A_Instrucao_Do_Auto_De_Infração_E_Informar_Um_Profissional_O_Mesmo_Deve_Corresponder_A_Complementacao()
        {
            var aiBD = AutoComplementacaoInstrucao();


            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(aiBD);


            var complementacaoView = AutoInfracaoComplementacaoBuilder.CriarNovaComplementacaoBuilder()
                .ComArtID(1)
                .ComProfissionalPessoaID(5)
                .Criar();

            var autoInfracao = _service.ComplementarInstrucao(complementacaoView, _usuarioLogado);

            Assert.True(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(complementacaoView.ProfissionalPessoaID, autoInfracao.Instrucoes.Last().Complementacao.ProfissionalPessoaID);
        }

        [Test]
        public void Ao_Complementar_A_Instrucao_Do_Auto_De_Infração_E_Informar_Uma_Empresa_A_Mesma_Deve_Corresponder_A_Complementacao()
        {
            var aiBD = AutoComplementacaoInstrucao();


            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(aiBD);


            var complementacaoView = AutoInfracaoComplementacaoBuilder.CriarNovaComplementacaoBuilder()
                .ComArtID(1)
                .ComEmpresaPessoaID(5)
                .Criar();

            var autoInfracao = _service.ComplementarInstrucao(complementacaoView, _usuarioLogado);

            Assert.True(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(complementacaoView.EmpresaPessoaID, autoInfracao.Instrucoes.Last().Complementacao.EmpresaPessoaID);
        }

        [Test]
        public void Ao_Complementar_A_Instrucao_Do_Auto_De_Infração_E_Informar_Uma_ART_A_Mesma_Deve_Corresponder_A_Complementacao()
        {
            var aiBD = AutoComplementacaoInstrucao();


            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(aiBD);


            var complementacaoView = AutoInfracaoComplementacaoBuilder.CriarNovaComplementacaoBuilder()
                .ComArtID(1)
                .ComEmpresaPessoaID(5)
                .ComArtID(898)
                .Criar();

            var autoInfracao = _service.ComplementarInstrucao(complementacaoView, _usuarioLogado);

            Assert.True(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(complementacaoView.EmpresaPessoaID, autoInfracao.Instrucoes.Last().Complementacao.EmpresaPessoaID);
            Assert.AreEqual(complementacaoView.ArtID, autoInfracao.Instrucoes.Last().Complementacao.ArtID);
        }

        [Test]
        public void Ao_Complementar_A_Instrucao_Do_Auto_De_Infração_E_Informar_Uma_Observação_A_Mesma_Deve_Corresponder_A_Complementacao()
        {
            var aiBD = AutoComplementacaoInstrucao();


            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(aiBD);


            var complementacaoView = AutoInfracaoComplementacaoBuilder.CriarNovaComplementacaoBuilder()
                .ComArtID(1)
                .ComEmpresaPessoaID(5)
                .ComArtID(898)
                .ComObservacao("Teste Teste TEste")
                .Criar();

            var autoInfracao = _service.ComplementarInstrucao(complementacaoView, _usuarioLogado);

            Assert.True(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(complementacaoView.EmpresaPessoaID, autoInfracao.Instrucoes.Last().Complementacao.EmpresaPessoaID);
            Assert.AreEqual(complementacaoView.Observacao, autoInfracao.Instrucoes.Last().Complementacao.Observacao);
        }

        [Test]
        public void Ao_Complementar_A_Instrucao_Do_Auto_De_Infração_O_Usuario_De_Cadastro_Deve_Corresponder_Ao_Usuario_Logado()
        {
            var aiBD = AutoComplementacaoInstrucao();


            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(aiBD);


            var complementacaoView = AutoInfracaoComplementacaoBuilder.CriarNovaComplementacaoBuilder()
                .ComArtID(1)
                .ComEmpresaPessoaID(5)
                .ComArtID(898)
                .ComObservacao("Teste Teste TEste")
                .Criar();

            var autoInfracao = _service.ComplementarInstrucao(complementacaoView, _usuarioLogado);

            Assert.True(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, autoInfracao.Instrucoes.Last().Complementacao.UsuarioCadastroID);
          
        }

        [Test]
        public void Ao_Complementar_A_Instrucao_Do_Auto_De_Infração_A_Data_Do_Cadastro_Deve_Corresponder_Hoje()
        {
            var aiBD = AutoComplementacaoInstrucao();


            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(aiBD);


            var complementacaoView = AutoInfracaoComplementacaoBuilder.CriarNovaComplementacaoBuilder()
                .ComArtID(1)
                .ComEmpresaPessoaID(5)
                .ComArtID(898)
                .ComObservacao("Teste Teste TEste")
                .Criar();

            var autoInfracao = _service.ComplementarInstrucao(complementacaoView, _usuarioLogado);

            Assert.True(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(DateTime.Today, autoInfracao.Instrucoes.Last().Complementacao.DataCadastro.Date);

        }
        private AutoInfracao AutoComplementacaoInstrucao()
        {
            return AutoInfracaoBuilder
                .CriarUmNovoAutoInfracao()
                .ComSituacaoValorID(ESituacaoAutoInfracao.GERADO)
                .ComAutoInfracaoID(1)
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
