namespace Test.Logic.Modules.Service.Diaria.Solicitacao.AtualizarSituacao
{
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Diaria.Solicitacao;
    using Builders.Processo.Administrativo;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class AtualizarSituacaoDiariaSolicitacaoTest
    {
        [Test]
        public void Dado_Atualizar_Situação_Das_Solicitações_Assinadas_De_Documento_Recebido_Em_Que_A_Situação_Da_Diária_Não_Seja_Documentação_Recebida_A_Diária_Não_Deve_Ser_Alterada()
        {
            var diaria = DiariaDocumentacaoRecebidaAssinada();
            diaria.SituacaoValorID = ESituacaoDiariaSolicitacao.BLOQUEADA;
            var situacaoOriginal = diaria.SituacaoValorID;
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(new List<DiariaSolicitacao> { diaria }.AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.AreEqual(situacaoOriginal, diaria.SituacaoValorID);
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Dado_Atualizar_Situação_Das_Solicitações_Assinadas_De_Documento_Recebido_Em_Que_Ao_Menos_Um_Documento_Não_Tenha_Sido_Assinado_A_Diária_Não_Deve_Ser_Alterada()
        {
            var diaria = DiariaDocumentacaoRecebidaAssinada();
            diaria.AnexosAtivos.First().ProcessoAdmDocumento.AssinaturasAtivas.First().DataAssinatura = null;
            var situacaoOriginal = diaria.SituacaoValorID;
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(new List<DiariaSolicitacao> { diaria }.AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.AreEqual(situacaoOriginal, diaria.SituacaoValorID);
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Dado_Atualizar_Situação_Das_Solicitações_Assinadas_De_Documento_Recebido_Realizada_O_Último_Histórico_Deve_Ser_Atualizar_Situação()
        {
            var diaria = DiariaDocumentacaoRecebidaAssinada();
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(new List<DiariaSolicitacao> { diaria }.AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.AreEqual(ESituacaoDiariaSolicitacao.AUTORIZADA, diaria.Historicos.Last().SituacaoValorID);
                Assert.AreEqual(EAcaoDiariaSolicitacao.Atualizar_Situação, diaria.Historicos.Last().AcaoValorID);
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Dado_Atualizar_Situação_Das_Solicitações_Assinadas_De_Documento_Recebido_Realizada_A_Nova_Situação_Deve_Ser_Autorizada()
        {
            var diaria = DiariaDocumentacaoRecebidaAssinada();
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(new List<DiariaSolicitacao> { diaria }.AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.AreEqual(ESituacaoDiariaSolicitacao.AUTORIZADA, diaria.SituacaoValorID);
            }, mensagem => { }, _usuarioLogado);
        }

        private DiariaSolicitacao DiariaDocumentacaoRecebidaAssinada()
        {
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComNumeroProtocolo($"{Today.Year}123456")
                .ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("99999999999")
                .ComNome("Pessoa Física")
                .ComPessoaID(15)
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .Criar();
            var sumario = SumarioAnexoBuilder
                .CriarUmNovoAnexo()
                .ComSituacao(ESituacaoSumarioAnexo.ATIVO)
                .ComSumarioAnexoID(1)
                .ComArquivoID(Guid.NewGuid())
                .Criar();
            var controleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComUsuarioDeveAssinarID(1)
                .ComDataAssinatura(Now)
                .Criar();
            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComTitulo(ETipoAnexoSolicitacaoDiaria.Solicitação.Descricao())
                .ComSumarioAnexoID(1)
                .AdicionarControleAssinatura(controleAssinatura)
                .Criar();
            var anexo = DiariaSolicitacaoAnexoBuilder
                .CriarUmaNovaDiariaSolicitacaoAnexo()
                .ComSituacao(ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO)
                .ComSumarioAnexo(sumario)
                .ComoTipoAnexoSolicitacaoDiaria(ETipoAnexoSolicitacaoDiaria.Solicitação)
                .ComOrdem(1)
                .ComUsuarioDeveAssinarID(1)
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComProcessoAdmDocumento(documento)
                .Criar();
            var sumario2 = SumarioAnexoBuilder.CriarUmNovoAnexo()
                .ComSituacao(ESituacaoSumarioAnexo.ATIVO)
                .ComArquivoID(Guid.NewGuid())
                .ComSumarioAnexoID(2)
                .Criar();
            var controleAssinatura2 = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComUsuarioDeveAssinarID(2)
                .ComDataAssinatura(Now)
                .Criar();
            var documento2 = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(2)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComTitulo(ETipoAnexoSolicitacaoDiaria.Disponiblidade_Orçamentária.Descricao())
                .ComSumarioAnexoID(2)
                .AdicionarControleAssinatura(controleAssinatura2)
                .Criar();
            var anexo2 = DiariaSolicitacaoAnexoBuilder
                .CriarUmaNovaDiariaSolicitacaoAnexo()
                .ComSituacao(ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO)
                .ComSumarioAnexo(sumario2)
                .ComoTipoAnexoSolicitacaoDiaria(ETipoAnexoSolicitacaoDiaria.Disponiblidade_Orçamentária)
                .ComOrdem(2)
                .ComUsuarioDeveAssinarID(2)
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComProcessoAdmDocumento(documento2)
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComProtocolo(protocolo)
                .ComPessoaFisica(pessoaFisica)
                .ComSituacao(ESituacaoDiariaSolicitacao.DOCUMENTAÇÃO_RECEBIDA)
                .AdicionarAnexo(anexo)
                .AdicionarAnexo(anexo2)
                .Criar();
        }
    }
}