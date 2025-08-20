namespace Application.AutoMapper.Reuniao
{
    using Application.ViewModel.Reuniao.Ata;
    using Application.ViewModel.Reuniao.Incubencia;
    using global::AutoMapper;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    using Domain.Logic.Entities.Reuniao.Votacao;
    using Domain.Logic.Entities.Reuniao.Ata;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Reuniao.Votacao;
    using ViewModel.Reuniao.Votacao.Visualizar;
    using Application.ViewModel.Reuniao.Votacao.ConsultaItemVotacao;

    public partial class ReuniaoMapper
    {
        public void ReuniaoVotacaoMapper()
        {
            CreateMap<ReuniaoVotacao, VisualizarReuniaoVotacaoViewModel>()
                .ForMember(x => x.EhVotacaoPorOpcao, y => y.MapFrom(z => z.EhVotacaoPorOpcao()));
            CreateMap<ReuniaoSituacao, VisualizarReuniaoSituacaoViewModel>();
            CreateMap<ReuniaoItemHistorico, VisualizarReuniaoItemHistoricoViewModel>()
                .ForMember(x => x.NomeParticipantePedidoVistas, y =>
                {
                    y.PreCondition(z => z.ParticipantePedidoVistas != null);
                    y.MapFrom(z => z.ParticipantePedidoVistas.Usuario.Nome);
                })
                .ForMember(x => x.CargoParticipantePedidoVistas, y =>
                {
                    y.PreCondition(z => z.ParticipantePedidoVistas != null);
                    y.MapFrom(z => z.ParticipantePedidoVistas.ObterNomeCargo());
                });
            CreateMap<ReuniaoItem, VisualizarReuniaoItemViewModel>()
                .ForMember(x => x.PossuiProcessosAutoInfracaoOuAtendimentoVinculados, y => y.MapFrom(z => z.Filhos.Any(i => i.ItemEhProcessoAutoInfracaoOuProcessoAtendimento)))
                .ForMember(x => x.Filhos, y => y.MapFrom(z => z.Filhos.Any(i => i.ItemEhProcessoAutoInfracaoOuProcessoAtendimento) ? new List<ReuniaoItem>() : z.Filhos))
                .ForMember(x => x.ResumoCompleto, y => y.MapFrom(z => z.ObterResumoCompleto()))
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.ItemEhProcessoAutoInfracaoOuProcessoAtendimento || z.ProcessoAdministrativo != null || z.Documento != null);
                    y.MapFrom(z => z.ProcessoAtendimento != null ? z.ProcessoAtendimento.Solicitacao.NumeroProtocoloFormatado : z.ProcessoAdministrativo != null ? z.ProcessoAdministrativo.NumeroProtocoloFormatado : z.Julgamento != null ? z.Julgamento.ProcessoAutoInfracao.ProcessoAdministrativo.NumeroProtocoloFormatado : z.Documento.Processo.NumeroProtocoloFormatado);
                })
                .ForMember(x => x.ProcessoAutoInfracaoID, y =>
                {
                    y.PreCondition(z => z.Julgamento != null);
                    y.MapFrom(z => z.Julgamento.ProcessoAutoInfracaoID);
                })
                .ForMember(x => x.NomeParticipantePedidoVistas, y =>
                {
                    y.PreCondition(z => z.ParticipantePedidoVistas != null);
                    y.MapFrom(z => z.ParticipantePedidoVistas.Usuario.Nome);
                })
                .ForMember(x => x.CargoParticipantePedidoVistas, y =>
                {
                    y.PreCondition(z => z.ParticipantePedidoVistas != null);
                    y.MapFrom(z => z.ParticipantePedidoVistas.ObterNomeCargo());
                }).ForMember(x => x.DocumentoArquivoID, y =>
                {
                    y.PreCondition(z => z.Documento?.SumarioAnexoID != null);
                    y.MapFrom(z => z.Documento.SumarioAnexo.ArquivoID);
                })
                .ForMember(x => x.DocumentoProcessoAdministrativoID, y =>
                {
                    y.PreCondition(z => z.Documento != null);
                    y.MapFrom(z => z.Documento.ProcessoAdministrativoID);
                })
                .ForMember(x => x.CodigoReuniao, y =>
                {
                    y.PreCondition(z => z.Reuniao != null);
                    y.MapFrom(z => z.Reuniao.Codigo);
                })
                .ForMember(x => x.SituacaoReuniaoValorID, y =>
                {
                    y.PreCondition(z => z.Reuniao != null);
                    y.MapFrom(z => z.Reuniao.SituacaoValorID);
                });



            CreateMap<ReuniaoVotacaoItem, ResultadoConsultaItemVotacaoViewModel>()
                .ForMember(x => x.OrdemCompleta, y => y.MapFrom(z => z.Item.OrdemCompleta))
                .ForMember(x => x.Resumo, y => y.MapFrom(z => z.Item.Resumo))
                .ForMember(x => x.SituacaoVotacaoValorID, y => y.MapFrom(z => z.Votacao.SituacaoValorID))
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.Item.ItemEhProcessoAutoInfracaoOuProcessoAtendimento || z.Item.ProcessoAdministrativo != null || z.Item.Documento != null);
                    y.MapFrom(z => z.Item.ProcessoAtendimento != null ? z.Item.ProcessoAtendimento.Solicitacao.NumeroProtocoloFormatado : z.Item.ProcessoAdministrativo != null ? z.Item.ProcessoAdministrativo.NumeroProtocoloFormatado : z.Item.Julgamento != null ? z.Item.Julgamento.ProcessoAutoInfracao.ProcessoAdministrativo.NumeroProtocoloFormatado : z.Item.Documento.Processo.NumeroProtocoloFormatado);
                })
                .ForMember(x => x.ProcessoAutoInfracaoID, y =>
                {
                    y.PreCondition(z => z.Item.Julgamento != null);
                    y.MapFrom(z => z.Item.Julgamento.ProcessoAutoInfracaoID);
                })                
                .ForMember(x => x.ProcessoAdministrativoID, y =>
                {
                    y.PreCondition(z => z.Item.ProcessoAdministrativoID != null);
                    y.MapFrom(z => z.Item.ProcessoAdministrativoID);
                })
                .ForMember(x => x.ProcessoAdmDocumentoID, y =>
                {
                    y.PreCondition(z => z.Item.ProcessoAdmDocumentoID != null);
                    y.MapFrom(z => z.Item.ProcessoAdmDocumentoID);
                })
                .ForMember(x => x.ProcessoAtendimentoID, y =>
                {
                    y.PreCondition(z => z.Item.ProcessoAtendimentoID != null);
                    y.MapFrom(z => z.Item.ProcessoAtendimentoID);
                });






            CreateMap<ReuniaoParticipante, VisualizarReuniaoParticipanteViewModel>()
                .ForMember(x => x.TipoConfirmacaoValorID, y =>
                {
                    y.PreCondition(z => z.Convocado != null);
                    y.MapFrom(z => z.Convocado.TipoConfirmacaoValorID);
                })
                .ForMember(x => x.Cargo, y => y.MapFrom(z => z.ObterNomeCargo()))
                .ForMember(x => x.UsuarioEfetivo, y =>
                {
                    y.PreCondition(z => z.Efetivo != null);
                    y.MapFrom(z => z.Efetivo.Usuario);
                })
                .ForMember(x => x.AvatarArquivoID, y =>
                {
                    y.PreCondition(z => z.Usuario?.AvatarArquivoID != null);
                    y.MapFrom(z => z.Usuario.AvatarArquivoID);
                })
                .ForMember(x => x.PodePresidirOuParticiparReuniao, y => y.MapFrom(z => z.PodePresidirOuParticiparReuniao()));
            CreateMap<Reuniao, VisualizarReuniaoViewModel>()
                .ForMember(x => x.Itens, y => y.MapFrom(z => z.Itens.Where(i => !i.ReuniaoItemPaiID.HasValue)))
                .ForMember(x => x.PossuiItemAguardandoVotacaoOuEmVotacao, y => y.MapFrom(z => z.PossuiItemAguardandoVotacaoOuEmVotacao()))
                .ForMember(x => x.Participantes, y => y.MapFrom(z => z.ParticipantesAtivos))
                .ForMember(x => x.PodeSerCancelada, y => y.MapFrom(z => z.PodeSerCancelada()))
                .ForMember(x => x.PodeSerEncerrada, y => y.MapFrom(z => z.PodeSerEncerrada()))
                .ForMember(x => x.PodeIniciarVerificacaoQuorum, y => y.MapFrom(z => z.PodeIniciarVerificacaoQuorum()))
                .ForMember(x => x.PodeEncerrarVerificacaoQuorum, y => y.MapFrom(z => z.PodeEncerrarVerificacaoQuorum()))
                .ForMember(x => x.PodeIniciarVotacao, y => y.MapFrom(z => z.PodeIniciarVotacao()))
                .ForMember(x => x.PodeVotar, y => y.MapFrom(z => z.PodeVotar()))
                .ForMember(x => x.PodePresidenteVotar, y => y.MapFrom(z => z.PodePresidenteVotar()))
                .ForMember(x => x.PodeColocarItensEmVotacao, y => y.MapFrom(z => z.PodeColocarItensEmVotacao()))
                .ForMember(x => x.Agenda, y =>
                {
                    y.PreCondition(z => z.Pauta?.Agenda != null);
                    y.MapFrom(z => z.Pauta.Agenda);
                });


            CreateMap<Reuniao, GerenciarIncumbenciaViewModel>()
                .ForMember(x => x.TotalDeDecisoesGenericasFinalizadas, y => y.MapFrom(z => z.ContarDecisoesPorTipoESituacao(ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica, ESituacaoDecisaoReuniao.GERADA)))
                .ForMember(x => x.TotalDeDecisoesGenericasPendentes, y => y.MapFrom(z => z.ContarDecisoesPorTipoESituacao(ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica, ESituacaoDecisaoReuniao.PENDENTE)))
                .ForMember(x => x.TotalDeDecisoesAIFinalizadas, y => y.MapFrom(z => z.ContarDecisoesPorTipoESituacao(ETipoProcessoReuniaoConfiguradorPauta.Auto_Infração,ESituacaoDecisaoReuniao.GERADA)))
                .ForMember(x => x.TotalDeDecisoesAIPendentes, y => y.MapFrom(z => z.ContarDecisoesPorTipoESituacao(ETipoProcessoReuniaoConfiguradorPauta.Auto_Infração, ESituacaoDecisaoReuniao.PENDENTE)))
                .ForMember(x => x.TotalDeDecisoesAtendimentoFinalizadas, y => y.MapFrom(z => z.ContarDecisoesPorTipoESituacao(ETipoProcessoReuniaoConfiguradorPauta.Processo_do_Atendimento, ESituacaoDecisaoReuniao.GERADA)))
                .ForMember(x => x.TotalDeDecisoesAtendimentoPendentes, y => y.MapFrom(z => z.ContarDecisoesPorTipoESituacao(ETipoProcessoReuniaoConfiguradorPauta.Processo_do_Atendimento, ESituacaoDecisaoReuniao.PENDENTE)))
                .ForMember(x => x.TotalDeDecisoesProcessoAdmFinalizadas, y => y.MapFrom(z => z.ContarDecisoesPorTipoESituacao(ETipoProcessoReuniaoConfiguradorPauta.Processo_Administrativo, ESituacaoDecisaoReuniao.GERADA) + z.ContarDecisoesPorTipoESituacao(ETipoProcessoReuniaoConfiguradorPauta.Documento_do_Processo_ADM, ESituacaoDecisaoReuniao.GERADA)))
                .ForMember(x => x.TotalDeDecisoesProcessoAdmPendentes, y => y.MapFrom(z => z.ContarDecisoesPorTipoESituacao(ETipoProcessoReuniaoConfiguradorPauta.Processo_Administrativo, ESituacaoDecisaoReuniao.PENDENTE) + z.ContarDecisoesPorTipoESituacao(ETipoProcessoReuniaoConfiguradorPauta.Documento_do_Processo_ADM, ESituacaoDecisaoReuniao.PENDENTE)))
                .ForMember(x => x.PodeInformarUltimoNumeroDecisao, y => y.MapFrom(z => z.PodeInformarUltimoNumeroDecisao()))
                .ForMember(x => x.PodeGerarDecisaoGenerica, y => y.MapFrom(z => z.PodeGerarDecisaoGenerica()))
                .ForMember(x => x.PodeGerarDecisaoAI, y => y.MapFrom(z => z.PodeGerarDecisaoAI()))
                .ForMember(x => x.PodeGerarDecisaoAtendimento, y => y.MapFrom(z => z.PodeGerarDecisaoAtendimento()))
                .ForMember(x => x.PodeGerarAta, y => y.MapFrom(z => z.PodeGerarAta()))
                .ForMember(x => x.PodeInformarProcessoAdm, y => y.MapFrom(z => z.PodeInformarProcessoAdm()))
                .ForMember(x => x.PodeGerarDecisaoProcessoAdm, y => y.MapFrom(z => z.PodeGerarDecisaoProcessoAdm()))
                .ForMember(x => x.MaiorNumeroDecisaoGerada, y => y.MapFrom(z => z.ObterMaiorNumeroDecisao()))
                .ForMember(x => x.Agenda, y =>
            {
                y.PreCondition(z => z.Pauta?.Agenda != null);
                y.MapFrom(z => z.Pauta.Agenda);
            });

            CreateMap<ReuniaoAta, VisualizarReuniaoAtaViewModel>();

            CreateMap<ReuniaoItem, PedirVistasReuniaoViewModel>()
                .ForMember(x => x.Resumo, y => y.MapFrom(z => $"{z.OrdemCompleta} - {z.Resumo}"))
                .ForMember(x => x.Codigo, y =>
                {
                    y.PreCondition(z => z.Reuniao != null);
                    y.MapFrom(z => z.Reuniao.Codigo);
                })
                .ForMember(x => x.Participantes, y =>
                {
                    y.PreCondition(z => z.Reuniao != null && z.Reuniao.ObterParticipantesAptosVotar().Any());
                    y.MapFrom(z => z.Reuniao.ObterParticipantesAptosVotar().OrderBy(p => p.Usuario.Nome).Select(p => new SelectListItem { Value = p.Codigo.ToString(), Text = $"{p.Usuario.Nome} - {p.ObterNomeCargo()}" }));
                });
            CreateMap<ItemReuniaoViewModel, ReuniaoItem>();
            CreateMap<Reuniao, ColocarEmVotacaoReuniaoViewModel>()
                .ForMember(x => x.ItensGrupo, y =>
                {
                    y.PreCondition(z => z.ObterGrupoDeItensParaVotacao().Any());
                    y.MapFrom(z => Mapper.Map<List<SelectListItem>>(z.ObterGrupoDeItensParaVotacaoSelec2()));
                });
            CreateMap<Reuniao, VotarReuniaoViewModel>()
                .ForMember(x => x.EhVotacaoPorOpcao, y =>
                {
                    y.PreCondition(z => z.PodeVotar() || z.PodePresidenteVotar());
                    y.MapFrom(z => z.PodeVotar() ? z.Votacoes.First(v => v.SituacaoValorID == ESituacaoReuniaoVotacao.EM_VOTAÇÃO).EhVotacaoPorOpcao() : z.Votacoes.First(v => v.SituacaoValorID == ESituacaoReuniaoVotacao.ENCERRADA && v.ResultadoFinalVotacaoValorID == null).EhVotacaoPorOpcao());
                })
                .ForMember(x => x.TipoVotacaoValorID, y =>
                {
                    y.PreCondition(z => z.PodeVotar() || z.PodePresidenteVotar());
                    y.MapFrom(z => z.PodeVotar() ? z.Votacoes.First(v => v.SituacaoValorID == ESituacaoReuniaoVotacao.EM_VOTAÇÃO).TipoVotacaoValorID : z.Votacoes.First(v => v.SituacaoValorID == ESituacaoReuniaoVotacao.ENCERRADA && v.ResultadoFinalVotacaoValorID == null).TipoVotacaoValorID);
                })
                .ForMember(x => x.OpcoesDeVoto, y =>
                {
                    y.PreCondition(z => z.PodeVotar() || z.PodePresidenteVotar());
                    y.MapFrom(z => z.PodeVotar() ? z.Votacoes.First(v => v.SituacaoValorID == ESituacaoReuniaoVotacao.EM_VOTAÇÃO).OpcoesAtivas : z.Votacoes.First(v => v.SituacaoValorID == ESituacaoReuniaoVotacao.ENCERRADA && v.ResultadoFinalVotacaoValorID == null).OpcoesPorResultado(EResultadoVotacao.Empate));
                })
                 .ForMember(x => x.ReuniaoVotacaoID, y =>
                 {
                     y.PreCondition(z => z.PodeVotar() || z.PodePresidenteVotar());
                     y.MapFrom(z => z.PodeVotar() ? z.Votacoes.First(v => v.SituacaoValorID == ESituacaoReuniaoVotacao.EM_VOTAÇÃO).ReuniaoVotacaoID : z.Votacoes.First(v => v.SituacaoValorID == ESituacaoReuniaoVotacao.ENCERRADA && v.ResultadoFinalVotacaoValorID == null).ReuniaoVotacaoID);
                 });

                //.ForMember(x => x.Itens, y =>
                //{
                //    y.PreCondition(z => z.PodeVotar() || z.PodePresidenteVotar());
                //    y.MapFrom(z => z.PodeVotar() ? z.Votacoes.First(v => v.SituacaoValorID == ESituacaoReuniaoVotacao.EM_VOTAÇÃO).ItensVotacaoAtivos.Select(i => i.Item) : z.Votacoes.First(v => v.SituacaoValorID == ESituacaoReuniaoVotacao.ENCERRADA && v.ResultadoFinalVotacaoValorID == null).ItensVotacaoAtivos.Select(i => i.Item));
                //});
            CreateMap<ReuniaoVotacaoItem, VisualizarReuniaoVotacaoItemViewModel>()
                .ForMember(x => x.TextoDecisao, y =>
                {
                    y.PreCondition(z => z.SituacaoValorID == ESituacaoReuniaoVotacaoItem.ATIVO);
                    y.MapFrom(z => z.ObterTextoDecisao());
                });
            CreateMap<ReuniaoVotacaoParticipante, VisualizarReuniaoVotacaoParticipanteViewModel>()
                .ForMember(x => x.OpcaoVoto, y =>
                {
                    y.PreCondition(z => z.OpcaoVoto != null);
                    y.MapFrom(z => z.OpcaoVoto.Descricao);
                })
                .ForMember(x => x.AvatarArquivoID, y =>
                {
                    y.PreCondition(z => z.Participante?.Usuario?.AvatarArquivoID != null);
                    y.MapFrom(z => z.Participante.Usuario.AvatarArquivoID);
                });
            CreateMap<ReuniaoVotacao, GerenciarVotacaoViewModel>()
                .ForMember(x => x.Codigo, y =>
                {
                    y.PreCondition(z => z.Reuniao != null);
                    y.MapFrom(z => z.Reuniao.Codigo);
                })
                .ForMember(x => x.DescricaoOpcaoMaisVotada, y =>
                {
                    y.PreCondition(z => z.OpcaoMaisVotada != null);
                    y.MapFrom(z => z.OpcaoMaisVotada.Descricao);
                })
                .ForMember(x => x.PodeIniciarVotacao, y =>
                {
                    y.PreCondition(z => z.Reuniao != null);
                    y.MapFrom(z => z.Reuniao.PodeIniciarVotacao());
                })
                .ForMember(x => x.PodeVotar, y =>
                {
                    y.PreCondition(z => z.Reuniao != null);
                    y.MapFrom(z => z.Reuniao.PodeVotar());
                })
                .ForMember(x => x.PodePresidenteVotar, y =>
                {
                    y.PreCondition(z => z.Reuniao != null);
                    y.MapFrom(z => z.Reuniao.PodePresidenteVotar());
                })
                .ForMember(x => x.PodeColocarItensEmVotacao, y =>
                {
                    y.PreCondition(z => z.Reuniao != null);
                    y.MapFrom(z => z.Reuniao.PodeColocarItensEmVotacao());
                });
            CreateMap<Reuniao, PainelVerificacaoQuorumVotacaoViewModel>()
                .ForMember(x => x.Agenda, y =>
                {
                    y.PreCondition(z => z.Pauta != null);
                    y.MapFrom(z => z.Pauta.Agenda);
                })
                .ForMember(x => x.Votacao, y =>
                {
                    y.PreCondition(z => z.Votacoes.Any());
                    y.MapFrom(z => z.Votacoes.OrderBy(v => v.ReuniaoVotacaoID).Last());
                })
                .ForMember(x => x.ItensVotacao, y =>
                {
                    y.PreCondition(z => z.Votacoes.Any() && z.Votacoes.OrderBy(v => v.ReuniaoVotacaoID).Last().ItensVotacaoAtivos.Count() == 1);
                    y.MapFrom(z => z.Votacoes.OrderBy(v => v.ReuniaoVotacaoID).Last().ItensVotacaoAtivos);
                })
                .ForMember(x => x.Presidente, y =>
                {
                    y.PreCondition(z => z.Votacoes.Any() && z.Votacoes.OrderBy(v => v.ReuniaoVotacaoID).Last().ParticipantesVotacao.Any(p => p.SituacaoValorID != ESituacaoReuniaoVotacaoParticipante.CANCELADO && p.AcaoValorID == EAcaoParticipanteReuniao.Preside));
                    y.MapFrom(z => z.Votacoes.OrderBy(v => v.ReuniaoVotacaoID).Last().ParticipantesVotacao.Last(p => p.SituacaoValorID != ESituacaoReuniaoVotacaoParticipante.CANCELADO && p.AcaoValorID == EAcaoParticipanteReuniao.Preside));
                })
                .ForMember(x => x.ParticipantesVotacao, y =>
                {
                    y.PreCondition(z => z.Votacoes.Any() && z.Votacoes.OrderBy(v => v.ReuniaoVotacaoID).Last().ParticipantesVotacao.Any(p => p.SituacaoValorID != ESituacaoReuniaoVotacaoParticipante.CANCELADO && p.AcaoValorID == EAcaoParticipanteReuniao.Vota));
                    y.MapFrom(z => z.Votacoes.OrderBy(v => v.ReuniaoVotacaoID).Last().ParticipantesVotacao.Where(p => p.SituacaoValorID != ESituacaoReuniaoVotacaoParticipante.CANCELADO && p.AcaoValorID == EAcaoParticipanteReuniao.Vota));
                })
                .ForMember(x => x.Participantes, y =>
                {
                    y.PreCondition(z => z.SituacaoValorID == ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM && z.ObterParticipantesAptosVotar().Any());
                    y.MapFrom(z => z.ObterParticipantesAptosVotar());
                });
        }
    }
}