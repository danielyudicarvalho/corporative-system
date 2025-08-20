namespace Test.Logic.Modules.Service.Diaria.Reembolso
{
    using Builders.Administracao;
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Cadastro.Arquivo.Documento;
    using Builders.Diaria.Reembolso;
    using Builders.Diaria.Solicitacao;
    using Builders.Processo.Administrativo;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Diaria.Reembolso;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaReembolsoServiceTest
    {
        private const string _nomeDoBancoArquivoAtivo = "nomeDoBancoArquivoAtivo";

        [Test]
        public void Dado_Informar_Pagamento_Em_Que_O_Reembolso_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _reembolsoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var reembolso = _service.InformarPagamento(PagamentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.False(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Pagamento_Do_Reembolso_E_Nao_For_Possivel_Criar_Novo_Documento_No_Processo_Adm_Com_A_Justificativa_Retornar_Quera_De_Regra()
        {
            var reembolso = DiariaReembolsoValidoParaInformarPagamento();
            _reembolsoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(reembolso);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(reembolso.Solicitacao.ProcessoAdministrativo);

            var doc = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar();
            doc.AdicionarQuebraDeRegra("O Processo adm não está na área atual!");
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(doc);
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoAutomatico());

            reembolso = _service.InformarPagamento(PagamentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.False(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());            
        }


        [Test]
        public void Ao_Informar_Pagamento_Do_Reembolso_E_Nao_For_Possivel_Finalizar_Documento_No_Processo_Adm_Com_A_Justificativa_Retornar_Quera_De_Regra()
        {
            var reembolso = DiariaReembolsoValidoParaInformarPagamento();
            _reembolsoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(reembolso);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(reembolso.Solicitacao.ProcessoAdministrativo);

            var doc = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar();
            doc.AdicionarQuebraDeRegra("O Processo adm não está na área atual!");
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar());
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(doc);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoAutomatico());

            reembolso = _service.InformarPagamento(PagamentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.False(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Pagamento_Do_Reembolso_E_Nao_For_Possivel_Anexar_O_Anexo_Da_Justificativa_No_Processo_Adm_Retornar_Quera_De_Regra()
        {
            var reembolso = DiariaReembolsoValidoParaInformarPagamento();
            reembolso.SumarioAnexoID = 44;
            _reembolsoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(reembolso);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var processoRetorno = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .Criar();
            processoRetorno.AdicionarQuebraDeRegra("Processo não está na área!");
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(processoRetorno);

            var doc = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar();          
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar());
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(doc);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoAutomatico());

            reembolso = _service.InformarPagamento(PagamentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.False(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
        }



        [Test]
        public void Dado_Informar_Pagamento_Realizado_A_Situação_Do_Reembolso_Deve_Ser_Finalizado()
        {
            var reembolso = DiariaReembolsoValidoParaInformarPagamento();
            _reembolsoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(reembolso);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(reembolso.Solicitacao.ProcessoAdministrativo);
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar());
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoAutomatico());

            reembolso = _service.InformarPagamento(PagamentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaReembolso.FINALIZADO, reembolso.SituacaoValorID);
        }

        [Test]
        public void Dado_Informar_Pagamento_Realizado_O_Usuário_Informou_Pagamento_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var reembolso = DiariaReembolsoValidoParaInformarPagamento();
            _reembolsoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(reembolso);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(reembolso.Solicitacao.ProcessoAdministrativo);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoAutomatico());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar());
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar());
            reembolso = _service.InformarPagamento(PagamentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.UsuarioInformouPagamentoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reembolso.UsuarioInformouPagamentoID);
        }

        [Test]
        public void Dado_Informar_Pagamento_Realizado_A_Data_Informou_Pagamento_Deve_Estar_Preenchida_E_Deve_Ser_Valida()
        {
            var reembolso = DiariaReembolsoValidoParaInformarPagamento();
            _reembolsoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(reembolso);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(reembolso.Solicitacao.ProcessoAdministrativo);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoAutomatico());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar());
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar());
            reembolso = _service.InformarPagamento(PagamentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.DataInformouPagamento.HasValue);
            Assert.AreEqual(Today, reembolso.DataInformouPagamento.Value.Date);
        }

        [Test]
        public void Dado_Informar_Pagamento_Realizado_O_Sumário_Anexo_Do_Pagamento_Deve_Estar_Preenchido()
        {
            var reembolso = DiariaReembolsoValidoParaInformarPagamento();
            _reembolsoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(reembolso);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(reembolso.Solicitacao.ProcessoAdministrativo);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoAutomatico());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar());
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar());
            reembolso = _service.InformarPagamento(PagamentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.SumarioAnexoPagamentoID.HasValue);
            Assert.AreNotEqual(null, reembolso.AnexoPagamento);
        }

        [Test]
        public void Dado_Informar_Pagamento_Realizado_Os_Campos_De_Atualização_Do_Reembolso_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var reembolso = DiariaReembolsoValidoParaInformarPagamento();
            _reembolsoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(reembolso);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(reembolso.Solicitacao.ProcessoAdministrativo);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoAutomatico());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar());
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar());
            reembolso = _service.InformarPagamento(PagamentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.DataAtualizacao.HasValue);
            Assert.True(reembolso.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reembolso.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, reembolso.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Informar_Pagamento_Realizado_O_Reembolso_Deve_Possuir_Histórico_Válido()
        {
            var reembolso = DiariaReembolsoValidoParaInformarPagamento();
            _reembolsoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(reembolso);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(reembolso.Solicitacao.ProcessoAdministrativo);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoAutomatico());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar());
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar());
            reembolso = _service.InformarPagamento(PagamentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaReembolso.Pagamento_de_Reembolso_Realizado && h.SituacaoValorID == ESituacaoDiariaReembolso.FINALIZADO));
        }

        [Test]
        public void Dado_Informar_Pagamento_Realizado_O_Anexo_De_Pagamento_Deve_Ser_Anexado_Ao_Processo_Administrativo()
        {
            var reembolso = DiariaReembolsoValidoParaInformarPagamento();
            _reembolsoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(reembolso);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(reembolso.Solicitacao.ProcessoAdministrativo);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoAutomatico());
            _documentoProcessoAdmService.Setup(_ => _.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar());
            _documentoProcessoAdmService.Setup(_ => _.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar());
            reembolso = _service.InformarPagamento(PagamentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            _documentoProcessoAdmService.Verify(_ => _.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }

        private DiariaReembolso PagamentoTela()
        {
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[10])
                .ComNomeArquivo("Anexo.pdf")
                .ComSumarioAnexo(new SumarioAnexo { SumarioAnexoID = 15 })
                .Criar();
            var reembolso = DiariaReembolsoBuilder
                .CriarUmaNovaDiariaReembolso()
                .Criar();

            reembolso.AnexoPag = anexo;
            return reembolso;
        }
        private DiariaReembolso DiariaReembolsoValidoParaInformarPagamento()
        {
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComNumeroProtocolo($"{Today.Year}123456")
                .ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID((int)EArea.SETOR_FINANCEIRO_E_CONTÁBIL)
                .ComDescricao(EArea.SETOR_FINANCEIRO_E_CONTÁBIL.Descricao())
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtual(areaAtual)
                .ComProcessoAdministrativoID(10)
                .Criar();
            var solicitacao = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
            return DiariaReembolsoBuilder
                .CriarUmaNovaDiariaReembolso()
                .ComSituacao(ESituacaoDiariaReembolso.AUTORIZADO)
                .ComJustificativa("Teste reembolso")
                .ComSolicitacao(solicitacao)
                .ComProtocolo(protocolo)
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