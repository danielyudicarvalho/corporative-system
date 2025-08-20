namespace Test.Logic.Modules.Service.Reuniao.Pauta
{
    using Builders.Cadastro;
    using Builders.Fiscalizacao.Ficha;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using Builders.Reuniao.Agenda;
    using Builders.Reuniao.Pauta;
    using Builders.Reuniao.Votacao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes.Reuniao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Reuniao.Pauta;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class ReuniaoPautaServiceTest
    {
        [Test]
        public void Ao_Inserir_Os_Itens_De_Processo_AI_Para_Pauta_E_Nao_Localizar_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var pauta = _service.InserirItensProcessoAI(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Itens_De_Processo_AI_Em_Que_A_Pauta_Possua_Reunião_Valida_Diferente_De_Cancelada_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.INICIADA)
                .ComReuniaoID(10)
                .Criar();
            var pautaBD = PautaValidaProcessoAI();
            pautaBD.ReuniaoValida = reuniao;
            pautaBD.ReuniaoValidaID = reuniao.ReuniaoID;
            pautaBD.Reunioes.Add(reuniao);
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);
            _processoAutoInfracaoRepository.Setup(x => x.ObterProcessosAguardandoDecisaoPorAreaID(It.IsAny<int>())).Returns(ProcessosAI().AsQueryable);

            var pauta = _service.InserirItensProcessoAI(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Os_Itens_De_Processo_AI_Para_Pauta_E_Nao_Localizar_Processos_Aguardando_Homologacao_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaProcessoAI());
            _processoAutoInfracaoRepository.Setup(x => x.ObterProcessosAguardandoDecisaoPorAreaID(It.IsAny<int>())).Returns(new List<ProcessoAutoInfracao>().AsQueryable);

            var pauta = _service.InserirItensProcessoAI(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Os_Itens_De_Processo_AI_E_O_Mesmo_Nao_Possuir_Um_Item_Ativo_Do_Auto_Infracao_Retornar_Quebra_De_Regra()
        {
            var pautaBD = PautaValidaProcessoAI();
            pautaBD.ItensAtivos.First().TipoProcessoValorID = ETipoProcessoReuniaoConfiguradorPauta.Processo_do_Atendimento;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);
            _processoAutoInfracaoRepository.Setup(x => x.ObterProcessosAguardandoDecisaoPorAreaID(It.IsAny<int>())).Returns(ProcessosAI().AsQueryable);

            var pauta = _service.InserirItensProcessoAI(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Os_Itens_De_Processo_AI_E_O_Processo_Nao_Estiver_Com_Situacao_Aguardando_Decisao_Retornar_Quebra_De_Regra()
        {
            var pautaBD = PautaValidaProcessoAI();
            var processosAI = ProcessosAI();
            processosAI.Last().SituacaoValorID = ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);
            _processoAutoInfracaoRepository.Setup(x => x.ObterProcessosAguardandoDecisaoPorAreaID(It.IsAny<int>())).Returns(processosAI.AsQueryable);

            var pauta = _service.InserirItensProcessoAI(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Os_Itens_De_Processo_AI_E_Instancia_For_Diferente_Da_Camara_Da_Pauta_Retornar_Quebra_De_Regra()
        {
            var pautaBD = PautaValidaProcessoAI();
            var processosAI = ProcessosAI();
            processosAI.Last().ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.AreaID = EArea.PLENÁRIO.ToInt32();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);
            _processoAutoInfracaoRepository.Setup(x => x.ObterProcessosAguardandoDecisaoPorAreaID(It.IsAny<int>())).Returns(processosAI.AsQueryable);

            var pauta = _service.InserirItensProcessoAI(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Inserir_Os_Itens_De_Processo_AI_E_O_Processo_Adm_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var pautaBD = PautaValidaProcessoAI();
            var processosAI = ProcessosAI();
            processosAI.Last().ProcessoAIJulgamentoValido.ProcessoAutoInfracao.ProcessoAdministrativo.SituacaoValorID =
                ESituacaoProcessoAdministrativo.INTERROMPIDO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);
            _processoAutoInfracaoRepository.Setup(x => x.ObterProcessosAguardandoDecisaoPorAreaID(It.IsAny<int>())).Returns(processosAI.AsQueryable);

            var pauta = _service.InserirItensProcessoAI(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Inserir_Os_Itens_De_Processo_AI_Um_Item_Agrupador_Com_Defesa_Deve_Existir()
        {
            var pautaBD = PautaValidaProcessoAI();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);
            _processoAutoInfracaoRepository.Setup(x => x.ObterProcessosAguardandoDecisaoPorAreaID(It.IsAny<int>())).Returns(ProcessosAI().AsQueryable);

            var pauta = _service.InserirItensProcessoAI(1, _usuarioLogado);

            Assert.True(pauta.ItensAtivos.Any(x => x.Resumo.Contains("Com Defesa")), pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Os_Itens_De_Processo_AI_Um_Item_Agrupador_Revel_Deve_Existir()
        {
            var pautaBD = PautaValidaProcessoAI();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);
            _processoAutoInfracaoRepository.Setup(x => x.ObterProcessosAguardandoDecisaoPorAreaID(It.IsAny<int>())).Returns(ProcessosAI().AsQueryable);

            var pauta = _service.InserirItensProcessoAI(1, _usuarioLogado);

            Assert.True(pauta.ItensAtivos.Any(x => x.Resumo.Contains("Revel")), pauta.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Inserir_Os_Itens_De_Processo_AI_Que_Atenda_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var pautaBD = PautaValidaProcessoAI();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);
            _processoAutoInfracaoRepository.Setup(x => x.ObterProcessosAguardandoDecisaoPorAreaID(It.IsAny<int>())).Returns(ProcessosAI().AsQueryable);

            var pauta = _service.InserirItensProcessoAI(1, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        private List<ProcessoAutoInfracao> ProcessosAI()
        {
            var processo1 = ProcessoAutoInfracaoBuilder.CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(ETipoProcessoAutoInfracao.Com_Defesa.ToInt32())
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                .ComTipoProcessoValorID(ETipoProcessoAutoInfracao.Com_Defesa)
                .ComProcessoAdministrativo(ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                    .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                    .ComProtocolo(ProtocoloBuilder
                        .CriarUmNovoProtocolo()
                        .ComProtocoloID(5)
                        .ComTipo("F")
                        .ComNumeroProtocolo(Now.ToLongTimeString())
                        .Criar())
                    .Criar())
                .ComIrregularidadeFiscalizada(IrregularidadeFiscalizadaBuilder
                    .CriarUmaNovaIrregularidadeFiscalizada()
                    .ComPenalidade(PenalidadeBuilder
                        .CriarUmaNovaPenalidade()
                        .ComNome("Penalidade 1")
                        .Criar())
                    .ComDescricao("Teste 1")
                    .Criar())
                .ComProcessoAIJulgamentoValido(
                    ProcessoAIJulgamentoBuilder
                    .CriarUmNovoProcessoAIJulgamento()
                    .ComProcessoAIInstanciaJulgadora(ProcessoAIInstanciaJulgadoraBuilder
                        .CriarUmNovoProcessoAIInstanciaJulgadora()
                        .ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt32())
                        .Criar())
                    .ComProcessoAIJulgamentoID(6)
                    .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                    .ComProcessoAIJulgamentoRelator(
                        ProcessoAIJulgamentoRelatorBuilder
                            .CriarUmNovoProcessoAIJulgamentoRelator()
                            .ComTexto("teste teste teste teste...")
                            .ComSituacaoPenalidade(ESituacaoPenalidade.Manter_em_grau_mínimo)
                            .Criar())
                    .Criar())
                .Criar();
            processo1.ProcessoAIJulgamentoValido.ProcessoAutoInfracao = processo1;

            var processo2 = ProcessoAutoInfracaoBuilder.CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(ETipoProcessoAutoInfracao.Revel.ToInt32())
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                .ComTipoProcessoValorID(ETipoProcessoAutoInfracao.Revel)
                .ComProcessoAdministrativo(ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                    .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                    .ComProtocolo(ProtocoloBuilder
                        .CriarUmNovoProtocolo()
                        .ComProtocoloID(5)
                        .ComTipo("F")
                        .ComNumeroProtocolo(Now.ToLongTimeString())
                        .Criar())
                    .Criar())
                .ComIrregularidadeFiscalizada(IrregularidadeFiscalizadaBuilder
                    .CriarUmaNovaIrregularidadeFiscalizada()
                    .ComPenalidade(PenalidadeBuilder
                        .CriarUmaNovaPenalidade()
                        .ComNome("Penalidade 2")
                        .Criar())
                    .ComDescricao("Teste 2")
                    .Criar())
                .ComProcessoAIJulgamentoValido(
                    ProcessoAIJulgamentoBuilder
                        .CriarUmNovoProcessoAIJulgamento()
                        .ComProcessoAIInstanciaJulgadora(ProcessoAIInstanciaJulgadoraBuilder
                            .CriarUmNovoProcessoAIInstanciaJulgadora()
                            .ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt32())
                            .Criar())
                            .ComProcessoAIJulgamentoID(7)
                            .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                            .ComProcessoAIJulgamentoRelator(
                                ProcessoAIJulgamentoRelatorBuilder
                                    .CriarUmNovoProcessoAIJulgamentoRelator()
                                    .ComTexto("Agora agora agora...")
                                    .ComSituacaoPenalidade(ESituacaoPenalidade.Grau_máximo)
                                    .Criar())
                            .Criar())
                .Criar();
            processo2.ProcessoAIJulgamentoValido.ProcessoAutoInfracao = processo2;
            return new List<ProcessoAutoInfracao> { processo1, processo2 };
        }
        private ReuniaoPauta PautaValidaProcessoAI()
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
                    .ComDataHoraInicio(Today.AddDays(1))
                    .ComDataHoraPrevisaoFim(Today.AddDays(2))
                    .Criar())
                .ComReuniaoPautaID(_reuniaoPautaMoverItemOuSubItemID)
                .ComSituacao(ESituacaoReuniaoPauta.ATIVA)
                .AdicionarItem(ReuniaoPautaItemBuilder
                    .CriarUmNovoItemDePauta()
                    .ComReuniaoPautaItemID(1)
                    .ComReuniaoConfiguradorPautaID(1)
                    .ComResumo("Processo do Atendimento")
                    .ComAcao(EAcaoReuniaoPautaItem.Conhecimento)
                    .ComTipoProcessoValorID(ETipoProcessoReuniaoConfiguradorPauta.Auto_Infração)
                    .ComOrdem(1)
                    .ComNivel(1)
                    .ComSituacao(ESituacaoReuniaoPautaItem.ATIVO)
                    .Criar())
                .Criar();
        }
    }
}