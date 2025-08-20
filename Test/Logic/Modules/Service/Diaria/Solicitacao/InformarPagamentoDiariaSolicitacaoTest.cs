namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Cadastro.Arquivo.Documento;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Diaria.Solicitacao;
    using Builders.Processo.Administrativo;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {
        [Test]
        public void Dado_Informar_Pagamento_Em_Que_A_Solicitação_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var solicitacao = _service.InformarPagamento(PagamentoTela(), NomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Pagamento_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Anexo_Ativo_Do_Tipo_Pagamento_Com_Documento_Do_Processo_Adm_Preenchido()
        {
            var solicitacao = DiariaSolicitacaoValidaParaInformarPagamento();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(solicitacao.ProcessoAdministrativo);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoAutomatico());

            solicitacao = _service.InformarPagamento(PagamentoTela(), NomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAnexoSolicitacaoDiaria.Pagamento, solicitacao.AnexosAtivos.Last().TipoAnexoValorID);
            Assert.AreNotEqual(null, solicitacao.AnexosAtivos.Last().ProcessoAdmDocumentoID);
        }

        [Test]
        public void Dado_Informar_Pagamento_Realizado_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Aguardando_Prestação_De_Contas()
        {
            var solicitacao = DiariaSolicitacaoValidaParaInformarPagamento();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(solicitacao.ProcessoAdministrativo);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoAutomatico());

            solicitacao = _service.InformarPagamento(PagamentoTela(), NomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_PRESTAÇÃO_DE_CONTAS, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Informar_Pagamento_Realizado_A_Data_De_Pagamento_Da_Solicitação_De_Diária_Deve_Estar_Preenchida_E_Deve_Ser_Válida()
        {
            var solicitacao = DiariaSolicitacaoValidaParaInformarPagamento();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(solicitacao.ProcessoAdministrativo);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoAutomatico());

            solicitacao = _service.InformarPagamento(PagamentoTela(), NomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DataPagamento.HasValue);
            Assert.AreEqual(Today, solicitacao.DataPagamento.Value.Date);
        }

        [Test]
        public void Dado_Informar_Pagamento_Realizado_Os_Campos_De_Atualização_Da_Solicitação_De_Diária_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var solicitacao = DiariaSolicitacaoValidaParaInformarPagamento();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(solicitacao.ProcessoAdministrativo);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoAutomatico());

            solicitacao = _service.InformarPagamento(PagamentoTela(), NomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DataAtualizacao.HasValue);
            Assert.True(solicitacao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacao.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, solicitacao.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Informar_Pagamento_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Válido()
        {
            var solicitacao = DiariaSolicitacaoValidaParaInformarPagamento();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(solicitacao.ProcessoAdministrativo);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoAutomatico());

            solicitacao = _service.InformarPagamento(PagamentoTela(), NomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação && h.SituacaoValorID == ESituacaoDiariaSolicitacao.AGUARDANDO_PRESTAÇÃO_DE_CONTAS));
        }

        [Test]
        public void Dado_Informar_Pagamento_Realizado_O_Anexo_De_Pagamento_Deve_Ser_Anexado_Ao_Processo_Administrativo()
        {
            var solicitacao = DiariaSolicitacaoValidaParaInformarPagamento();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(solicitacao.ProcessoAdministrativo);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoAutomatico());

            solicitacao = _service.InformarPagamento(PagamentoTela(), NomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            _documentoProcessoAdministrativoService.Verify(_ => _.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }

        private DiariaSolicitacao PagamentoTela()
        {
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[10])
                .ComNomeArquivo("Anexo.pdf")
                .ComSumarioAnexo(new SumarioAnexo { SumarioAnexoID = 15 })
                .Criar();
            var solicitacao = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComDataPagamento(Today)
                .Criar();

            solicitacao.Anexo = anexo;
            return solicitacao;
        }
        private DiariaSolicitacao DiariaSolicitacaoValidaParaInformarPagamento()
        {
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComNumeroProtocolo($"{Today.Year}123456")
                .ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária)
                .Criar();
            var usuarioCadastro = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("99999999999")
                .ComNome("Pessoa Física")
                .ComPessoaID(_usuarioLogado.PessoaID)
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .ComUsuario()
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID((int)EArea.SETOR_FINANCEIRO_E_CONTÁBIL)
                .ComDescricao(EArea.SETOR_FINANCEIRO_E_CONTÁBIL.Descricao())
                .Criar();
            var documentoPagamento = ProcessoAdmDocumentoBuilder
               .CriarUmNovoProcessoAdmDocumento()
               .ComProcessoAdmDocumentoID(15963)
               .ComSumarioAnexo(new SumarioAnexo { SumarioAnexoID = 15 })
               .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
               .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtual(areaAtual)
                .ComProcessoAdministrativoID(10)
                .AdicionarDocumento(documentoPagamento)
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.AUTORIZADA)
                .ComPessoaFisica(pessoaFisica)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComProtocolo(protocolo)
                .ComUsuarioCadastro(usuarioCadastro)
                .Criar();
        }
        private Documento DocumentoAutomatico()
        {
            return DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(10)
                .Criar();
        }
    }
}