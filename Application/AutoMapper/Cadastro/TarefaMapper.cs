using Application.ViewModel.Tarefa;
using Application.ViewModel.Tarefa.Anotacao;
using Application.ViewModel.Tarefa.Anotacao.Manutencao;
using Application.ViewModel.Tarefa.Apontamento;
using Application.ViewModel.Tarefa.Classificacao;
using Application.ViewModel.Tarefa.Classificacao.Mnt;
using Application.ViewModel.Tarefa.Manutencao;
using Application.ViewModel.Tarefa.Visualizar;
using Domain.Logic.Entities.Tarefa;

namespace Application.AutoMapper.Cadastro
{
    using static System.DateTime;

    public partial class CadastroMapper
    {
        public void MapearTarefa()
        {
            CreateMap<PesquisaTarefaViewModel, Tarefa>()
                .ForMember(x => x.DataCadastro, y => y.MapFrom(h => h.DataInicial))
                .ForMember(x => x.DataAbertura, y => y.MapFrom(h => h.DataFinal));
            
            CreateMap<TarefaViewModel, Tarefa>();
            CreateMap<Tarefa, TarefaViewModel>();
            CreateMap<AtribuirApontamentoViewModel, Apontamento>();
            CreateMap<AutorizacaoApontamentoViewModel, Apontamento>();
            CreateMap<TransferirApontamentoViewModel, Apontamento>();
            CreateMap<IterarApontamentoViewModel, Apontamento>();
            CreateMap<Apontamento, ResultadoPesquisaApontamentoViewModel>()
                .ForMember(x => x.TarefaAreaOrigem, y => y.MapFrom(z => z.Tarefa != null && z.Tarefa.AreaOrigem != null ? z.Tarefa.AreaOrigem.DescricaoComSigla : string.Empty))
                .ForMember(x => x.TarefaServico, y => y.MapFrom(z => z.Tarefa != null && z.Tarefa.Servico != null ? z.Tarefa.Servico.Descricao : string.Empty))
                .ForMember(x => x.TarefaPossuiAnexo, y => y.MapFrom(z => z.Tarefa != null && z.Tarefa.PossuiAnexo))
                .ForMember(x => x.TarefaDataPrevisaoAtendimento, y => y.MapFrom(z => z.Tarefa != null ? z.Tarefa.DataPrevisaoAtendimento : MinValue))
                .ForMember(x => x.Servico, y => y.MapFrom(z => z.Servico != null ? z.Servico.Descricao : string.Empty))
                .ForMember(x => x.PodeInteragir, y => y.MapFrom(z => z.PodeInteragir()))
                .ForMember(x => x.TempoDecorrido, y => y.MapFrom(z => z.ObterTempoDecorrido()));
            CreateMap<Apontamento, VisualizarApontamentoViewModel>()
                .ForMember(x => x.Area, o => o.MapFrom(x => x.Area.DescricaoComSigla))
                .ForMember(x => x.Servico, o => o.MapFrom(x => x.Servico.Descricao));
            CreateMap<TarefaAnotacao, VisualizarTarefaAnotacaoViewModel>();
            CreateMap<TarefaClassificacao, VisualizarTarefaClassificacaoViewModel>();
            CreateMap<Tarefa, VisualizarTarefaViewModel>()
                .ForMember(x => x.AreaDestino, o => o.MapFrom(x => x.AreaDestino.DescricaoComSigla))
                .ForMember(x => x.Servico, o => o.MapFrom(x => x.Servico.Descricao))
                .ForMember(x => x.AreaOrigem, o => o.MapFrom(x => x.AreaOrigem.DescricaoComSigla))
                .ForMember(x => x.AreaUltimoApontamentoID, o =>
                {
                    o.PreCondition(p => p.UltimoApontamentoID.HasValue);
                    o.MapFrom(x => x.UltimoApontamento.AreaID);
                });
            CreateMap<Tarefa, ResultadoConsultaClassificacaoTarefaViewModel>()
                .ForMember(x => x.TarefaAreaOrigem, y => y.MapFrom(z => z.AreaOrigem.DescricaoComSigla))
                .ForMember(x => x.Area, o =>
                {
                    o.PreCondition(p => p.UltimoApontamentoID.HasValue);
                    o.MapFrom(x => x.UltimoApontamento.Area.DescricaoComSigla);
                })
                .ForMember(x => x.Sprint, o =>
                {
                    o.PreCondition(p => p.UltimaTarefaClassificacaoID.HasValue);
                    o.MapFrom(x => x.UltimaClassificacao.Sprint);
                })
                .ForMember(x => x.UsuarioClassificacao, o =>
                {
                    o.PreCondition(p => p.UltimaTarefaClassificacaoID.HasValue);
                    o.MapFrom(x => x.UltimaClassificacao.UsuarioResponsavel.ToString());
                })
                .ForMember(x => x.TarefaTipoValorID, o =>
                {
                    o.PreCondition(p => p.UltimaTarefaClassificacaoID.HasValue);
                    o.MapFrom(x => x.UltimaClassificacao.TarefaTipoValorID);
                })
                .ForMember(x => x.SituacaoValorID, o =>
                {
                    o.PreCondition(p => p.UltimaTarefaClassificacaoID.HasValue);
                    o.MapFrom(x => x.UltimaClassificacao.SituacaoValorID);
                });
            CreateMap<TarefaClassificacaoViewModel, TarefaClassificacao>()
                .ForMember(x => x.TarefaID, t => t.MapFrom(x => x.ClassificacaoTarefaID))
                .ForMember(x => x.SituacaoValorID, t => t.MapFrom(x => x.SituacaoClassificacaoValorID));
            CreateMap<TarefaAnotacaoViewModel, TarefaAnotacao>()
                .ForMember(x => x.TarefaID,t=>t.MapFrom(x=>x.AnotacaoTarefaID))
                .ForMember(x => x.UsuarioResponsavelID, o =>
                {
                    o.PreCondition(p => p.UsuarioResponsavelAnotacaoID.HasValue);
                    o.MapFrom(x => x.UsuarioResponsavelAnotacaoID);
                });

            CreateMap<Tarefa, ResultadoConsultaAnotacaoTarefaViewModel>()
                .ForMember(x => x.AreaOrigem, y => y.MapFrom(z => z.AreaOrigem != null ? z.AreaOrigem.DescricaoComSigla : string.Empty))
                .ForMember(x => x.Area, y => y.MapFrom(z => z.UltimoApontamento != null ? z.UltimoApontamento.Area.DescricaoComSigla : string.Empty))
                .ForMember(x => x.Versao, y => y.MapFrom(z => z.UltimaAnotacao != null && z.UltimaAnotacao.Versao != null ? z.UltimaAnotacao.Versao.NomeVersao : string.Empty))
                .ForMember(x => x.UsuarioResponsavel, y => y.MapFrom(z => z.UltimaAnotacao != null ? z.UltimaAnotacao.UsuarioResponsavel.ToString() : string.Empty))
                .ForMember(x => x.AmbienteTesteValorID, y => y.MapFrom(z => z.UltimaAnotacao != null ? z.UltimaAnotacao.AmbienteTesteValorID : null))
                .ForMember(x => x.SituacaoValorID, y => y.MapFrom(z => z.UltimaAnotacao != null ? z.UltimaAnotacao.SituacaoValorID : 0));
            CreateMap<Tarefa, ResultadoConsultaTarefaViewModel>()
                .ForMember(x => x.PossuiAnexo, y => y.MapFrom(z => z.PossuiAnexo))
                .ForMember(x => x.TotalDeApntamentos, y => y.MapFrom(z => z.Apontamentos.Count));

        }
    }
}