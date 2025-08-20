namespace Test.Logic.Modules.Service.Cadastro.ProfissionalSistema
{
    using System;
    using System.Linq;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using static System.DateTime;
    public partial class ProfissionalSistemaServiceTest
    {
        [Test]
        public void Ao_Inserir_Auotrizacao_Para_Analista_Tecnico_E_Nao_Encontralo_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var profissionalSistema = _service.InserirAutorizacaoAnalistaTecnico(1, ETipoAutorizacaoAnalistaTecnico.PARECER_TÉCNICO_PROCESSO_AI, _usuarioLogado);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Auotrizacao_Para_Analista_Tecnico_E_O_Mesmo_Nao_Estiver_Com_A_Situacao_Ativa_Retornar_Quebra_De_Regra()
        {
            var profissionalBD = ProfissionalSistemaAtivo();
            profissionalBD.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalBD);

            var profissionalSistema = _service.InserirAutorizacaoAnalistaTecnico(1, ETipoAutorizacaoAnalistaTecnico.PARECER_TÉCNICO_PROCESSO_AI, _usuarioLogado);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Auotrizacao_Para_Analista_Tecnico_E_O_Mesmo_Ja_Possuir_A_Autrizacao_Sem_Data_Final_Retornar_Quebra_De_Regra()
        {
            var profissionalBD = ProfissionalSistemaAtivo();
            profissionalBD.AutorizacoesAnalistaTecnicos.Add(ProfissionalSistemaAnalistaTecnicoBuilder
                .CriarUmaNovaProfissionalSistemaAnalistaTecnicoBuilder()
                .ComDataInicio(DateTime.Today)
                .ComTipoAutorizacaoValorID(ETipoAutorizacaoAnalistaTecnico.PARECER_TÉCNICO_PROCESSO_AI)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro(DateTime.Now)
                .Criar());

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalBD);

            var profissionalSistema = _service.InserirAutorizacaoAnalistaTecnico(1, ETipoAutorizacaoAnalistaTecnico.PARECER_TÉCNICO_PROCESSO_AI, _usuarioLogado);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Auotrizacao_Para_Analista_Tecnico_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaAtivo());

            var profissionalSistema = _service.InserirAutorizacaoAnalistaTecnico(1, ETipoAutorizacaoAnalistaTecnico.PARECER_TÉCNICO_PROCESSO_AI, _usuarioLogado);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Auotrizacao_Para_Analista_Tecnico_O_Mesmo_Deve_Possuir_A_Autorizacao_Informada()
        {

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaAtivo());

            var profissionalSistema = _service.InserirAutorizacaoAnalistaTecnico(1, ETipoAutorizacaoAnalistaTecnico.PARECER_TÉCNICO_PROCESSO_AI, _usuarioLogado);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAutorizacaoAnalistaTecnico.PARECER_TÉCNICO_PROCESSO_AI,profissionalSistema.AutorizacoesAnalistaTecnicos.Last().TipoAutorizacaoValorID);
            Assert.AreEqual(Today, profissionalSistema.AutorizacoesAnalistaTecnicos.Last().DataInicio);
            Assert.AreEqual(null, profissionalSistema.AutorizacoesAnalistaTecnicos.Last().DataFinal);
        }

        [Test]
        public void Ao_Finalizar_Auotrizacao_Para_Analista_Tecnico_E_Nao_Encontralo_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var profissionalSistema = _service.FinalizarAutorizacaoAnalistaTecnico(1, 0, _usuarioLogado);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Auotrizacao_Para_Analista_Tecnico_E_O_Mesmo_Nao_Possuir_A_Autrizacao_Retornar_Quebra_De_Regra()
        {
            var profissionalBD = ProfissionalSistemaAtivo();
            profissionalBD.AutorizacoesAnalistaTecnicos.Add(ProfissionalSistemaAnalistaTecnicoBuilder
                .CriarUmaNovaProfissionalSistemaAnalistaTecnicoBuilder()
                .ComProfissionalSistemaAnalistaTecnicoID(5)
                .ComDataInicio(DateTime.Today)
                .ComTipoAutorizacaoValorID(ETipoAutorizacaoAnalistaTecnico.PARECER_TÉCNICO_PROCESSO_AI)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro(DateTime.Now)
                .Criar());

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalBD);

            var profissionalSistema = _service.FinalizarAutorizacaoAnalistaTecnico(1, 1, _usuarioLogado);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Auotrizacao_Para_Analista_Tecnico_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
            
        {
            var profissionalBD = ProfissionalSistemaAtivo();
            profissionalBD.AutorizacoesAnalistaTecnicos.Add(ProfissionalSistemaAnalistaTecnicoBuilder
                .CriarUmaNovaProfissionalSistemaAnalistaTecnicoBuilder()
                .ComProfissionalSistemaAnalistaTecnicoID(5)
                .ComDataInicio(DateTime.Today)
                .ComTipoAutorizacaoValorID(ETipoAutorizacaoAnalistaTecnico.PARECER_TÉCNICO_PROCESSO_AI)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro(DateTime.Now)
                .Criar());

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalBD);

            var profissionalSistema = _service.FinalizarAutorizacaoAnalistaTecnico(1, 5, _usuarioLogado);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Auotrizacao_Para_Analista_Tecnico_A_Mesma_Deve_Possuir_A_Data_Final()

        {
            var profissionalBD = ProfissionalSistemaAtivo();
            profissionalBD.AutorizacoesAnalistaTecnicos.Add(ProfissionalSistemaAnalistaTecnicoBuilder
                .CriarUmaNovaProfissionalSistemaAnalistaTecnicoBuilder()
                .ComProfissionalSistemaAnalistaTecnicoID(5)
                .ComDataInicio(DateTime.Today)
                .ComTipoAutorizacaoValorID(ETipoAutorizacaoAnalistaTecnico.PARECER_TÉCNICO_PROCESSO_AI)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro(DateTime.Now)
                .Criar());

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalBD);

            var profissionalSistema = _service.FinalizarAutorizacaoAnalistaTecnico(1, 5, _usuarioLogado);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
            Assert.AreEqual(Today,profissionalSistema.AutorizacoesAnalistaTecnicos.Last().DataFinal);
        }

    }
}
