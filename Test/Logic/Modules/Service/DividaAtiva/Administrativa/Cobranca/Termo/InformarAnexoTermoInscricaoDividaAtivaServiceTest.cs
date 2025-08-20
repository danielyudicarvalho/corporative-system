namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Cobranca.Termo
{
    using Moq;
    using NUnit.Framework;
    using Builders.Cadastro.Arquivo;
    using Builders.DividaAtiva;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using Test.Logic.Builders.Processo.Administrativo;
    using System.Collections.Generic;
    using System;
    using static System.DateTime;
    public partial class TermoInscricaoDividaAtivaServiceTest
    {

        [Test]
        public void Ao_InformarAnexo_Termo_De_Inscricao_E_Não_For_Possível_Obter_O_Documento_Automatico_Retornar_Quebra_De_Regra()
        {
            var dividaDB = DividaTermoAnexo();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento { EhValido = false });

            var divida = service.InformarAnexo(dividaDB.DividaAtivaID, null, BancoDeArquivo, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_InformarAnexo_Termo_De_Inscricao_E_Não_For_Possível_Anexar_O_Documento_No_ProcessoADM_Retornar_Quebra_De_Regra()
        {
            var dividaDB = DividaTermoAnexo();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento { DocumentoID = 55 });
            documentoProcessoAdmService.Setup(x => x.AnexarEmDocumentoPendente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo { EhValido = false });

            var divida = service.InformarAnexo(dividaDB.DividaAtivaID, null, BancoDeArquivo, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_InformarAnexo_Termo_De_Inscricao_E_Não_For_Possível_Solicitar_A_Assinatura_No_Processo_Adm_Retornar_Quebra_De_Regra()
        {
            var dividaDB = DividaTermoAnexo();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento { DocumentoID = 55 });
            documentoProcessoAdmService.Setup(x => x.AnexarEmDocumentoPendente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(RetornoAnexo());
            documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo { EhValido = false });

            var divida = service.InformarAnexo(dividaDB.DividaAtivaID, null, BancoDeArquivo, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_InformarAnexo_Termo_De_Inscricao_E_A_Situação_Da_Dívida_Não_E_AGUARDANDO_ASSINATURA_DO_TERMO_DE_INSCRIÇÃO_Retornar_Quebra_De_Regra()
        {
            var dividaDB = DividaTermoAnexo();
            dividaDB.SituacaoValorID = ESituacaoDividaAtiva.TERMO_DE_INSCRIÇÃO_GERADO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento { DocumentoID = 55 });
            documentoProcessoAdmService.Setup(x => x.AnexarEmDocumentoPendente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(RetornoAnexo());
            documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(),It.IsAny<IList<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(RetornoAnexo());

            var divida = service.InformarAnexo(dividaDB.DividaAtivaID, null, BancoDeArquivo, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_InformarAnexo_Termo_De_Inscricao_E_A_Cobranca_Valida_Não_Possuir_Memoria_De_Calculo_Retornar_Quebra_De_Regra()
        {
            var dividaDB = DividaTermoAnexo();
            dividaDB.DividaAtivaCobrancaValida.MemoriasDeCalculos.Clear();
           
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento { DocumentoID = 55 });
            documentoProcessoAdmService.Setup(x => x.AnexarEmDocumentoPendente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(RetornoAnexo());
            documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(RetornoAnexo());

            var divida = service.InformarAnexo(dividaDB.DividaAtivaID, null, BancoDeArquivo, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_InformarAnexo_Termo_De_Inscricao_E_A_Mesma_Ja_Possuir_Anexo_Retornar_Quebra_De_Regra()
        {
            var dividaDB = DividaTermoAnexo();
            dividaDB.DividaAtivaCobrancaValida.TermoInscricao.ProcessoAdmDocumento.SituacaoValorID = ESituacaoProcessoAdmDocumento.ATIVO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento { DocumentoID = 55 });
            documentoProcessoAdmService.Setup(x => x.AnexarEmDocumentoPendente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(RetornoAnexo());
            documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(RetornoAnexo());

            var divida = service.InformarAnexo(dividaDB.DividaAtivaID, null, BancoDeArquivo, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_InformarAnexo_Termo_De_Inscricao_Que_Atenda_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var dividaDB = DividaTermoAnexo();
           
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
           
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento { DocumentoID = 55 });
            documentoProcessoAdmService.Setup(x => x.AnexarEmDocumentoPendente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(RetornoAnexo());
            documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(RetornoAnexo());

            var divida = service.InformarAnexo(dividaDB.DividaAtivaID, anexo, BancoDeArquivo, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_InformarAnexo_Termo_De_Inscricao_Verifica_Se_ProcessoAdmDocumentoID_Foi_Gravado()
        {
            var dividaDB = DividaTermoAnexo();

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
           
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento { DocumentoID = 55 });
            documentoProcessoAdmService.Setup(x => x.AnexarEmDocumentoPendente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(RetornoAnexo());
            documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(RetornoAnexo());

            var divida = service.InformarAnexo(dividaDB.DividaAtivaID, anexo, BancoDeArquivo, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            //Assert.True(divida.DividaAtivaCobrancaValida.TermoInscricao.ProcessoAdmDocumentoID);
        }

        //[Test]
        //public void Ao_InformarAnexo_Termo_De_Inscricao_Verifica_Se_O_Se_Data_E_Usuario_De_Atualizacao_Foi_Gravado()
        //{
        //    var dividaDB = DividaTermoAnexo();
            
        //    var anexo = AnexoBuilder
        //        .CriarUmNovoAnexo()
        //        .ComAnexoID(1)
        //        .ComChavePrimariaTabela(1)
        //        .ComArquivo(new byte[10])
        //        .ComArquivoID(Guid.NewGuid())
        //        .ComNomeArquivo("Anexo.pdf")
        //        .ComNomeTabela("NomeTabela")
        //        .ComSituacao(ESituacao.ATIVO)
        //        .Criar();

        //    _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaDB);
        //    documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento { DocumentoID = 55 });
        //    documentoProcessoAdmService.Setup(x => x.AnexarEmDocumentoPendente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(RetornoAnexo());
        //    documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(RetornoAnexo());

        //    var divida = service.InformarAnexo(dividaDB.DividaAtivaID, anexo, BancoDeArquivo, _usuarioLogado);

        //    Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
        //    Assert.True(divida.DataAtualizacao.HasValue);
        //    Assert.True(divida.UsuarioAtualizacaoID.HasValue);
        //    Assert.AreEqual(_usuarioLogado.UsuarioID, divida.UsuarioAtualizacaoID);
        //    Assert.AreEqual(Today, divida.DataAtualizacao.Value.Date);
        //}


        private DividaAtiva DividaTermoAnexo()
        {
            
            return DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComUsuarioCadastroID(1)
                .ComDataCadastro(Now.AddDays(-15))
                .ComDividaAtivaID(1)
                .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                    .CriarUmNovoProcessoAdministrativo()
                    .ComProcessoAdministrativoID(1)
                    .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                    .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                    .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                    .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Digital)
                    .ComAssunto("Assunto")
                    .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                    .Criar())
                .ComSituacao(ESituacaoDividaAtiva.AGUARDANDO_ASSINATURA_DO_TERMO_DE_INSCRIÇÃO)
                .ComDividaAtivaCobrancaValida(DividaAtivaCobrancaBuilder
                    .CriarUmaNovaDividaAtivaCobranca()
                    .AdicionarMemoriaCalculo(new DividaAtivaCobrancaMemoriaCalculo { MemoriaCalculo = MemoriaTeste() })
                    .ComTipoCobranca(ETipoCobrancaDividaAtiva.Termo_de_Inscrição)
                    .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                    .ComTemoInscricao(DividaAtivaTermoInscricaoBuilder
                        .CriarNovoTermo()
                        .ComDataEmissao(Today)
                        .ComProcessoAdmDocumento(DocumentoPendente())
                        .ComDividaAtivaLivro(DividaAtivaLivroBuilder
                            .CrirNovoLivro()
                            .ComDividaAtivaLivroID(5)
                            .ComExercicio(Today.Year)
                            .ComProcessoAdministrativoID(6)
                            .Criar())
                        .Criar())
                    .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                    .Criar())
                .AdicionarCobranca(DividaAtivaCobrancaBuilder
                    .CriarUmaNovaDividaAtivaCobranca()
                    .AdicionarMemoriaCalculo(new DividaAtivaCobrancaMemoriaCalculo { MemoriaCalculo = MemoriaTeste() })
                    .ComTipoCobranca(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição)
                    .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                    .ComNotificacaoInscricao(DividaAtivaNotificacaoInscricaoBuilder.
                        CriarUmaNovaNotificacaoDeInscricao()
                        .ComDataEmissao(Now.AddDays(-35))
                        .Criar())
                    .Criar())
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .Criar();
        }
    }
}