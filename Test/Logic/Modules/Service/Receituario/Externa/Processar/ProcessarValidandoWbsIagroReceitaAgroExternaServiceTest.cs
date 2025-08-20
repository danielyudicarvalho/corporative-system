namespace Test.Logic.Modules.Service.Receituario.Externa.Processar
{
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Receituario.Externa;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    [TestFixture]
    public partial class ProcessarReceitaAgroExternaServiceTest
    {
        [Test]
        public void Ao_Processar_Uma_Receita__Validando_No_Wbs_Iagro_E_A_Situação_Da_Receita_Não_Estiver_Aguardando_Processamento_Retorna_Quebra_De_Regra()
        {
            var receitaExternaBd = ObterReceitaAgroExternaTeste();
            receitaExternaBd.SituacaoValorID = ESituacaoReceitaAgroExterna.PROCESSADA;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(receitaExternaBd);
            var lista = new List<ReceitaAgroExterna> { ObterReceitaAgroExternaTeste() };

            var mensagem = _service.ProcessarReceitasQueForamValidadasNoWbsIagro(lista, _usuarioLogado);

            Assert.True(mensagem.Any(x => x.Tipo == ETipoMensagem.ERRO_DE_VALIDAÇÃO));
        }

        [Test]
        public void Ao_Processar_Uma_Receita__Validando_No_Wbs_Iagro_E_O_Credenciamento_Ativo_Na_Base_De_Dados_A_Mensagem_Adicionada_Deve_Profissional_não_autorizado_à_transmitir_receitas_pelo_credenciado()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            receitaExterna.ProfissionalCredenciado.ReceitaAgroCredenciamento.SituacaoValorID = ESituacaoReceitaAgroCredenciamento.CANCELADO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(receitaExterna);
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);

            var lista = new List<ReceitaAgroExterna> { ObterReceitaAgroExternaTeste() };

            _service.ProcessarReceitasQueForamValidadasNoWbsIagro(lista, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.ERRO_DE_VALIDAÇÃO);
            Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Credenciado_não_está_ativo)));
        }

        [Test]
        public void Ao_Processar_Uma_Receita__Validando_No_Wbs_Iagro_E_O_Credenciamento_Do_Profissional_Não_Estiver_Ativo_Na_Base_De_Dados_A_Mensagem_Adicionada_Deve_Profissional_não_autorizado_à_transmitir_receitas_pelo_credenciado()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            receitaExterna.ProfissionalCredenciado.SituacaoValorID = ESituacaoReceitaAgroCredenciamentoProfissional.AGUARDANDO_APROVAÇÃO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(receitaExterna);
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);
            var lista = new List<ReceitaAgroExterna> { ObterReceitaAgroExternaTeste() };

            _service.ProcessarReceitasQueForamValidadasNoWbsIagro(lista, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.ERRO_DE_VALIDAÇÃO);
            Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Profissional_não_autorizado_à_transmitir_receitas_pelo_credenciado)));
        }

        [Test]
        public void Ao_Processar_Uma_Receita__Validando_No_Wbs_Iagro_E_O_Profissional_Não_Possui_Titulo_Que_Emite_RA_A_Mensagem_Adicionada_Deve_Profissional_não_está_habilitado_para_emitir_receita_agronômica__________()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            receitaExterna.ProfissionalCredenciado.ProfissionalSistema.Titulos.Clear();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(receitaExterna);
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);
            var lista = new List<ReceitaAgroExterna> { ObterReceitaAgroExternaTeste() };

            _service.ProcessarReceitasQueForamValidadasNoWbsIagro(lista, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.ERRO_DE_VALIDAÇÃO);
            Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Profissional_não_está_habilitado_para_emitir_receita_agronômica__________)));
        }

        //[Test]
        //public void Ao_Processar_Uma_Receita__Validando_No_Wbs_Iagro_E_A_Anuidade_Não_Estiver_Em_Dia_Mensagem_Adicionada_Deve_Profissional_possui_pendencia_referente_a_anuidade__________()
        //{
        //    var receitaExterna = ObterReceitaAgroExternaTeste();
        //    var anuidadeAnterior = AnuidadeProfissionalBuilder
        //        .CriarUmaNovaAnuidadeProfissional()
        //        .ComAno(DateTime.Today.Year - 1)
        //        .ComSituacao(ESituacaoAnuidade.ATIVA)
        //        .EmAberto(500, DateTime.Today.Year - 1)
        //        .Criar();
        //    receitaExterna.ProfissionalCredenciado.ProfissionalSistema.AnuidadesProfissional.Add(anuidadeAnterior);
        //    _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(receitaExterna);
        //    _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
        //    _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);
        //    _unidadeMedidaAgrotoxicoRepository.SetupSequence(x => x.ExisteUnidadeMedidaDoseOuVolumeDeCalda(It.IsAny<int>())).Returns(true).Returns(true);
        //    _unidadeMedidaAgrotoxicoRepository.Setup(x => x.ExisteUnidadeMedidaQuantidadeTotal(It.IsAny<int>())).Returns(true);
        //    var lista = new List<ReceitaAgroExterna> { ObterReceitaAgroExternaTeste() };

        //    _service.ProcessarReceitasQueForamValidadasNoWbsIagro(lista, _usuarioLogado);

        //    Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.PENDENTE);
        //    Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Profissional_possui_pendencia_referente_a_anuidade__________)));
        //}
        [Test]
        public void Ao_Processar_Uma_Receita__Validando_No_Wbs_Iagro_E_A_Anuidade_Não_Estiver_Em_Dia_A_Situação_Deve_Ser_Processada()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            var anuidadeAnterior = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAno(DateTime.Today.Year - 1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(500, DateTime.Today.Year - 1)
                .Criar();
            receitaExterna.ProfissionalCredenciado.ProfissionalSistema.AnuidadesProfissional.Add(anuidadeAnterior);
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(receitaExterna);
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.SetupSequence(x => x.ExisteUnidadeMedidaDoseOuVolumeDeCalda(It.IsAny<int>())).Returns(true).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.Setup(x => x.ExisteUnidadeMedidaQuantidadeTotal(It.IsAny<int>())).Returns(true);
            var lista = new List<ReceitaAgroExterna> { ObterReceitaAgroExternaTeste() };

            _service.ProcessarReceitasQueForamValidadasNoWbsIagro(lista, _usuarioLogado);

            Assert.True(receitaExterna.SituacoesReceita.Any(x => x.SituacaoValorID == ESituacaoReceitaAgroExterna.PROCESSADA));
        }

        [Test]
        public void Ao_Processar_Uma_Receita__Validando_No_Wbs_Iagro_E_A_Receita_Oriunda_Do_Wbs_Não_Econtar_Cultura_Retornar_Erro_De_Validacao_Cultura_não_encontrada_na_IAGRO__________()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(receitaExterna);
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
            _receitaAgronomicaRepository.Setup(x => x.ObterMaiorNumeroReceitaAtivaDoAno(It.IsAny<int>())).Returns("00012016024514");
            var receitaWbs = ObterReceitaAgroExternaTeste();
            receitaWbs.AdicionarQuebraDeRegra(EMensagemValidacao.Cultura_não_encontrada_na_IAGRO__________);
            foreach (var recomendacao in receitaWbs.Recomendacoes)
            {
                recomendacao.ProdutoDescricao = "Produto";
                recomendacao.DiagnosticoDescricao = "Diagnóstico";
                recomendacao.ClasseToxicologicaDescricao = "Classe Toxicologica";
                recomendacao.ClasseToxicologicaIDIAGRO = 22;
                recomendacao.ClasseAgronomicaDescricao = "Classe Agronomica";
                recomendacao.ModalidadeDescricao = "Modalidade";
            }
            var lista = new List<ReceitaAgroExterna> { receitaWbs };

            _service.ProcessarReceitasQueForamValidadasNoWbsIagro(lista, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.ERRO_DE_VALIDAÇÃO);
            Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Cultura_não_encontrada_na_IAGRO__________)));
        }

        [Test]
        public void Ao_Processar_Uma_Receita__Validando_No_Wbs_Iagro_E_A_Receita_Oriunda_Do_Wbs_Não_Econtar_Produto_Retornar_Erro_De_Validacao_Produto_comercial_não_encontrado_na_IAGRO__________()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(receitaExterna);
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
            _receitaAgronomicaRepository.Setup(x => x.ObterMaiorNumeroReceitaAtivaDoAno(It.IsAny<int>())).Returns("00012016024514");
            var receitaWbs = ObterReceitaAgroExternaTeste();
            receitaWbs.CulturaDescricao = "Cultura";
            foreach (var recomendacao in receitaWbs.Recomendacoes)
            {
                recomendacao.AdicionarQuebraDeRegra(EMensagemValidacao.Produto_comercial_não_encontrado_na_IAGRO__________);

                //recomendacao.ProdutoDescricao = "Produto";
                recomendacao.DiagnosticoDescricao = "Diagnóstico";
                recomendacao.ClasseToxicologicaDescricao = "Classe Toxicologica";
                recomendacao.ClasseToxicologicaIDIAGRO = 22;
                recomendacao.ClasseAgronomicaDescricao = "Classe Agronomica";
                recomendacao.ModalidadeDescricao = "Modalidade";
            }
            var lista = new List<ReceitaAgroExterna> { receitaWbs };

            _service.ProcessarReceitasQueForamValidadasNoWbsIagro(lista, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.ERRO_DE_VALIDAÇÃO);
            Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Produto_comercial_não_encontrado_na_IAGRO__________)));

        }

        [Test]
        public void Ao_Processar_Uma_Receita__Validando_No_Wbs_Iagro_E_A_Receita_Oriunda_Do_Wbs_Não_Econtar_Diagnostico_Retornar_Erro_De_Validacao_Diagnóstico_não_encontrado_na_IAGRO__________()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(receitaExterna);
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
            _receitaAgronomicaRepository.Setup(x => x.ObterMaiorNumeroReceitaAtivaDoAno(It.IsAny<int>())).Returns("00012016024514");
            var receitaWbs = ObterReceitaAgroExternaTeste();
            receitaWbs.CulturaDescricao = "Cultura";
            foreach (var recomendacao in receitaWbs.Recomendacoes)
            {
                recomendacao.ProdutoDescricao = "Produto";
                recomendacao.AdicionarQuebraDeRegra(EMensagemValidacao.Diagnóstico_não_encontrado_na_IAGRO__________);
                recomendacao.ClasseToxicologicaDescricao = "Classe Toxicologica";
                recomendacao.ClasseToxicologicaIDIAGRO = 22;
                recomendacao.ClasseAgronomicaDescricao = "Classe Agronomica";
                recomendacao.ModalidadeDescricao = "Modalidade";
            }
            var lista = new List<ReceitaAgroExterna> { receitaWbs };

            _service.ProcessarReceitasQueForamValidadasNoWbsIagro(lista, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.ERRO_DE_VALIDAÇÃO);
            Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Diagnóstico_não_encontrado_na_IAGRO__________)));
        }

        [Test]
        public void Ao_Processar_Uma_Receita__Validando_No_Wbs_Iagro_E_A_Receita_Oriunda_Do_Wbs_Não_Econtar_Classe_agronômica_Retornar_Erro_De_Validacao_Classe_agronômica_comercial_não_encontrado_na_IAGRO__________()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(receitaExterna);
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
            _receitaAgronomicaRepository.Setup(x => x.ObterMaiorNumeroReceitaAtivaDoAno(It.IsAny<int>())).Returns("00012016024514");
            var receitaWbs = ObterReceitaAgroExternaTeste();
            receitaWbs.CulturaDescricao = "Cultura";
            foreach (var recomendacao in receitaWbs.Recomendacoes)
            {

                recomendacao.AdicionarQuebraDeRegra(EMensagemValidacao.Classe_agronômica_comercial_não_encontrado_na_IAGRO__________);

                recomendacao.ProdutoDescricao = "Produto";
                recomendacao.DiagnosticoDescricao = "Diagnóstico";
                recomendacao.ClasseToxicologicaDescricao = "Classe Toxicologica";
                recomendacao.ClasseToxicologicaIDIAGRO = 22;
                recomendacao.ModalidadeDescricao = "Modalidade";
            }
            var lista = new List<ReceitaAgroExterna> { receitaWbs };

            _service.ProcessarReceitasQueForamValidadasNoWbsIagro(lista, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.ERRO_DE_VALIDAÇÃO);
            Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Classe_agronômica_comercial_não_encontrado_na_IAGRO__________)));
        }

        [Test]
        public void Ao_Processar_Uma_Receita__Validando_No_Wbs_Iagro_E_A_Receita_Oriunda_Do_Wbs_Não_Econtar_Modalidade_Retornar_Erro_De_Validacao_Modalidade_de_aplicação_não_encontrado_na_IAGRO__________()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(receitaExterna);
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
            _receitaAgronomicaRepository.Setup(x => x.ObterMaiorNumeroReceitaAtivaDoAno(It.IsAny<int>())).Returns("00012016024514");
            var receitaWbs = ObterReceitaAgroExternaTeste();
            receitaWbs.CulturaDescricao = "Cultura";
            foreach (var recomendacao in receitaWbs.Recomendacoes)
            {
                recomendacao.AdicionarQuebraDeRegra(EMensagemValidacao.Modalidade_de_aplicação_não_encontrado_na_IAGRO__________);

                recomendacao.ProdutoDescricao = "Produto";
                recomendacao.DiagnosticoDescricao = "Diagnóstico";
                recomendacao.ClasseToxicologicaDescricao = "Classe Toxicologica";
                recomendacao.ClasseToxicologicaIDIAGRO = 22;
                recomendacao.ClasseAgronomicaDescricao = "Classe Agronomica";
            }
            var lista = new List<ReceitaAgroExterna> { receitaWbs };

            _service.ProcessarReceitasQueForamValidadasNoWbsIagro(lista, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.ERRO_DE_VALIDAÇÃO);
            Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Modalidade_de_aplicação_não_encontrado_na_IAGRO__________)));
        }

        [Test]
        public void Ao_Processar_Uma_Receita__Validando_No_Wbs_Iagro_E_Não_Tiver_Erro_De_Validacao_A_Situação_Deve_Ser_Processada()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(receitaExterna);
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
            _receitaAgronomicaRepository.Setup(x => x.ObterMaiorNumeroReceitaAtivaDoAno(It.IsAny<int>())).Returns("00012016024514");
            var receitaWbs = ObterReceitaAgroExternaTeste();
            receitaWbs.CulturaDescricao = "Cultura";
            foreach (var recomendacao in receitaWbs.Recomendacoes)
            {
                recomendacao.ProdutoDescricao = "Produto";
                recomendacao.DiagnosticoDescricao = "Diagnóstico";
                recomendacao.ClasseToxicologicaDescricao = "Classe Toxicologica";
                recomendacao.ClasseToxicologicaIDIAGRO = 22;
                recomendacao.ClasseAgronomicaDescricao = "Classe Agronomica";
                recomendacao.ModalidadeDescricao = "Modalidade";
            }
            var lista = new List<ReceitaAgroExterna> { receitaWbs };

            _service.ProcessarReceitasQueForamValidadasNoWbsIagro(lista, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.PROCESSADA, receitaExterna.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Processar_Uma_Receita__Validando_No_Wbs_Iagro_E_Não_Tiver_Erro_De_Validacao_Deve_Gerar_Uma_Receita_Do_ECrea()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(receitaExterna);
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
            _receitaAgronomicaRepository.Setup(x => x.ObterMaiorNumeroReceitaAtivaDoAno(It.IsAny<int>())).Returns("00012016024514");
            var receitaWbs = ObterReceitaAgroExternaTeste();
            receitaWbs.CulturaDescricao = "Cultura";
            foreach (var recomendacao in receitaWbs.Recomendacoes)
            {
                recomendacao.ProdutoDescricao = "Produto";
                recomendacao.DiagnosticoDescricao = "Diagnóstico";
                recomendacao.ClasseToxicologicaDescricao = "Classe Toxicologica";
                recomendacao.ClasseToxicologicaIDIAGRO = 22;
                recomendacao.ClasseAgronomicaDescricao = "Classe Agronomica";
                recomendacao.ModalidadeDescricao = "Modalidade";
            }
            var lista = new List<ReceitaAgroExterna> { receitaWbs };

            _service.ProcessarReceitasQueForamValidadasNoWbsIagro(lista, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.PROCESSADA);
            Assert.True(receitaExterna.ReceitaCrea.Count == 1);
        }
    }
}