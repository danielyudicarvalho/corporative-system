namespace Application.AutoMapper.Diaria
{
    using Domain.Logic.Entities.Diaria;
    using Domain.Logic.Entities.Diaria.Reembolso;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using global::AutoMapper;
    using System.Linq;
    using ViewModel.Diaria.Reembolso;
    using ViewModel.Diaria.Solicitacao.Autorizacao;
    using ViewModel.Diaria.Solicitacao.Visualizar;

    public partial class DiariaMapper
    {
        private void ReembolsoMapper()
        {
            CreateMap<DiariaSolicitacao, SolicitarReembolsoDiariaViewModel>()
                .ForMember(x => x.Codigo, y => y.MapFrom(z => z.Id))
                .ForMember(x => x.Beneficiario, y => y.MapFrom(z => z.PessoaFisica))
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.Protocolo != null);
                    y.MapFrom(z => z.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.Justificativa, y => y.Ignore())
                .ForMember(x => x.Anexos, y => y.Ignore());
            CreateMap<SolicitarReembolsoDiariaViewModel, DiariaReembolso>();
            CreateMap<DiariaReembolso, AnalisarReembolsoDiariaViewModel>()
                .ForMember(x => x.Codigo, y =>
                {
                    y.PreCondition(z => z.Solicitacao != null);
                    y.MapFrom(z => z.Solicitacao.Id);
                })
                .ForMember(x => x.Beneficiario, y =>
                {
                    y.PreCondition(z => z.Solicitacao != null);
                    y.MapFrom(z => z.Solicitacao.PessoaFisica);
                })
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.Solicitacao?.Protocolo != null);
                    y.MapFrom(z => z.Solicitacao.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.NumeroProtocoloReembolsoFormatado, y =>
                {
                    y.PreCondition(z => z.Protocolo != null);
                    y.MapFrom(z => z.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.Reembolso, y => y.MapFrom(z => Mapper.Map<VisualizarDiariaReembolsoViewModel>(z)));
            CreateMap<AnalisarReembolsoDiariaViewModel, DiariaReembolso>()
                .ForMember(x => x.MotivosRejeicao, y =>
                {
                    y.PreCondition(z => z.MotivosID.Any());
                    y.MapFrom(z => z.MotivosID.Select(x => new DiariaMotivo { DiariaMotivoID = x }));
                });
            CreateMap<IndeferirDiariaReembolsoViewModel, DiariaReembolso>();
        }
    }
}