namespace Application.AutoMapper.DividaAtiva
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva;
    using System.Linq;
    using ViewModel.DividaAtiva.Administrativa;
    using static System.DateTime;

    public partial class DividaAtivaMapper
    {
        public void MapearPasso5()
        {
            CreateMap<DividaAtiva, DividaAtivaFisicaPasso5ViewModel>()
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
                .ForMember(x => x.FoiEnviadoAoCadin, y => y.MapFrom(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN) != null))
                .ForMember(x => x.DataEnvio, y =>
                {
                    y.PreCondition(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN)?.CADIN != null);
                    y.MapFrom(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.DataEnvio);
                })
                .ForMember(x => x.NumeroAR, y =>
                {
                    y.PreCondition(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN)?.CADIN != null);
                    y.MapFrom(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.NumeroAR);
                })
                .ForMember(x => x.DataPostagemAR, y =>
                {
                    y.PreCondition(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN)?.CADIN != null);
                    y.MapFrom(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.DataPostagemAR);
                })
                .ForMember(x => x.DataRecebimentoAR, y =>
                {
                    y.PreCondition(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN)?.CADIN != null);
                    y.MapFrom(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.DataRecebimentoAR);
                })
                .ForMember(x => x.DataInclusao, y =>
                {
                    y.PreCondition(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN)?.CADIN != null && z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.Historicos.Any(h => h.TipoDataValorID == ETipoDataCADIN.Inclusão));
                    y.MapFrom(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.Historicos.Last(h => h.TipoDataValorID == ETipoDataCADIN.Inclusão).Data);
                })
                .ForMember(x => x.DataSuspensao, y =>
                {
                    y.PreCondition(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN)?.CADIN != null && z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.Historicos.Any(h => h.TipoDataValorID == ETipoDataCADIN.Suspensão));
                    y.MapFrom(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.Historicos.Last(h => h.TipoDataValorID == ETipoDataCADIN.Suspensão).Data);
                })
                .ForMember(x => x.DataReativacao, y =>
                {
                    y.PreCondition(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN)?.CADIN != null && z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.Historicos.Any(h => h.TipoDataValorID == ETipoDataCADIN.Reativação));
                    y.MapFrom(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.Historicos.Last(h => h.TipoDataValorID == ETipoDataCADIN.Reativação).Data);
                })
                .ForMember(x => x.DataExclusao, y =>
                {
                    y.PreCondition(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN)?.CADIN != null && z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.Historicos.Any(h => h.TipoDataValorID == ETipoDataCADIN.Exclusão));
                    y.MapFrom(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN.Historicos.Last(h => h.TipoDataValorID == ETipoDataCADIN.Exclusão).Data);
                });
            CreateMap<DividaAtivaFisicaPasso5ViewModel, DividaAtivaCADIN>()
                .ForMember(p => p.NumeroAR, o =>
                {
                    o.PreCondition(x => x.FoiEnviadoAoCadin && x.NumeroAR != null);
                    o.MapFrom(x => x.NumeroAR.RemoveMascara().RemoveEspacoVazio());
                })
                .ForMember(t => t.DataPostagemAR, y =>
                {
                    y.PreCondition(z => z.FoiEnviadoAoCadin && z.DataPostagemAR.HasValue);
                    y.MapFrom(z => z.DataPostagemAR);
                })
                .ForMember(t => t.DataRecebimentoAR, y =>
                {
                    y.PreCondition(z => z.FoiEnviadoAoCadin && z.DataRecebimentoAR.HasValue);
                    y.MapFrom(z => z.DataRecebimentoAR);
                })
                .ForMember(p => p.DataEnvio, o =>
                {
                    o.PreCondition(x => x.FoiEnviadoAoCadin);
                    o.MapFrom(x => x.DataEnvio ?? MinValue);
                });
        }
    }
}