namespace Test.Logic.Modules.Service.Reuniao.Pauta
{
    using Builders.Administracao;
    using Builders.Atendimento.Processo;
    using Builders.Atendimento.Solicitacao;
    using Builders.Cadastro;
    using Builders.Processo.Atendimento;
    using Builders.Reuniao.Agenda;
    using Builders.Reuniao.Pauta;
    using Builders.Reuniao.Votacao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Atendimento;
    using global::Domain.Logic.ConstantTypes.Reuniao;
    using global::Domain.Logic.Entities.Atendimento;
    using global::Domain.Logic.Entities.Reuniao.Pauta;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class ReuniaoPautaServiceTest
    {
        [Test]
        public void Ao_Inserir_Os_Itens_De_Processo_Do_Atendimento_Para_Pauta_E_Nao_Localizar_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var pauta = _service.InserirItensProcessoAtendimento(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Itens_De_Processo_Do_Atendimento_Em_Que_A_Pauta_Possua_Reunião_Valida_Diferente_De_Cancelada_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.INICIADA)
                .ComReuniaoID(10)
                .Criar();
            var pautaBD = PautaValidaProcAtendimento();
            pautaBD.ReuniaoValida = reuniao;
            pautaBD.ReuniaoValidaID = reuniao.ReuniaoID;
            pautaBD.Reunioes.Add(reuniao);
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);
            _processoAtendimentoRepository.Setup(x => x.ObterProcessosQueEstaoAguardandoAprovacao(It.IsAny<int>())).Returns(ProcessosAtendimento().AsQueryable);

            var pauta = _service.InserirItensProcessoAtendimento(pautaBD.ReuniaoPautaID, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Os_Itens_De_Processo_Do_Atendimento_Para_Pauta_E_Nao_Localizar_Processos_Aguardando_Homologacao_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaProcAtendimento());
            _processoAtendimentoRepository.Setup(x => x.ObterProcessosQueEstaoAguardandoAprovacao(It.IsAny<int>())).Returns(new List<Processo>().AsQueryable);

            var pauta = _service.InserirItensProcessoAtendimento(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Os_Itens_De_Processo_Do_Atendimento_E_O_Mesmo_Nao_Possuir_Um_Item_Ativo_Do_Tipo_Processo_do_Atendimento_Retornar_Quebra_De_Regra()
        {
            var pautaBD = PautaValidaProcAtendimento();
            pautaBD.ItensAtivos.First().TipoProcessoValorID = ETipoProcessoReuniaoConfiguradorPauta.Auto_Infração;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);
            _processoAtendimentoRepository.Setup(x => x.ObterProcessosQueEstaoAguardandoAprovacao(It.IsAny<int>())).Returns(ProcessosAtendimento().AsQueryable);

            var pauta = _service.InserirItensProcessoAtendimento(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Os_Itens_De_Processo_Do_Atendimento_E_O_Mesmo_Nao_Estiver_Com_A_Situacao_Distribuido_Retornar_Quebra_De_Regra()
        {
            var pautaBD = PautaValidaProcAtendimento();
            var processos = ProcessosAtendimento();
            processos.First().SituacaoValorID = ESituacaoProcessoAtendimento.FINALIZADO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);
            _processoAtendimentoRepository.Setup(x => x.ObterProcessosQueEstaoAguardandoAprovacao(It.IsAny<int>())).Returns(processos.AsQueryable);

            var pauta = _service.InserirItensProcessoAtendimento(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Os_Itens_De_Processo_Do_Atendimento_E_O_Mesmo_Estiver_Aguardando_A_Decisao_De_Outra_Camar_O_Mesmo_Nao_Deve_Ser_Adicionado()
        {
            var pautaBD = PautaValidaProcAtendimento();
            var processos = ProcessosAtendimento();
            processos.First().AreasResponsaveisAtivas.Last().AreaID = EArea.CÂMARA_ESPECIALIZADA_DE_ENGENHARIA_CIVIL_______AGRIMENSURA_E_SEGURANÇA_DO_TRABALHO.ToInt32();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);
            _processoAtendimentoRepository.Setup(x => x.ObterProcessosQueEstaoAguardandoAprovacao(It.IsAny<int>())).Returns(processos.AsQueryable);

            var pauta = _service.InserirItensProcessoAtendimento(1, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.True(pauta.ItensAtivos.Any(x=>x.ProcessoAtendimentoID == processos.Last().ProcessoID));
            Assert.False(pauta.ItensAtivos.Any(x => x.ProcessoAtendimentoID == processos.First().ProcessoID));
        }

        [Test]
        public void Ao_Inserir_Os_Itens_De_Processo_Do_Atendimento_Um_Item_Agrupador_Deferido_Deve_Existir()
        {
            var pautaBD = PautaValidaProcAtendimento();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);
            _processoAtendimentoRepository.Setup(x => x.ObterProcessosQueEstaoAguardandoAprovacao(It.IsAny<int>())).Returns(ProcessosAtendimento().AsQueryable);

            var pauta = _service.InserirItensProcessoAtendimento(1, _usuarioLogado);

            Assert.True(pauta.ItensAtivos.Any(x => x.Resumo.Equals("Deferido(s)")), pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Os_Itens_De_Processo_Do_Atendimento_Um_Item_Agrupador_Indeferido_Deve_Existir()
        {
            var pautaBD = PautaValidaProcAtendimento();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);
            _processoAtendimentoRepository.Setup(x => x.ObterProcessosQueEstaoAguardandoAprovacao(It.IsAny<int>())).Returns(ProcessosAtendimento().AsQueryable);

            var pauta = _service.InserirItensProcessoAtendimento(1, _usuarioLogado);

            Assert.True(pauta.ItensAtivos.Any(x => x.Resumo.Equals("Indeferido(s)")), pauta.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Inserir_Os_Itens_De_Processo_Do_Atendimento_Que_Atenda_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var pautaBD = PautaValidaProcAtendimento();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);
            _processoAtendimentoRepository.Setup(x => x.ObterProcessosQueEstaoAguardandoAprovacao(It.IsAny<int>())).Returns(ProcessosAtendimento().AsQueryable);

            var pauta = _service.InserirItensProcessoAtendimento(1, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }


        private List<Processo> ProcessosAtendimento()
        {
            return new List<Processo>
            {
                ProcessoBuilder.CriarUmNovoProcesso()
                    .ComSituacao(ESituacaoProcessoAtendimento.DISTRIBUÍDO)
                    .ComProcessoID(1)
                    .AdicionarAreaResponsavel(
                        AreaResponsavelProcessoBuilder
                            .CriarUmaNovaAreaResponsavel()
                            .ComSituacao(ESituacaoAreaResponsavelProcessoAtendimento.DEFERIDO)
                            .ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt32())
                            .AdicionarHistorico(HistoricoRelatoBuilder.CriarUmNovoHistorico()
                                .ComSituacao(ESituacaoHistoricoRelato.Aguardando_Aprovação_da_Câmara)
                                .ComHistoricoRelatoAnterior(HistoricoRelatoBuilder
                                    .CriarUmNovoHistorico()
                                    .ComSituacao(ESituacaoHistoricoRelato.Aprovação_Ad_Referendum_Realizada)
                                    .ComAprovacaoAdReferendum(AprovacaoAdReferendumBuilder.CriarUmaNovaAprovacaoAdReferendum()
                                        .ComSituacaoAprovacaoAdReferendum(ESituacaoAprovacaoAdReferendum.DEFERIR)
                                        .Criar())
                                    .Criar())
                                .Criar())
                            .AdicionarHistorico(HistoricoRelatoBuilder.CriarUmNovoHistorico()
                                .ComSituacao(ESituacaoHistoricoRelato.Relatado)
                                .ComRelato(RelatoBuilder
                                    .CriarUmNovoRelato()
                                    .ComVoto("Voto voto voto")
                                    .Criar())
                                .Criar())
                            .Criar())
                    .ComSolicitacao(SolicitacaoBuilder
                        .CriarUmaNovaSolicitacao()
                        .ComProtocolo(ProtocoloBuilder
                            .CriarUmNovoProtocolo()
                            .ComProtocoloID(5)
                            .ComTipo("F")
                            .ComNumeroProtocolo(Now.ToLongTimeString())
                            .Criar())
                        .ComPessoa(PessoaBuilder
                            .CriarUmaNovaPessoa()
                            .ComNome("Pessoa PF")
                            .ComCpfCnpj("75942716374")
                            .ComPessoaID(6)
                            .Criar())
                        .ComServico(ServicoBuilder.CriarUmNovoServico()
                            .ComSituacao(ESituacao.ATIVO)
                            .ComDescricao(EServicoPF.Baixa_de_ART_com_Registro_de_Atestado.Descricao())
                            .ComServicoID(EServicoPF.Baixa_de_ART_com_Registro_de_Atestado.ToInt32())
                            .Criar()
                        ).Criar())
                    .Criar(),


                ProcessoBuilder.CriarUmNovoProcesso()
                    .ComSituacao(ESituacaoProcessoAtendimento.DISTRIBUÍDO)
                    .ComProcessoID(2)
                    .AdicionarAreaResponsavel(
                        AreaResponsavelProcessoBuilder
                            .CriarUmaNovaAreaResponsavel()
                            .ComSituacao(ESituacaoAreaResponsavelProcessoAtendimento.DEFERIDO)
                            .ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt32())
                            .AdicionarHistorico(HistoricoRelatoBuilder.CriarUmNovoHistorico()
                                .ComHistoricoRelatoAnterior(HistoricoRelatoBuilder
                                    .CriarUmNovoHistorico()
                                    .ComSituacao(ESituacaoHistoricoRelato.Aprovação_Ad_Referendum_Realizada)
                                    .ComAprovacaoAdReferendum(AprovacaoAdReferendumBuilder.CriarUmaNovaAprovacaoAdReferendum()
                                        .ComSituacaoAprovacaoAdReferendum(ESituacaoAprovacaoAdReferendum.INDEFERIR)
                                        .Criar())
                                    .Criar())
                                .ComSituacao(ESituacaoHistoricoRelato.Aguardando_Aprovação_da_Câmara)
                                .Criar())
                            .AdicionarHistorico(HistoricoRelatoBuilder.CriarUmNovoHistorico()
                                .ComSituacao(ESituacaoHistoricoRelato.Relatado)
                                .ComRelato(RelatoBuilder
                                    .CriarUmNovoRelato()
                                    .ComVoto("Voto voto voto")
                                    .Criar())
                                .Criar())
                            .Criar())
                    .ComSolicitacao(SolicitacaoBuilder
                        .CriarUmaNovaSolicitacao()
                        .ComProtocolo(ProtocoloBuilder
                            .CriarUmNovoProtocolo()
                            .ComProtocoloID(6)
                            .ComTipo("J")
                            .ComNumeroProtocolo(Now.ToLongTimeString())
                            .Criar())
                        .ComPessoa(PessoaBuilder
                            .CriarUmaNovaPessoa()
                            .ComNome("Pessoa PJ")
                            .ComCpfCnpj("36336915000110")
                            .ComPessoaID(6)
                            .Criar())
                        .ComServico(ServicoBuilder.CriarUmNovoServico()
                            .ComSituacao(ESituacao.ATIVO)
                            .ComDescricao(EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica.Descricao())
                            .ComServicoID(EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica.ToInt32())
                            .Criar()
                        ).Criar())
                    .Criar() };
        }
        private ReuniaoPauta PautaValidaProcAtendimento()
        {
            return ReuniaoPautaBuilder
                .CriarUmaNovaPauta()
                .ComAgendaReuniao(
                    AgendaReuniaoBuilder.CriarUmaNovaAgendaReuniao()
                    .ComSituacaoValorID(ESituacaoAgendaReuniao.ATIVO)
                    .ComAgendaReuniaoID(5)
                    .ComFinalidadeValorID(EFinalidadeReuniao.Câmara_especializada)
                    .ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt32())
                    .ComTipoReuniaoValorID(ETipoReuniao.Ordinária)
                    .ComDataHoraInicio(DateTime.Today.AddDays(1))
                    .ComDataHoraPrevisaoFim(DateTime.Today.AddDays(2))
                    .Criar())
                .ComReuniaoPautaID(_reuniaoPautaMoverItemOuSubItemID)
                .ComSituacao(ESituacaoReuniaoPauta.ATIVA)
                .AdicionarItem(ReuniaoPautaItemBuilder
                    .CriarUmNovoItemDePauta()
                    .ComReuniaoPautaItemID(1)
                    .ComReuniaoConfiguradorPautaID(1)
                    .ComResumo("Processo do Atendimento")
                    .ComAcao(EAcaoReuniaoPautaItem.Conhecimento)
                    .ComTipoProcessoValorID(ETipoProcessoReuniaoConfiguradorPauta.Processo_do_Atendimento)
                    .ComOrdem(1)
                    .ComNivel(1)
                    .ComSituacao(ESituacaoReuniaoPautaItem.ATIVO)
                    .Criar())

                .Criar();
        }
    }
}