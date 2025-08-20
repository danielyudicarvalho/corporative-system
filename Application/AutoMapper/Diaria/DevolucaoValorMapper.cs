namespace Application.AutoMapper.Diaria
{
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using Domain.Logic.Entities.Diaria.SolicitacaoDevolucao;
    using ViewModel.Diaria.BloqueioBeneficiario;
    using ViewModel.Diaria.DevolucaoValor;
    using static System.DateTime;

    public partial class DiariaMapper
    {
        private void DevolucaoValorMapper()
        {
            CreateMap<DiariaSolicitacao, SolicitarDevolucaoValorDiariaViewModel>()
                .ForMember(x => x.Codigo, y => y.MapFrom(z => z.Id))
                .ForMember(x => x.Beneficiario, y => y.MapFrom(z => z.PessoaFisica))
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.Protocolo != null);
                    y.MapFrom(z => z.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.Justificativa, y => y.Ignore());
            CreateMap<DiariaSolicitacao, RealizarDevolucaoValorDiariaViewModel>()
                .ForMember(x => x.Codigo, y => y.MapFrom(z => z.Id))
                .ForMember(x => x.Beneficiario, y => y.MapFrom(z => z.PessoaFisica))
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.Protocolo != null);
                    y.MapFrom(z => z.Protocolo.ProtocoloFormatado);
                });
            CreateMap<SolicitarDevolucaoValorDiariaViewModel, DiariaDevolucaoValor>();
            CreateMap<RealizarDevolucaoValorDiariaViewModel, DiariaDevolucaoValorItem>();
            CreateMap<RejeitarDevolucaoValorDiariaViewModel, DiariaDevolucaoValorItem>();
            CreateMap<DiariaSolicitacao, ResultadoConsultaDiariaBloqueioBeneficiarioViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.Protocolo != null);
                    y.MapFrom(z => z.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.PrazoTranscorridoDevolucaoValor, y =>
                {
                    y.PreCondition(z => z.DevolucaoValorValida != null);
                    y.MapFrom(z => $"{Today.Subtract(z.DevolucaoValorValida.DataCadastro).Days} dias");
                });
            //.ForMember(x => x.PrazoTranscorridoPrestacaoConta, y =>
            //{
            //    y.PreCondition(z => z.PrestacaoContaValida != null);
            //    y.MapFrom(z => $"{Today.Subtract(z.PrestacaoContaValida.DataCadastro).Days} dias");
            //});
        }
    }
}