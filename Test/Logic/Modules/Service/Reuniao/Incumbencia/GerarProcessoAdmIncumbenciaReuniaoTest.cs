using Domain.Logic.Entities.Cadastro.Arquivo;
using Domain.Logic.Entities.Processo.Administrativo.Documento;
using Test.Logic.Builders.Cadastro.Arquivo.Documento;
using Test.Logic.Builders.Reuniao.Convocacao;

namespace Test.Logic.Modules.Service.Reuniao.Incumbencia
{
    using Moq;
    using NUnit.Framework;
    using Commons.Util.ConstantTypes;
    using Commons.Util.PDF;
    using System;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Reuniao.Votacao;
    using Test.Logic.Builders.Reuniao.Agenda;
    using Test.Logic.Builders.Reuniao.Pauta;
    using Test.Logic.Builders.Reuniao.Votacao;
    using static System.DateTime;
    
    [TestFixture]
    public partial class IncumbenciaReuniaoTest
    {

        [Test]
        public void Ao_Gear_Processo_Adm_E_Nao_Encontrar_A_Reuniao_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));
            var reuniao = service.GerarProcessoAdministrativo(Guid.Empty,null,null,NomeBanco, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gear_Processo_Adm_E_A_Situacao_Da_Reuniao_Nao_For_Encerrada_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ReuniaoProcessoAdm();
            reuniaoBD.SituacaoValorID = ESituacaoReuniao.EM_ANDAMENTO;
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = service.GerarProcessoAdministrativo(codigoReuniao,null,null,NomeBanco, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gear_Processo_Adm_E_A_Reuniao_Ja_Possuir_Processo_Retornar_Quebra_De_Regra()
        {

            var reuniaoBD = ReuniaoProcessoAdm();
            reuniaoBD.ProcessoAdministrativoID = 1;
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = service.GerarProcessoAdministrativo(codigoReuniao, DocumentoPauta(), DocumentoListaDePresenca(), NomeBanco,  usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Gear_Processo_Adm_E_Nao_For_Possivel_Obter_O_Documento_Automatico_Retornar_Quebra_De_Regra()
        {

            var reuniaoBD = ReuniaoProcessoAdm();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var documento = DocumentoBuilder.CriarUmNovoDocumento().Criar();
            documento.EstadoValido();

            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(documento);

            var reuniao = service.GerarProcessoAdministrativo(codigoReuniao, DocumentoPauta(), DocumentoListaDePresenca(), NomeBanco, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Gear_Processo_Adm_E_Nao_For_Possivel_Gerar_Processo_Retornar_Quebra_De_Regra()
        {

            var reuniaoBD = ReuniaoProcessoAdm();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);


            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoBuilder.CriarUmNovoDocumento().ComDocumentoID(1).ComDescricao("Automatico").Criar());

            processoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>()))
                .Returns(new ProcessoAdministrativo {EhValido = false});

            var reuniao = service.GerarProcessoAdministrativo(codigoReuniao, DocumentoPauta(), DocumentoListaDePresenca(), NomeBanco, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Gear_Processo_Adm_E_A_Convocacao_Nao_Foi_Gerada_Retornar_Quebra_De_Regra()
        {

            var reuniaoBD = ReuniaoProcessoAdm();
            reuniaoBD.Pauta.ConvocacaoValida = null;
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);


            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoBuilder.CriarUmNovoDocumento().ComDocumentoID(1).ComDescricao("Automatico").Criar());

            processoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>()))
                .Returns(new ProcessoAdministrativo { ProcessoAdministrativoID = 1 });

            documentoProcessoAdmService
                .Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(),
                    It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo { ProcessoAdministrativoID = 1 });


            var reuniao = service.GerarProcessoAdministrativo(codigoReuniao, DocumentoPauta(), DocumentoListaDePresenca(), NomeBanco, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }




        [Test]
        public void Ao_Gear_Processo_Adm_E_Nao_For_Possivel_Anexar_Documentos_Ao_Mesmo_Retornar_Quebra_De_Regra()
        {

            var reuniaoBD = ReuniaoProcessoAdm();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);


            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoBuilder.CriarUmNovoDocumento().ComDocumentoID(1).ComDescricao("Automatico").Criar());

            processoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>()))
                .Returns(new ProcessoAdministrativo { ProcessoAdministrativoID = 1 });

            documentoProcessoAdmService
                .Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(),
                    It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo {EhValido = false});


            var reuniao = service.GerarProcessoAdministrativo(codigoReuniao, DocumentoPauta(), DocumentoListaDePresenca(), NomeBanco, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }




        [Test]
        public void Ao_Gear_Processo_Adm_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {

            var reuniaoBD = ReuniaoProcessoAdm();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);


            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoBuilder.CriarUmNovoDocumento().ComDocumentoID(1).ComDescricao("Automatico").Criar());

            processoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>()))
                .Returns(new ProcessoAdministrativo { ProcessoAdministrativoID =  1});

            documentoProcessoAdmService
                .Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(),
                    It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo { ProcessoAdministrativoID = 1 });


            var reuniao = service.GerarProcessoAdministrativo(codigoReuniao, DocumentoPauta(), DocumentoListaDePresenca(), NomeBanco, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gear_Processo_Adm_O_Mesmo_Deve_Possuir_O_ProcessoID_Informado()
        {

            var reuniaoBD = ReuniaoProcessoAdm();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);


            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoBuilder.CriarUmNovoDocumento().ComDocumentoID(1).ComDescricao("Automatico").Criar());

            processoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>()))
                .Returns(new ProcessoAdministrativo { ProcessoAdministrativoID = 1 });


            documentoProcessoAdmService
                .Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(),
                    It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo { ProcessoAdministrativoID = 1 });


            var reuniao = service.GerarProcessoAdministrativo(codigoReuniao, DocumentoPauta(), DocumentoListaDePresenca(), NomeBanco, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.ProcessoAdministrativoID.HasValue, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gear_Processo_Adm_O_Usuario_De_Atualizacao_Deve_Ser_O_Logado()
        {

            var reuniaoBD = ReuniaoProcessoAdm();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);


            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoBuilder.CriarUmNovoDocumento().ComDocumentoID(1).ComDescricao("Automatico").Criar());
            processoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>()))
                .Returns(new ProcessoAdministrativo { ProcessoAdministrativoID = 1 });

            documentoProcessoAdmService
                .Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(),
                    It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo { ProcessoAdministrativoID = 1 });


            var reuniao = service.GerarProcessoAdministrativo(codigoReuniao, DocumentoPauta(), DocumentoListaDePresenca(), NomeBanco, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(usuarioLogado.UsuarioID,reuniao.UsuarioAtualizacaoID);
        }

        [Test]
        public void Ao_Gear_Processo_Adm_A_Data_De_Atualizacao_Deve_Ser_A_Atual()
        {

            var reuniaoBD = ReuniaoProcessoAdm();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoBuilder.CriarUmNovoDocumento().ComDocumentoID(1).ComDescricao("Automatico").Criar());

            processoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>()))
                .Returns(new ProcessoAdministrativo { ProcessoAdministrativoID = 1 });

            documentoProcessoAdmService
                .Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(),
                    It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo { ProcessoAdministrativoID = 1 });


            var reuniao = service.GerarProcessoAdministrativo(codigoReuniao, DocumentoPauta(), DocumentoListaDePresenca(), NomeBanco, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, reuniao.DataAtualizacao.Value.Date);
        }


        private DocumentoPdf DocumentoListaDePresenca()
        {
            return new DocumentoPdf {Arquivo = new byte[56], TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF};
        }

        private DocumentoPdf  DocumentoPauta()
        {
            return new DocumentoPdf { Arquivo = new byte[95], TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF };
        }


        private Reuniao ReuniaoProcessoAdm()
        {
            return ReuniaoBuilder.CriarUmaNovaReuniao()
                .ComCodigo(codigoReuniao)
                .ComSituacao(ESituacaoReuniao.ENCERRADA)
                .ComPauta(ReuniaoPautaBuilder
                    .CriarUmaNovaPauta()
                    .ComSituacao(ESituacaoReuniaoPauta.ATIVA)
                    .ComConvocacaoValida(ReuniaoConvocacaoBuilder.CriarUmaNovaConvocacao()
                        .ComSituacao(ESituacaoReuniaoConvocacao.ATIVA)
                        .ComTexto("Convoco")
                        .Criar())
                    .ComAgendaReuniao(AgendaReuniaoBuilder
                        .CriarUmaNovaAgendaReuniao()
                        .ComExercicio(Today.Year)
                        .ComFinalidadeValorID(EFinalidadeReuniao.Plenária)
                        .ComSituacaoValorID(ESituacaoAgendaReuniao.ATIVO)
                        .Criar())
                    .Criar())
                .Criar();
        }
    }
}
