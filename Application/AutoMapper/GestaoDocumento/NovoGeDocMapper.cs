namespace Application.AutoMapper.GestaoDocumento
{
    using Domain.Logic.Entities.GestaoDocumento;
    using System.Linq;
    using ViewModel.GestaoDocumento.Passo;
    using ViewModel.GestaoDocumento.Passo.NivelAcesso;
    using ViewModel.GestaoDocumento.Passo.PalavraChave;

    public partial class GeDocMapper
    {
        private void NovoGeDocMapper()
        {
            CreateMap<GeDoc, GeDocMenuViewModel>()
                .ForMember(x => x.PassosJaCadastrados, y => y.MapFrom(z => z.Historicos.Where(h => h.GeDocHistoricoID > 0).Select(h => h.AcaoValorID).Distinct()));
            CreateMap<GeDoc, Passo1DadosGeDocViewModel>()
                .ForMember(x => x.Codigo, y => y.MapFrom(z => z.Id));
            CreateMap<Passo1DadosGeDocViewModel, GeDoc>()
                .ForMember(x => x.Id, y => y.MapFrom(z => z.Codigo));
            CreateMap<GeDocNivelAcesso, AdicionarNivelAcessoGeDocViewModel>()
                .ForMember(z => z.Codigo, y =>
                {
                    y.PreCondition(z => z.Documento != null);
                    y.MapFrom(z => z.Documento.Id);
                })
                .ForMember(z => z.Perfil, y =>
                {
                    y.PreCondition(z => z.Perfil != null);
                    y.MapFrom(z => z.Perfil.Nome);
                });
            CreateMap<GeDoc, Passo2NivelAcessoGeDocViewModel>()
                .ForMember(x => x.Codigo, y => y.MapFrom(z => z.Id))
                .ForMember(x => x.Area, y => y.MapFrom(z => z.Area))
                .ForMember(x => x.Servico, y => y.MapFrom(z => z.Servico))
                .ForMember(x => x.Descricao, y => y.MapFrom(z => z.Descricao))
                .ForMember(x => x.Niveis, y => y.MapFrom(z => z.NiveisValidos));
            CreateMap<Passo2NivelAcessoGeDocViewModel, GeDoc>()
                .ForMember(x => x.Id, y => y.MapFrom(z => z.Codigo))
                .ForMember(x => x.Area, y => y.Ignore())
                .ForMember(x => x.Servico, y => y.Ignore())
                .ForMember(x => x.Descricao, y => y.Ignore());
            CreateMap<GeDocPalavra, AdicionarPalavraChaveGeDocViewModel>()
                .ForMember(z => z.Codigo, y =>
                {
                    y.PreCondition(z => z.Documento != null);
                    y.MapFrom(z => z.Documento.Id);
                })
                .ForMember(z => z.Descricao, y =>
                {
                    y.PreCondition(z => z.PalavraChave != null);
                    y.MapFrom(z => z.PalavraChave.Descricao);
                });
            CreateMap<AdicionarPalavraChaveGeDocViewModel, GeDocPalavra>();
            CreateMap<GeDoc, Passo3PalavraChaveGeDocViewModel>()
                .ForMember(x => x.Codigo, y => y.MapFrom(z => z.Id))
                .ForMember(x => x.Palavras, y => y.MapFrom(z => z.PalavrasValidas.ToList()));
            CreateMap<Passo3PalavraChaveGeDocViewModel, GeDoc>()
                .ForMember(x => x.Id, y => y.MapFrom(z => z.Codigo))
                .ForMember(x => x.Area, y => y.Ignore())
                .ForMember(x => x.Servico, y => y.Ignore())
                .ForMember(x => x.Descricao, y => y.Ignore());
        }
    }
}