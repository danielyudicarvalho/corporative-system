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
        public void Ao_Atualizar_Situação_Das_Solicitações_Assinadas_E_A_Situação_For_Diferente_De_Aguardando_Assinatura_A_Situação_Da_Solicitação_De_Diária_Não_Deve_Ser_Alterada()
        {
            var diarias = DiariasAssinatura();
            diarias.First().SituacaoValorID = ESituacaoDiariaSolicitacao.BLOQUEADA;
            var situacaoOriginal = diarias.First().SituacaoValorID;
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(diarias.AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.AreEqual(situacaoOriginal, diarias.First().SituacaoValorID);
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Ao_Atualizar_Situação_Das_Solicitações_Assinadas_E_A_Diária_Não_Estiver_Com_Todos_Documentos_Assinados_A_Situação_Da_Solicitação_De_Diária_Não_Deve_Ser_Alterada()
        {
            var diarias = DiariasAssinatura();
            diarias.First().AnexosAtivos.First().ProcessoAdmDocumento.AssinaturasAtivas.First().DataAssinatura = null;
            var situacaoOriginal = diarias.First().SituacaoValorID;
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(diarias.AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.AreEqual(situacaoOriginal, diarias.First().SituacaoValorID);
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Ao_Atualizar_Situação_Das_Solicitações_Assinadas_O_Último_Histórico_Deve_Ser_Atualizar_Situação()
        {
            var diarias = DiariasAssinatura();
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(diarias.AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.True(diarias.All(x => x.Historicos.Last().SituacaoValorID == ESituacaoDiariaSolicitacao.AGUARDANDO_EMPENHO && x.Historicos.Last().AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação));
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Ao_Atualizar_Situação_Das_Solicitações_Assinadas_A_Nova_Situação_Deve_Ser_AGUARDANDO_EMPENHO()
        {
            var diarias = DiariasAssinatura();
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(diarias.AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.True(diarias.All(x => x.SituacaoValorID == ESituacaoDiariaSolicitacao.AGUARDANDO_EMPENHO));
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Ao_Atualizar_Situação_Das_Solicitações_Assinadas_E_Possuir_Um_Roteiro_De_Ônibus_Uma_Solicitacao_De_Cotacao_De_Passagem_Deve_Ser_Gerada()
        {
            var diarias = DiariasAssinatura();
            var roteiro = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComMeioTransporte(EMeioTransporte.Ônibus)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .Criar();
            diarias.First().Roteiros.Add(roteiro);
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(diarias.AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.True(diarias.All(x => x.SituacaoValorID == ESituacaoDiariaSolicitacao.AGUARDANDO_COTAÇÃO));
                Assert.True(diarias.All(x => x.DiariaCotacaoValida != null));
                Assert.AreEqual(ESituacaoDiariaCotacao.AGUARDANDO_COTAÇÃO, diarias.First().DiariaCotacaoValida.SituacaoValorID);
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Ao_Atualizar_Situação_Das_Solicitações_Assinadas_E_Possuir_Um_Roteiro_Aereo_Uma_Solicitacao_De_Cotacao_De_Passagem_Deve_Ser_Gerada()
        {
            var diarias = DiariasAssinatura();
            var roteiro = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComMeioTransporte(EMeioTransporte.Aéreo)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .Criar();
            diarias.First().Roteiros.Add(roteiro);
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(diarias.AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.True(diarias.All(x => x.SituacaoValorID == ESituacaoDiariaSolicitacao.AGUARDANDO_COTAÇÃO));
                Assert.True(diarias.All(x => x.DiariaCotacaoValida != null));
                Assert.AreEqual(ESituacaoDiariaCotacao.AGUARDANDO_COTAÇÃO, diarias.First().DiariaCotacaoValida.SituacaoValorID);
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Ao_Atualizar_Situação_Das_Solicitações_Assinadas_E_Não_Possuir_Um_Roteiro_Aereo_Ou_Ônibus_Não_Deve_Possuir_Solicitacao_De_Cotacao_De_Passagem()
        {
            var diarias = DiariasAssinatura();
            var roteiro = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComMeioTransporte(EMeioTransporte.Veículo_Próprio)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .Criar();
            diarias.First().Roteiros.Add(roteiro);
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(diarias.AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.True(diarias.All(x => x.SituacaoValorID == ESituacaoDiariaSolicitacao.AGUARDANDO_EMPENHO));
                Assert.True(diarias.All(x => x.DiariaCotacaoValida == null));
            }, mensagem => { }, _usuarioLogado);
        }

        private List<DiariaSolicitacao> DiariasAssinatura()
        {
            return new List<DiariaSolicitacao>
            {
                DiariaSolicitacaoBuilder
                    .CriarUmaNovaDiariaSolicitacao()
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
                    .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_ASSINATURA)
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
                            .ComProcessoAdmDocumento( ProcessoAdmDocumentoBuilder
                                .CriarUmNovoProcessoAdmDocumento()
                                .ComProcessoAdmDocumentoID(1)
                                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                                .ComTitulo(ETipoAnexoSolicitacaoDiaria.Solicitação.Descricao())
                                .ComSumarioAnexoID(1)
                                .AdicionarControleAssinatura(ProcessoAdmControleAssinaturaBuilder.CriarUmNovoProcessoAdmControleAssinatura()
                                    .ComSituacaoValorID(ESituacao.ATIVO)
                                    .ComUsuarioDeveAssinarID(1)
                                    .ComDataAssinatura(Now)
                                    .Criar())
                                .Criar())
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
                        .ComProcessoAdmDocumento(ProcessoAdmDocumentoBuilder
                            .CriarUmNovoProcessoAdmDocumento()
                            .ComProcessoAdmDocumentoID(2)
                            .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                            .ComTitulo(ETipoAnexoSolicitacaoDiaria.Disponiblidade_Orçamentária.Descricao())
                            .ComSumarioAnexoID(2)
                            .AdicionarControleAssinatura(ProcessoAdmControleAssinaturaBuilder.CriarUmNovoProcessoAdmControleAssinatura()
                                .ComSituacaoValorID(ESituacao.ATIVO)
                                .ComUsuarioDeveAssinarID(2)
                                .ComDataAssinatura(Now)
                                .Criar())
                            .Criar())
                        .Criar())
                    .Criar()
            };
        }
    }
}