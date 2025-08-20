namespace Application.AutoMapper.GestaoDocumento
{
    using Domain.Logic.Entities.GestaoDocumento;
    using System.Linq;
    using ViewModel.GestaoDocumento;

    public partial class GeDocMapper
    {
        private void RevisarGeDocMapper()
        {
            CreateMap<GeDoc, AtualizarOuRevisarGeDocViewModel>()
                .ForMember(x => x.Codigo, y => y.MapFrom(z => z.Id))
                .ForMember(x => x.SumarioAnexoOriginalArquivoID, y =>
                {
                    y.PreCondition(z => z.DocumentoOriginal != null);
                    y.MapFrom(z => z.DocumentoOriginal.ArquivoID);
                })
                .ForMember(x => x.SumarioAnexoVisualizacaoArquivoID, y =>
                {
                    y.PreCondition(z => z.DocumentoVisualizacao != null);
                    y.MapFrom(z => z.DocumentoVisualizacao.ArquivoID);
                })
                .ForMember(x => x.SumarioAnexoVisualizacaoEhPdf, y =>
                {
                    y.PreCondition(z => z.DocumentoVisualizacao != null);
                    y.MapFrom(z => z.DocumentoVisualizacao.EhPdf);
                })
                .ForMember(x => x.Area, y => y.MapFrom(z => z.Area))
                .ForMember(x => x.Servico, y => y.MapFrom(z => z.Servico))
                .ForMember(x => x.Descricao, y => y.MapFrom(z => z.Descricao))
                .ForMember(x => x.Palavras, y => y.MapFrom(z => z.PalavrasValidas.ToList()));
            CreateMap<AtualizarOuRevisarGeDocViewModel, GeDoc>()
                .ForMember(x => x.Id, y => y.MapFrom(z => z.Codigo))
                .ForMember(x => x.Area, y => y.Ignore())
                .ForMember(x => x.Servico, y => y.Ignore());
        }
    }
}