namespace Application.AutoMapper.GestaoDocumento
{
    using Domain.Logic.Entities.GestaoDocumento;
    using ViewModel.GestaoDocumento.Visualizar;

    public partial class GeDocMapper
    {
        private void VisualizarGeDocMapper()
        {
            CreateMap<GeDoc, VisualizarGeDocViewModel>()
                .ForMember(x => x.IdDocumentoSubstituto, y =>
                {
                    y.PreCondition(z => z.DocumentoSubstituto != null);
                    y.MapFrom(z => z.DocumentoSubstituto.Id);
                })
                .ForMember(x => x.IdDocumentoSubstituido, y =>
                {
                    y.PreCondition(z => z.DocumentoSubstituido != null);
                    y.MapFrom(z => z.DocumentoSubstituido.Id);
                })
                .ForMember(x => x.PodeRevisarDocumento, y => y.MapFrom(z => z.PodeRevisarDocumento()))
                .ForMember(x => x.PodeAtualizarDocumento, y => y.MapFrom(z => z.PodeAtualizarDocumento()))
                .ForMember(x => x.PodeAlterarPalavraChaveOuNivelAcesso, y => y.MapFrom(z => z.PodeAlterarPalavraChaveOuNivelAcesso()));
            CreateMap<GeDocHistorico, VisualizarGeDocHistoricoViewModel>()
                .ForMember(x => x.HistoricoPodeSerDetalhado, y => y.MapFrom(z => z.HistoricoPodeSerDetalhado()));
            CreateMap<GeDocNivelAcesso, VisualizarGeDocNivelAcessoViewModel>()
                .ForMember(x => x.Perfil, y =>
                {
                    y.PreCondition(z => z.Perfil != null);
                    y.MapFrom(z => z.Perfil.Nome);
                });
            CreateMap<GeDocPalavra, VisualizarGeDocPalavraViewModel>();
        }
    }
}