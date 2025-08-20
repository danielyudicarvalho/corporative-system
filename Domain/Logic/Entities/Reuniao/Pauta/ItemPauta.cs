namespace Domain.Logic.Entities.Reuniao.Pauta
{
    using Atendimento;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Reuniao;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Processo.AutoInfracao;
    using System.Collections.Generic;
    using System.Linq;
    public partial class ReuniaoPauta
    {
        internal ReuniaoPautaItem ObterItemPorID(int reuniaoPautaItemID)
        {
            return Itens.FirstOrDefault(x => x.ReuniaoPautaItemID == reuniaoPautaItemID);
        }

        internal void VerificaSeExisteItemDoTipo(ETipoProcessoReuniaoConfiguradorPauta tipo)
        {
            if (ItensAtivos.Any(x => x.TipoProcessoValorID == tipo)) return;
            AdicionarQuebraDeRegra($"Não existe item ativo do tipo {tipo.Descricao()}");
        }

        internal void VerificaSeNaoExisteItemDoTipo(ETipoProcessoReuniaoConfiguradorPauta tipo)
        {
            if (ItensAtivos.All(x => x.TipoProcessoValorID != tipo)) return;

            AdicionarQuebraDeRegra($"Já existe item ativo do tipo {tipo.Descricao()}");
        }

        internal void VerificaSePodeAdicionarItensProcessoAI()
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoPauta.ATIVA);
            VerificaSePossuiReuniaoValidaDiferenteDeCancelada();
            VerificaSeExisteItemDoTipo(ETipoProcessoReuniaoConfiguradorPauta.Auto_Infração);

            if (ItensAtivos.Any(x => x.TipoProcessoValorID == ETipoProcessoReuniaoConfiguradorPauta.Auto_Infração && x.ItensFilhosAtivos.Any(f => f.ProcessoAIJulgamentoID.HasValue)))
                AdicionarQuebraDeRegra("Os processos AI já foram adicionados!");
        }

        internal void VerificaSePodeAdicionarItensProcessoAtendimento()
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoPauta.ATIVA);
            VerificaSePossuiReuniaoValidaDiferenteDeCancelada();
            VerificaSeExisteItemDoTipo(ETipoProcessoReuniaoConfiguradorPauta.Processo_do_Atendimento);

            if (ItensAtivos.Any(x => x.TipoProcessoValorID == ETipoProcessoReuniaoConfiguradorPauta.Processo_do_Atendimento && x.ItensFilhosAtivos.Any(f => f.ProcessoAtendimentoID.HasValue)))
                AdicionarQuebraDeRegra("Os processos do Atendimento já foram adicionados!");
        }

        internal void VerificaSeItemPodeSerEditado(int reuniaoPautaItemID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoPauta.ATIVA);
            if (!EhValido) return;

            VerificaSePossuiReuniaoValidaDiferenteDeCancelada();
            if (!EhValido) return;

            if (ItensAtivos.Any(i => i.ReuniaoPautaItemID == reuniaoPautaItemID)) return;

            AdicionarQuebraDeRegra("Item não encontrado!");
        }

        internal void EditarItem(ReuniaoPautaItem item, int usuarioID)
        {
            VerificaSeItemPodeSerEditado(item.ReuniaoPautaItemID);
            if (!EhValido) return;

            var itemBD = ObterItemPorID(item.ReuniaoPautaItemID);

            if (ItensAtivos.Any(i => i.Resumo == item.Resumo && i.ReuniaoPautaItemID != item.ReuniaoPautaItemID))
            {
                AdicionarQuebraDeRegra($"O resumo {item.Resumo} já está sendo utilizado por outro item/subitem!");
                return;
            }

            itemBD.Editar(item, usuarioID);
            if (!itemBD.EhValido)
            {
                AdicionarQuebrasDeRegra(itemBD.ObterMensagens());
                return;
            }

            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void CancelarItem(int reuniaoPautaItemID, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoPauta.ATIVA);
            VerificaSePossuiReuniaoValidaDiferenteDeCancelada();
            if (!EhValido) return;

            var item = ObterItemPorID(reuniaoPautaItemID);
            if (item == null)
            {
                AdicionarQuebraDeRegra("Item não encontrado!");
                return;
            }

            item.Cancelar(usuarioID);
            if (item.EhValido)
            {
                ReordenarItensPorPaiID(item.ReuniaoPautaItemPaiID);
                InformarUsuarioDataAtualizacao(usuarioID);
            }
            else
                AdicionarQuebrasDeRegra(item.ObterMensagens());
        }

        internal void AdicionarItem(ReuniaoPautaItem item, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoPauta.ATIVA);
            if (!EhValido) return;

            VerificaSePossuiReuniaoValidaDiferenteDeCancelada();
            if (!EhValido) return;

            if (item.ReuniaoPautaItemPaiID.HasValue)
                item.ItemPai = ItensAtivos.FirstOrDefault(x => x.ReuniaoPautaItemID == item.ReuniaoPautaItemPaiID);

            var nivel = item.ObtemNovoNivel();
            item.InformarOrdemNivelSituacaoUsuarioDataCadastro(ObterProximaOrdemPorNivelEItemPaiID(nivel, item.ReuniaoPautaItemPaiID), nivel, usuarioID);
            AdicionarItem(item);
        }


        internal void AdicionarItensAI(List<ProcessoAutoInfracao> processos, int usuarioID)
        {
            VerificaSePodeAdicionarItensProcessoAI();

            if (!EhValido) return;

            if (!processos.Any())
                AdicionarQuebraDeRegra("Não foram encontrados processos de AI aguardando aprovação!");

            if (!EhValido) return;

            var itemProcessoAI = ItensAtivos.First(x =>
                x.TipoProcessoValorID == ETipoProcessoReuniaoConfiguradorPauta.Auto_Infração);

            var processosComDefesa = processos.Where(x => x.TipoProcessoValorID == ETipoProcessoAutoInfracao.Com_Defesa).ToList();

            var processosRevel = processos.Where(x => x.TipoProcessoValorID == ETipoProcessoAutoInfracao.Revel).ToList();

            var ordem = 1;

            if (processosComDefesa.Any())
            {
                var itemComDefesa = new ReuniaoPautaItem("Com Defesa", itemProcessoAI, ordem, usuarioID);

                AdicionarItem(itemComDefesa);

                if (!EhValido) return;

                GerarCargaProcessoAI(processosComDefesa, usuarioID, itemComDefesa);

                ordem++;
            }

            if (processosRevel.Any())
            {
                var itemRevel = new ReuniaoPautaItem("Revel", itemProcessoAI, ordem, usuarioID);

                AdicionarItem(itemRevel);

                if (!EhValido) return;

                GerarCargaProcessoAI(processosRevel, usuarioID, itemRevel);
            }
        }

        internal void GerarCargaProcessoAI(List<ProcessoAutoInfracao> processos, int usuarioID, ReuniaoPautaItem itemProcessoAI)
        {
            int ordemAgrupador = 1;

            foreach (var situacao in processos.Select(t => t.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.SituacaoPenalidadeValorID).Distinct())
            {
                foreach (var penalidade in processos.Where(t => t.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.SituacaoPenalidadeValorID == situacao).Select(p => p.IrregularidadeFiscalizada.Penalidade.Nome).Distinct())
                {
                    var item = new ReuniaoPautaItem($"{penalidade} - {situacao.Descricao()}", itemProcessoAI, ordemAgrupador, usuarioID);

                    AdicionarItem(item);

                    if (!EhValido) break;

                    int ordemJulgamento = 1;

                    foreach (var julgamento in processos.Where(x =>
                       x.IrregularidadeFiscalizada.Penalidade.Nome == penalidade && x.ProcessoAIJulgamentoValido
                           .ProcessoAIJulgamentoRelator.SituacaoPenalidadeValorID == situacao).Select(j => j.ProcessoAIJulgamentoValido))
                    {
                        var itemJulgamento = new ReuniaoPautaItem(julgamento, item, ordemJulgamento, usuarioID);

                        AdicionarItem(itemJulgamento);

                        if (!EhValido) break;

                        ordemJulgamento++;
                    }
                    ordemAgrupador++;
                }
            }
        }


        internal void AdicionarItensProcessoAtendimento(List<Processo> processos, int usuarioID)
        {
            VerificaSePodeAdicionarItensProcessoAtendimento();

            if (!processos.Any())
                AdicionarQuebraDeRegra("Não foram encontrados processos do atendimento aguardando aprovação!");

            if (!EhValido) return;

            var itemProcessoAtendimento = ItensAtivos.First(x =>
                x.TipoProcessoValorID == ETipoProcessoReuniaoConfiguradorPauta.Processo_do_Atendimento);

            var processosAdRefeendum = processos.Where(x => x.PossuiAprovacaoAdReferendum()).ToList();
            var processoAguardandoAprovacao = processos.Except(processosAdRefeendum).ToList();

            var ordem = 1;

            if (processosAdRefeendum.Any())
            {
                var itemAdRefeendum = new ReuniaoPautaItem("Aprovados por ad referendum", itemProcessoAtendimento, ordem, usuarioID);

                AdicionarItem(itemAdRefeendum);

                if (!EhValido) return;

                var ordemItemFilho = 1;

                var processosAdReferendumDeferidoIndeferido = processos.Where(x => x.PossuiAprovacaoAdReferendumComSituacao(ObterAreaID(), ESituacaoAprovacaoAdReferendum.DEFERIR)).ToList();

                if (processosAdReferendumDeferidoIndeferido.Any())
                {
                    var itemAdReferendumDeferido = new ReuniaoPautaItem("Deferido(s)", itemAdRefeendum, ordemItemFilho, usuarioID);

                    AdicionarItem(itemAdReferendumDeferido);

                    if (!EhValido) return;

                    GearCargaProcessoAtendimento(processosAdReferendumDeferidoIndeferido, usuarioID, itemAdReferendumDeferido);

                    ordemItemFilho++;
                }

                processosAdReferendumDeferidoIndeferido = processos.Where(x => x.PossuiAprovacaoAdReferendumComSituacao(ObterAreaID(),ESituacaoAprovacaoAdReferendum.INDEFERIR)).ToList();

                if (processosAdReferendumDeferidoIndeferido.Any())
                {
                    var itemAdReferendumIndeferido = new ReuniaoPautaItem("Indeferido(s)", itemAdRefeendum, ordemItemFilho, usuarioID);

                    AdicionarItem(itemAdReferendumIndeferido);

                    if (!EhValido) return;

                    GearCargaProcessoAtendimento(processosAdReferendumDeferidoIndeferido, usuarioID, itemAdReferendumIndeferido);
                }
                ordem++;
            }

            if (!processoAguardandoAprovacao.Any()) return;

            var itemAguardandoAprovacao = new ReuniaoPautaItem("Aguardando aprovação da Câmara", itemProcessoAtendimento, ordem, usuarioID);

            AdicionarItem(itemAguardandoAprovacao);

            if (!EhValido) return;

            GearCargaProcessoAtendimento(processoAguardandoAprovacao, usuarioID, itemAguardandoAprovacao);
        }

        private void GearCargaProcessoAtendimento(List<Processo> processos, int usuarioID, ReuniaoPautaItem itemProcessoAtendimento)
        {
            int ordemAgrupador = 1;

            foreach (var servico in processos.Select(x => x.Solicitacao.Servico).OrderBy(s => s.Descricao).Distinct())
            {
                var item = new ReuniaoPautaItem($"{servico.Descricao}", itemProcessoAtendimento, ordemAgrupador, usuarioID);

                AdicionarItem(item);

                if (!EhValido) break;

                int ordemProcesso = 1;

                foreach (var processo in processos.Where(x => x.Solicitacao.ServicoID == servico.ServicoID).OrderBy(p=>p.ProcessoID).Distinct())
                {
                    var itemProcesso = new ReuniaoPautaItem(processo, item, processo.ObterVotoRelatoPautaReuniao(ObterAreaID()), ordemProcesso, usuarioID);

                    AdicionarItem(itemProcesso);

                    if (!EhValido) break;

                    ordemProcesso++;
                }
                ordemAgrupador++;
            }
        }

        internal void AdicionarItensDoConfigurador(List<ReuniaoConfiguradorPauta> configuradores, int usuarioID)
        {
            if (!configuradores.Any())
            {
                AdicionarQuebraDeRegra($"Não existem Configuração de pauta para {Agenda.ObterDescricao()}");
                return;
            }

            AdicionarItemDoConfigurador(null, configuradores.Where(a => a.ReuniaoConfiguradorPautaPaiID == null).OrderBy(x => x.Sequencia), usuarioID);
        }

        private int ObterProximaOrdemPorNivelEItemPaiID(int nivel, int? itemPaiID)
        {
            return ItensAtivos.Any(x => x.Nivel == nivel && x.ReuniaoPautaItemPaiID == itemPaiID) ? ItensAtivos.Where(x => x.Nivel == nivel && x.ReuniaoPautaItemPaiID == itemPaiID).Max(x => x.Ordem) + 1 : 1;
        }
        private void AdicionarItemDoConfigurador(ReuniaoPautaItem itemPai, IEnumerable<ReuniaoConfiguradorPauta> configuradores, int usuarioID)
        {
            foreach (var configurador in configuradores)
            {
                var item = itemPai != null ? new ReuniaoPautaItem(configurador, itemPai, usuarioID) : new ReuniaoPautaItem(configurador, usuarioID);

                AdicionarItem(item);
                if (!EhValido) break;

                if (configurador.ItensFilhosAtivos.Any())
                    AdicionarItemDoConfigurador(item, configurador.ItensFilhosAtivos, usuarioID);
            }
        }
        private void AdicionarItem(ReuniaoPautaItem item)
        {
            VerificaSeItemJaFoiAdicionado(item);
            if (!EhValido) return;

            item.Pauta = this;

            if (item.EstadoValido())
                Itens.Add(item);
            else
                AdicionarQuebrasDeRegra(item.ObterMensagens());
        }
        private void VerificaSeItemJaFoiAdicionado(ReuniaoPautaItem item)
        {
            if (!string.IsNullOrEmpty(item.Resumo) && !item.EhProcessoAIOuAtendimento() && ItensAtivos.Any(x => x.Resumo == item.Resumo && (x.ItemPai == null || x.ItemPai.OrdemCompleta == item?.ItemPai?.OrdemCompleta)))
            {
                AdicionarQuebraDeRegra($"O resumo {item.Resumo} já foi adicionado!");
                return;
            }

            if (item.TipoProcessoValorID == ETipoProcessoReuniaoConfiguradorPauta.Auto_Infração || item.TipoProcessoValorID == ETipoProcessoReuniaoConfiguradorPauta.Processo_do_Atendimento)
                VerificaSeNaoExisteItemDoTipo(item.TipoProcessoValorID.Value);

            if (ItensAtivos.Any(x => x.ItemPai == item.ItemPai && x.Ordem == item.Ordem && x.Nivel == item.Nivel))
                AdicionarQuebraDeRegra($"A Ordem {item.Ordem} já foi cadastrada para o nível {item.Nivel}!");

            if (item.ReuniaoConfiguradorPautaID.HasValue && ItensAtivos.Any(x => x.ReuniaoConfiguradorPautaID == item.ReuniaoConfiguradorPautaID))
                AdicionarQuebraDeRegra($"O Item {ItensAtivos.FirstOrDefault(x => x.ReuniaoConfiguradorPautaID == item.ReuniaoConfiguradorPautaID)?.Configurador.Descricao} já foi adicionado!");

            if (item.ProcessoAdmDocumentoID.HasValue && ItensAtivos.Any(x => x.ProcessoAdmDocumentoID == item.ProcessoAdmDocumentoID))
                AdicionarQuebraDeRegra($"O Documento nº {item.ProcessoAdmDocumentoID} - {ItensAtivos.FirstOrDefault(x => x.ProcessoAdmDocumentoID == item.ProcessoAdmDocumentoID)?.ProcessoAdmDocumento?.Titulo} já foi adicionado!");

            if (item.ProcessoAdministrativoID.HasValue && ItensAtivos.Any(x => x.ProcessoAdministrativoID == item.ProcessoAdministrativoID))
                AdicionarQuebraDeRegra($"O Processo Administrativo nº {ItensAtivos.FirstOrDefault(x => x.ProcessoAdministrativoID == item.ProcessoAdministrativoID)?.ProcessoAdministrativo?.NumeroProtocoloFormatado} já foi adicionado!");

            if (item.ProcessoAIJulgamentoID.HasValue && ItensAtivos.Any(x => x.ProcessoAIJulgamentoID == item.ProcessoAIJulgamentoID))
                AdicionarQuebraDeRegra($"O Processo de Auto de Infração nº {ItensAtivos.FirstOrDefault(x => x.ProcessoAIJulgamentoID == item.ProcessoAIJulgamentoID)?.JulgamentoProcessoAutoInfracao?.ProcessoAutoInfracao?.ObterNumeroProtocoloFormatado()} já foi adicionado!");

            if (item.ProcessoAtendimentoID.HasValue && ItensAtivos.Count(x => x.ProcessoAtendimentoID == item.ProcessoAtendimentoID) > 2)
                AdicionarQuebraDeRegra($"O Processo do Atendimento {ItensAtivos.FirstOrDefault(x => x.ProcessoAtendimentoID == item.ProcessoAtendimentoID)?.ProcessoAtendimento?.ObterNumeroProtocoloFormatado()} já foi adicionado!");

        }
        private void ReordenarItensPorPaiID(int? reuniaoPautaItemPaiID)
        {
            var ordem = 1;

            foreach (var item in ItensAtivos.Where(x => x.ReuniaoPautaItemPaiID == reuniaoPautaItemPaiID).OrderBy(x => x.Ordem))
            {
                item.Ordem = ordem;
                item.OrdemCompleta = item.ObterOrdemCompleta();
                ordem++;

                if (item.ItensFilhosAtivos.Any())
                    ReordenarItensPorPaiID(item.ReuniaoPautaItemID);
            }
        }
    }
}