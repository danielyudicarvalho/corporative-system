namespace Application.AutoMapper.DividaAtiva
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using Domain.Logic.Entities.Poco.DividaAtiva;
    using Domain.Logic.Entities.Poco.DividaAtiva.TermoConfissao;
    using global::AutoMapper;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.DividaAtiva.TermoConfissao;
    using ViewModel.DividaAtiva.TermoConfissao.Manutencao;
    using ViewModel.DividaAtiva.TermoConfissao.Novo;
    using ViewModel.DividaAtiva.Visualizar;
    using Application.ViewModel.DividaAtiva.Administrativa.TermoConfissao;

    public partial class DividaAtivaMapper
    {
        public void MapearTermoConfissao()
        {
            //CreateMap<DividaAtiva, ResultadoConsultaDividaAtivaTermoConfissaoProcessoViewModel>()
            //    .ForMember(x => x.NumeroProtocoloFormatado, y =>
            //    {
            //        y.PreCondition(z => z.ProcessoAdministrativo != null);
            //        y.MapFrom(z => z.ProcessoAdministrativo.NumeroProtocoloFormatado);
            //    })
            //    .ForMember(x => x.SituacaoPagamentoValorID, y =>
            //    {
            //        y.PreCondition(z => z.DividaAtivaCobrancaValida?.SituacaoPagamentoValorID != null);
            //        y.MapFrom(z => z.DividaAtivaCobrancaValida.SituacaoPagamentoValorID);
            //    });
            CreateMap<DividaAtivaTermoConfissao, ResultadoConsultaDividaAtivaTermoConfissaoViewModel>()
                .ForMember(x => x.Processos, y =>
                {
                    y.PreCondition(z => z.Pagamentos.Any(p => p.ControlesDePagamentos.Any(c => c.Cobranca?.FaseValorID == EFaseDividaAtiva.Administrativa)));
                    //y.MapFrom(z => Mapper.Map<List<ResultadoConsultaDividaAtivaTermoConfissaoProcessoViewModel>>(z.Pagamentos.Last(x=>x.DividaAtivaTermoConfissaoID == z.DividaAtivaTermoConfissaoID).ControlesDePagamentos.Where(c => c.Cobranca.FaseValorID == EFaseDividaAtiva.Administrativa).Select(c => c.Cobranca.Dividas.First())));

                    y.MapFrom(z => z.Pagamentos.Last().ControlesDePagamentos
                        .Where(c => c.Cobranca.FaseValorID == EFaseDividaAtiva.Administrativa).Select(c =>
                            new ResultadoConsultaDividaAtivaTermoConfissaoProcessoViewModel
                            {
                                NumeroProtocoloFormatado = c.Cobranca.Dividas.First().ProcessoAdministrativo
                                    .NumeroProtocoloFormatado,
                                SituacaoPagamentoValorID = c.Cobranca.SituacaoPagamentoValorID

                            }));

                })
                .ForMember(x => x.ExecucaoFiscal, y =>
                {
                    y.PreCondition(z => z.Pagamentos.Any(p => p.ControlesDePagamentos.Any(c => c.Cobranca?.ExecucaoFiscal != null)));
                    y.MapFrom(z => z.Pagamentos.Last().ControlesDePagamentos.First().Cobranca.ExecucaoFiscal);
                });
            CreateMap<DividaAtivaTermoConfissaoParcelaNovoViewModel, GerarDividaAtivaTermoConfissaoParcelaPoco>();
            CreateMap<DividaAtivaTermoConfissaoNovoViewModel, GerarDividaAtivaTermoConfissaoPoco>()
                .ForMember(x => x.NumeroProtocolo, y => y.MapFrom(z => z.NumeroTermoConfissao.RemoveMascara()))
                .ForMember(x => x.ValorTermoConfissao, y => y.MapFrom(z => z.ValorTermoConfissao.StrToDecimalNull()));
            CreateMap<DividaAtivaTermoConfissao, DividaAtivaTermoConfissaoNovoViewModel>()
                .ForMember(x => x.Parcelas, y =>
                {
                    y.PreCondition(z => z.Parcelas.Any());
                    y.MapFrom(z => Mapper.Map<List<VisualizarDividaAtivaTermoConfissaoParcelaViewModel>>(z.Parcelas));
                });
            CreateMap<DividaAtivaTermoConfissao, SolicitarAssinaturaDividaAtivaTermoConfissaoViewModel>()
                .ForMember(x => x.ProprioDevedorVaiAssinar, y =>
                {
                    y.PreCondition(z =>  z.CpfCnpjInteressado.ValidarCPF() && (z.UsuarioDevedorID.HasValue || z.UsuarioRepresentanteLegalID.HasValue));
                    y.MapFrom(z => z.UsuarioDevedorID.HasValue ? EBoleano.SIM : EBoleano.NÃO);
                })
                .ForMember(x => x.DevedorEhEmpresa, y => y.MapFrom(z => z.PessoaInteressado is PessoaJuridica));
            CreateMap<SolicitarAssinaturaDividaAtivaTermoConfissaoViewModel, SolicitarAssinaturaDividaAtivaTermoConfissaoPoco>()
                .ForMember(x => x.ProprioDevedorVaiAssinar, y => y.MapFrom(z => z.ProprioDevedorVaiAssinar == EBoleano.SIM));


            CreateMap<DividaAtivaTermoConfissaoParcela, ParcelaEmAbertoTermoConfissaoViewModel>()
                .ForMember(x => x.NumeroParcela, y => y.MapFrom(z => z.Numero));


            CreateMap<DividaAtivaTermoConfissao, GerarProcessoDividaAtivaTermoConfissaoViewModel>()
                .ForMember(x => x.ParcelasEmAberto, y =>
                {
                    y.PreCondition(z => z.ParcelasAtivas.Any());
                    y.MapFrom(z => z.ParcelasAtivas.Where(x=>!x.ParcelaEstaPaga));
                })
                .ForMember(x => x.NumeroTermo, y => y.MapFrom(z => z.Numero))
                .ForMember(x => x.Nome, y => y.MapFrom(z => z.NomeInteressado))
                .ForMember(x => x.CpfCnpj, y => y.MapFrom(z => z.CpfCnpjInteressado));


            CreateMap<DividaAtivaTermoConfissao, GerarBoletoUnificadoTermoConfissaoViewModel>()
               .ForMember(x => x.ParcelasEmAberto, y =>
               {
                   y.PreCondition(z => z.ParcelasAtivas.Any());
                   y.MapFrom(z => z.ObterParcelasAtivasSemPagamento());
               })
               .ForMember(x => x.NumeroTermo, y => y.MapFrom(z => z.Numero))
               .ForMember(x => x.NomeInteressado, y => y.MapFrom(z => z.NomeInteressado))
               .ForMember(x => x.CpfCnpjInteressado, y => y.MapFrom(z => z.CpfCnpjInteressado));
        }
    }
}