namespace Test.Logic.Modules.Service.DividaAtiva.TermoConfissao.AtualizarSituacao
{
    using Builders.Cadastro.Arquivo.Documento;
    using Builders.DividaAtiva;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva.TermoConfissao;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.DividaAtiva.TermoConfissao;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class AtualizarSituacaoTermoConfissaoDividaAtivaServiceTest
    {
        private readonly IAtualizarSituacaoTermoConfissaoDividaAtivaService _service;
        private readonly Mock<IDividaAtivaTermoConfissaoRepository> _repository;
        private readonly Mock<IDocumentoService> _documentoService;
        private readonly Mock<IDocumentoProcessoAdministrativoService> _documentoProcessoAdmService;
        private readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { CPF = "31061756211", Email = "teste@teste.com.br", Nome = "Teste", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 33, PessoaID = 36, PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = (int)EArea.ÁREA_DE_REGISTRO_E_CADASTRO, PessoaID = 36 } } };

        public AtualizarSituacaoTermoConfissaoDividaAtivaServiceTest()
        {
            _repository = new Mock<IDividaAtivaTermoConfissaoRepository>();
            _repository.Setup(_ => _.Atualizar(It.IsAny<DividaAtivaTermoConfissao>())).Returns(true);
            _documentoService = new Mock<IDocumentoService>();
            _documentoProcessoAdmService = new Mock<IDocumentoProcessoAdministrativoService>();

            _service = new AtualizarSituacaoTermoConfissaoDividaAtivaService(_repository.Object, _documentoService.Object, _documentoProcessoAdmService.Object);
        }

        [Test]
        public void Dado_Termo_De_Confissão_Que_Esteja_Com_Situação_Aguardando_Assinatura_Com_Documento_Sem_Assinatura_A_Situação_Termo_De_Confissão_Não_Deve_Sofrer_Alteração()
        {
            var termoConfissao = DividaAtivaTermoConfissaoAguardandoAssinatura();
            termoConfissao.DocumentoTermoConfissao.DataAssinatura = null;
            _repository.Setup(_ => _.ObterTermosAguardandoAssinatura()).Returns(new List<DividaAtivaTermoConfissao> { termoConfissao });
            _repository.Setup(_ => _.ObterTermosComParcelasEmAbertoOuComRetornoOnline()).Returns(new List<DividaAtivaTermoConfissao>());
            _repository.Setup(_ => _.ObterTermosComParcelasEmAberto()).Returns(new List<DividaAtivaTermoConfissao>());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDividaAtiva(termoConfissao.DocumentoTermoConfissao, termoConfissao.PagamentosAtivos.First().ControlesDePagamentosAtivos.First().Cobranca.Dividas.Last()));

            _service.AtualizarSituacao((termoConfissaoAtualizado, total, processados) =>
            {
                Assert.False(termoConfissaoAtualizado.EhValido, termoConfissaoAtualizado.ObterMensagensPorExtenso());
                Assert.AreEqual(termoConfissao.SituacaoValorID, termoConfissaoAtualizado.SituacaoValorID);
            }, fimAtualizacao => { }, new List<KeyValuePair<int, byte[]>> { new KeyValuePair<int, byte[]>(termoConfissao.ProcessoAdmDocumentoID ?? 0, new byte[50]) }, _nomeBancoArquivoAtivo, _usuarioLogado);
        }

        [Test]
        public void Dado_Termo_De_Confissão_Que_Esteja_Com_Situação_Aguardando_Assinatura_Com_Documento_Assinado_O_Documento_Deve_Ser_Anexado_Nos_Processo_Do_Termo_De_Confissão()
        {
            var termoConfissao = DividaAtivaTermoConfissaoAguardandoAssinatura();
            _repository.Setup(_ => _.ObterTermosAguardandoAssinatura()).Returns(new List<DividaAtivaTermoConfissao> { termoConfissao });
            _repository.Setup(_ => _.ObterTermosComParcelasEmAbertoOuComRetornoOnline()).Returns(new List<DividaAtivaTermoConfissao>());
            _repository.Setup(_ => _.ObterTermosComParcelasEmAberto()).Returns(new List<DividaAtivaTermoConfissao>());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDividaAtiva(termoConfissao.DocumentoTermoConfissao, termoConfissao.PagamentosAtivos.First().ControlesDePagamentosAtivos.First().Cobranca.Dividas.Last()));

            _service.AtualizarSituacao((termoConfissaoAtualizado, total, processados) =>
            {
                Assert.True(termoConfissaoAtualizado.EhValido, termoConfissaoAtualizado.ObterMensagensPorExtenso());
                _documentoProcessoAdmService.Verify(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
                Assert.True(termoConfissaoAtualizado.PagamentosAtivos.Any(pagamento => pagamento.ControlesDePagamentosAtivos.Any(controlePagamento => controlePagamento.Cobranca.Dividas.Any(dividaAtiva => dividaAtiva.ProcessoAdministrativo.Documentos.Any()))));
            }, fimAtualizacao => { }, new List<KeyValuePair<int, byte[]>> { new KeyValuePair<int, byte[]>(termoConfissao.ProcessoAdmDocumentoID ?? 0, new byte[50]) }, _nomeBancoArquivoAtivo, _usuarioLogado);
        }

        [Test]
        public void Dado_Termo_De_Confissão_Que_Esteja_Com_Situação_Aguardando_Assinatura_Com_Documento_Assinado_A_Nova_Situação_Do_Termo_De_Confissão_Deve_Ser_Ativo()
        {
            var termoConfissao = DividaAtivaTermoConfissaoAguardandoAssinatura();
            _repository.Setup(_ => _.ObterTermosAguardandoAssinatura()).Returns(new List<DividaAtivaTermoConfissao> { termoConfissao });
            _repository.Setup(_ => _.ObterTermosComParcelasEmAbertoOuComRetornoOnline()).Returns(new List<DividaAtivaTermoConfissao>());
            _repository.Setup(_ => _.ObterTermosComParcelasEmAberto()).Returns(new List<DividaAtivaTermoConfissao>());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDividaAtiva(termoConfissao.DocumentoTermoConfissao, termoConfissao.PagamentosAtivos.First().ControlesDePagamentosAtivos.First().Cobranca.Dividas.Last()));

            _service.AtualizarSituacao((termoConfissaoAtualizado, total, processados) =>
            {
                Assert.True(termoConfissaoAtualizado.EhValido, termoConfissaoAtualizado.ObterMensagensPorExtenso());
                Assert.AreEqual(ESituacaoDividaAtivaTermoConfissao.ATIVO, termoConfissaoAtualizado.SituacaoValorID);
            }, fimAtualizacao => { }, new List<KeyValuePair<int, byte[]>> { new KeyValuePair<int, byte[]>(termoConfissao.ProcessoAdmDocumentoID ?? 0, new byte[50]) }, _nomeBancoArquivoAtivo, _usuarioLogado);
        }

        [Test]
        public void Dado_Termo_De_Confissão_Que_Esteja_Com_Situação_Aguardando_Assinatura_Com_Documento_Assinado_Os_Campos_DataAtualizacao_E_UsuarioAtualizacaoID_Do_Termo_De_Confissão_Devem_Estar_Preenchidos_E_Válidos()
        {
            var termoConfissao = DividaAtivaTermoConfissaoAguardandoAssinatura();
            _repository.Setup(_ => _.ObterTermosAguardandoAssinatura()).Returns(new List<DividaAtivaTermoConfissao> { termoConfissao });
            _repository.Setup(_ => _.ObterTermosComParcelasEmAbertoOuComRetornoOnline()).Returns(new List<DividaAtivaTermoConfissao>());
            _repository.Setup(_ => _.ObterTermosComParcelasEmAberto()).Returns(new List<DividaAtivaTermoConfissao>());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDividaAtiva(termoConfissao.DocumentoTermoConfissao, termoConfissao.PagamentosAtivos.First().ControlesDePagamentosAtivos.First().Cobranca.Dividas.Last()));

            _service.AtualizarSituacao((termoConfissaoAtualizado, total, processados) =>
            {
                Assert.True(termoConfissaoAtualizado.EhValido, termoConfissaoAtualizado.ObterMensagensPorExtenso());
                Assert.True(termoConfissaoAtualizado.DataAtualizacao.HasValue);
                Assert.True(termoConfissaoAtualizado.UsuarioAtualizacaoID.HasValue);
                Assert.AreEqual(_usuarioLogado.UsuarioID, termoConfissaoAtualizado.UsuarioAtualizacaoID);
                Assert.AreEqual(Today, termoConfissaoAtualizado.DataAtualizacao.Value.Date);
            }, fimAtualizacao => { }, new List<KeyValuePair<int, byte[]>> { new KeyValuePair<int, byte[]>(termoConfissao.ProcessoAdmDocumentoID ?? 0, new byte[50]) }, _nomeBancoArquivoAtivo, _usuarioLogado);
        }

        [Test]
        public void Dado_Termo_De_Confissão_Que_Esteja_Com_Situação_Aguardando_Assinatura_Com_Documento_Assinado_A_Data_De_Assinatura_Do_Termo_De_Confissão_Deve_Ser_A_Data_De_Assinatura_Do_Documento_Do_Termo_De_Confissão()
        {
            var termoConfissao = DividaAtivaTermoConfissaoAguardandoAssinatura();
            _repository.Setup(_ => _.ObterTermosAguardandoAssinatura()).Returns(new List<DividaAtivaTermoConfissao> { termoConfissao });
            _repository.Setup(_ => _.ObterTermosComParcelasEmAbertoOuComRetornoOnline()).Returns(new List<DividaAtivaTermoConfissao>());
            _repository.Setup(_ => _.ObterTermosComParcelasEmAberto()).Returns(new List<DividaAtivaTermoConfissao>());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDividaAtiva(termoConfissao.DocumentoTermoConfissao, termoConfissao.PagamentosAtivos.First().ControlesDePagamentosAtivos.First().Cobranca.Dividas.Last()));

            _service.AtualizarSituacao((termoConfissaoAtualizado, total, processados) =>
            {
                Assert.True(termoConfissaoAtualizado.EhValido, termoConfissaoAtualizado.ObterMensagensPorExtenso());
                Assert.True(termoConfissaoAtualizado.DataAssinatura.HasValue);
                Assert.AreEqual(termoConfissao.DocumentoTermoConfissao.DataAssinatura, termoConfissaoAtualizado.DataAssinatura);
            }, fimAtualizacao => { }, new List<KeyValuePair<int, byte[]>> { new KeyValuePair<int, byte[]>(termoConfissao.ProcessoAdmDocumentoID ?? 0, new byte[50]) }, _nomeBancoArquivoAtivo, _usuarioLogado);
        }

        [Test]
        public void Dado_Termo_De_Confissão_Que_Esteja_Com_Situação_Aguardando_Assinatura_Com_Documento_Assinado_A_Situação_Do_Pagamento_Dos_Processos_Devem_Ser_Parcelado()
        {
            var termoConfissao = DividaAtivaTermoConfissaoAguardandoAssinatura();
            _repository.Setup(_ => _.ObterTermosAguardandoAssinatura()).Returns(new List<DividaAtivaTermoConfissao> { termoConfissao });
            _repository.Setup(_ => _.ObterTermosComParcelasEmAbertoOuComRetornoOnline()).Returns(new List<DividaAtivaTermoConfissao>());
            _repository.Setup(_ => _.ObterTermosComParcelasEmAberto()).Returns(new List<DividaAtivaTermoConfissao>());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDividaAtiva(termoConfissao.DocumentoTermoConfissao, termoConfissao.PagamentosAtivos.First().ControlesDePagamentosAtivos.First().Cobranca.Dividas.Last()));

            _service.AtualizarSituacao((termoConfissaoAtualizado, total, processados) =>
            {
                Assert.True(termoConfissaoAtualizado.EhValido, termoConfissaoAtualizado.ObterMensagensPorExtenso());
                Assert.AreEqual(ESituacaoPagamentoDividaAtivaCobranca.PARCELADO, termoConfissaoAtualizado.Pagamentos.Last().ControlesDePagamentos.Last().Cobranca.SituacaoPagamentoValorID);
            }, fimAtualizacao => { }, new List<KeyValuePair<int, byte[]>> { new KeyValuePair<int, byte[]>(termoConfissao.ProcessoAdmDocumentoID ?? 0, new byte[50]) }, _nomeBancoArquivoAtivo, _usuarioLogado);
        }

        [Test]
        public void Dado_Termo_De_Confissão_Que_Esteja_Com_Situação_Aguardando_Assinatura_Com_Documento_Assinado_O_Termo_De_Confissão_Deve_Possuir_Histórico_Válido()
        {
            var termoConfissao = DividaAtivaTermoConfissaoAguardandoAssinatura();
            _repository.Setup(_ => _.ObterTermosAguardandoAssinatura()).Returns(new List<DividaAtivaTermoConfissao> { termoConfissao });
            _repository.Setup(_ => _.ObterTermosComParcelasEmAbertoOuComRetornoOnline()).Returns(new List<DividaAtivaTermoConfissao>());
            _repository.Setup(_ => _.ObterTermosComParcelasEmAberto()).Returns(new List<DividaAtivaTermoConfissao>());
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdmService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDividaAtiva(termoConfissao.DocumentoTermoConfissao, termoConfissao.PagamentosAtivos.First().ControlesDePagamentosAtivos.First().Cobranca.Dividas.Last()));

            _service.AtualizarSituacao((termoConfissaoAtualizado, total, processados) =>
            {
                Assert.True(termoConfissaoAtualizado.EhValido, termoConfissaoAtualizado.ObterMensagensPorExtenso());
                Assert.True(termoConfissaoAtualizado.Historicos.Any(h => h.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.ATIVO && h.AcaoValorID == EAcaoDividaAtivaTermoConfissao.Assinado && h.DataAssinatura == termoConfissao.DocumentoTermoConfissao.DataAssinatura));
            }, fimAtualizacao => { }, new List<KeyValuePair<int, byte[]>> { new KeyValuePair<int, byte[]>(termoConfissao.ProcessoAdmDocumentoID ?? 0, new byte[50]) }, _nomeBancoArquivoAtivo, _usuarioLogado);
        }

        private DividaAtivaTermoConfissao DividaAtivaTermoConfissaoAguardandoAssinatura()
        {
            var processoAdmDocumentoTermoConfissao = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(15963)
                .ComTitulo("Titulo 1")
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDataAssinatura(Today.AddDays(-5))
                .ComSumarioAnexoID(10)
                .ComDataCadastro(Now.AddDays(-1))
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .AdicionarDividaAtiva(dividaAtiva)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida = cobranca;
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComCobranca(cobranca)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var cobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComDividaAtivaCobrancaPagamentoID(1574)
                .AdicionarControlePagamento(controlePagamento)
                .Criar();
            return DividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissao()
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_ASSINATURA)
                .ComTotalParcelasPagas(2)
                .AdicionarCobrancaPagamento(cobrancaPagamento)
                .ComDocumentoTermoConfissao(processoAdmDocumentoTermoConfissao)
                .Criar();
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
        private ProcessoAdministrativo ProcessoAdministrativoDividaAtiva(ProcessoAdmDocumento documentoAssinado, DividaAtiva dividaAtiva)
        {
            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComSumarioAnexoID(documentoAssinado.SumarioAnexoID)
                .ComTitulo(documentoAssinado.Titulo)
                .ComDataCadastro(documentoAssinado.DataCadastro)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .Criar();
            dividaAtiva.ProcessoAdministrativo.Documentos.Add(documento);
            return dividaAtiva.ProcessoAdministrativo;
        }
    }
}