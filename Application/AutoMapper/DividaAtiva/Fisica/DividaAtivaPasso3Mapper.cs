namespace Application.AutoMapper.DividaAtiva
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva;
    using ViewModel.DividaAtiva.Administrativa;
    using static System.DateTime;

    public partial class DividaAtivaMapper
    {
        public void MapearPasso3()
        {
            CreateMap<DividaAtiva, DividaAtivaFisicaPasso3ViewModel>()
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
                .ForMember(x => x.FoiGeradaCartaCobranca, y => y.MapFrom(z => z.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)))
                .ForMember(x => x.Valor, y =>
                {
                    y.PreCondition(z => z.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança));
                    y.MapFrom(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).Valor);
                })
                .ForMember(x => x.NumeroAR, y =>
                {
                    y.PreCondition(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)?.CartaCobranca != null);
                    y.MapFrom(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.NumeroAR);
                })
                .ForMember(x => x.DataPostagemAR, y =>
                {
                    y.PreCondition(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)?.CartaCobranca != null);
                    y.MapFrom(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.DataPostagemAR);
                })
                .ForMember(x => x.DataRecebimentoAR, y =>
                {
                    y.PreCondition(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)?.CartaCobranca != null);
                    y.MapFrom(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.DataRecebimentoAR);
                })
                .ForMember(x => x.DataEmissao, y =>
                {
                    y.PreCondition(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)?.CartaCobranca != null);
                    y.MapFrom(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.DataEmissao);
                })
                .ForMember(x => x.DataVencimento, y =>
                {
                    y.PreCondition(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)?.CartaCobranca != null);
                    y.MapFrom(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.DataVencimento);
                });
            CreateMap<DividaAtivaFisicaPasso3ViewModel, DividaAtivaCartaCobranca>()
                .ForMember(t => t.NumeroAR, y =>
                {
                    y.PreCondition(z => z.FoiGeradaCartaCobranca && !string.IsNullOrWhiteSpace(z.NumeroAR));
                    y.MapFrom(z => z.NumeroAR.RemoveMascara().RemoveEspacoVazio());
                })
                .ForMember(t => t.DataPostagemAR, y =>
                {
                    y.PreCondition(z => z.FoiGeradaCartaCobranca && z.DataPostagemAR.HasValue);
                    y.MapFrom(z => z.DataPostagemAR);
                })
                .ForMember(t => t.DataRecebimentoAR, y =>
                {
                    y.PreCondition(z => z.FoiGeradaCartaCobranca && z.DataRecebimentoAR.HasValue);
                    y.MapFrom(z => z.DataRecebimentoAR);
                })
                .ForMember(t => t.DataVencimento, y =>
                {
                    y.PreCondition(z => z.FoiGeradaCartaCobranca);
                    y.MapFrom(z => z.DataVencimento ?? MinValue);
                });
        }
    }
}