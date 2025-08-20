namespace Application.AutoMapper.Diaria
{
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Diaria.AlcadaAprovacao;
    using ViewModel.Diaria.AlcadaAprovacao.EditarInserir;
    using ViewModel.Diaria.AlcadaAprovacao.Manutencao;
    using ViewModel.Diaria.AlcadaAprovacao.Visualizar;

    public partial class DiariaMapper
    {
        private void AlcadaAprovacaoMapper()
        {
            CreateMap<DiariaAlcadaAprovacao, ResultadoConsultaDiariaAlcadaAprovacaoViewModel>();
            CreateMap<EditarInserirDiariaAlcadaAprovacaoAprovadorViewModel, DiariaAlcadaAprovacaoAprovador>()
                .ForMember(x => x.Area, y => y.MapFrom(z => (Area)null))
                .ForMember(x => x.Cargo, y => y.MapFrom(z => (Cargo)null));
            CreateMap<DiariaAlcadaAprovacaoAprovador, EditarInserirDiariaAlcadaAprovacaoAprovadorViewModel>();
            CreateMap<DiariaAlcadaAprovacao, EditarInserirDiariaAlcadaAprovacaoViewModel>()
                .ForMember(x => x.Aprovadores, y => y.MapFrom(z => z.AprovadoresAtivos));
            CreateMap<EditarInserirDiariaAlcadaAprovacaoViewModel, DiariaAlcadaAprovacao>();
            CreateMap<DiariaAlcadaAprovacao, VisualizarDiariaAlcadaAprovacaoViewModel>()
                .ForMember(x => x.PodeSerEditada, y => y.MapFrom(z => z.PodeSerEditada()))
                .ForMember(x => x.PodeSerCancelada, y => y.MapFrom(z => z.PodeSerCancelada()))
                .ForMember(x => x.PodeSerAtivada, y => y.MapFrom(z => z.PodeSerAtivada()));
            CreateMap<DiariaAlcadaAprovacaoAprovador, VisualizarDiariaAlcadaAprovacaoAprovadorViewModel>();
        }
    }
}