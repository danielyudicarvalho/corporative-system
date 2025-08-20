namespace Application.AutoMapper.DividaAtiva
{
    using Commons.Util;
    using Domain.Logic.Entities.DividaAtiva;
    using global::AutoMapper;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.DividaAtiva.Administrativa;
    using ViewModel.Financeiro.Boleto;

    public partial class DividaAtivaMapper
    {
        public void MapearPasso7()
        {
            CreateMap<DividaAtiva, DividaAtivaFisicaPasso7ViewModel>()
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
                .ForMember(x => x.EstaEmPagamento, y => y.MapFrom(z => z.ObterUltimoPagamentoAtivo() != null))
                .ForMember(p => p.TipoCobranca, o =>
                {
                    o.PreCondition(x => x.ObterUltimoPagamentoAtivo() != null);
                    o.MapFrom(x => x.ObterUltimoPagamentoAtivo().Cobranca.TipoCobrancaValorID);
                })
                .ForMember(p => p.Boleto, o =>
                {
                    o.PreCondition(x => x.ObterUltimoPagamentoAtivo() != null);
                    o.MapFrom(x => Mapper.Map<VisualizarBoletoViewModel>(x.ObterUltimoPagamentoAtivo().Pagamento.Titulo.Guias.Last().Boleto));
                })
                .ForMember(x => x.Tipos, y =>
                {
                    y.PreCondition(z => z.CobrancasAtivas.Any());
                    y.MapFrom(z => z.CobrancasAtivas.Select(c => new SelectListItem { Text = c.TipoCobrancaValorID.Descricao(), Value = ((int)c.TipoCobrancaValorID).ToString() }));
                });
        }
    }
}