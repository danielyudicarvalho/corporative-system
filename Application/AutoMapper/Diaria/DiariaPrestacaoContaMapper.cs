namespace Application.AutoMapper.Diaria
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Diaria;
    using Domain.Logic.Entities.Diaria.PrestacaoConta;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using System.Linq;
    using ViewModel.Diaria.PrestacaoConta;
    using Application.ViewModel.Diaria.PrestacaoConta.Conferencia;

    public partial class DiariaMapper
    {
        private void PrestacaoContaMapper()
        {
            CreateMap<DiariaSolicitacao, AnalisarPrestacaoContaDiariaViewModel>()
                .ForMember(x => x.Codigo, y => y.MapFrom(z => z.Id))
                .ForMember(x => x.Beneficiario, y => y.MapFrom(z => z.PessoaFisica))
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.Protocolo != null);
                    y.MapFrom(z => z.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.Justificativa, y => y.Ignore());
            CreateMap<AnalisarPrestacaoContaDiariaViewModel, DiariaPrestacaoContaAnalise>()
                .ForMember(x => x.PossuiComprovanteDevolucaoValor, y => y.MapFrom(z => z.PossuiComprovanteDevolucaoValor == EBoleano.SIM))
                .ForMember(x => x.Motivos, y => y.MapFrom(z => z.MotivosID.Select(x => new DiariaMotivo { DiariaMotivoID = x })));
            CreateMap<DiariaSolicitacaoRoteiro, DiariaPrestacaoContaItemViewModel>()
                .ForMember(x => x.Anexos, t => t.Ignore())
                .ForMember(x => x.Roteiro, y => y.MapFrom(z => z.ToString()));
            CreateMap<DiariaSolicitacao, InserirDiariaPrestacaoContaViewModel>()
                .ForMember(x => x.Beneficiario, y => y.MapFrom(z => z.PessoaFisica))
                .ForMember(x => x.Itens, y => y.MapFrom(z => z.RoteirosAtivos))
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.Protocolo != null);
                    y.MapFrom(z => z.Protocolo.ProtocoloFormatado);
                });
            CreateMap<DiariaPrestacaoContaItemViewModel, DiariaPrestacaoContaItem>()
                .ForMember(x => x.Placa, y =>
                {
                    y.PreCondition(z => z.Placa != null);
                    y.MapFrom(z => z.Placa.ToUpper().RemoveMascara());
                })
                .ForMember(x=>x.Roteiro,x=>x.Ignore());
            CreateMap<InserirDiariaPrestacaoContaViewModel, DiariaPrestacaoConta>()
                .ForMember(x => x.Anexos, y =>
                {
                    y.PreCondition(z => z.AnexosPrestacao.Any());
                    y.MapFrom(z => z.AnexosPrestacao);
                });
            CreateMap<Anexo, AnexoPrestacaoContaViewModel>();
            CreateMap<AnexoPrestacaoContaViewModel, Anexo>()
                .ForMember(x => x.ArquivoID, x => x.Ignore());


            CreateMap<DiariaSolicitacao, ResultadoConsultaConferirPrestacaoContaDiariaViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(x => x.ProtocoloID.HasValue && x.Protocolo != null);
                    y.MapFrom(z => z.Protocolo.ProtocoloFormatado);
                });
        }
    }
}