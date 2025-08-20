namespace Test.Logic.Modules.Service.Reuniao.Incumbencia
{
    using Test.Logic.Builders.Reuniao.Ata;
    using System;
    using System.Linq;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes.Reuniao;
    using Moq;
    using NUnit.Framework;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using Test.Logic.Builders.Administracao;
    using Test.Logic.Builders.Atendimento.Processo;
    using Test.Logic.Builders.Atendimento.Solicitacao;
    using Test.Logic.Builders.Cadastro;
    using Test.Logic.Builders.Fiscalizacao.Auto;
    using Test.Logic.Builders.Fiscalizacao.Ficha;
    using Test.Logic.Builders.Processo.Administrativo;
    using Test.Logic.Builders.Processo.AutoInfracao;
    using Test.Logic.Builders.Reuniao.Agenda;
    using Test.Logic.Builders.Reuniao.Pauta;
    using Test.Logic.Builders.Reuniao.Votacao;
    using global::Domain.Logic.Entities.Reuniao.Votacao;
    using global::Domain.Logic.Entities.Atendimento;
    using static System.DateTime;
    public partial class IncumbenciaReuniaoTest
    {
        [Test]
        public void Ao_Gerar_Ata_Da_Reuniao_E_Nao_Encontrala_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));
            var reuniao = service.GerarAta(Guid.Empty, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Ata_E_A_Situacao_Da_Reuniao_Nao_For_Encerrada_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ObterReuniaoAta();
            reuniaoBD.SituacaoValorID = ESituacaoReuniao.EM_ANDAMENTO;
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = service.GerarAta(codigoReuniao, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Ata_E_A_Reuniao_Ja_Possuir_Ata_Gerada_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ObterReuniaoAta();
            reuniaoBD.Atas.Add(ReuniaoAtaBuilder.CriarUmaNovaAta().ComSituacaoValorID(ESituacaoReuniaoAta.ATIVO).ComTexto("test").ComDataCadastro().Criar());
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = service.GerarAta(codigoReuniao, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Ata_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var reuniaoBD = ObterReuniaoAta();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = service.GerarAta(codigoReuniao, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Ata_A_Situacao_Da_Mesma_Deve_Ser_Ativa()
        {
            var reuniaoBD = ObterReuniaoAta();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = service.GerarAta(codigoReuniao, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoAta.ATIVO,reuniao.Atas.Last().SituacaoValorID);
        }

        [Test]
        public void Ao_Gerar_Ata_O_Titulo_Da_Mesma_Deve_Estar_Preenchido()
        {
            var reuniaoBD = ObterReuniaoAta();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = service.GerarAta(codigoReuniao, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(!string.IsNullOrEmpty(reuniao.Atas.Last().Titulo));
        }

        [Test]
        public void Ao_Gerar_Ata_O_Texto_Da_Mesma_Deve_Estar_Preenchido()
        {
            var reuniaoBD = ObterReuniaoAta();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = service.GerarAta(codigoReuniao, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(!string.IsNullOrEmpty(reuniao.Atas.Last().Texto));
        }


        [Test]
        public void Ao_Gerar_Ata_O_Usuario_De_Cadastro_Deve_Corresponder_Ao_Logado()
        {
            var reuniaoBD = ObterReuniaoAta();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = service.GerarAta(codigoReuniao, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(usuarioLogado.UsuarioID, reuniao.Atas.Last().UsuarioCadastroID);
        }
        [Test]
        public void Ao_Gerar_Ata_A_Data_De_Cadastro_Deve_Ser_A_Atual()
        {
            var reuniaoBD = ObterReuniaoAta();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = service.GerarAta(codigoReuniao, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(Today.Date, reuniao.Atas.Last().DataCadastro.Date);
        }


        private Processo ObterProcessoAtendimento()
        {
            return ProcessoBuilder.CriarUmNovoProcesso()
                .ComProcessoID(12)
                .ComSolicitacao(SolicitacaoBuilder.CriarUmaNovaSolicitacao()
                    .ComPessoa(PessoaBuilder.CriarUmaNovaPessoa()
                        .ComCpfCnpj("85418104373")
                        .ComNome("Fulano teste")
                        .Criar())
                    .ComProtocolo(ProtocoloBuilder.CriarUmNovoProtocolo()
                        .ComProtocoloID(9898)
                        .ComTipoProtocolo(ETipoProtocolo.Pessoa_Física)
                        .ComNumeroProtocolo("45454")
                        .Criar())
                    .ComServico(ServicoBuilder
                        .CriarUmNovoServico()
                        .ComServicoID(1)
                        .ComDescricao("Registro")
                        .Criar())
                    .Criar())
                .Criar();

        }

        private ProcessoAdministrativo ObterProcessoAdm()
        {
            return ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(55)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComProtocolo(ProtocoloBuilder.CriarUmNovoProtocolo()
                    .ComTipoProtocolo(ETipoProtocolo.Ofício)
                    .ComNumeroProtocolo($"{Today.Ticks}")
                    .Criar())
                .AdicionarInteressado(ProcessoAdmInteressadoBuilder
                    .CriarUmNovoProcessoAdmInteressado()
                    .ComNome("Fulano")
                    .ComCpfCnpj("53348717728")
                    .ComPessoaID(9)
                    .Criar())
                .Criar();
        }

        private Reuniao ObterReuniaoAta()
        {
            var itemAi = ReuniaoItemBuilder
             .CriarUmNovoItem()
             .ComReuniaoItemID(1)
             .ComSituacaoValorID(ESituacaoReuniaoItem.ENCERRADO)
             .ComUsuarioCadastroID(1)
             .ComJulgamento(ProcessoAIJulgamentoBuilder
                 .CriarUmNovoProcessoAIJulgamento()
                 .ComProcessoAIJulgamentoID(78)
                 .ComProcessoAIInstanciaJulgadoraID(5)
                 .ComProcessoAutoInfracao(ProcessoAutoInfracaoBuilder
                     .CriarUmNovoProcessoAutoInfracao()
                     .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                     .ComIrregularidadeFiscalizada(IrregularidadeFiscalizadaBuilder
                         .CriarUmaNovaIrregularidadeFiscalizada()
                         .ComInfracao(InfracaoBuilder
                             .CriarUmaNovaInfracao()
                             .ComNome("Infração")
                             .Criar())
                         .ComPenalidade(PenalidadeBuilder
                             .CriarUmaNovaPenalidade()
                             .ComNome("Irregularidade")
                             .Criar())
                         .Criar())
                     .ComAutoInfracao(AutoInfracaoBuilder
                         .CriarUmNovoAutoInfracao()
                         .ComSituacaoValorID(ESituacaoAutoInfracao.PROCESSO_GERADO)
                         .ComNomeAutuado("Fulano teste")
                         .Criar())
                     .Criar())
                 .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                 .ComTipoInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                 .ComProcessoAIJulgamentoRelator(ProcessoAIJulgamentoRelatorBuilder
                     .CriarUmNovoProcessoAIJulgamentoRelator()
                     .ComTexto("Relato processo teste.")
                     .ComFundamentacao("Fundamentação tete")
                     .ComJustificativa("Justificativa um dois")
                     .ComSituacaoPenalidade(ESituacaoPenalidade.Grau_máximo)
                     .ComRelatorPessoaID(5)
                     .Criar())
                 .Criar())
             .ComDataCadastro()
             .ComResumo("teste")
             .ComOrdem(1)
             .ComNivel(1)
             .ComHistorico()
             .Criar();


            var itemAtendimento = ReuniaoItemBuilder
             .CriarUmNovoItem()
             .ComReuniaoItemID(2)
             .ComSituacaoValorID(ESituacaoReuniaoItem.ENCERRADO)
             .ComUsuarioCadastroID(1)
             .ComProcessoAtendimento(ObterProcessoAtendimento())
             .ComDataCadastro()
             .ComResumo("teste")
             .ComOrdem(2)
             .ComNivel(2)
             .ComHistorico()
             .Criar();

            var itemProcessoAdm = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComReuniaoItemID(3)
                .ComSituacaoValorID(ESituacaoReuniaoItem.ENCERRADO)
                .ComUsuarioCadastroID(1)
                .ComProcessoAdministrativo(ObterProcessoAdm())
                .ComDataCadastro()
                .ComResumo("teste")
                .ComTipoProcessoValorID(ETipoProcessoReuniaoConfiguradorPauta.Processo_Administrativo)
                .ComOrdem(3)
                .ComNivel(3)
                .ComHistorico()
                .Criar();

            var itemProcessoDoc = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComReuniaoItemID(4)
                .ComSituacaoValorID(ESituacaoReuniaoItem.ENCERRADO)
                .ComUsuarioCadastroID(1)
                .ComProcessoAdmDocumento(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                    .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                    .ComTitulo("Titulo")
                    .ComTexto("Texto texto texto")
                    .ComProcessoAdministrativo(ObterProcessoAdm())
                    .ComProcessoAdmDocumentoID(55)
                    .Criar())
                .ComDataCadastro()
                .ComTipoProcessoValorID(ETipoProcessoReuniaoConfiguradorPauta.Documento_do_Processo_ADM)
                .ComResumo("teste")
                .ComOrdem(4)
                .ComNivel(4)
                .ComHistorico()
                .Criar();


            var itemGenerico = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComReuniaoItemID(5)
                .ComSituacaoValorID(ESituacaoReuniaoItem.ENCERRADO)
                .ComUsuarioCadastroID(1)
                .ComTipoProcessoValorID(ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica)
                .ComDataCadastro()
                .ComResumo("teste")
                .ComOrdem(5)
                .ComNivel(5)
                .ComHistorico()
                .Criar();



            var participante1 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(1)
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .ComCodigo(Guid.NewGuid())
                .ComUsuarioID(1)
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .SendoEfetivo()
                .Criar();
            var participante2 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(2)
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .ComCodigo(Guid.NewGuid())
                .ComUsuarioID(2)
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .SendoEfetivo()
                .Criar();

            var participantePresidente = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(6)
                .ComAcao(EAcaoParticipanteReuniao.Preside)
                .ComCodigo(Guid.NewGuid())
                .ComUsuarioID(5)
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .SendoEfetivo()
                .Criar();

            var reuniao = ReuniaoBuilder.CriarUmaNovaReuniao()
                .ComCodigo(codigoReuniao)
                .ComUltimoNumeroDecisao(1)
                .ComProcessoAdministrativoID(89898)
                .ComSituacao(ESituacaoReuniao.ENCERRADA)
                .AdicionarVotacao(ReuniaoVotacaoBuilder
                    .CriarUmaNovaVotacao()
                    .ComReuniaoVotacaoID(1)
                    .ComDataInicio(Today)
                    .ComSituacao(ESituacaoReuniaoVotacao.ENCERRADA)
                    .ComQtdQuorum(3)
                    .AdicionarParticipante(ReuniaoVotacaoParticipanteBuilder.CriarUmNovoParticipanteVotacao()
                        .ComSituacao(ESituacaoReuniaoVotacaoParticipante.VOTOU)
                        .ComReuniaoVotacaoParticipanteID(1)
                        .ComDataVoto(Today)
                        .ComTipoOpcaoVoto(ETipoOpcaoVotoReuniao.Favorável)
                        .ComAcao(EAcaoParticipanteReuniao.Vota)
                        .ComParticipante(participante1)
                        .Criar())
                    .AdicionarParticipante(ReuniaoVotacaoParticipanteBuilder.CriarUmNovoParticipanteVotacao()
                        .ComSituacao(ESituacaoReuniaoVotacaoParticipante.VOTOU)
                        .ComReuniaoVotacaoParticipanteID(2)
                        .ComDataVoto(Today)
                        .ComTipoOpcaoVoto(ETipoOpcaoVotoReuniao.Favorável)
                        .ComAcao(EAcaoParticipanteReuniao.Vota)
                        .ComParticipante(participante2)
                        .Criar())
                    .AdicionarParticipante(ReuniaoVotacaoParticipanteBuilder.CriarUmNovoParticipanteVotacao()
                        .ComSituacao(ESituacaoReuniaoVotacaoParticipante.ATIVO)
                        .ComParticipante(participantePresidente)
                        .ComReuniaoVotacaoParticipanteID(3)
                        .ComAcao(EAcaoParticipanteReuniao.Preside)
                        .Criar())
                    .ComTipoVotacao(ETipoVotacaoReuniao.Maioria_Simples)
                    .AdicionarItem(ReuniaoVotacaoItemBuilder.CriarUmNovoItemVotacao()
                        .ComItem(itemAi)
                        .ComSituacao(ESituacaoReuniaoVotacaoItem.ATIVO)
                        .Criar())
                    .AdicionarItem(ReuniaoVotacaoItemBuilder.CriarUmNovoItemVotacao()
                        .ComItem(itemAtendimento)
                        .ComSituacao(ESituacaoReuniaoVotacaoItem.ATIVO)
                        .Criar())
                    .AdicionarItem(ReuniaoVotacaoItemBuilder.CriarUmNovoItemVotacao()
                        .ComItem(itemProcessoAdm)
                        .ComSituacao(ESituacaoReuniaoVotacaoItem.ATIVO)
                        .Criar())
                    .AdicionarItem(ReuniaoVotacaoItemBuilder.CriarUmNovoItemVotacao()
                        .ComItem(itemProcessoDoc)
                        .ComSituacao(ESituacaoReuniaoVotacaoItem.ATIVO)
                        .Criar())
                    .AdicionarItem(ReuniaoVotacaoItemBuilder.CriarUmNovoItemVotacao()
                        .ComItem(itemGenerico)
                        .ComSituacao(ESituacaoReuniaoVotacaoItem.ATIVO)
                        .Criar())
                    .Criar())
                .AdicionarItem(itemAi)
                .AdicionarItem(itemAtendimento)
                .AdicionarItem(itemProcessoAdm)
                .AdicionarItem(itemProcessoDoc)
                .AdicionarItem(itemGenerico)
                .AdicionarParticipante(participante1)
                .AdicionarParticipante(participante2)
                .ComPauta(ReuniaoPautaBuilder
                    .CriarUmaNovaPauta()
                    .ComSituacao(ESituacaoReuniaoPauta.ATIVA)
                    .ComAgendaReuniao(AgendaReuniaoBuilder
                        .CriarUmaNovaAgendaReuniao()
                        .ComExercicio(Today.Year)
                        .ComFinalidadeValorID(EFinalidadeReuniao.Plenária)
                        .ComSituacaoValorID(ESituacaoAgendaReuniao.ATIVO)
                        .Criar())
                    .Criar())
                .Criar();

            foreach (var votacao in reuniao.Votacoes)
            {
                votacao.Reuniao = reuniao;
                votacao.ItensVotacao.ToList().ForEach(i => i.Votacao = votacao);
            }



            return reuniao;
        }
    }
}
