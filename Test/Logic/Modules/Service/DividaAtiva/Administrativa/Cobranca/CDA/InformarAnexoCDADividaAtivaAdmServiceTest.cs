namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Cobranca.CDA
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Cadastro.Arquivo.Documento;
    using Builders.DividaAtiva;
    using Builders.Fiscalizacao;
    using Builders.Processo.Administrativo;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class InformarAnexoCDADividaAtivaAdmServiceTest : BaseCertidaoDividaAtivaAdmServiceTest
    {
        private const string NomeBancoArquivoAtivo = "NomeBanco";

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Informar_Anexo_CDA()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarEmDocumentoPendente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoAnexado());
            

            var dividaAtiva = _service.InformarAnexo(1, Anexo(), NomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_Situação_Não_Seja_CDA_GERADA_Não_Deve_Permitir_Informar_Anexo_CDA()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.TERMO_DE_INSCRIÇÃO_GERADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarEmDocumentoPendente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoAnexado());

            dividaAtiva = _service.InformarAnexo(1, Anexo(), NomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_Última_Cobrança_Válida_Não_Esteja_Ativa_Não_Deve_Permitir_Informar_Anexo_CDA()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.DividaAtivaCobrancaValida.SituacaoValorID = ESituacaoDividaAtivaCobranca.CANCELADA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarEmDocumentoPendente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoAnexado());
            

            dividaAtiva = _service.InformarAnexo(1, Anexo(), NomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_CDA_Da_Última_Cobrança_Válida_Não_Esteja_Ativa_Não_Deve_Permitir_Informar_Anexo_CDA()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.SituacaoValorID = ESituacaoCertidaoDividaAtiva.CANCELADA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarEmDocumentoPendente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoAnexado());
            

            dividaAtiva = _service.InformarAnexo(1, Anexo(), NomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Informar_O_Anexo_Da_CDA_E_A_Mesma_Nao_Possuir_Documento_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.ProcessoAdmDocumento = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarEmDocumentoPendente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoAnexado());

            dividaAtiva = _service.InformarAnexo(1, Anexo(), NomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Informar_O_Anexo_Da_CDA_E_O_Documento_Nao_Estiver_Pendente_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.ProcessoAdmDocumento.SituacaoValorID =
                ESituacaoProcessoAdmDocumento.EXCLUÍDO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoAnexado());
            _documentoProcessoAdministrativoService.Setup(_ => _.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoAnexado());

            dividaAtiva = _service.InformarAnexo(1, Anexo(), NomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }



        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_CDA_Da_Última_Cobrança_Válida_Já_Possua_Anexo_Não_Deve_Permitir_Informar_Anexo_CDA()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.ProcessoAdmDocumento.SituacaoValorID =
                ESituacaoProcessoAdmDocumento.ATIVO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarEmDocumentoPendente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoAnexado());

            dividaAtiva = _service.InformarAnexo(1, Anexo(), NomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Anexo_CDA_Que_Não_Possua_Memoria_De_Calculo_Não_Deve_Permitir_Informar_Anexo_CDA()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.DividaAtivaCobrancaValida.MemoriasDeCalculos.Clear();
            var processoAdministrativoDocumentoAnexado = ProcessoAdministrativoDocumentoAnexado();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarEmDocumentoPendente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAdministrativoDocumentoAnexado);

            dividaAtiva = _service.InformarAnexo(1, Anexo(), NomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }



        [Test]
        public void Ao_Informar_Anexo_CDA_E_Nao_For_Possivel_Anexar_Em_Documento_Pendente_Retornar_Quebra_De_Rergra()
        {
            var dividaAtiva = DividaAtivaValida();
            var processoAdministrativoDocumentoAnexado = ProcessoAdministrativoDocumentoAnexado();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarEmDocumentoPendente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo {EhValido =  false});

            dividaAtiva = _service.InformarAnexo(1, Anexo(), NomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Anexo_CDA_Realizado_O_Campo_ProcessoAdmDocumentoID_Da_CDA_Da_Última_Cobrança_Válida_Deve_Corresponder_Ao_ProcessoAdmDocumentoID_Anexado()
        {
            var dividaAtiva = DividaAtivaValida();
            var processoAdministrativoDocumentoAnexado = ProcessoAdministrativoDocumentoAnexado();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarEmDocumentoPendente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAdministrativoDocumentoAnexado);
            

            dividaAtiva = _service.InformarAnexo(1, Anexo(), NomeBancoArquivoAtivo, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        

        private DividaAtiva DividaAtivaValida()
        {
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome(_usuarioLogado.Nome)
                .ComCpf(_usuarioLogado.CPF)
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
                .ComUsuarioRecebimentoAtual(usuario)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .Criar();
            var unidadeFederativa = UnidadeFederativaBuilder
                .CriarUmaNovaUnidadeFederativa()
                .ComUf(EUF.MS.Descricao())
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipio = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComNome("Município")
                .ComMunicipioID(10)
                .ComUnidadeFederativa(unidadeFederativa)
                .Criar();
            var enderecoAutuado = EnderecoFiscalizacaoBuilder
                .CriarUmNovoEndereco()
                .ComCep("79000000")
                .ComNumero("123")
                .ComBairro("Bairro")
                .ComLogradouro("Logradouro")
                .ComMunicipio(municipio)
                .ComEnderecoID(15788)
                .Criar();
            var dataAutuacao = Today.AddDays(-50);
            var dividaAtivaAI = DividaAtivaAIBuilder
                .CriarUmaNovaDividaAtivaAI()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtivaAI.ATIVA)
                .ComDataAutuacao(dataAutuacao)
                .ComValorOriginal(500)
                .ComValorDevido(1000)
                .ComDataPrescricao(dataAutuacao.AddYears(5))
                .ComDataTermoInicial(dataAutuacao.AddDays(60))
                .ComEnderecoAutuado(enderecoAutuado)
               .Criar();
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            var dividaAtivaCobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(1574)
                .ComCertidaoDividaAtiva(CertidaoDividaAtivaBuilder
                    .CriarUmaNovaCertidaoDividaAtiva()
                    .ComCertidaoDividaAtivaID(4563)
                    .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                    .ComProcessoAdmDocumento(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                        .ComProcessoAdmDocumentoID(1)
                        .ComSituacao(ESituacaoProcessoAdmDocumento.PENDENTE)
                        .ComTitulo("CDA")
                        .Criar())
                    .ComDataEmissao(Now)
                    .Criar())
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .AdicionarMemoriaCalculo(new DividaAtivaCobrancaMemoriaCalculo { MemoriaCalculo = memoriaCalculoDividaAtivaAI })
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(dividaAtivaAI.DividaAtivaID)
                .ComDividaAtivaAI(dividaAtivaAI)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacao(ESituacaoDividaAtiva.CDA_GERADA)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .AdicionarCobranca(dividaAtivaCobranca)
                .ComDividaAtivaCobrancaValida(dividaAtivaCobranca)
                .Criar();
            dividaAtivaAI.DividaAtiva = dividaAtiva;
            return dividaAtiva;
        }
        private Anexo Anexo()
        {
            return AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[10])
                .ComNomeArquivo(ETipoCobrancaDividaAtiva.CDA.Descricao())
                .Criar();
        }
        private Documento Documento()
        {
            return DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(15874)
                .ComTipoDocumentoAutomatico(ETipoDocumentoAutomatico.Processo_Administrativo)
                .ComDescricao("Documento")
                .Criar();
        }
        private ProcessoAdministrativo ProcessoAdministrativoDocumentoAnexado()
        {
            var processoAdministrativo = DividaAtivaValida().ProcessoAdministrativo;
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(147852)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();

            processoAdministrativo.Documentos.Add(processoAdmDocumento);
            return processoAdministrativo;
        }
    }
}