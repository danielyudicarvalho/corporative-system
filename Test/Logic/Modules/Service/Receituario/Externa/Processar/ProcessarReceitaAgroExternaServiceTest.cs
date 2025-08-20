namespace Test.Logic.Modules.Service.Receituario.Externa.Processar
{
    using Builders.Art;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.Endereco;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Builders.Receituario.Credenciamento;
    using Builders.Receituario.Externa;
    using Builders.Receituario.ReceitaAgronomica;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Receituario;
    using global::Domain.Logic.Entities.Receituario.Externa;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.Municipio;
    using global::Domain.Logic.Interfaces.Repository.Modules.Receiturario;
    using global::Domain.Logic.Interfaces.Repository.Modules.Receiturario.Externa;
    using global::Domain.Logic.Interfaces.Service.Modules.Receiturario.Externa;
    using global::Domain.Logic.Services.Receiturario.Externa;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ProcessarReceitaAgroExternaServiceTest
    {
        private readonly Mock<IReceitaAgroExternaRepository> _repository;
        private readonly Mock<IReceitaAgronomicaRepository> _receitaAgronomicaRepository;
        private readonly Mock<IReceitaAgronomicaRecomendacaoTecnicaRepository> _receitaAgroRecomendacaoTecnicaRepository;
        private readonly Mock<IUnidadeMedidaAgrotoxicoRepository> _unidadeMedidaAgrotoxicoRepository;
        private readonly Mock<IMunicipioRepository> _municipioRepository;
        private readonly Mock<ILocalDescarteEmbalagemRepository> _localDescarteEmbalagemRepository;
        private readonly IProcessarReceitaAgroExternaService _service;
        private readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { CPF = "99999999999", Email = "teste@teste.com.br", Nome = "Sistema", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 1, PessoaID = 1 };

        public ProcessarReceitaAgroExternaServiceTest()
        {
            _repository = new Mock<IReceitaAgroExternaRepository>();
            _receitaAgronomicaRepository = new Mock<IReceitaAgronomicaRepository>();
            _receitaAgroRecomendacaoTecnicaRepository = new Mock<IReceitaAgronomicaRecomendacaoTecnicaRepository>();
            _unidadeMedidaAgrotoxicoRepository = new Mock<IUnidadeMedidaAgrotoxicoRepository>();
            _municipioRepository = new Mock<IMunicipioRepository>();
            _localDescarteEmbalagemRepository = new Mock<ILocalDescarteEmbalagemRepository>();

            _repository.Setup(x => x.Atualizar(It.IsAny<ReceitaAgroExterna>())).Returns(true);

            _service = new ProcessarReceitaAgroExternaService(_repository.Object, _municipioRepository.Object, _receitaAgronomicaRepository.Object, _receitaAgroRecomendacaoTecnicaRepository.Object, _unidadeMedidaAgrotoxicoRepository.Object, _localDescarteEmbalagemRepository.Object);
        }

        [Test]
        public void Ao_Processar_Uma_Receita_E_O_Codigo_Do_IBGE_Informado_Não_For_Do_MS_A_Mensagem_Adicionada_Deve_Ser_Municipio_informado_não_pertence_a_Mato_Grosso_do_Sul___________()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            _repository.Setup(x => x.ObterReceitasQueEstaoAguardandoProcessamento(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(false);

            _service.ProcessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.ERRO_DE_VALIDAÇÃO);
            Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Municipio_informado_não_pertence_a_Mato_Grosso_do_Sul__________)));
        }

        [Test]
        public void Ao_Processar_Uma_Receita_E_O_Local_De_Descarte_Não_Existir_Na_Base_De_Dados_A_Mensagem_Adicionada_Deve_Local_de_descarte_da_embalagem_não_encontrado_na_base_de_dados__________()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            _repository.Setup(x => x.ObterReceitasQueEstaoAguardandoProcessamento(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(false);

            _service.ProcessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.ERRO_DE_VALIDAÇÃO);
            Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Local_de_descarte_da_embalagem_não_encontrado_na_base_de_dados__________)));
        }

        [Test]
        public void Ao_Processar_Uma_Receita_E_O_Credenciado_Não_Estiver_Ativo_Na_Base_De_Dados_A_Mensagem_Adicionada_Deve_Credenciado_não_está_ativo()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            receitaExterna.ProfissionalCredenciado.ReceitaAgroCredenciamento.SituacaoValorID = ESituacaoReceitaAgroCredenciamento.CANCELADO;
            _repository.Setup(x => x.ObterReceitasQueEstaoAguardandoProcessamento(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);

            _service.ProcessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.ERRO_DE_VALIDAÇÃO);
            Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Credenciado_não_está_ativo)));
        }

        [Test]
        public void Ao_Processar_Uma_Receita_E_O_Credenciamento_Do_Profissional_Não_Estiver_Ativo_Na_Base_De_Dados_A_Mensagem_Adicionada_Deve_Profissional_não_autorizado_à_transmitir_receitas_pelo_credenciado()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            receitaExterna.ProfissionalCredenciado.SituacaoValorID = ESituacaoReceitaAgroCredenciamentoProfissional.AGUARDANDO_APROVAÇÃO;
            _repository.Setup(x => x.ObterReceitasQueEstaoAguardandoProcessamento(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);

            _service.ProcessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.ERRO_DE_VALIDAÇÃO);
            Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Profissional_não_autorizado_à_transmitir_receitas_pelo_credenciado)));
        }

        [Test]
        public void Ao_Processar_Uma_Receita_E_O_Profissional_Não_Possui_Titulo_Que_Emite_RA_A_Mensagem_Adicionada_Deve_Profissional_não_está_habilitado_para_emitir_receita_agronômica__________()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            receitaExterna.ProfissionalCredenciado.ProfissionalSistema.Titulos.Clear();
            _repository.Setup(x => x.ObterReceitasQueEstaoAguardandoProcessamento(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);

            _service.ProcessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.ERRO_DE_VALIDAÇÃO);
            Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Profissional_não_está_habilitado_para_emitir_receita_agronômica__________)));
        }

        [Test]
        public void Ao_Processar_Uma_Receita_E_A_Unidade_De_Medida_UnidadeMedidaVolumeCaldaID_Não_Exista_A_Mensagem_Adicionada_Deve_Unidade_do_volume_de_calda_não_encontrado_na_base_de_dados__________()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            _repository.Setup(x => x.ObterReceitasQueEstaoAguardandoProcessamento(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.SetupSequence(x => x.ExisteUnidadeMedidaDoseOuVolumeDeCalda(It.IsAny<int>())).Returns(false).Returns(true);

            _service.ProcessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.ERRO_DE_VALIDAÇÃO);
            Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Unidade_do_volume_de_calda_não_encontrado_na_base_de_dados__________)));
        }

        [Test]
        public void Ao_Processar_Uma_Receita_E_A_Unidade_De_Medida_UnidadeMedidaDoseID_Não_Exista_A_Mensagem_Adicionada_Deve_Unidade_da_dose_não_encontrado_na_base_de_dados__________()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            _repository.Setup(x => x.ObterReceitasQueEstaoAguardandoProcessamento(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.SetupSequence(x => x.ExisteUnidadeMedidaDoseOuVolumeDeCalda(It.IsAny<int>())).Returns(true).Returns(false);

            _service.ProcessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.ERRO_DE_VALIDAÇÃO);
            Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Unidade_da_dose_não_encontrado_na_base_de_dados__________)));
        }

        [Test]
        public void Ao_Processar_Uma_Receita_E_A_Unidade_De_Medida_UnidadeMedidaTotalID_Não_Exista_A_Mensagem_Adicionada_Deve_Unidade_da_quantidade_total_não_encontrado_na_base_de_dados__________()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            _repository.Setup(x => x.ObterReceitasQueEstaoAguardandoProcessamento(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.SetupSequence(x => x.ExisteUnidadeMedidaDoseOuVolumeDeCalda(It.IsAny<int>())).Returns(true).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.Setup(x => x.ExisteUnidadeMedidaQuantidadeTotal(It.IsAny<int>())).Returns(false);

            _service.ProcessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.ERRO_DE_VALIDAÇÃO);
            Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Unidade_da_quantidade_total_não_encontrado_na_base_de_dados__________)));
        }

        //[Test]
        //public void Ao_Processar_Uma_Receita_E_A_Anuidade_Não_Estiver_Em_Dia_Mensagem_Adicionada_Deve_Profissional_possui_pendencia_referente_a_anuidade__________()
        //{
        //    var receitaExterna = ObterReceitaAgroExternaTeste();
        //    var anuidadeAnterior = AnuidadeProfissionalBuilder
        //        .CriarUmaNovaAnuidadeProfissional()
        //        .ComAno(DateTime.Today.Year - 1)
        //        .ComSituacao(ESituacaoAnuidade.ATIVA)
        //        .EmAberto(500, DateTime.Today.Year - 1)
        //        .Criar();
        //    receitaExterna.ProfissionalCredenciado.ProfissionalSistema.AnuidadesProfissional.Add(anuidadeAnterior);
        //    _repository.Setup(x => x.ObterReceitasQueEstaoAguardandoProcessamento(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
        //    _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
        //    _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);
        //    _unidadeMedidaAgrotoxicoRepository.SetupSequence(x => x.ExisteUnidadeMedidaDoseOuVolumeDeCalda(It.IsAny<int>())).Returns(true).Returns(true);
        //    _unidadeMedidaAgrotoxicoRepository.Setup(x => x.ExisteUnidadeMedidaQuantidadeTotal(It.IsAny<int>())).Returns(true);

        //    _service.ProcessarReceitas(1, _usuarioLogado);

        //    Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.PENDENTE);
        //    Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Profissional_possui_pendencia_referente_a_anuidade__________)));
        //}

        [Test]
        public void Ao_Processar_Uma_Receita_E_A_Anuidade_Não_Estiver_Em_Dia_E_O_Codigo_Do_Produto_Não_Estiver_Validado_Na_Iagro_Em_Dia_A_Situação_Deve_Ser_AGUARDANDO_PROCESSAMENTO()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            var anuidadeAnterior = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAno(Today.Year - 1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(500, Today.Year - 1)
                .Criar();
            receitaExterna.ProfissionalCredenciado.ProfissionalSistema.AnuidadesProfissional.Add(anuidadeAnterior);
            _repository.Setup(x => x.ObterReceitasQueEstaoAguardandoProcessamento(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteDiagnosticoIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteClasseAgronomicaIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteModalidadeIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteProdutoIDIAGRO(It.IsAny<int>())).Returns(false);

            _unidadeMedidaAgrotoxicoRepository.SetupSequence(x => x.ExisteUnidadeMedidaDoseOuVolumeDeCalda(It.IsAny<int>())).Returns(true).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.Setup(x => x.ExisteUnidadeMedidaQuantidadeTotal(It.IsAny<int>())).Returns(true);

            _service.ProcessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacoesReceita.Any(i => i.SituacaoValorID == ESituacaoReceitaAgroExterna.AGUARDANDO_PROCESSAMENTO));
        }

        [Test]
        public void Ao_Processar_Uma_Receita_E_Não_Tiver_Erro_De_Validacao_Mas_Não_Encontrar_A_CulturaIDIAGRO_Na_Base_De_Dados_A_Situação_Deve_Permanecer_Aguardando_Processamento()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            _repository.Setup(x => x.ObterReceitasQueEstaoAguardandoProcessamento(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
            _receitaAgronomicaRepository.Setup(x => x.ExisteParaCulturaIDIAGRO(It.IsAny<int>())).Returns(false);
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.SetupSequence(x => x.ExisteUnidadeMedidaDoseOuVolumeDeCalda(It.IsAny<int>())).Returns(true).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.Setup(x => x.ExisteUnidadeMedidaQuantidadeTotal(It.IsAny<int>())).Returns(true);

            _service.ProcessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.AGUARDANDO_PROCESSAMENTO);
        }

        [Test]
        public void Ao_Processar_Uma_Receita_E_Não_Tiver_Erro_De_Validacao_Mas_Não_Encontrar_A_DiagnosticoIDIAGRO_Na_Base_De_Dados_A_Situação_Deve_Permanecer_Aguardando_Processamento()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            _repository.Setup(x => x.ObterReceitasQueEstaoAguardandoProcessamento(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
            _receitaAgronomicaRepository.Setup(x => x.ExisteParaCulturaIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteDiagnosticoIDIAGRO(It.IsAny<int>())).Returns(false);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteClasseAgronomicaIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteModalidadeIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteProdutoIDIAGRO(It.IsAny<int>())).Returns(true);
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.SetupSequence(x => x.ExisteUnidadeMedidaDoseOuVolumeDeCalda(It.IsAny<int>())).Returns(true).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.Setup(x => x.ExisteUnidadeMedidaQuantidadeTotal(It.IsAny<int>())).Returns(true);

            _service.ProcessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.AGUARDANDO_PROCESSAMENTO);
        }

        [Test]
        public void Ao_Processar_Uma_Receita_E_Não_Tiver_Erro_De_Validacao_Mas_Não_Encontrar_A_ClasseAgronomicaIDIAGRO_Na_Base_De_Dados_A_Situação_Deve_Permanecer_Aguardando_Processamento()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            _repository.Setup(x => x.ObterReceitasQueEstaoAguardandoProcessamento(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
            _receitaAgronomicaRepository.Setup(x => x.ExisteParaCulturaIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteDiagnosticoIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteClasseAgronomicaIDIAGRO(It.IsAny<int>())).Returns(false);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteModalidadeIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteProdutoIDIAGRO(It.IsAny<int>())).Returns(true);
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.SetupSequence(x => x.ExisteUnidadeMedidaDoseOuVolumeDeCalda(It.IsAny<int>())).Returns(true).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.Setup(x => x.ExisteUnidadeMedidaQuantidadeTotal(It.IsAny<int>())).Returns(true);

            _service.ProcessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.AGUARDANDO_PROCESSAMENTO);
        }

        [Test]
        public void Ao_Processar_Uma_Receita_E_Não_Tiver_Erro_De_Validacao_Mas_Não_Encontrar_A_ModalidadeIDIAGRO_Na_Base_De_Dados_A_Situação_Deve_Permanecer_Aguardando_Processamento()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            _repository.Setup(x => x.ObterReceitasQueEstaoAguardandoProcessamento(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
            _receitaAgronomicaRepository.Setup(x => x.ExisteParaCulturaIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteDiagnosticoIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteClasseAgronomicaIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteModalidadeIDIAGRO(It.IsAny<int>())).Returns(false);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteProdutoIDIAGRO(It.IsAny<int>())).Returns(true);
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.SetupSequence(x => x.ExisteUnidadeMedidaDoseOuVolumeDeCalda(It.IsAny<int>())).Returns(true).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.Setup(x => x.ExisteUnidadeMedidaQuantidadeTotal(It.IsAny<int>())).Returns(true);

            _service.ProcessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.AGUARDANDO_PROCESSAMENTO);
        }

        [Test]
        public void Ao_Processar_Uma_Receita_E_Não_Tiver_Erro_De_Validacao_Mas_Não_Encontrar_A_ProdutoIDIAGRO_Na_Base_De_Dados_A_Situação_Deve_Permanecer_Aguardando_Processamento()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            _repository.Setup(x => x.ObterReceitasQueEstaoAguardandoProcessamento(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
            _receitaAgronomicaRepository.Setup(x => x.ExisteParaCulturaIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteDiagnosticoIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteClasseAgronomicaIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteModalidadeIDIAGRO(It.IsAny<int>())).Returns(true);
            _receitaAgroRecomendacaoTecnicaRepository.Setup(x => x.ExisteProdutoIDIAGRO(It.IsAny<int>())).Returns(false);
            _municipioRepository.Setup(x => x.PertenceAoMatoGrossoDoSulCodigoIBGE(It.IsAny<int>())).Returns(true);
            _localDescarteEmbalagemRepository.Setup(x => x.ExisteLocal(It.IsAny<int>())).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.SetupSequence(x => x.ExisteUnidadeMedidaDoseOuVolumeDeCalda(It.IsAny<int>())).Returns(true).Returns(true);
            _unidadeMedidaAgrotoxicoRepository.Setup(x => x.ExisteUnidadeMedidaQuantidadeTotal(It.IsAny<int>())).Returns(true);

            _service.ProcessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.AGUARDANDO_PROCESSAMENTO);
        }

        [Test]
        public void Ao_Processar_Uma_Receita_E_O_Profissional_Não_Possuir_Saldo_De_RA_Valido_A_Mensagem_Adicionada_Deve_Ser_Profissional_Não_Possui_Saldo_Para_Emissão_De_RA_E_A_Situação_Da_Receita_Externa_Deve_Ser_Pendente()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            receitaExterna.ProfissionalCredenciado.ProfissionalSistema.Arts.ToList().ForEach(art => art.SaldoRA = 0);
            _repository.Setup(x => x.ObterReceitasQueEstaoAguardandoProcessamento(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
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

            _service.ProcessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.PENDENTE);
            Assert.True(receitaExterna.SituacoesReceita.Any(j => j.Mensagens.Any(u => u.MensagemValidacaoID == (int)EMensagemValidacao.Profissional_não_possui_saldo_para_emissão_de_RA)));
        }

        [Test]
        public void Ao_Processar_Uma_Receita_E_Não_Tiver_Erro_De_Validacao_A_Situação_Deve_Ser_Processada()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            _repository.Setup(x => x.ObterReceitasQueEstaoAguardandoProcessamento(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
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

            _service.ProcessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.PROCESSADA);
        }

        [Test]
        public void Ao_Processar_Uma_Receita_E_Não_Tiver_Erro_De_Validacao_Deve_Gerar_Uma_Receita_Do_ECrea()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            _repository.Setup(x => x.ObterReceitasQueEstaoAguardandoProcessamento(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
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

            _service.ProcessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.PROCESSADA);
            Assert.True(receitaExterna.ReceitaCrea.Count == 1);

        }

        [Test]
        public void Ao_Processar_Uma_Receita_E_Não_Tiver_Erro_De_Validacao_A_ART_Deve_Ter_Seu_Saldo_Decrementado_Em_Menos_1()
        {
            var receitaExterna = ObterReceitaAgroExternaTeste();
            var novoSaldo = receitaExterna.ProfissionalCredenciado.ProfissionalSistema.Arts.First().SaldoRA - 1;
            _repository.Setup(x => x.ObterReceitasQueEstaoAguardandoProcessamento(It.IsAny<int>())).Returns(new List<ReceitaAgroExterna> { receitaExterna }.AsQueryable());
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

            _service.ProcessarReceitas(1, _usuarioLogado);

            Assert.True(receitaExterna.SituacaoValorID == ESituacaoReceitaAgroExterna.PROCESSADA);
            Assert.AreEqual(novoSaldo, receitaExterna.ProfissionalCredenciado.ProfissionalSistema.Arts.First().SaldoRA);
        }

        private ReceitaAgronomicaRecomendacaoTecnica ObterRecomendacaoTeste()
        {
            return ReceitaAgronomicaRecomendacaoTecnicaBuilder
                .CriarUmaNovaReceitaAgronomicaRecomendacaoTecnicaBuilder()
                .ComProdutoIDIAGRO(88)
                .ComUnidadeMedidaTotalID(5)
                .ComUnidadeMedidaDoseID(5)
                .ComUnidadeMedidaVolumeCaladaID(8)
                .ComModalidadeIDIAGRO(55)
                .ComModalidadeDescricao("Modalidade")
                .ComQuantidadeTotal(55)
                .ComAreaTratar(54545)
                .ComIntervaloSeguranca(55)
                .ComVolumeCalda(151)
                .ComClasseAgronomicaDescricao("Classe agronomica")
                .ComClasseAgronomicaIDIAGRO(656)
                .ComClasseToxicologicaDescricao("Tóxico")
                .ComClasseToxicologicaIDIAGRO(55)
                .ComDiagnosticoDescricao("Diagnóstico")
                .ComDiagnosticoIDIAGRO(555)
                .ComDose(5)
                .ComEpocaAplicacao("epoca")
                .ComInstrucoesAplicacaoAerea("Instrucao")
                .ComAreaTratar(212121)
                .ComObservacao("Observação")
                .Criar();

        }
        private ReceitaAgronomica ObterReceitaAgronomica()
        {
            return ReceitaAgronomicaBuilder.CriarUmaNovaReceitaAgronomica()
                .ComCulturaIDIAGRO(15)
                .ComCulturaDescricao("Cultura")
                .Criar();
        }
        private Municipio ObterMunicipio()
        {
            return MunicipioBuilder.CriarUmNovoMunicipio()
                .ComMunicipioID(154)
                .ComMunicipioIBGE(32323)
                .ComNome("Campo Grande")
                .ComUnidadeFederativa(UnidadeFederativaBuilder.CriarUmaNovaUnidadeFederativa().ComUf("MS").Criar())
                .Criar();
        }
        private ReceitaAgroExterna ObterReceitaAgroExternaTeste()
        {
            var profissionalSistemaCredenciado = UsuarioWbsCredenciado().ObterCredenciadoAtivo().ProfissionaisAtivos.First();

            var recomendacao = ReceitaAgroExternaRecomendacaoTecnicaBuilder
                .CriarUmaNovaReceitaAgroExternaRecomendacaoTecnica()
                .ComReceitaAgroExternaRecomendacaoTecnicaID(25)
                .ComAreaTratar(10)
                .ComClasseAgronomicaIDIAGRO(10)
                .ComDiagnosticoIDIAGRO(10)
                .ComDose(10)
                .ComEpocaAplicacao("Época Aplicação")
                .ComIntervaloSeguranca(1)
                .ComModalidadeIDIAGRO(10)
                .ComNomePopularDiagnostico("Nome Popular Diagnóstico")
                .ComNumeroAplicacao(1)
                .ComObservacao("Observação")
                .ComProdutoIDIAGRO(10)
                .ComUnidadeMedidaDoseID(5)
                .ComQuantidadeTotal(10)
                .ComUnidadeMedidaTotalID(6)
                .ComVolumeCalda(10)
                .ComUnidadeMedidaVolumeCaldaID(7)
                .Criar();
            return ReceitaAgroExternaBuilder
                .CriarUmaNovaReceitaAgroExterna()
                .ComReceitaAgroCredenciamentoProfissional(profissionalSistemaCredenciado)
                .ComCodigoIBGE(10)
                .ComCpfCnpjProdutor("43664267000196")
                .ComNomeProdutor("Nome Produtor")
                .ComNomePropriedade("Nome Propriedade")
                .ComLocalizacaoPropriedadeRural("Localização Propriedade Rural")
                .ComInscricaoEstadual("286212005")
                .ComCulturaIDIAGRO(10)
                .ComDataEmissao(Today)
                .ComLocalDescarteEmbalagemID(10)
                .ComSituacao(ESituacaoReceitaAgroExterna.AGUARDANDO_PROCESSAMENTO)
                .ComNomeProfissional(profissionalSistemaCredenciado.ProfissionalSistema.Nome)
                .ComCpfProfissional(profissionalSistemaCredenciado.ProfissionalSistema.Cpf)
                .ComNumeroReceita($"{Today.Year}123456789")
                .AdicionarRecomendacao(recomendacao)
                .Criar();
        }
        private UsuarioWbs UsuarioWbsCredenciado()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(10)
                .ComNome("Pessoa")
                .ComCpfCnpj("42125645211")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var urlWbs = UsuarioWbsUrlBuilder
                .CriarUmNovoUsuarioWbsUrl()
                .ComUrl("ReceitaArgoExterna")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComSaldoRA(51)
                .ComQtdMaximaRA(51)
                .ComDataValidadeSaldoRA(Today.AddDays(1))
                .Criar();
            var movimentoRA = ProfissionalSistemaMovimentoRABuilder
                .CriarUmNovoMovimentoRA()
                .ComQuantidade(art.QtdMaximaRA ?? 0)
                .ComQuantidadeAtual(art.QtdMaximaRA ?? 0)
                .ComArt(art)
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarART(art)
                .AdicionarMovimentoRA(movimentoRA)
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTipoProfissional(ETipoProfissional.Registro)
                .ComNumeroDeRegistro("123456")
                .ComPontuacao(10)
                .ComUfRegistro(EUF.MS)
                .ComRegistroNacionalProfissional("123456")
                .ComTituloSuperiorDefinitivoValido()
                .ComTituloTecnicoDefinitivoValido()
                .ComTituloQueEmiteRA()
                .ComAnuidadeDoExercicioQuitada(Today.Year, 600, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .AdicionarPessoaFisica(PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComDataEmissaoRG(Today.AddYears(-50))
                .ComDataNascimento(Today.AddYears(-60))
                .ComEstadoCivil(ETipoEstadoCivil.SOLTEIRO)
                .ComFatorRH(EFatorRH.POSITIVO)
                .ComMunicipioEleitoralID(1)
                .ComMunicipioNaturalidadeID(1)
                .ComNaturalidade("Naturalidade")
                .ComNomeMae("Nome mãe")
                .ComNomePai("Nome pai")
                .ComNumeroTituloEleitoral("663311781902")
                .ComOrgaoEmissorID(1)
                .ComPaisNacionalidade(EPais.Brasil)
                .ComPaisNaturalidade(EPais.Brasil)
                .ComRg("139118871")
                .ComSecaoEleitoral(048)
                .ComSexo(ETipoSexo.MASCULINO)
                .ComTipoNecessidadeEspecial(ETipoNecessidadeEspecial.NENHUMA)
                .ComTipoSanguineo(ETipoSanguineo.O)
                .ComUfRG(EUF.MS)
                .ComZonaEleitoral(123)
                .ComPessoa(PessoaBuilder
                    .CriarUmaNovaPessoa()
                    .ComPessoaID(_usuarioLogado.PessoaID)
                    .ComCpfCnpj("94235276808")
                    .ComEmail("email@gmail.com")
                    .ComNome("Nome")
                    .ComSituacao(ESituacaoPessoa.ATIVO)
                    .AdicionarTelefone(TelefoneBuilder
                        .CriarUmNovoTelefone()
                        .ComNumero("12345621")
                        .ComSituacao(ESituacaoTelefone.ATIVO)
                        .ComDDD("67")
                        .ComTipoTelefone(ETipoTelefone.CELULAR)
                        .Criar())
                    .AdicionarEndereco(EnderecoBuilder
                        .CriarUmNovoEndereco()
                        .ComBairro("Bairro")
                        .ComCaixaPostal("123")
                        .ComCep("12345789")
                        .ComEnderecoID(1)
                        .ComLogradouro("Logradouro")
                        .ComMunicipio(MunicipioBuilder
                            .CriarUmNovoMunicipio()
                            .ComNome("Municipio")
                            .ComMunicipioID(1)
                            .ComUnidadeFederativa(UnidadeFederativaBuilder
                                .CriarUmaNovaUnidadeFederativa()
                                .ComConselhoRegionalID(EConselhoRegional.CREA___MS)
                                .ComUf(EUF.MS.Descricao())
                                .ComUnidadeFederativaID((int)EUF.MS)
                                .Criar())
                            .Criar())
                        .ComNumero("123")
                        .ComPaisID(1)
                        .ComSituacao(ESituacaoEndereco.ATIVO)
                        .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                        .Criar())
                    .Criar())
                .Criar())
                .Criar();
            var profissional = ReceitaAgroCredenciamentoProfissionalBuilder
                .CriarUmaNovaReceitaAgroCredenciamentoProfissional()
                .ComSituacao(ESituacaoReceitaAgroCredenciamentoProfissional.ATIVO)
                .ComReceitaAgroCredenciamentoProfissionalID(10)
                .ComProfissionalSistema(profissionalSistema)
                .Criar();
            var credenciado = ReceitaAgroCredenciamentoBuilder
                .CriarUmaNovaReceitaAgroCredenciamento()
                .ComReceitaAgroCredenciamentoID(10)
                .ComSituacao(ESituacaoReceitaAgroCredenciamento.ATIVO)
                .AdicionarProfissional(profissional)
                .Criar();
            profissional.ReceitaAgroCredenciamento = credenciado;

            var usuarioWbs = UsuarioWbsBuilder
                .CriarUmNovoUsuarioWbs()
                .ComSituacao(ESituacao.ATIVO)
                .ComUsuarioWbsID(10)
                .ComPessoa(pessoa)
                .AdicionarUrl(urlWbs)
                .AdicionarCredenciado(credenciado)
                .Criar();
            credenciado.UsuarioWbs = usuarioWbs;
            return usuarioWbs;
        }
    }
}