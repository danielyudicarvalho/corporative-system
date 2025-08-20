namespace Test.Logic.Modules.Service.Receituario.Externa.Processar
{
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Receituario.Externa;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ProcessarReceitaAgroExternaServiceTest
    {
        [Test]
        public void Ao_Reprocessar_Uma_Receita_E_O_Credenciado_Não_Estiver_Ativo_Na_Base_De_Dados_A_Mensagem_Adicionada_Deve_Credenciado_não_está_ativo()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            receitaExterna.ProfissionalCredenciado.ReceitaAgroCredenciamento.SituacaoValorID = ESituacaoReceitaAgroCredenciamento.CANCELADO;
            receitaExterna.SituacaoValorID = ESituacaoReceitaAgroExterna.PENDENTE;
            _repository.Setup(x => x.ObterReceitasQueEstaoPendentes(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);

            _service.ReprocessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.ERRO_DE_VALIDAÇÃO);
            Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Credenciado_não_está_ativo)));
        }

        [Test]
        public void Ao_Reprocessar_Uma_Receita_E_O_Credenciamento_Do_Profissional_Não_Estiver_Ativo_Na_Base_De_Dados_A_Mensagem_Adicionada_Deve_Profissional_não_autorizado_à_transmitir_receitas_pelo_credenciado()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            receitaExterna.ProfissionalCredenciado.SituacaoValorID = ESituacaoReceitaAgroCredenciamentoProfissional.AGUARDANDO_APROVAÇÃO;
            receitaExterna.SituacaoValorID = ESituacaoReceitaAgroExterna.PENDENTE;
            _repository.Setup(x => x.ObterReceitasQueEstaoPendentes(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);

            _service.ReprocessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.ERRO_DE_VALIDAÇÃO);
            Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Profissional_não_autorizado_à_transmitir_receitas_pelo_credenciado)));
        }

        [Test]
        public void Ao_Reprocessar_Uma_Receita_E_O_Profissional_Não_Possui_Titulo_Que_Emite_RA_A_Mensagem_Adicionada_Deve_Profissional_não_está_habilitado_para_emitir_receita_agronômica__________()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            receitaExterna.ProfissionalCredenciado.ProfissionalSistema.Titulos.Clear();
            receitaExterna.SituacaoValorID = ESituacaoReceitaAgroExterna.PENDENTE;
            _repository.Setup(x => x.ObterReceitasQueEstaoPendentes(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);

            _service.ReprocessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.ERRO_DE_VALIDAÇÃO);
            Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Profissional_não_está_habilitado_para_emitir_receita_agronômica__________)));
        }

        //[Test]
        //public void Ao_Reprocessar_Uma_Receita_E_A_Anuidade_Não_Estiver_Em_Dia_Mensagem_Adicionada_Deve_Profissional_possui_pendencia_referente_a_anuidade__________()
        //{
        //    var receitaExterna = ObterReceitaAgroExternaTeste();
        //    receitaExterna.SituacaoValorID = ESituacaoReceitaAgroExterna.PENDENTE;
        //    var anuidadeAnterior = AnuidadeProfissionalBuilder
        //        .CriarUmaNovaAnuidadeProfissional()
        //        .ComAno(DateTime.Today.Year - 1)
        //        .ComSituacao(ESituacaoAnuidade.ATIVA)
        //        .EmAberto(500, DateTime.Today.Year - 1)
        //        .Criar();
        //    receitaExterna.ProfissionalCredenciado.ProfissionalSistema.AnuidadesProfissional.Add(anuidadeAnterior);
        //    _repository.Setup(x => x.ObterReceitasQueEstaoPendentes(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
        //    _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
        //    _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);
        //    _unidadeMedidaAgrotoxicoRepository.SetupSequence(x => x.ExisteUnidadeMedidaDoseOuVolumeDeCalda(It.IsAny<int>())).Returns(true).Returns(true);
        //    _unidadeMedidaAgrotoxicoRepository.Setup(x => x.ExisteUnidadeMedidaQuantidadeTotal(It.IsAny<int>())).Returns(true);

        //    _service.ReprocessarReceitas(1, _usuarioLogado);

        //    Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.PENDENTE);
        //    Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Profissional_possui_pendencia_referente_a_anuidade__________)));
        //}

        [Test]
        public void Ao_Reprocessar_Uma_Receita_E_O_Profissional_Não_Possuir_Saldo_De_RA_Valido_A_Mensagem_Adicionada_Deve_Ser_Profissional_Não_Possui_Saldo_Para_Emissão_De_RA_E_A_Situação_Da_Receita_Externa_Deve_Ser_Pendente()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            receitaExterna.ProfissionalCredenciado.ProfissionalSistema.Arts.ToList().ForEach(art => art.SaldoRA = 0);
            _repository.Setup(x => x.ObterReceitasQueEstaoPendentes(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
            _receitaAgronomicaRepository.Setup(x => x.ExisteParaCulturaIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteDiagnosticoIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteClasseAgronomicaIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteModalidadeIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteProdutoIDIAGRO(It.IsAny<int>())).Returns(true);
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.SetupSequence(x => x.ExisteUnidadeMedidaDoseOuVolumeDeCalda(It.IsAny<int>())).Returns(true).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.Setup(x => x.ExisteUnidadeMedidaQuantidadeTotal(It.IsAny<int>())).Returns(true);
            _municipioRepository.Setup(x => x.ObterPorCodigoIBGE(It.IsAny<int>())).Returns(ObterMunicipio);
            _receitaAgronomicaRepository.Setup(x => x.ObterPorCulturaIDIAGRO(It.IsAny<int>())).Returns(ObterReceitaAgronomica());
            _receitaAgronomicaRepository.Setup(x => x.ObterMaiorNumeroReceitaAtivaDoAno(It.IsAny<int>())).Returns("00012016024514");
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ObterPorDiagnosticoIDIAGRO(It.IsAny<int>())).Returns(ObterRecomendacaoTeste);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ObterPorProdutoIDIAGRO(It.IsAny<int>())).Returns(ObterRecomendacaoTeste);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ObterPorModalidadeIDIAGRO(It.IsAny<int>())).Returns(ObterRecomendacaoTeste);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ObterPorClasseAgronomicaIDIAGRO(It.IsAny<int>())).Returns(ObterRecomendacaoTeste);

            _service.ReprocessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.PENDENTE);
            Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Profissional_não_possui_saldo_para_emissão_de_RA)));
        }

        [Test]
        public void Ao_Reprocessar_Uma_Receita_E_A_Anuidade_Não_Estiver_Em_Dia_Deve_Processar()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            receitaExterna.SituacaoValorID = ESituacaoReceitaAgroExterna.PENDENTE;
            var anuidadeAnterior = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAno(Today.Year - 1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(500, Today.Year - 1)
                .Criar();
            receitaExterna.ProfissionalCredenciado.ProfissionalSistema.AnuidadesProfissional.Add(anuidadeAnterior);
            _repository.Setup(x => x.ObterReceitasQueEstaoPendentes(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.SetupSequence(x => x.ExisteUnidadeMedidaDoseOuVolumeDeCalda(It.IsAny<int>())).Returns(true).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.Setup(x => x.ExisteUnidadeMedidaQuantidadeTotal(It.IsAny<int>())).Returns(true);

            _service.ReprocessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacoesReceita.Any(j => j.SituacaoValorID == ESituacaoReceitaAgroExterna.PROCESSADA));
        }

        [Test]
        public void Ao_Reprocessar_Uma_Receita_E_Não_Tiver_Erro_De_Validacao_A_Situação_Deve_Ser_Processada()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            receitaExterna.SituacaoValorID = ESituacaoReceitaAgroExterna.PENDENTE;
            _repository.Setup(x => x.ObterReceitasQueEstaoPendentes(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
            _receitaAgronomicaRepository.Setup(x => x.ExisteParaCulturaIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteDiagnosticoIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteClasseAgronomicaIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteModalidadeIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteProdutoIDIAGRO(It.IsAny<int>())).Returns(true);
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.SetupSequence(x => x.ExisteUnidadeMedidaDoseOuVolumeDeCalda(It.IsAny<int>())).Returns(true).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.Setup(x => x.ExisteUnidadeMedidaQuantidadeTotal(It.IsAny<int>())).Returns(true);
            _municipioRepository.Setup(x => x.ObterPorCodigoIBGE(It.IsAny<int>())).Returns(ObterMunicipio);
            _receitaAgronomicaRepository.Setup(x => x.ObterPorCulturaIDIAGRO(It.IsAny<int>())).Returns(ObterReceitaAgronomica());
            _receitaAgronomicaRepository.Setup(x => x.ObterMaiorNumeroReceitaAtivaDoAno(It.IsAny<int>())).Returns("00012016024514");
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ObterPorDiagnosticoIDIAGRO(It.IsAny<int>())).Returns(ObterRecomendacaoTeste);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ObterPorProdutoIDIAGRO(It.IsAny<int>())).Returns(ObterRecomendacaoTeste);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ObterPorModalidadeIDIAGRO(It.IsAny<int>())).Returns(ObterRecomendacaoTeste);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ObterPorClasseAgronomicaIDIAGRO(It.IsAny<int>())).Returns(ObterRecomendacaoTeste);

            _service.ReprocessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.PROCESSADA);
        }

        [Test]
        public void Ao_Reprocessar_Uma_Receita_E_Não_Tiver_Erro_De_Validacao_Deve_Gerar_Uma_Receita_Do_ECrea()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            receitaExterna.SituacaoValorID = ESituacaoReceitaAgroExterna.PENDENTE;
            _repository.Setup(x => x.ObterReceitasQueEstaoPendentes(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
            _receitaAgronomicaRepository.Setup(x => x.ExisteParaCulturaIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteDiagnosticoIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteClasseAgronomicaIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteModalidadeIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteProdutoIDIAGRO(It.IsAny<int>())).Returns(true);
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.SetupSequence(x => x.ExisteUnidadeMedidaDoseOuVolumeDeCalda(It.IsAny<int>())).Returns(true).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.Setup(x => x.ExisteUnidadeMedidaQuantidadeTotal(It.IsAny<int>())).Returns(true);
            _municipioRepository.Setup(x => x.ObterPorCodigoIBGE(It.IsAny<int>())).Returns(ObterMunicipio);
            _receitaAgronomicaRepository.Setup(x => x.ObterPorCulturaIDIAGRO(It.IsAny<int>())).Returns(ObterReceitaAgronomica());
            _receitaAgronomicaRepository.Setup(x => x.ObterMaiorNumeroReceitaAtivaDoAno(It.IsAny<int>())).Returns("00012016024514");
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ObterPorDiagnosticoIDIAGRO(It.IsAny<int>())).Returns(ObterRecomendacaoTeste);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ObterPorProdutoIDIAGRO(It.IsAny<int>())).Returns(ObterRecomendacaoTeste);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ObterPorModalidadeIDIAGRO(It.IsAny<int>())).Returns(ObterRecomendacaoTeste);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ObterPorClasseAgronomicaIDIAGRO(It.IsAny<int>())).Returns(ObterRecomendacaoTeste);

            _service.ReprocessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.PROCESSADA);
            Assert.True(receitaExterna.ReceitaCrea.Count == 1);
        }

        [Test]
        public void Ao_Reprocessar_Uma_Receita_E_Não_Tiver_Erro_De_Validacao_A_ART_Deve_Ter_Seu_Saldo_Decrementado_Em_Menos_1()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            receitaExterna.SituacaoValorID = ESituacaoReceitaAgroExterna.PENDENTE;
            var novoSaldo = receitaExterna.ProfissionalCredenciado.ProfissionalSistema.Arts.First().SaldoRA - 1;
            _repository.Setup(x => x.ObterReceitasQueEstaoPendentes(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
            _receitaAgronomicaRepository.Setup(x => x.ExisteParaCulturaIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteDiagnosticoIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteClasseAgronomicaIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteModalidadeIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteProdutoIDIAGRO(It.IsAny<int>())).Returns(true);
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.SetupSequence(x => x.ExisteUnidadeMedidaDoseOuVolumeDeCalda(It.IsAny<int>())).Returns(true).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.Setup(x => x.ExisteUnidadeMedidaQuantidadeTotal(It.IsAny<int>())).Returns(true);
            _municipioRepository.Setup(x => x.ObterPorCodigoIBGE(It.IsAny<int>())).Returns(ObterMunicipio);
            _receitaAgronomicaRepository.Setup(x => x.ObterPorCulturaIDIAGRO(It.IsAny<int>())).Returns(ObterReceitaAgronomica());
            _receitaAgronomicaRepository.Setup(x => x.ObterMaiorNumeroReceitaAtivaDoAno(It.IsAny<int>())).Returns("00012016024514");
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ObterPorDiagnosticoIDIAGRO(It.IsAny<int>())).Returns(ObterRecomendacaoTeste);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ObterPorProdutoIDIAGRO(It.IsAny<int>())).Returns(ObterRecomendacaoTeste);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ObterPorModalidadeIDIAGRO(It.IsAny<int>())).Returns(ObterRecomendacaoTeste);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ObterPorClasseAgronomicaIDIAGRO(It.IsAny<int>())).Returns(ObterRecomendacaoTeste);

            _service.ReprocessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.PROCESSADA);
            Assert.AreEqual(novoSaldo, receitaExterna.ProfissionalCredenciado.ProfissionalSistema.Arts.First().SaldoRA);
        }
    }
}