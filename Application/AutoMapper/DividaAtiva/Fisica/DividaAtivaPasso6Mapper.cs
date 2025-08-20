namespace Application.AutoMapper.DividaAtiva
{
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva;
    using ViewModel.DividaAtiva.Administrativa;

    public partial class DividaAtivaMapper
    {
        public void MapearPasso6()
        {
            CreateMap<DividaAtiva, DividaAtivaFisicaPasso6ViewModel>()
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
                .ForMember(x => x.FoiEnviadoParaProtesto, y => y.MapFrom(z => z.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Protesto)))
                .ForMember(x => x.DataEnvio, y =>
                {
                    y.PreCondition(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Protesto)?.CertidaoDividaAtiva != null);
                    y.MapFrom(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Protesto).CertidaoDividaAtiva.DataEnvioProtesto);
                })
                .ForMember(x => x.CartorioID, y =>
                {
                    y.PreCondition(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Protesto)?.CertidaoDividaAtiva != null);
                    y.MapFrom(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Protesto).CertidaoDividaAtiva.CartorioID);
                })
                .ForMember(x => x.DataProtesto, y =>
                {
                    y.PreCondition(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Protesto)?.CertidaoDividaAtiva != null);
                    y.MapFrom(z => z.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Protesto).CertidaoDividaAtiva.DataProtesto);
                });
        }
    }
}