namespace Test.Logic.Modules.Service.Diaria.Solicitacao.AtualizarSituacao
{
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Cadastro.Arquivo.Documento;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Diaria.AlcadaAprovacao;
    using Builders.Diaria.Solicitacao;
    using Builders.Processo.Administrativo;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using global::Domain.Logic.Entities.Poco.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using global::Domain.Logic.Interfaces.Service.Modules.Diaria;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class AtualizarSituacaoDiariaSolicitacaoTest : BaseServiceTest
    {
        private readonly IAtualizarSituacaoDiariaSolicitacaoService _service;
        private readonly Mock<IDiariaSolicitacaoRepository> _repository;
        private readonly Mock<INovoProcessoAdministrativoService> _processoAdmService;
        private readonly Mock<IDocumentoProcessoAdministrativoService> _documentoProcessoAdmService;
        private readonly Mock<IConfiguracaoModuloRepository> _configuracaoModuloRepository;
        private readonly Mock<IDocumentoService> _documentoService;

        public AtualizarSituacaoDiariaSolicitacaoTest()
        {
            _repository = new Mock<IDiariaSolicitacaoRepository>();
            _processoAdmService = new Mock<INovoProcessoAdministrativoService>();
            _documentoService = new Mock<IDocumentoService>();
            var receberProcessoAdmService = new Mock<IReceberProcessoAdministrativoService>();
            _documentoService = new Mock<IDocumentoService>();
            _documentoProcessoAdmService = new Mock<IDocumentoProcessoAdministrativoService>();
            _configuracaoModuloRepository = new Mock<IConfiguracaoModuloRepository>();
            var tramitarProcessoAdmService = new Mock<ITramitarProcessoAdministrativoService>();

            tramitarProcessoAdmService.Setup(x => x.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo { EhValido = true });
            _repository.Setup(x => x.Atualizar(It.IsAny<DiariaSolicitacao>())).Returns(true);
            receberProcessoAdmService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo { EhValido = true });

            _service = new AtualizarSituacaoDiariaSolicitacaoService(_repository.Object, _processoAdmService.Object, _documentoProcessoAdmService.Object, receberProcessoAdmService.Object, _documentoService.Object, _configuracaoModuloRepository.Object, tramitarProcessoAdmService.Object);
        }

        [Test]
        public void Ao_Atualizar_Situação_Para_Gerar_Processo_E_Não_Encontrar_Diarias_Com_Situação_Gerar_Processo_Ou_Aguardando_Assinatura_Retornar_Total_Igual_A_Zero()
        {
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.AreEqual(0, total);
                Assert.AreEqual(0, qtdProcessados);
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Ao_Atualizar_Situação_Para_Gerar_Processo_E_Não_For_Possível_Gerar_O_Processo_Adm_Retornar_Quebra_De_Regra()
        {
            var diarias = DiariasGerarProcesso().AsQueryable();
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(diarias);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _processoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<Protocolo>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo { EhValido = false });
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.False(diarias.First().EhValido);
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Ao_Atualizar_Situação_Para_Gerar_Processo_E_Não_For_Possível_Obter_O_Documento_Automático_Para_Anexar_Os_Documentos_Da_Solicitação_No_Processo_Adm_Retornar_Quebra_De_Regra()
        {
            var diarias = DiariasGerarProcesso().AsQueryable();
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(diarias);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _processoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<Protocolo>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdm());
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento { EhValido = false });
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.False(diarias.First().EhValido);
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Ao_Atualizar_Situação_Para_Gerar_Processo_E_Não_For_Possível_Anexar_Os_Documentos_Da_Solicitação_No_Processo_Adm_Retornar_Quebra_De_Regra()
        {
            var diarias = DiariasGerarProcesso().AsQueryable();
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(diarias);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _processoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<Protocolo>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdm());
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoBuilder.CriarUmNovoDocumento().ComDocumentoID(5).Criar);
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo { EhValido = false });
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.False(diarias.First().EhValido);
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Ao_Atualizar_Situação_Para_Gerar_Processo_E_Não_For_Possível_Solicitar_A_Assinatura_Dos_Documentos_No_Processo_Adm_Retornar_Quebra_De_Regra()
        {
            var diarias = DiariasGerarProcesso().AsQueryable();
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(diarias);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _processoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<Protocolo>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdm());
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoBuilder.CriarUmNovoDocumento().ComDocumentoID(5).Criar);
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdm());
            _documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo { EhValido = false });
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.False(diarias.First().EhValido);
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Ao_Atualizar_Situação_Para_Gerar_Processo_E_A_Situação_Da_Diária_Não_For_Gerar_Processo_A_Situação_Da_Solicitação_De_Diária_Não_Deve_Ser_Alterada()
        {
            var diarias = DiariasGerarProcesso();
            diarias.First().SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_COTAÇÃO;
            var situacaoOriginal = diarias.First().SituacaoValorID;
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(diarias.AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _processoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<Protocolo>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdm());
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoBuilder.CriarUmNovoDocumento().ComDocumentoID(5).Criar);
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdm());
            _documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdm());
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.AreEqual(situacaoOriginal, diarias.First().SituacaoValorID);
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Ao_Atualizar_Situação_Para_Gerar_Processo_E_A_Situação_Da_Diária_Deve_Ser_Igual_A_AGUARDANDO_ASSINATURA()
        {
            var diarias = DiariasGerarProcesso();
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(diarias.AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _processoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<Protocolo>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdm());
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoBuilder.CriarUmNovoDocumento().ComDocumentoID(5).Criar);
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdm());
            _documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdm());
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_ASSINATURA, diarias.First().SituacaoValorID);
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Ao_Atualizar_Situação_Para_Gerar_Processo_Deve_Possuir_ProcessoAdministrativoID()
        {
            var diarias = DiariasGerarProcesso();
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(diarias.AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _processoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<Protocolo>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdm());
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoBuilder.CriarUmNovoDocumento().ComDocumentoID(5).Criar);
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdm());
            _documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdm());
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.True(diarias.All(x => x.ProcessoAdministrativoID > 0));
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Ao_Atualizar_Situação_Para_Gerar_Processo_Todos_Anexos_Deve_Possuir_ProcessoAdmDocumentoID()
        {
            var diarias = DiariasGerarProcesso();
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(diarias.AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _processoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<Protocolo>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdm());
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoBuilder.CriarUmNovoDocumento().ComDocumentoID(5).Criar);
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdm());
            _documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdm());
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.True(diarias.All(x => x.AnexosAtivos.All(d => d.ProcessoAdmDocumentoID.HasValue)));
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Ao_Atualizar_Situação_Para_Gerar_Processo_O_Último_Histórico_Deve_Ser_Atualiza_Situação()
        {
            var diarias = DiariasGerarProcesso();
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(diarias.AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _processoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<Protocolo>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdm());
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoBuilder.CriarUmNovoDocumento().ComDocumentoID(5).Criar);
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdm());
            _documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdm());
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.True(diarias.All(x => x.Historicos.Last().AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação && x.SituacaoValorID == ESituacaoDiariaSolicitacao.AGUARDANDO_ASSINATURA));
            }, mensagem => { }, _usuarioLogado);
        }

        private List<DiariaSolicitacao> DiariasGerarProcesso()
        {
            return new List<DiariaSolicitacao>
            {
                DiariaSolicitacaoBuilder
                    .CriarUmaNovaDiariaSolicitacao()
                    .ComAlcadaAprovacao(DiariaAlcadaAprovacaoBuilder
                        .CriarUmaNovaDiariaAlcadaAprovacao()
                        .ComAreaID((int)EArea.PRESIDÊNCIA)
                        .ComDiariaAlcadaAprovacaoID(15)
                        .ComSituacao(ESituacaoDiariaAlcadaAprovacao.ATIVA)
                        .ComUsuarioCadastroID(22)
                        .ComDataCadastro(Now.AddDays(-6))
                        .ComTipoParticipacao(ETipoParticipacao.Evento)
                        .Criar())
                    .ComProtocolo(ProtocoloBuilder
                        .CriarUmNovoProtocolo()
                        .ComNumeroProtocolo($"{Today.Year}123456")
                        .ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária)
                        .Criar())
                    .ComPessoaFisica(PessoaFisicaBuilder
                        .CriarUmaNovaPessoaFisica()
                        .ComPessoa(PessoaBuilder
                            .CriarUmaNovaPessoa()
                            .ComCpfCnpj("99999999999")
                            .ComNome("Pessoa Física")
                            .ComPessoaID(15)
                            .Criar()).Criar())
                    .ComSituacao(ESituacaoDiariaSolicitacao.GERAR_PROCESSO)
                    .AdicionarAnexo(
                        DiariaSolicitacaoAnexoBuilder.CriarUmaNovaDiariaSolicitacaoAnexo()
                            .ComSituacao(ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO)
                            .ComSumarioAnexo(SumarioAnexoBuilder.CriarUmNovoAnexo()
                                .ComSituacao(ESituacaoSumarioAnexo.ATIVO)
                                .ComSumarioAnexoID(1)
                                .ComArquivoID(Guid.NewGuid())
                                .Criar())
                            .ComoTipoAnexoSolicitacaoDiaria(ETipoAnexoSolicitacaoDiaria.Solicitação)
                            .ComOrdem(1)
                            .ComUsuarioDeveAssinarID(1)
                            .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                            .Criar()

                        )
                    .AdicionarAnexo(DiariaSolicitacaoAnexoBuilder
                        .CriarUmaNovaDiariaSolicitacaoAnexo()
                        .ComSituacao(ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO)
                        .ComSumarioAnexo(SumarioAnexoBuilder.CriarUmNovoAnexo()
                            .ComSituacao(ESituacaoSumarioAnexo.ATIVO)
                            .ComArquivoID(Guid.NewGuid())
                            .ComSumarioAnexoID(2)
                            .Criar())
                        .ComoTipoAnexoSolicitacaoDiaria(ETipoAnexoSolicitacaoDiaria.Disponiblidade_Orçamentária)
                        .ComOrdem(2)
                        .ComUsuarioDeveAssinarID(2)
                        .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                        .Criar())
                    .Criar()
            };
        }
        private ProcessoAdministrativo ObterProcessoAdm()
        {
            return ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(6)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .ComProtocolo(ProtocoloBuilder
                    .CriarUmNovoProtocolo()
                    .ComNumeroProtocolo($"{Today.Year}123456")
                    .ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária)
                    .Criar()
                )
                .AdicionarDocumento(
                    ProcessoAdmDocumentoBuilder
                        .CriarUmNovoProcessoAdmDocumento()
                        .ComProcessoAdmDocumentoID(1)
                        .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                        .ComTitulo(ETipoAnexoSolicitacaoDiaria.Solicitação.Descricao())
                        .ComSumarioAnexoID(1)
                        .AdicionarControleAssinatura(ProcessoAdmControleAssinaturaBuilder.CriarUmNovoProcessoAdmControleAssinatura()
                            .ComSituacaoValorID(ESituacao.ATIVO)
                            .ComUsuarioDeveAssinarID(1)
                            .Criar())
                        .Criar()
                    )
                .AdicionarDocumento(
                    ProcessoAdmDocumentoBuilder
                        .CriarUmNovoProcessoAdmDocumento()
                        .ComProcessoAdmDocumentoID(2)
                        .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                        .ComTitulo(ETipoAnexoSolicitacaoDiaria.Disponiblidade_Orçamentária.Descricao())
                        .ComSumarioAnexoID(2)
                        .AdicionarControleAssinatura(ProcessoAdmControleAssinaturaBuilder.CriarUmNovoProcessoAdmControleAssinatura()
                            .ComSituacaoValorID(ESituacao.ATIVO)
                            .ComUsuarioDeveAssinarID(2)
                            .Criar())
                        .Criar()
                )
                .Criar();

        }
    }
}