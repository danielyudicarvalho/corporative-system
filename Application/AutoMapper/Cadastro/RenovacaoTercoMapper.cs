namespace Application.AutoMapper.Cadastro
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using System.Linq;
    using ViewModel.Cadastro.RenovacaoTerco.Calendario;
    using ViewModel.Cadastro.RenovacaoTerco.EntidadeClasse;
    using ViewModel.Cadastro.RenovacaoTerco.OpcaoProfissionalRenovacaoTerco;

    public partial class CadastroMapper
    {
        public void MapearRenovacaoTerco()
        {
            CreateMap<CalendarioRenovacaoTerco, CalendarioRenovacaoTercoViewModel>();
            CreateMap<CalendarioRenovacaoTercoViewModel, CalendarioRenovacaoTerco>();
            CreateMap<PesquisaCalendarioRenovacaoTercoViewModel, CalendarioRenovacaoTerco>();
            CreateMap<CalendarioRenovacaoTerco, EntidadeClasseCalendarioRenovacaoTercoViewModel>();
            CreateMap<OpcaoProfissionalRenovacaoTerco, OpcaoProfissionalRenovacaoTercoViewModel>()
                .ForMember(x => x.OptarPelaEntidadeClasse, y => y.MapFrom(z => !z.NaoOptouValorID.HasValue))
                .ForMember(x => x.OptarPeloTitulo, y => y.MapFrom(z => !z.NaoOptouValorID.HasValue))
                .ForMember(x => x.DataLimiteQuitacaoAnuidade, y =>
                {
                    y.PreCondition(z => z.Calendario != null);
                    y.MapFrom(z => z.Calendario.DataLimiteQuitacaoAnuidade);
                })
                .ForMember(x => x.DataFim, y =>
                {
                    y.PreCondition(z => z.Calendario != null);
                    y.MapFrom(z => z.Calendario.DataFim);
                })
                .ForMember(x => x.TipoOpcaoValorID, y =>
                {
                    y.PreCondition(z => z.Calendario != null);
                    y.MapFrom(z => z.Calendario.TipoOpcaoValorID);
                })
                .ForMember(x => x.ExercicioQuitacaoAnuidade, y =>
                {
                    y.PreCondition(z => z.Calendario != null);
                    y.MapFrom(z => z.Calendario.ExercicioQuitacaoAnuidade);
                });
            CreateMap<OpcaoProfissionalRenovacaoTercoViewModel, OpcaoProfissionalRenovacaoTerco>()
                .ForMember(x => x.NaoOptouValorID, y =>
                {
                    y.PreCondition(z => !z.OptarPelaEntidadeClasse);
                    y.MapFrom(z => ETipoNaoOptouRenovacaoTerco.Entidade_de_Classe);
                });
            CreateMap<OpcaoProfissionalRenovacaoTerco, VisualizarOpcaoProfissionalRenovacaoTercoRealizadaViewModel>();
            CreateMap<EntidadeClasseCalendarioRenovacaoTerco, VisualizarEntidadeClasseCalendarioRenovacaoTercoViewModel>();
            CreateMap<ProfissionalTituloRenovacaoTerco, VisualizarProfissionalTituloRenovacaoTercoViewModel>()
                .ForMember(x => x.TituloProfissional, y =>
                {
                    y.PreCondition(z => z.TituloProfissional != null && z.ProfissionalSistema != null);
                    y.MapFrom(z => z.TituloProfissional.ObterDescricaoTitulo(z.ProfissionalSistema.TipoSexoID));
                })
                .ForMember(x => x.NomeProfissional, y =>
                {
                    y.PreCondition(z => z.ProfissionalSistema != null);
                    y.MapFrom(z => z.ProfissionalSistema.Nome);
                });
            CreateMap<CalendarioRenovacaoTerco, VisualizarCalendarioRenovacaoTercoViewModel>()
                .ForMember(x => x.Titulos, y =>
                {
                    y.PreCondition(z => z.TipoOpcaoValorID == ETipoRenovacaoTerco.OPÇÃO_DO_TÍTULO && z.Titulos.Any());
                    y.MapFrom(z => z.Titulos);
                })
                .ForMember(x => x.EntidadesDeClasseAtivas, y =>
                {
                    y.PreCondition(z => z.TipoOpcaoValorID == ETipoRenovacaoTerco.OPÇÃO_DA_ENTIDADE_DE_CLASSE && z.EntidadesDeClasseAtivas.Any());
                    y.MapFrom(z => z.EntidadesDeClasseAtivas);
                })
                .ForMember(x => x.EntidadesDeClasseCanceladas, y =>
                {
                    y.PreCondition(z => z.TipoOpcaoValorID == ETipoRenovacaoTerco.OPÇÃO_DA_ENTIDADE_DE_CLASSE && z.EntidadesDeClasseCanceladas.Any());
                    y.MapFrom(z => z.EntidadesDeClasseCanceladas);
                });
        }
    }
}