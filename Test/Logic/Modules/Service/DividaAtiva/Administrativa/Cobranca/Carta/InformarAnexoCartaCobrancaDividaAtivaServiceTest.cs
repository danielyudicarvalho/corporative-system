namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Cobranca.Carta
{
    using Builders.Cadastro.Arquivo;
    using Builders.DividaAtiva;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Moq;
    using NUnit.Framework;
    using System;
    using static System.DateTime;

    public partial class GerarCartaCobrancaDividaAtivaServiceTest
    {

        [Test]
        public void Ao_InformarAnexoECriarVinculoDePostagem_Carta_De_Cobranca_E_Não_For_Possível_Obter_O_Documento_Automatico_Retornar_Quebra_De_Regra()
        {
            var dividaDB = DividaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento { EhValido = false });

            var divida = _service.InformarAnexoECriarVinculoDePostagem(dividaDB.DividaAtivaID, null, BancoDeArquivo, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_InformarAnexoECriarVinculoDePostagem_Carta_De_Cobranca_E_Não_For_Possível_Anexar_O_Documento_No_ProcessoADM_Retornar_Quebra_De_Regra()
        {
            var dividaDB = DividaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento { DocumentoID = 55 });
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo { EhValido = false });

            var divida = _service.InformarAnexoECriarVinculoDePostagem(dividaDB.DividaAtivaID, null, BancoDeArquivo, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_InformarAnexoECriarVinculoDePostagem_Carta_De_Cobranca_E_A_Situação_Da_Dívida_Não_E_Carta_Gerada_Retornar_Quebra_De_Regra()
        {
            var dividaDB = DividaTeste();
            dividaDB.SituacaoValorID = ESituacaoDividaAtiva.ARQUIVADO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento { DocumentoID = 55 });
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(RetornoAnexo());

            var divida = _service.InformarAnexoECriarVinculoDePostagem(dividaDB.DividaAtivaID, null, BancoDeArquivo, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_InformarAnexoECriarVinculoDePostagem_Carta_De_Cobranca_E_A_Cobranca_Valida_Não_Possuir_Memoria_De_Calculo_Retornar_Quebra_De_Regra()
        {
            var dividaDB = DividaTeste();
            dividaDB.SituacaoValorID = ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA;
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCartaCobranca(carta)
                .Criar();
            dividaDB.DividaAtivaCobrancaValida = cobranca;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento { DocumentoID = 55 });
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(RetornoAnexo());

            var divida = _service.InformarAnexoECriarVinculoDePostagem(dividaDB.DividaAtivaID, null, BancoDeArquivo, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_InformarAnexoECriarVinculoDePostagem_Carta_De_Cobranca_E_A_Mesma_Ja_Possuir_Anexo_Retornar_Quebra_De_Regra()
        {
            var dividaDB = DividaTeste();
            dividaDB.SituacaoValorID = ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA;
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComProcessoAdmDocumentoID(5)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCartaCobranca(carta)
                .Criar();
            cobranca.MemoriasDeCalculos.Add(new DividaAtivaCobrancaMemoriaCalculo { MemoriaCalculo = MemoriaTeste() });
            dividaDB.DividaAtivaCobrancaValida = cobranca;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento { DocumentoID = 55 });
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(RetornoAnexo());

            var divida = _service.InformarAnexoECriarVinculoDePostagem(dividaDB.DividaAtivaID, null, BancoDeArquivo, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_InformarAnexoECriarVinculoDePostagem_Carta_De_Cobranca_E_A_Mesma_Ja_Possuir_Vinculo_De_Postagem_Retornar_Quebra_De_Regra()
        {
            var dividaDB = DividaTeste();
            dividaDB.SituacaoValorID = ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA;
            var postagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(6)
                .Criar();
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComProcessoAdmPostagem(postagem)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCartaCobranca(carta)
                .Criar();
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComAnexoID(1)
                .ComChavePrimariaTabela(1)
                .ComArquivo(new byte[10])
                .ComArquivoID(Guid.NewGuid())
                .ComNomeArquivo("Anexo.pdf")
                .ComNomeTabela("NomeTabela")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            cobranca.MemoriasDeCalculos.Add(new DividaAtivaCobrancaMemoriaCalculo { MemoriaCalculo = MemoriaTeste() });
            dividaDB.DividaAtivaCobrancaValida = cobranca;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento { DocumentoID = 55 });
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(RetornoAnexo());

            var divida = _service.InformarAnexoECriarVinculoDePostagem(dividaDB.DividaAtivaID, anexo, BancoDeArquivo, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_InformarAnexoECriarVinculoDePostagem_Carta_De_Cobranca_Que_Atenda_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var dividaDB = DividaTeste();
            dividaDB.SituacaoValorID = ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA;
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCartaCobranca(carta)
                .Criar();
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComAnexoID(1)
                .ComChavePrimariaTabela(1)
                .ComArquivo(new byte[10])
                .ComArquivoID(Guid.NewGuid())
                .ComNomeArquivo("Anexo.pdf")
                .ComNomeTabela("NomeTabela")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            cobranca.MemoriasDeCalculos.Add(new DividaAtivaCobrancaMemoriaCalculo { MemoriaCalculo = MemoriaTeste() });
            dividaDB.DividaAtivaCobrancaValida = cobranca;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento { DocumentoID = 55 });
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(RetornoAnexo());

            var divida = _service.InformarAnexoECriarVinculoDePostagem(dividaDB.DividaAtivaID, anexo, BancoDeArquivo, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_InformarAnexoECriarVinculoDePostagem_Carta_De_Cobranca_Verifica_Se_ProcessoAdmDocumentoID_Foi_Gravado()
        {
            var dividaDB = DividaTeste();
            dividaDB.SituacaoValorID = ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA;
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCartaCobranca(carta)
                .Criar();
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComAnexoID(1)
                .ComChavePrimariaTabela(1)
                .ComArquivo(new byte[10])
                .ComArquivoID(Guid.NewGuid())
                .ComNomeArquivo("Anexo.pdf")
                .ComNomeTabela("NomeTabela")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            cobranca.MemoriasDeCalculos.Add(new DividaAtivaCobrancaMemoriaCalculo { MemoriaCalculo = MemoriaTeste() });
            dividaDB.DividaAtivaCobrancaValida = cobranca;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento { DocumentoID = 55 });
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(RetornoAnexo());

            var divida = _service.InformarAnexoECriarVinculoDePostagem(dividaDB.DividaAtivaID, anexo, BancoDeArquivo, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.True(divida.DividaAtivaCobrancaValida.CartaCobranca.ProcessoAdmDocumentoID.HasValue);
        }

        [Test]
        public void Ao_InformarAnexoECriarVinculoDePostagem_Carta_De_Cobranca_Verifica_Se_O_Controle_De_Postagem_Foi_Gravado()
        {
            var dividaDB = DividaTeste();
            dividaDB.SituacaoValorID = ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA;
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCartaCobranca(carta)
                .Criar();
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComAnexoID(1)
                .ComChavePrimariaTabela(1)
                .ComArquivo(new byte[10])
                .ComArquivoID(Guid.NewGuid())
                .ComNomeArquivo("Anexo.pdf")
                .ComNomeTabela("NomeTabela")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            cobranca.MemoriasDeCalculos.Add(new DividaAtivaCobrancaMemoriaCalculo { MemoriaCalculo = MemoriaTeste() });
            dividaDB.DividaAtivaCobrancaValida = cobranca;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento { DocumentoID = 55 });
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(RetornoAnexo());

            var divida = _service.InformarAnexoECriarVinculoDePostagem(dividaDB.DividaAtivaID, anexo, BancoDeArquivo, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, divida.DividaAtivaCobrancaValida.CartaCobranca.ProcessoAdmPostagem);
        }

        [Test]
        public void Ao_InformarAnexoECriarVinculoDePostagem_Carta_De_Cobranca_Verifica_Se_O_Se_Data_E_Usuario_De_Atualizacao_Foi_Gravado()
        {
            var dividaDB = DividaTeste();
            dividaDB.SituacaoValorID = ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA;
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCartaCobranca(carta)
                .Criar();
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComAnexoID(1)
                .ComChavePrimariaTabela(1)
                .ComArquivo(new byte[10])
                .ComArquivoID(Guid.NewGuid())
                .ComNomeArquivo("Anexo.pdf")
                .ComNomeTabela("NomeTabela")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            cobranca.MemoriasDeCalculos.Add(new DividaAtivaCobrancaMemoriaCalculo { MemoriaCalculo = MemoriaTeste() });
            dividaDB.DividaAtivaCobrancaValida = cobranca;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            _documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento { DocumentoID = 55 });
            _documentoProcessoAdmService.Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(RetornoAnexo());

            var divida = _service.InformarAnexoECriarVinculoDePostagem(dividaDB.DividaAtivaID, anexo, BancoDeArquivo, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.True(divida.DataAtualizacao.HasValue);
            Assert.True(divida.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, divida.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, divida.DataAtualizacao.Value.Date);
        }
    }
}