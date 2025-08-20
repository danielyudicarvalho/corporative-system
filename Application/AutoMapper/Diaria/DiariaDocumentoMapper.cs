namespace Application.AutoMapper.Diaria
{
    using System;
    using Application.ViewModel.Diaria.Documento;
    using Domain.Logic.Entities.Diaria.Documento;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    public partial class DiariaMapper
    {
        private void DocumentoMapper()
        {
            CreateMap<DiariaDocumento, AutorizacaoParaPagamentoDiariaViewModel>()
                .ForMember(x => x.Codigo, y => y.MapFrom(z => z.DiariaSolicitacao != null ? z.DiariaSolicitacao.Id : Guid.Empty))
                .ForMember(x => x.TipoBeneficiarioValorID, y => y.MapFrom(z => z.DiariaSolicitacao != null  ? z.DiariaSolicitacao.TipoBeneficiarioValorID: 0))
                .ForMember(x => x.TipoParticipacaoValorID, y => y.MapFrom(z => z.DiariaSolicitacao != null ? z.DiariaSolicitacao.TipoParticipacaoValorID : 0))
                .ForMember(x => x.DiariaSolicitacaoID, y => y.MapFrom(z => z.DiariaSolicitacao != null ? z.DiariaSolicitacao.DiariaSolicitacaoID : 0))
            .ForMember(x => x.Descricao, y => y.MapFrom(z => z.ProcessoAdmDocumento != null  ? z.ProcessoAdmDocumento.Texto : string.Empty))
            .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.DiariaSolicitacao != null &&  z.DiariaSolicitacao.Protocolo != null ? z.DiariaSolicitacao.Protocolo.ProtocoloFormatado : string.Empty))
            .ForMember(x => x.PessoaFisica, y => y.MapFrom(z => z.DiariaSolicitacao != null && z.DiariaSolicitacao.PessoaFisica != null ? z.DiariaSolicitacao.PessoaFisica.ToString() : string.Empty));            
            CreateMap<AutorizacaoParaPagamentoDiariaViewModel, DiariaSolicitacao>();

            CreateMap<DiariaSolicitacao, EmpenhoDiariaViewModel>()
                  .ForMember(x => x.Anexos, y => y.Ignore())
                  .ForMember(x=>x.Codigo,y=>y.MapFrom(e=>e.Id))
                  .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.Protocolo != null ? z.Protocolo.ProtocoloFormatado : string.Empty));
            

        }
    }
}
