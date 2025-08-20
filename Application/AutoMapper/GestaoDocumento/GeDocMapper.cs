namespace Application.AutoMapper.GestaoDocumento
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.GestaoDocumento;
    using global::AutoMapper;
    using System.Linq;
    using ViewModel.GestaoDocumento;
    using ViewModel.GestaoDocumento.ConsultaPublica;
    using ViewModel.GestaoDocumento.Manutencao;

    public partial class GeDocMapper : Profile
    {
        public GeDocMapper()
        {
            CreateMap<GeDoc, ProcedimentoOuManualAcessoRapidoViewModel>()
                .ForMember(x => x.Descricao, y => y.MapFrom(z => $"{z.Descricao} - Versão: <strong>{z.Versao}</strong> - Dt. Próx. Revisão: <strong>{z.DataProximaRevisao.DateToStr()}</strong>"))
                .ForMember(x => x.SumarioAnexoVisualizacaoArquivoID, y =>
                {
                    y.PreCondition(z => z.DocumentoVisualizacao != null);
                    y.MapFrom(z => z.DocumentoVisualizacao.ArquivoID);
                })
                .ForMember(x => x.SumarioAnexoVisualizacaoEhPdf, y =>
                {
                    y.PreCondition(z => z.DocumentoVisualizacao != null);
                    y.MapFrom(z => z.DocumentoVisualizacao.EhPdf);
                });
            CreateMap<GeDoc, ResultadoConsultaGeDocViewModel>()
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
                .ForMember(x => x.Palavras, y => y.MapFrom(z => z.PalavrasAtivas.Select(p => p.PalavraChave.Descricao)))
                .ForMember(x => x.UsuariosAcessosRapidosAtivos, y => y.MapFrom(z => z.AcessosRapidosAtivos.Select(p => p.UsuarioID)))
                .ForMember(x => x.UsuariosAcessosRapidosCancelados, y => y.MapFrom(z => z.AcessosRapidos.Where(a => a.SituacaoValorID == ESituacaoGeDocAcessoRapido.CANCELADO).Select(p => p.UsuarioID)))
                .ForMember(x => x.PodeSerAlterado, y => y.MapFrom(z => z.PodeSerAlterado()));

            CreateMap<GeDoc, ResultadoConsultaPublicaGeDocViewModel>()
                .ForMember(x => x.SumarioAnexoVisualizacaoArquivoID, y =>
                {
                    y.PreCondition(z => z.DocumentoVisualizacao != null);
                    y.MapFrom(z => z.DocumentoVisualizacao.ArquivoID);
                })
                .ForMember(x => x.Palavras,
                    y => y.MapFrom(z => z.PalavrasAtivas.Select(p => p.PalavraChave.Descricao).ToList()));


            NovoGeDocMapper();
            VisualizarGeDocMapper();
            RevisarGeDocMapper();
        }
    }
}