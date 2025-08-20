using System;
using System.Collections.Generic;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Cadastro;
using Domain.Logic.Entities.Cadastro.Arquivo;
using Moq;
using NUnit.Framework;
using Test.Logic.Builders.Financeiro.Anuidade.Profissional.BaixaAnuidadeOutroCrea;

namespace Test.Logic.Modules.Service.Anuidade.Profissional.BaixaAnuidadePagaEmOutroCrea
{
    public partial class BaixaAnuidadePagaEmOutroCreaTest
    {
        [Test]
        public void Dada_Solicitação_Diferente_De_Ativa_Ao_Chamar_Método_PodeInformarPagamentoParcela_Não_Deve_Permitir_Realizar_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder
                .CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.EXCLUÍDA)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComConselhoRegional(EConselhoRegional.CREA___AC)
                .ComAnos(new List<int> { DateTime.Today.Year })
                .ComTotalParcelas(5)
                .Parcelada()
                .ComParcelasJaPagas(new List<int> { 1 })
                .ComAnexos(new List<Anexo> { new Anexo() })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.InformarPagamentoParcela(solicitacaoBaixaAnuidade, string.Empty, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Ativa_Ao_Chamar_Método_PodeInformarPagamentoParcela_Deve_Permitir_Realizar_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder
                .CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComConselhoRegional(EConselhoRegional.CREA___AC)
                .ComAnos(new List<int> { DateTime.Today.Year })
                .ComTotalParcelas(5)
                .Parcelada()
                .ComParcelasJaPagas(new List<int> { 1 })
                .ComAnexos(new List<Anexo> { new Anexo() })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.InformarPagamentoParcela(solicitacaoBaixaAnuidade, string.Empty, _usuarioLogado);

            Assert.True(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Que_Não_Tenha_Parcelas_A_Serem_Baixadas_Ao_Chamar_Método_PodeInformarPagamentoParcela_Não_Deve_Permitir_Realizar_Baixa()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder
                .CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComConselhoRegional(EConselhoRegional.CREA___AC)
                .ComAnos(new List<int> { DateTime.Today.Year })
                .ComTotalParcelas(5)
                .Parcelada()
                .ComParcelasJaPagas(new List<int> { 1 })
                .ComAnexos(new List<Anexo> { new Anexo() })
                .ComParcelasDeferidas(new List<int> { 1, 2, 3, 4, 5 })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.InformarPagamentoParcela(solicitacaoBaixaAnuidade, string.Empty, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Que_Tenha_Parcelas_A_Serem_Baixadas_Ao_Chamar_Método_PodeInformarPagamentoParcela_Deve_Permitir_Realizar_Baixa()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder
                .CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComConselhoRegional(EConselhoRegional.CREA___AC)
                .ComAnos(new List<int> { DateTime.Today.Year })
                .ComTotalParcelas(5)
                .Parcelada()
                .ComParcelasJaPagas(new List<int> { 1 })
                .ComAnexos(new List<Anexo> { new Anexo() })
                //.ComParcelasDeferidas(new List<int> { 1, 2, 3, 4, 5 })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.InformarPagamentoParcela(solicitacaoBaixaAnuidade, string.Empty, _usuarioLogado);

            Assert.True(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Sem_Parcelas_Já_Pagas_Não_Deve_Permitir_Realizar_A_Baixa()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder
                .CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComConselhoRegional(EConselhoRegional.CREA___AC)
                .ComAnos(new List<int> { DateTime.Today.Year })
                .ComTotalParcelas(5)
                .Parcelada()
                //.ComParcelasJaPagas(new List<int> { 1 })
                .ComAnexos(new List<Anexo> { new Anexo() })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.InformarPagamentoParcela(solicitacaoBaixaAnuidade, string.Empty, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Com_Parcelas_Já_Pagas_Deve_Permitir_Realizar_A_Baixa()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder
                .CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComConselhoRegional(EConselhoRegional.CREA___AC)
                .ComAnos(new List<int> { DateTime.Today.Year })
                .ComTotalParcelas(5)
                .Parcelada()
                .ComParcelasJaPagas(new List<int> { 1 })
                .ComAnexos(new List<Anexo> { new Anexo() })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.InformarPagamentoParcela(solicitacaoBaixaAnuidade, string.Empty, _usuarioLogado);

            Assert.True(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Sem_Anexos_Não_Deve_Permitir_Realizar_A_Baixa()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder
                .CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComConselhoRegional(EConselhoRegional.CREA___AC)
                .ComAnos(new List<int> { DateTime.Today.Year })
                .ComTotalParcelas(5)
                .Parcelada()
                .ComParcelasJaPagas(new List<int> { 1 })
                .ComDataDoPrimeiroVencimento(DateTime.Today)
                //.ComAnexos(new List<Anexo> { new Anexo() })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.InformarPagamentoParcela(solicitacaoBaixaAnuidade, string.Empty, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Cem_Anexos_Deve_Permitir_Realizar_A_Baixa()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder
                .CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComConselhoRegional(EConselhoRegional.CREA___AC)
                .ComAnos(new List<int> { DateTime.Today.Year })
                .ComTotalParcelas(5)
                .Parcelada()
                .ComParcelasJaPagas(new List<int> { 1 })
                .ComAnexos(new List<Anexo> { new Anexo() })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.InformarPagamentoParcela(solicitacaoBaixaAnuidade, string.Empty, _usuarioLogado);

            Assert.True(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Com_Parcelamento_Atualizado_Todas_As_Parcelas_Informadas_Para_Serem_Baixadas_Devem_Estar_Com_A_Situação_Aguardando_Aprovação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder
                .CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComConselhoRegional(EConselhoRegional.CREA___AC)
                .ComAnos(new List<int> { DateTime.Today.Year })
                .ComTotalParcelas(5)
                .Parcelada()
                .ComParcelasJaPagas(new List<int> { 1 })
                .ComDataDoPrimeiroVencimento(DateTime.Today)
                .ComAnexos(new List<Anexo> { new Anexo() })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.InformarPagamentoParcela(solicitacaoBaixaAnuidade, string.Empty, _usuarioLogado);
            solicitacaoBaixaAnuidade.VerificaSeParcelasEstaoComSituacaoDeAprovacao(solicitacaoBaixaAnuidade.ParcelasJaPagas, ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao.AGUARDANDO_APROVAÇÃO);

            Assert.True(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }
    }
}