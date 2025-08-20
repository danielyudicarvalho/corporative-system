namespace Test.Logic.Modules.Service.Diaria.Solicitacao.AtualizarSituacao
{
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Cadastro.Arquivo.Documento;
    using Builders.Diaria.Reembolso;
    using Builders.Diaria.Solicitacao;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class AtualizarSituacaoDiariaSolicitacaoTest
    {
        [Test]
        public void Dado_Atualizar_Situação_Em_Que_A_Solicitação_De_Diária_Possua_Reembolso_Finalizado_Com_Sumário_Anexo_Não_Vinculado_Ao_Processo_Adm_O_Documento_Do_Reembolso_Deve_Ser_Gerado_No_Processo_Adm()
        {
            var solicitacao = SolicitacaoComReembolsoValidoParaAnexarDocNoProcessoAdm();
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(new List<DiariaSolicitacao> { solicitacao }.AsQueryable());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoPendente(solicitacao));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(solicitacao));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(solicitacao.ProcessoAdministrativo);

            _service.Atualizar((total, qtdProcessados) =>
            {
                _documentoProcessoAdmService.Verify(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Dado_Atualizar_Situação_Em_Que_A_Solicitação_De_Diária_Possua_Reembolso_Finalizado_Com_Sumário_Anexo_Não_Vinculado_Ao_Processo_Adm_O_Documento_Do_Reembolso_Deve_Ser_Finalizado_No_Processo_Adm()
        {
            var solicitacao = SolicitacaoComReembolsoValidoParaAnexarDocNoProcessoAdm();
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(new List<DiariaSolicitacao> { solicitacao }.AsQueryable());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoPendente(solicitacao));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(solicitacao));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(solicitacao.ProcessoAdministrativo);

            _service.Atualizar((total, qtdProcessados) =>
            {
                _documentoProcessoAdmService.Verify(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Dado_Atualizar_Situação_Em_Que_A_Solicitação_De_Diária_Possua_Reembolso_Finalizado_Com_Sumário_Anexo_Não_Vinculado_Ao_Processo_Adm_O_Sumário_Anexo_Do_Reembolso_Deve_Ser_Adicionado_No_Processo_Adm()
        {
            var solicitacao = SolicitacaoComReembolsoValidoParaAnexarDocNoProcessoAdm();
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(new List<DiariaSolicitacao> { solicitacao }.AsQueryable());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoPendente(solicitacao));
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(DocumentoFinalizado(solicitacao));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(solicitacao.ProcessoAdministrativo);

            _service.Atualizar((total, qtdProcessados) =>
            {
                _documentoProcessoAdmService.Verify(_ => _.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
            }, mensagem => { }, _usuarioLogado);
        }

        private Documento Documento()
        {
            return DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(10)
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .ComTipoDocumentoAutomatico(ETipoDocumentoAutomatico.Processo_Administrativo)
                .Criar();
        }
        private ProcessoAdmDocumento DocumentoPendente(DiariaSolicitacao diaria)
        {
            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.PENDENTE)
                .Criar();

            diaria.ProcessoAdministrativo.Documentos.Add(documento);
            return documento;
        }
        private ProcessoAdmDocumento DocumentoFinalizado(DiariaSolicitacao diaria)
        {
            diaria.ProcessoAdministrativo.Documentos.First().SituacaoValorID = ESituacaoProcessoAdmDocumento.ATIVO;
            return diaria.ProcessoAdministrativo.Documentos.First();
        }
        private DiariaSolicitacao SolicitacaoComReembolsoValidoParaAnexarDocNoProcessoAdm()
        {
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(10)
                .Criar();
            var sumarioAnexo = SumarioAnexoBuilder
                .CriarUmNovoAnexo()
                .ComSumarioAnexoID(10)
                .Criar();
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComNumeroProtocolo($"{Today.Year}123456")
                .ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária)
                .Criar();
            var reembolso = DiariaReembolsoBuilder
                .CriarUmaNovaDiariaReembolso()
                .ComProtocolo(protocolo)
                .ComAnexo(sumarioAnexo)
                .ComSituacao(ESituacaoDiariaReembolso.FINALIZADO)
                .Criar(); ;
            var solicitacao = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComProtocolo(protocolo)
                .AdicionarReembolso(reembolso)
                .Criar();

            reembolso.DiariaSolicitacaoID = solicitacao.DiariaSolicitacaoID;
            reembolso.Solicitacao = solicitacao;
            return solicitacao;
        }
    }
}