namespace Application.AutoMapper
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Poco.RecuperacaoCredito;
    using Domain.Logic.Entities.RecuperacaoCredito;
    using global::AutoMapper;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.RecuperacaoCredito;
    using ViewModel.RecuperacaoCredito.Manutencao;
    using ViewModel.RecuperacaoCredito.Passo1;
    using ViewModel.RecuperacaoCredito.Passo2;
    using ViewModel.RecuperacaoCredito.Passo3;
    using ViewModel.RecuperacaoCredito.Passo4;
    using ViewModel.RecuperacaoCredito.Passo5;
    using ViewModel.RecuperacaoCredito.Visualizar;
    using Application.ViewModel.DividaAtiva.Administrativa.RecuperacaoCredito;
    using static System.DateTime;

    public class RecuperacaoCreditoMapper : Profile
    {
        public RecuperacaoCreditoMapper()
        {
            CreateMap<RecuperacaoCredito, RecuperacaoCreditoMenuViewModel>();
            CreateMap<RecuperacaoCredito, RecuperacaoCreditoPasso2ViewModel>()
                .ForMember(x => x.DataLimiteDebito, y => y.MapFrom(z => z.Calendario != null ? z.Calendario.DataLimiteDebito : MinValue))
                .ForMember(x => x.DividasAtivas, y => y.MapFrom(z => z.DividasAtivasValidas))
                .ForMember(x => x.Anuidades, y => y.MapFrom(z => z.AnuidadesAtivas));
            CreateMap<RecuperacaoCreditoPasso3ViewModel, RecuperacaoCredito>()
                .ForMember(x => x.TotalParcelas, y => y.MapFrom(z => z.QuantidadeParcelas));
            CreateMap<RecuperacaoCredito, RecuperacaoCreditoPasso3ViewModel>()
                .ForMember(x => x.NomePenalidade, y => y.MapFrom(z => z.ProcessoAIPenalidade != null ? z.ProcessoAIPenalidade.Nome : string.Empty))
                .ForMember(x => x.QuantidadeMaximaParcelamento, y => y.MapFrom(z => z.Calendario != null ? z.Calendario.QuantidadeMaximaParcelas : 0))
                .ForMember(x => x.Parcelas, y => y.MapFrom(z => z.Titulo != null ? z.Titulo.Guias.GroupBy(g => g.NumeroParcela).Select(g => new RecuperacaoCreditoPasso3ParcelaViewModel
                {
                    Numero = g.Key,
                    DataVencimento = g.First().DataVencimento,
                    Valor = z.TipoDividaRecuperacaoCreditoValorID == ETipoDividaRecuperacaoCredito.Anuidade ? g.Sum(x => x.Valor) : g.Where(x => !x.AcrescimoDecrescimoID.HasValue).Select(x => x.Valor).DefaultIfEmpty(0).Sum(),
                    ValorJurosMora = z.TipoDividaRecuperacaoCreditoValorID == ETipoDividaRecuperacaoCredito.Anuidade ? 0 : g.Where(x => x.AcrescimoDecrescimoID.HasValue).Select(x => x.Valor - (x.ValorDesconto ?? 0)).DefaultIfEmpty(0).Sum()
                }) : new List<RecuperacaoCreditoPasso3ParcelaViewModel>()))
                .ForMember(x => x.DividasAtivas, y => y.MapFrom(z => z.DividasAtivasValidas))
                .ForMember(x => x.Anuidades, y => y.MapFrom(z => z.AnuidadesAtivas));
            CreateMap<RecuperacaoCreditoPasso2ViewModel, RecuperacaoCredito>();
            CreateMap<RecuperacaoCreditoDividaAtivaPasso2ViewModel, RecuperacaoCreditoDividaAtiva>();
            CreateMap<RecuperacaoCreditoDividaAtiva, RecuperacaoCreditoDividaAtivaPasso2ViewModel>();
            CreateMap<RecuperacaoCreditoAnuidadePasso2ViewModel, RecuperacaoCreditoAnuidade>();
            CreateMap<RecuperacaoCreditoAnuidade, RecuperacaoCreditoAnuidadePasso2ViewModel>()
                .ForMember(x => x.Ano, y => y.MapFrom(z => z.AnuidadeProfissional != null ? z.AnuidadeProfissional.Ano : z.AnuidadeEmpresa.Ano))
                .ForMember(x => x.ValorDevido, y => y.MapFrom(z => z.ValorDevido ?? 0))
                .ForMember(x => x.ValorPago, y => y.MapFrom(z => z.ValorPago ?? 0))
                .ForMember(x => x.ValorMulta, y => y.MapFrom(z => z.ValorMulta ?? 0));
            CreateMap<RecuperacaoCredito, RecuperacaoCreditoPasso1ViewModel>()
                .ForMember(p => p.EhEmpresaOuProfissionalDoSistemaConfeaCrea, o =>
                {
                    o.PreCondition(x => x.Pessoa != null);
                    o.MapFrom(x => x.Pessoa.EhEmpresaOuProfissionalDoSistemaConfeaCrea());
                });
            CreateMap<RecuperacaoCreditoPasso1ViewModel, RecuperacaoCredito>();
            CreateMap<RecuperacaoCreditoPasso4ViewModel, RecuperacaoCredito>()
                .ForMember(x => x.UsuarioRepresentanteLegalID, y => y.MapFrom(z => z.UsuarioPFRepresentanteLegalID ?? z.UsuarioPJRepresentanteLegalID));
            CreateMap<RecuperacaoCredito, RecuperacaoCreditoPasso4ViewModel>();
            CreateMap<RecuperacaoCredito, RecuperacaoCreditoPasso5ViewModel>();
            CreateMap<RecuperacaoCreditoPasso5ViewModel, RecuperacaoCredito>();
            CreateMap<RecuperacaoCredito, ResultadoConsultaRecuperacaoCreditoViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.ProcessoAdministrativo != null ? z.ProcessoAdministrativo.NumeroProtocoloFormatado : string.Empty));
            CreateMap<RecuperacaoCredito, VisualizarRecuperacaoCreditoViewModel>()
                .ForMember(x => x.DividasAtivas, y => y.MapFrom(z => z.DividasAtivas.Where(d => d.SituacaoValorID != ESituacaoRecuperacaoCreditoDividaAtiva.EXCLUÍDA)))
                .ForMember(x => x.ValorDevido, y => y.MapFrom(z => z.ValorDevido ?? 0))
                .ForMember(x => x.ValorTotalDevido, y => y.MapFrom(z => z.ValorTotalDevido ?? 0))
                .ForMember(x => x.ValorTotalDevidoComDesconto, y => y.MapFrom(z => z.ValorTotalDevidoComDesconto ?? 0))
                .ForMember(x => x.ValorTotalJuros, y => y.MapFrom(z => z.ValorTotalJuros ?? 0))
                .ForMember(x => x.ValorTotalJurosComDesconto, y => y.MapFrom(z => z.ValorTotalJurosComDesconto ?? 0))
                .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.ProcessoAdministrativo != null ? z.ProcessoAdministrativo.NumeroProtocoloFormatado : string.Empty))
                .ForMember(x => x.ProcessoAINomePenalidade, y => y.MapFrom(z => z.ProcessoAIPenalidade != null ? z.ProcessoAIPenalidade.Nome : string.Empty))
                .ForMember(x => x.PodeCancelar, y => y.MapFrom(z => z.PodeCancelar()))
                .ForMember(x => x.PodeGerarBoletoResidual, y => y.MapFrom(z => z.PodeGerarBoletoResidual()))
                .ForMember(x => x.PodeGerar2ViaBoletoResidual, y => y.MapFrom(z => z.PodeGerar2ViaBoletoResidual()))
                .ForMember(x => x.PodeEncaminharParaDividaAtiva, y => y.MapFrom(z => z.PodeEncaminharParaDividaAtiva()))
                .ForMember(x => x.PodeAtivarAposEncaminharParaDividaAtiva, y => y.MapFrom(z => z.PodeAtivarAposEncaminharParaDividaAtiva()))
                .ForMember(x => x.DeveAssinarTermoConfissao, y => y.MapFrom(z => z.DeveAssinarTermoConfissao()));
            CreateMap<RecuperacaoCreditoParcela, VisualizarRecuperacaoCreditoParcelaViewModel>()
                .ForMember(x => x.PodeImprimirBoleto, y => y.MapFrom(z => z.PodeImprimirBoleto()))
                .ForMember(x => x.PodeRealizarBaixaManual, y => y.MapFrom(t => t.PodeRealizarBaixaManual()))
                .ForMember(x => x.PodeGerarBoleto, y => y.MapFrom(z => z.PodeGerarBoleto() && z.RecuperacaoCredito != null && z.RecuperacaoCredito.SituacaoValorID == ESituacaoRecuperacaoCredito.ATIVA));
            CreateMap<RecuperacaoCreditoSituacao, VisualizarRecuperacaoCreditoSituacaoViewModel>()
                .ForMember(x => x.NomeUsuarioCadastro, y => y.MapFrom(z => z.UsuarioCadastro != null ? z.UsuarioCadastro.Nome : string.Empty));
            CreateMap<RecuperacaoCreditoAnuidade, VisualizarRecuperacaoCreditoAnuidadeViewModel>()
                .ForMember(x => x.Ano, y => y.MapFrom(z => z.ObterAno()))
                .ForMember(x => x.ValorDevido, y => y.MapFrom(z => z.ValorDevido ?? 0))
                .ForMember(x => x.ValorMulta, y => y.MapFrom(z => z.ValorMulta ?? 0))
                .ForMember(x => x.ValorPago, y => y.MapFrom(z => z.ValorPago ?? 0))
                .ForMember(x => x.ValorTotalDevido, y => y.MapFrom(z => z.ValorTotalDevido ?? 0));
            CreateMap<RecuperacaoCreditoDividaAtiva, VisualizarRecuperacaoCreditoDividaAtivaViewModel>();
            CreateMap<RecuperacaoCredito, VisualizarRecuperacaoCreditoSimplificadoViewModel>()
                .ForMember(p => p.Exercicios, o =>
                {
                    o.PreCondition(x => x.AnuidadesAtivas.Any());
                    o.MapFrom(x => x.AnuidadesAtivas.Select(a => a.ObterAno()));
                })
                .ForMember(p => p.NumeroProtocoloFormatado, o =>
                {
                    o.PreCondition(x => x.ProcessoAdministrativo != null);
                    o.MapFrom(x => x.ProcessoAdministrativo.NumeroProtocoloFormatado);
                });
            CreateMap<RecuperacaoCreditoParcelaTermoPasso2ViewModel, CalcularValoresParcelaTermoRecuperacaoCredito>();
            CreateMap<RecuperacaoCreditoParcelaTermoPasso2ViewModel, RecuperacaoCreditoParcelaTermo>();
            CreateMap<RecuperacaoCreditoParcelaTermo, RecuperacaoCreditoParcelaTermoPasso2ViewModel>();

            CreateMap<RecuperacaoCreditoParcela, ParcelaEmAbertoRCViewModel>();
            CreateMap<RecuperacaoCredito, GearProcessoDividaAtivaRCViewModel>()
                .ForMember(x => x.NumeroTermo, t => t.MapFrom(y => y.ProcessoAdministrativo.NumeroProtocoloFormatado))
                .ForMember(x=>x.ParcelasEmAberto,t=> t.MapFrom(y=> y.ObterParcelasAtivasSemPagamento()));
        }
    }
}