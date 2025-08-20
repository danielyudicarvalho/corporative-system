namespace Test.Logic.Modules.Service.Processo.AutoInfracao.GerarOficioJulgamento
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.Endereco;
    using Builders.Financeiro;
    using Builders.Fiscalizacao.Ficha;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public class CarregarTextoPadraoGerarOficioJulgamentoAITest : BaseProcessoAIServiceTest
    {
        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Carregar_Modal_Para_Gerar_Ofício()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAIJulgamentoOficio = _service.CarregarTextoPadraoGerarOficioJulgamento(0, _usuarioLogado);

            Assert.False(processoAIJulgamentoOficio.EhValido, processoAIJulgamentoOficio.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Não_Esteja_Com_A_Situação_Válida_Para_Gerar_Ofício_Não_Deve_Permitir_Carregar_Modal_Para_Gerar_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(MensagemPadrao());

            var processoAIJulgamentoOficio = _service.CarregarTextoPadraoGerarOficioJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, _usuarioLogado);

            Assert.False(processoAIJulgamentoOficio.EhValido, processoAIJulgamentoOficio.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Esteja_Com_A_Situação_Julgado_Deve_Permitir_Carregar_Modal_Para_Gerar_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.JULGADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(MensagemPadrao());

            var processoAIJulgamentoOficio = _service.CarregarTextoPadraoGerarOficioJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, _usuarioLogado);

            Assert.True(processoAIJulgamentoOficio.EhValido, processoAIJulgamentoOficio.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Esteja_Com_A_Situação_Recurso_Apresentado_Deve_Permitir_Carregar_Modal_Para_Gerar_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.RECURSO_APRESENTADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(MensagemPadrao());

            var processoAIJulgamentoOficio = _service.CarregarTextoPadraoGerarOficioJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, _usuarioLogado);

            Assert.True(processoAIJulgamentoOficio.EhValido, processoAIJulgamentoOficio.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Esteja_Com_A_Situação_Apresentar_Recurso_Deve_Permitir_Carregar_Modal_Para_Gerar_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(MensagemPadrao());

            var processoAIJulgamentoOficio = _service.CarregarTextoPadraoGerarOficioJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, _usuarioLogado);

            Assert.True(processoAIJulgamentoOficio.EhValido, processoAIJulgamentoOficio.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Esteja_Com_A_Situação_Arquivado_Deve_Permitir_Carregar_Modal_Para_Gerar_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(MensagemPadrao());

            var processoAIJulgamentoOficio = _service.CarregarTextoPadraoGerarOficioJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, _usuarioLogado);

            Assert.True(processoAIJulgamentoOficio.EhValido, processoAIJulgamentoOficio.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Esteja_Com_A_Situação_Nulidade_Deve_Permitir_Carregar_Modal_Para_Gerar_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.NULIDADE;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(MensagemPadrao());

            var processoAIJulgamentoOficio = _service.CarregarTextoPadraoGerarOficioJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, _usuarioLogado);

            Assert.True(processoAIJulgamentoOficio.EhValido, processoAIJulgamentoOficio.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Em_Que_O_Processo_Administrativo_Não_Esteja_Ativo_Não_Deve_Permitir_Carregar_Modal_Para_Gerar_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(MensagemPadrao());

            var processoAIJulgamentoOficio = _service.CarregarTextoPadraoGerarOficioJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, _usuarioLogado);

            Assert.False(processoAIJulgamentoOficio.EhValido, processoAIJulgamentoOficio.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Em_Que_O_Processo_Administrativo_Não_Tenha_Sido_Recebido_Não_Deve_Permitir_Carregar_Modal_Para_Gerar_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.UsuarioRecebimentoAtualID = null;
            processoAutoInfracao.ProcessoAdministrativo.UsuarioRecebimentoAtual = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(MensagemPadrao());

            var processoAIJulgamentoOficio = _service.CarregarTextoPadraoGerarOficioJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, _usuarioLogado);

            Assert.False(processoAIJulgamentoOficio.EhValido, processoAIJulgamentoOficio.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Em_Que_O_Autuado_Não_Possua_Endereço_De_Correspondência_Não_Deve_Permitir_Carregar_Modal_Para_Gerar_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.Interessados.ToList().ForEach(i => i.Pessoa.Enderecos.Clear());
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(MensagemPadrao());

            var processoAIJulgamentoOficio = _service.CarregarTextoPadraoGerarOficioJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, _usuarioLogado);

            Assert.False(processoAIJulgamentoOficio.EhValido, processoAIJulgamentoOficio.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Não_Possua_Julgamento_Ativo_Não_Deve_Permitir_Carregar_Modal_Para_Gerar_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j => j.SituacaoValorID = ESituacaoProcessoAIJulgamento.CANCELADO);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(MensagemPadrao());

            var processoAIJulgamentoOficio = _service.CarregarTextoPadraoGerarOficioJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, _usuarioLogado);

            Assert.False(processoAIJulgamentoOficio.EhValido, processoAIJulgamentoOficio.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Em_O_Último_Julgamento_Ativo_Não_Possua_Título_Financeiro_Não_Deve_Permitir_Carregar_Modal_Para_Gerar_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j =>
            {
                j.Titulo = null;
                j.TituloID = null;
            });
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(MensagemPadrao());

            var processoAIJulgamentoOficio = _service.CarregarTextoPadraoGerarOficioJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, _usuarioLogado);

            Assert.False(processoAIJulgamentoOficio.EhValido, processoAIJulgamentoOficio.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Executar_O_Método_ObterMensagemPadraoAtiva_E_Não_Retornar_A_Mensagem_Não_Deve_Permitir_Carregar_Modal_Para_Gerar_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var mensagemPadrao = MensagemPadrao();
            mensagemPadrao.EhValido = false;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(mensagemPadrao);

            var processoAIJulgamentoOficio = _service.CarregarTextoPadraoGerarOficioJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, _usuarioLogado);

            Assert.False(processoAIJulgamentoOficio.EhValido, processoAIJulgamentoOficio.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Carregar_A_Modal_De_Um_Ofício_Que_Já_Tenha_Sido_Salvo_E_O_Documento_Do_Ofício_Tenha_Sido_Finalizado_Não_Deve_Permitir_Carregar_Modal_Para_Gerar_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var documentoFinalizado = processoAutoInfracao.ProcessoAdministrativo.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.PENDENTE).Last();
            documentoFinalizado.SituacaoValorID = ESituacaoProcessoAdmDocumento.ATIVO;
            var oficio = ProcessoAIJulgamentoOficioBuilder
                .CriarUmNovoProcessoAIJulgamentoOficio()
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComProcessoAdmDocumento(documentoFinalizado)
                .Criar();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j => j.Oficios.Add(oficio));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(MensagemPadrao());

            var processoAIJulgamentoOficio = _service.CarregarTextoPadraoGerarOficioJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, _usuarioLogado);

            Assert.False(processoAIJulgamentoOficio.EhValido, processoAIJulgamentoOficio.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Carregar_A_Modal_De_Um_Ofício_Que_O_Valor_Do_Boleto_Seja_Menor_Ou_Igual_A_Zero_Não_Deve_Permitir_Carregar_Modal_Para_Gerar_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAIJulgamentoValido.Titulo.Valor = 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(MensagemPadrao());

            var processoAIJulgamentoOficio = _service.CarregarTextoPadraoGerarOficioJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, _usuarioLogado);

            Assert.False(processoAIJulgamentoOficio.EhValido, processoAIJulgamentoOficio.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Carregar_A_Modal_De_Um_Ofício_Que_Já_Tenha_Sido_Salvo_E_O_Documento_Do_Ofício_Esteja_Pendente_O_Campo_Texto_Deve_Corresponder_Ao_Campo_Texto_Do_Documento_Do_Ofício()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var oficio = ProcessoAIJulgamentoOficioBuilder
                .CriarUmNovoProcessoAIJulgamentoOficio()
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComProcessoAdmDocumento(processoAutoInfracao.ProcessoAdministrativo.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.PENDENTE).Last())
                .Criar();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j => j.Oficios.Add(oficio));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(MensagemPadrao());

            var processoAIJulgamentoOficio = _service.CarregarTextoPadraoGerarOficioJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, _usuarioLogado);

            Assert.True(processoAIJulgamentoOficio.EhValido, processoAIJulgamentoOficio.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAIJulgamentoOficio.ProcessoAdmDocumento.Texto, processoAutoInfracao.ProcessoAIJulgamentoValido.ObterUltimoOficioPorUsuarioCadastro(_usuarioLogado.UsuarioID).ProcessoAdmDocumento.Texto);
        }

        [Test]
        public void Ao_Carregar_A_Modal_De_Um_Ofício_Que_Não_Tenha_Sido_Salvo_O_Campo_Texto_Deve_Corresponder_Ao_Campo_MensagemFormatada_Da_Mansagem_Padrão()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var mensagemPadrao = MensagemPadrao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(mensagemPadrao);

            var processoAIJulgamentoOficio = _service.CarregarTextoPadraoGerarOficioJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, _usuarioLogado);

            Assert.True(processoAIJulgamentoOficio.EhValido, processoAIJulgamentoOficio.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAIJulgamentoOficio.ProcessoAdmDocumento.Texto, mensagemPadrao.MensagemFormatada);
        }

        [Test]
        public void Ao_Carregar_A_Modal_De_Um_Ofício_Que_Já_Tenha_Sido_Salvo_E_O_Documento_Do_Ofício_Tenha_Sido_Excluído_O_Campo_Texto_Deve_Corresponder_Ao_Campo_MensagemFormatada_Da_Mansagem_Padrão()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var documento = processoAutoInfracao.ProcessoAdministrativo.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.PENDENTE).Last();
            documento.SituacaoValorID = ESituacaoProcessoAdmDocumento.EXCLUÍDO;
            var oficio = ProcessoAIJulgamentoOficioBuilder
                .CriarUmNovoProcessoAIJulgamentoOficio()
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComProcessoAdmDocumento(documento)
                .Criar();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j => j.Oficios.Add(oficio));
            var mensagemPadrao = MensagemPadrao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(mensagemPadrao);

            var processoAIJulgamentoOficio = _service.CarregarTextoPadraoGerarOficioJulgamento(processoAutoInfracao.ProcessoAutoInfracaoID, _usuarioLogado);

            Assert.True(processoAIJulgamentoOficio.EhValido, processoAIJulgamentoOficio.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAIJulgamentoOficio.ProcessoAdmDocumento.Texto, mensagemPadrao.MensagemFormatada);
        }

        private ProcessoAutoInfracao ProcessoAutoInfracaoValido()
        {
            var recebidoPeloUsuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome(_usuarioLogado.Nome)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1)
                .ComTexto("Oficio")
                .ComSituacao(ESituacaoProcessoAdmDocumento.PENDENTE)
                .Criar();
            var unidadeFederativa = UnidadeFederativaBuilder
                .CriarUmaNovaUnidadeFederativa()
                .ComConselhoRegionalID(EConselhoRegional.CREA___MS)
                .ComUf(EUF.MS.Descricao())
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipio = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComNome("Municipio")
                .ComMunicipioID(1)
                .ComUnidadeFederativa(unidadeFederativa)
                .Criar();
            var enderecoCorrespondencia = EnderecoBuilder
                .CriarUmNovoEndereco()
                .ComEnderecoID(1)
                .ComPessoaID(1)
                .ComBairro("Bairro")
                .ComCaixaPostal("123456")
                .ComCep("79072246")
                .ComLogradouro("Logradouro")
                .ComNumero("123456")
                .ComSituacao(ESituacaoEndereco.ATIVO)
                .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                .ComMunicipio(municipio)
                .Criar();
            var pessoaFisica = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("06617605292")
                .ComNome("Interessado")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .ComPessoaID(10)
                .AdicionarEndereco(enderecoCorrespondencia)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComNome("Interessado")
                .ComCpfCnpj("93799289631")
                .ComSituacao(ESituacao.ATIVO)
                .ComPessoa(pessoaFisica)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Digital)
                .ComAreaAtual(areaAtual)
                .ComAreaOrigem(areaAtual)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .ComUsuarioRecebimentoAtual(recebidoPeloUsuario)
                .AdicionarDocumento(documento)
                .AdicionarInteressado(interessado)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Câmara")
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(1)
                .ComValor(100)
                .ComSaldo(100)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComTitulo(titulo)
                .Criar();
            var infracao = InfracaoBuilder
                .CriarUmaNovaInfracao()
                .ComNome("Infração")
                .ComSituacao(ESituacao.ATIVO)
                .ComInfracaoID(1)
                .Criar();
            var penalidade = PenalidadeBuilder
                .CriarUmaNovaPenalidade()
                .ComNome("Penalidade")
                .ComPenalidadeID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComTipoCriterioCobrancaMaximoPessoaFisica(ETipoCriterioCobrancaAutoInfracaoPF.Multa________PF________Alínea_A________Grau_Máximo)
                .ComTipoCriterioCobrancaMaximoPessoaJuridica(ETipoCriterioCobrancaAutoInfracaoPJ.Multa________PJ________Alínea_A________Grau_Máximo)
                .ComTipoCriterioCobrancaMinimoPessoaFisica(ETipoCriterioCobrancaAutoInfracaoPF.Multa________PF________Alínea_A________Grau_Mínimo)
                .ComTipoCriterioCobrancaMinimoPessoaJuridica(ETipoCriterioCobrancaAutoInfracaoPJ.Multa________PJ________Alínea_A________Grau_Mínimo)
                .Criar();
            var irregularidadeFiscalizada = IrregularidadeFiscalizadaBuilder
                .CriarUmaNovaIrregularidadeFiscalizada()
                .ComIrregularidadeFiscalizadaID(1)
                .ComNome("Irregularidade")
                .ComDescricao("Irregularidade")
                .ComPenalidade(penalidade)
                .ComInfracao(infracao)
                .ComSituacao(ESituacaoIrregularidadeFiscalizada.ATIVO)
                .Criar();
            var processoAutoInfracao = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.JULGADO)
                .ComUltimaAcao(EAcaoProcessoAutoInfracao.Distribuído)
                .ComTipoProcessoValorID(ETipoProcessoAutoInfracao.Com_Defesa)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComIrregularidadeFiscalizada(irregularidadeFiscalizada)
                .Criar();
            julgamento.ProcessoAutoInfracao = processoAutoInfracao;
            return processoAutoInfracao;
        }
        private MensagemPadrao MensagemPadrao()
        {
            var mensagemPadrao = MensagemPadraoBuilder
                .CriarUmaNovaMensagemPadrao()
                .ComMensagem("Teste {0}")
                .Criar();

            mensagemPadrao.MensagemFormatada = string.Format(mensagemPadrao.Mensagem, new object[] { "relato" });
            return mensagemPadrao;
        }
    }
}