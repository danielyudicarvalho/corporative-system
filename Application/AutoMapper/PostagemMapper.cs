using Application.ViewModel.Financeiro.Boleto.ConsultaPublica;
using Application.ViewModel.Postagem.DiarioOficial;
using Application.ViewModel.Postagem.DiarioOficial.Visualizar;
using AutoMapper;
using Domain.Logic.Entities.Fiscalizacao.Auto;
using Domain.Logic.Entities.Postagem;

namespace Application.AutoMapper
{
    public class PostagemMapper : Profile
    {
        public PostagemMapper()
        {
            CreateMap<InserirPublicacaoDiarioOficialViewModel, PublicacaoDiarioOficial>();
            CreateMap<PublicacaoDiarioOficial, ResultadoConsultaPublicaBoletoViewModel>();

            CreateMap<PublicacaoDiarioOficial, VisualizarPublicacaoDiarioOficialViewModel>()
                .ForMember(x => x.ArquivoID, v => v.MapFrom(a => a.SumarioAnexo.ArquivoID));

            CreateMap<PublicacaoDiarioOficial, VisualizarSimplificadoPublicacaoDiarioOficialViewModel>()
                .ForMember(x => x.ArquivoID, v => v.MapFrom(a => a.SumarioAnexo.ArquivoID));

            CreateMap<AutoInfracao, VisualizarAIPublicacaoDiarioOficialViewModel>()                
                .ForMember(x=>x.NumeroProtocoloAI, v=>v.MapFrom(a=>a.Protocolo.ProtocoloFormatado));

            CreateMap<PublicacaoDiarioOficial, VincularAIPublicacaoDiarioOficialViewModel>();
        }
    }
}
