namespace Test.Logic.Modules.Service.Diaria.Cotacao
{
    using Builders.Cadastro.Arquivo;
    using Builders.Diaria.Cotacao;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using global::Domain.Logic.Interfaces.Infra.Architecture;
    using global::Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using global::Domain.Logic.Interfaces.Service.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using global::Domain.Logic.Interfaces.Service.Modules.Diaria;
    using global::Domain.Logic.Services.Diaria.Cotacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    [TestFixture]

    public partial class DiariaCotarPassagemTest : BaseServiceTest
    {
        private readonly IDiariaCotacaoPassagemService _service;
        private readonly Mock<IDiariaSolicitacaoRepository> _repository;
        private readonly Mock<IDiariaMotivoRepository> _motivoRepository;
        private readonly Mock<IDiariaAutorizadorRepository> _autorizadorRepository;
        private readonly Mock<IDiariaEspeciePagamentoRepository> _especiePagamentoRepository;
        private readonly Guid _id = Guid.NewGuid();
        private readonly string _nomeBanco = "bdTeste";
        private readonly UsuarioLogado _usuarioLogadoValidoParaAutorizar = new UsuarioLogado
        {
            CPF = "31061756211",
            Email = "teste@teste.com.br",
            Nome = "Teste",
            GrupoAcessoID = (int)EGrupoAcesso.CREA,
            UsuarioID = 100,
            PessoaID = 200,
            PessoaAreas = new List<PessoaArea> { new PessoaArea { Cargo = new Cargo { CargoID = (int)ECargo.PRESIDENTE }, CargoID = (int)ECargo.PRESIDENTE } }
        };

        public DiariaCotarPassagemTest()
        {
            _repository = new Mock<IDiariaSolicitacaoRepository>();
            _motivoRepository = new Mock<IDiariaMotivoRepository>();
            _autorizadorRepository = new Mock<IDiariaAutorizadorRepository>();
            _especiePagamentoRepository = new Mock<IDiariaEspeciePagamentoRepository>();

            var notificacaoService = new Mock<INotificacaoService>();
            var enviarEmail = new Mock<IEnviarEmail>();
            var mensagemPadraoService = new Mock<IMensagemPadraoService>();
            var anexoService = new Mock<IAnexoService>();

            _repository.Setup(x => x.Atualizar(It.IsAny<DiariaSolicitacao>())).Returns(true);

            _service = new DiariaCotacaoPassagemService(_repository.Object, notificacaoService.Object, mensagemPadraoService.Object, enviarEmail.Object, anexoService.Object,
                _motivoRepository.Object, _autorizadorRepository.Object, _especiePagamentoRepository.Object);
        }

        [Test]
        public void Ao_Informar_Cotacao_E_Não_For_Possível_Obter_A_Solicitacao_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>()));

            var diaria = _service.InserirCotacao(_id, "Teste", null, _nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Cotacao_E_Não_Tiver_Uma_Solicitacao_De_Cotacao_Retornar_Quebra_De_Regra()
        {
            var solicitacaoBd = ObterDiariaBD();
            solicitacaoBd.DiariaCotacaoValida = null;

            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacaoBd);

            var diaria = _service.InserirCotacao(_id, "Teste", null, _nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Cotacao_E_Não_Tiver_Uma_Solicitacao_De_Cotacao_Com_A_Situação_AGUARDANDO_COTAÇÃO_Retornar_Quebra_De_Regra()
        {
            var solicitacaoBd = ObterDiariaBD();
            solicitacaoBd.DiariaCotacaoValida.SituacaoValorID = ESituacaoDiariaCotacao.PASSAGEM_EMITIDA;

            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacaoBd);

            var diaria = _service.InserirCotacao(_id, "Teste", null, _nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Cotacao_E_Não_Informar_O_Anexo_Das_Cotacoes_Retornar_Quebra_De_Regra()
        {

            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaBD());

            var diaria = _service.InserirCotacao(_id, "Teste", null, _nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Cotacao_E_Não_Informar_A_Descricao_Das_Cotacoes_Retornar_Quebra_De_Regra()
        {

            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaBD());

            var diaria = _service.InserirCotacao(_id, null, AnexosCotacao(), _nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Cotacao_Que_Satisfaca_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {

            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaBD());

            var diaria = _service.InserirCotacao(_id, "Teste Agora", AnexosCotacao(), _nomeBanco, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.AreEqual("Teste Agora", diaria.DiariaCotacaoValida.Descricao);
        }

        [Test]
        public void Ao_Informar_Cotacao_A_Situação_Da_Mesma_Deve_Ser_AGUARDANDO_SELECIONAR_PASSAGEM()
        {

            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaBD());

            var diaria = _service.InserirCotacao(_id, "Teste Agora", AnexosCotacao(), _nomeBanco, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaCotacao.AGUARDANDO_SELECIONAR_PASSAGEM, diaria.DiariaCotacaoValida.SituacaoValorID);
        }

        [Test]
        public void Ao_Informar_Cotacao_A_Situação_Da_Mesma_Deve_Possuir_Um_Histórico_AGUARDANDO_SELECIONAR_PASSAGEM()
        {

            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaBD());

            var diaria = _service.InserirCotacao(_id, "Teste Agora", AnexosCotacao(), _nomeBanco, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaCotacao.AGUARDANDO_SELECIONAR_PASSAGEM, diaria.DiariaCotacaoValida.Historicos.Last().SituacaoValorID);
        }

        private List<Anexo> AnexosCotacao()
        {
            return new List<Anexo>
            {
                AnexoBuilder
                    .CriarUmNovoAnexo()
                    .ComArquivo(new byte[5])
                    .ComSumarioAnexo(SumarioAnexoBuilder
                        .CriarUmNovoAnexo()
                        .ComSumarioAnexoID(5)
                        .ComAnexoID(5)
                        .ComArquivoID(_id)
                        .ComSituacao(ESituacaoSumarioAnexo.ATIVO)
                        .ComChavePrimariaTabela(4)
                        .ComUsuarioCadastroID(55)
                        .ComTipoArmazenamento(ETipoArmazenamentoArquivo.FileTable)
                        .ComNomeUsuarioCadastro("Zé goré")
                        .ComNomeArquivo("teste")
                        .ComNomeTabela("DiariaCotacao")
                        .Criar())
                    .Criar()
            };
        }
        private DiariaSolicitacao ObterDiariaBD()
        {
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .AdicionarRoteiro(DiariaSolicitacaoRoteiroBuilder
                    .CriarUmaNovaDiariaSolicitacaoRoteiro()
                    .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                    .ComMeioTransporte(EMeioTransporte.Aéreo)
                    .Criar()
                )
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_DOCUMENTAÇÃO)
                .ComCotacaoValida(DiariaCotacaoBuilder
                    .CriarUmaNovaDiariaCotacao()
                    .ComSituacao(ESituacaoDiariaCotacao.AGUARDANDO_COTAÇÃO)
                    .Criar()
                )
                .Criar();
        }
    }
}