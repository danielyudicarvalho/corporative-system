namespace Application.AutoMapper.Cadastro
{
    using Domain.Logic.Entities.Cadastro;
    using ViewModel.Cadastro.Feriado;
    using ViewModel.Cadastro.Feriado.Manutencao;

    public partial class CadastroMapper
    {
        public void FeriadoMapper()
        {
            CreateMap<FeriadoAno, ResultadoConsultaFeriadoAnoViewModel>();
            CreateMap<InserirFeriadoAnoViewModel, FeriadoAno>()
                .ForMember(x => x.FeriadoID, y => y.MapFrom(z => z.NovoFeriadoID))
                .ForMember(x => x.Ano, y =>
                {
                    y.PreCondition(z => z.Data.HasValue);
                    y.MapFrom(z => z.Data.Value.Year);
                })
                .ForMember(x => x.Mes, y =>
                {
                    y.PreCondition(z => z.Data.HasValue);
                    y.MapFrom(z => z.Data.Value.Month);
                })
                .ForMember(x => x.Dia, y =>
                {
                    y.PreCondition(z => z.Data.HasValue);
                    y.MapFrom(z => z.Data.Value.Day);
                });
        }
    }
}