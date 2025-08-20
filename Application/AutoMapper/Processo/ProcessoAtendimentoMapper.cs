namespace Application.AutoMapper.Processo
{
    using global::AutoMapper;
    using System.Linq;
    using Application.ViewModel.Processo.Atendimento;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using Domain.Logic.Entities.Poco.Atendimento.Processo;
    using Domain.Logic.Entities.Poco.DepartamentoAssessoriaTecnica;
    using ViewModel.DepartamentoAssessoriaTecnica.Processo;
    using ViewModel.Processo.Atendimento.Manutencao;
    public class ProcessoAtendimentoMapper : Profile
    {
        public ProcessoAtendimentoMapper()
        {
            CreateMap<Processo, ProcessoViewModel>();
            CreateMap<ConsultaProcessoAtendimentoViewModel, ConsultaProcesso>();
            CreateMap<AprovacaoAdReferendum, AprovacaoAdReferendumViewModel>();
            CreateMap<AprovacaoAdReferendumViewModel, AprovacaoAdReferendum>();
            CreateMap<AreaResponsavelProcesso, AreaResponsavelProcessoViewModel>();
            CreateMap<AreaResponsavelProcessoViewModel, AreaResponsavelProcesso>();
            CreateMap<DiligenciaRelato, DiligenciaRelatoViewModel>();
            CreateMap<DiligenciaRelatoViewModel, DiligenciaRelato>();
            CreateMap<HistoricoRelato, HistoricoRelatoViewModel>()
                .ForMember(x => x.ProcessoID, y => y.MapFrom(z => z.AreaResponsavelProcesso != null ? z.AreaResponsavelProcesso.ProcessoID : 0))
                .ForMember(x => x.ServicoID, y => y.MapFrom(z => z.AreaResponsavelProcesso != null ? z.AreaResponsavelProcesso.Processo.Solicitacao.ServicoID : 0))
                .ForMember(x => x.NomeUsuario, y => y.MapFrom(z => z.UsuarioCadastro != null ? z.UsuarioCadastro.Nome : string.Empty))
                .ForMember(x => x.DescricaoArea, y => y.MapFrom(z => z.DescricaoArea()))
                .ForMember(x => x.AreaID, y => y.MapFrom(z => z.AreaResponsavelProcesso != null ? z.AreaResponsavelProcesso.AreaID : 0))
                .ForMember(x => x.TipoEmpresaValorID, y =>
                {
                    y.PreCondition(z => z.AreaResponsavelProcesso?.Processo.Solicitacao.Pessoa is PessoaJuridica);
                    y.MapFrom(z => (z.AreaResponsavelProcesso.Processo.Solicitacao.Pessoa as PessoaJuridica).TipoEmpresaValorID);
                })
                .ForMember(p => p.AprovacaoAdReferendum, o =>
                {
                    o.Condition(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_Ad_Referendum_Realizada);
                    o.MapFrom(x => Mapper.Map<AprovacaoAdReferendumViewModel>(x.AprovacaoAdReferendum));
                })
                .ForMember(p => p.RespostaRelatoCamara, o =>
                {
                    o.Condition(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_da_Câmara_Realizada && x.RespostaRelatoCamaraID.HasValue && x.RespostaRelatoCamara.SituacaoValorID == ESituacaoRelatoCamara.DILIGÊNCIA_INTERNA);
                    o.MapFrom(x => Mapper.Map<RespostaRelatoCamaraViewModel>(x.RespostaRelatoCamara));
                })
                .ForMember(p => p.RespostaRelatoPlenario, o =>
                {
                    o.Condition(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_do_Plenário_Realizada && x.RespostaRelatoPlenarioID.HasValue && x.RespostaRelatoPlenario.SituacaoValorID == ESituacaoRelatoPlenario.INDEFERIDO);
                    o.MapFrom(x => Mapper.Map<RespostaRelatoPlenario>(x.RespostaRelatoPlenario));
                })
                .ForMember(p => p.DiligenciaRelato, o =>
                {
                    o.Condition(x => (new[] { ESituacaoHistoricoRelato.Diligência_Respondida, ESituacaoHistoricoRelato.Aguardando_Resposta_Diligência }.Contains(x.SituacaoValorID) && x.DiligenciaRelatoID.HasValue) // PRIMEIRA CONDICAO
                    ||
                    // SEGUNDA CONDICAO
                    (x.SituacaoValorID == ESituacaoHistoricoRelato.Relatado && new[] { ESituacaoRelato.DILIGÊNCIA_EXTERNA, ESituacaoRelato.DILIGÊNCIA_INTERNA }.Contains((ESituacaoRelato)x.Relato.SituacaoRelatoValorID))
                );
                    o.MapFrom(x =>
                        //PRIMEIRA CONDICAO
                        (new[] { ESituacaoHistoricoRelato.Diligência_Respondida, ESituacaoHistoricoRelato.Aguardando_Resposta_Diligência }.Contains(x.SituacaoValorID) && x.DiligenciaRelatoID.HasValue) ?
                            Mapper.Map<DiligenciaRelatoViewModel>(x.DiligenciaRelato) :
                            // SEGUNDA CONDICAO
                            Mapper.Map<DiligenciaRelatoViewModel>(x.HistoricoRelatoProximo.DiligenciaRelato)
                    );
                });
            CreateMap<ProcessoInserirTramitarAreaViewModel, ProcessoInserirTramitarArea>();
            CreateMap<HistoricoRelatoViewModel, HistoricoRelato>();
            CreateMap<RelatoPessoaFisicaViewModel, RelatoPessoaFisica>();
            CreateMap<RelatoPessoaFisica, RelatoPessoaFisicaViewModel>();
            CreateMap<RelatoPessoaFisicaItemViewModel, RelatoPessoaFisicaItem>();
            CreateMap<RelatoPessoaFisicaItem, RelatoPessoaFisicaItemViewModel>()
                .ForMember(x => x.NomeEmpresa, y =>
                {
                    y.Condition(z => z.ProcessoPFExclusaoResponsabilidade != null);
                    y.MapFrom(z => z.ProcessoPFExclusaoResponsabilidade.EmpresaSistema.RazaoSocial);
                })
                .ForMember(x => x.DescricaoTitulo, y =>
                {
                    y.Condition(z => z.ProcessoPFExclusaoResponsabilidade != null);
                    y.MapFrom(z => z.ProcessoPFExclusaoResponsabilidade.TituloProfissional.TituloMasculino);
                });
            CreateMap<RelatoPessoaJuridicaViewModel, RelatoPessoaJuridica>();
            CreateMap<RelatoPessoaJuridica, RelatoPessoaJuridicaViewModel>();
            CreateMap<RelatoPessoaJuridicaItemViewModel, RelatoPessoaJuridicaItem>();
            CreateMap<RelatoPessoaJuridicaItem, RelatoPessoaJuridicaItemViewModel>();
            CreateMap<Relato, RelatoViewModel>();
            CreateMap<RelatoViewModel, Relato>();
            CreateMap<RespostaRelatoCamara, RespostaRelatoCamaraViewModel>();
            CreateMap<RespostaRelatoCamaraViewModel, RespostaRelatoCamara>();
            CreateMap<RespostaRelatoPlenario, RespostaRelatoPlenarioViewModel>();
            CreateMap<RespostaRelatoPlenarioViewModel, RespostaRelatoPlenario>();
            CreateMap<AreaDiligencia, AreaDiligenciaViewModel>()
                .ForMember(x => x.DescricaoArea, y => y.MapFrom(z => z.Area != null ? z.Area.DescricaoComSigla : string.Empty));
            CreateMap<AreaDiligenciaViewModel, AreaDiligencia>();
            CreateMap<Processo, GerarPdfProcessoAtendimentoViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.Solicitacao.Protocolo.ProtocoloFormatado))
                .ForMember(x => x.AnexosProcessoValidosParaGeracaoDePDF, y => y.MapFrom(z => z.Anexos.ToList()))
                .ForMember(x => x.SolicitacaoItemValidasParaGeracaoDePDF, y => y.MapFrom(z => z.Solicitacao.Itens.Where(x => x.SituacaoValorID == ESituacao.DOCUMENTO_CONFIRMADO).ToList()))
                .ForMember(x => x.DiligenciasValidasParaGeracaoDePDF, y => y.MapFrom(z => z.ObterDiligenciasParaMergePdf()))
                .ForMember(x => x.RelatosValidosParaGeracaoDePDF, y => y.MapFrom(z => z.ObterRelatosParaMergePdf()));
            CreateMap<AnexoProcesso, AnexoProcessoViewModel>();
            CreateMap<AnexoProcessoViewModel, AnexoProcesso>();
            CreateMap<GerarPdfProcessoAtendimentoViewModel, GerarPdfProcessoAtendimentoPoco>();
            CreateMap<Processo, ResultadoConsultaProcessoAtendimentoViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.Solicitacao != null && z.Solicitacao.Protocolo != null ? z.Solicitacao.Protocolo.ProtocoloFormatado : string.Empty))
                .ForMember(x => x.CpfCnpjInteressado, y => y.MapFrom(z => z.Solicitacao != null && z.Solicitacao.Pessoa != null ? z.Solicitacao.Pessoa.CpfCnpj : string.Empty))
                .ForMember(x => x.NomeInteressado, y => y.MapFrom(z => z.Solicitacao != null && z.Solicitacao.Pessoa != null ? z.Solicitacao.Pessoa.Nome : string.Empty))
                .ForMember(x => x.DescricaoServico, y => y.MapFrom(z => z.Solicitacao != null && z.Solicitacao.Servico != null ? z.Solicitacao.Servico.Descricao : string.Empty))
                .ForMember(x => x.PodeArquivar, y => y.MapFrom(z => z.PodeArquivar()))
                .ForMember(x => x.PodeDesarquivar, y => y.MapFrom(z => z.PodeDesarquivar()))
                .ForMember(x => x.PodeDistribuir, y => y.MapFrom(z => z.PodeDistribuir()))
                .ForMember(x => x.PodeTransferir, y => y.MapFrom(z => z.PodeTransferir()))
                .ForMember(x => x.PodeResponderRelatoPlenario, y => y.MapFrom(z => z.PodeResponderRelatoPlenario()))
                .ForMember(x => x.PodeInserirArea, y => y.MapFrom(z => z.PodeInserirArea()))
                .ForMember(x => x.PodeGerarAnuidade, y => y.MapFrom(z => z.PodeGerarAnuidade()))
                .ForMember(x => x.PodeGerarCAT, y => y.MapFrom(z => z.PodeGerarCAT()));
            CreateMap<AreaResponsavelProcesso, ResultadoConsultaAreaResponsavelProcessoViewModel>()
                .ForMember(x => x.AreaID, y => y.MapFrom(z => z.AreaID))
                .ForMember(x => x.SiglaArea, y => y.MapFrom(z => z.Area != null ? z.Area.Sigla : string.Empty))
                .ForMember(x => x.UltimoHistorico, y => y.MapFrom(z => z.Historico.LastOrDefault(h => !h.HistoricoRelatoProximoID.HasValue)))
                .ForMember(x => x.TituloProfissionalDescricao, y => y.MapFrom(z => z.TituloProfissional != null && z.Processo != null && z.Processo.Solicitacao != null && z.Processo.Solicitacao.Pessoa is PessoaFisica ? z.TituloProfissional.ObterDescricaoTitulo((z.Processo.Solicitacao.Pessoa as PessoaFisica).TipoSexoID) : string.Empty))
                .ForMember(x => x.PodeAprovarAdReferendum, y => y.MapFrom(z => z.PodeAprovarAdReferendum()))
                .ForMember(x => x.PodeResponderRelatoCamara, y => y.MapFrom(z => z.PodeResponderRelatoCamara()))
                .ForMember(x => x.PodeTramitarArea, y => y.MapFrom(z => z.PodeTramitarArea()))
                .ForMember(x => x.PodeRelatar, y => y.MapFrom(z => z.PodeRelatar()));
            CreateMap<HistoricoRelato, ResultadoConsultaHistoricoRelatoViewModel>()
                .ForMember(x => x.ConselheiroAutorizador, y =>
                {
                    y.Condition(z => z.ConselheiroRelator != null);
                    y.MapFrom(z => z.ConselheiroRelator.Profissional.Nome);
                })
                .ForMember(x => x.RelatorPessoaID, y => y.MapFrom(z => z.Relato != null && z.Relato.PessoaArea != null ? z.Relato.PessoaArea.PessoaID : (int?)null));


            CreateMap<Processo, AutorizarRejeitarRelatoViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.Condition(z => z.Solicitacao != null);
                    y.MapFrom(z => z.Solicitacao.NumeroProtocoloFormatado);
                })
                .ForMember(x => x.Pessoa, y =>
                {
                    y.Condition(z => z.Solicitacao != null);
                    y.MapFrom(z => z.Solicitacao.Pessoa);
                })
                .ForMember(x => x.Servico, y =>
                {
                    y.Condition(z => z.Solicitacao != null);
                    y.MapFrom(z => z.Solicitacao.Servico);
                })
                .ForMember(x => x.DataCadastro, y =>
                {
                    y.Condition(z => z.Solicitacao != null);
                    y.MapFrom(z => z.Solicitacao.DataCadastro);
                })
                .ForMember(x => x.UsuarioCadastro, y =>
                {
                    y.Condition(z => z.Solicitacao != null);
                    y.MapFrom(z => z.Solicitacao.UsuarioCadastro);
                })
                .ForMember(x => x.HistoricoRelatoID, y =>
                {
                    y.Condition(z => z.AreasResponsaveisAtivas.Any() && z.AreasResponsaveisAtivas.Any(t=>t.Historico.Any(h=>h.RelatoID.HasValue)));
                    y.MapFrom(z => z.AreasResponsaveisAtivas.Last(h=>h.Historico.Any(x => x.RelatoID.HasValue)).Historico.Last(x=>x.RelatoID.HasValue).HistoricoRelatoID);
                });

        }
    }
}