namespace Application.AutoMapper.DividaAtiva
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva;
    using ViewModel.DividaAtiva.Administrativa;
    using static System.DateTime;

    public partial class DividaAtivaMapper
    {
        public void MapearPasso4()
        {
            CreateMap<DividaAtiva, DividaAtivaFisicaPasso4ViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.ProcessoAdministrativo != null);
                    y.MapFrom(z => z.ProcessoAdministrativo.NumeroProtocoloFormatado);
                })
                .ForMember(x => x.CpfCnpj, y =>
                {
                    y.PreCondition(z => z.ObterInteressado() != null);
                    y.MapFrom(z => z.ObterInteressado().CpfCnpj);
                })
                .ForMember(x => x.Nome, y =>
                {
                    y.PreCondition(z => z.ObterInteressado() != null);
                    y.MapFrom(z => z.ObterInteressado().Nome);
                })
                .ForMember(p => p.TipoPessoaValorID, o =>
                {
                    o.PreCondition(x => x.ObterInteressado() != null);
                    o.MapFrom(x => x.ObterInteressado().TipoPessoa);
                })
                .ForMember(x => x.FoiGeradaCDA, y => y.MapFrom(z => z.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA)))
                .ForMember(x => x.Numero, y =>
                {
                    y.PreCondition(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA)?.CertidaoDividaAtiva != null);
                    y.MapFrom(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA).CertidaoDividaAtiva.Numero);
                })
                .ForMember(x => x.DataEmissao, y =>
                {
                    y.PreCondition(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA)?.CertidaoDividaAtiva != null);
                    y.MapFrom(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA).CertidaoDividaAtiva.DataEmissao);
                })
                .ForMember(x => x.Valor, y =>
                {
                    y.PreCondition(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA)?.CertidaoDividaAtiva != null);
                    y.MapFrom(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA).Valor);
                });
            CreateMap<DividaAtivaFisicaPasso4ViewModel, DividaAtivaCertidao>()
                .ForMember(t => t.Numero, y =>
                {
                    y.PreCondition(z => z.FoiGeradaCDA);
                    y.MapFrom(z => z.Numero.RemoveMascara());
                })
                .ForMember(t => t.DataEmissao, y =>
                {
                    y.PreCondition(z => z.FoiGeradaCDA);
                    y.MapFrom(z => z.DataEmissao ?? MinValue);
                });
        }
    }
}