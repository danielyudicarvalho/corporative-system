namespace Application.AutoMapper
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Financeiro.Poco;
    using global::AutoMapper;
    using System.Linq;
    using ViewModel.Anuidade;
    using ViewModel.Anuidade.Imprimir;
    using ViewModel.Financeiro.TitulosReceber;
    using ViewModel.Financeiro.TitulosReceber.Visualizar;
    public partial class FinanceiroMapper
    {
        private void TituloMapper()
        {

            CreateMap<Guia, ParcelaTituloManualViewModel>();

            CreateMap<Titulo, TituloViewModel>()
                .ForMember(x => x.PermiteAtualizacaoDeTituloDeAnuidade,
                    y => y.MapFrom(z => z.PermiteAtualizacaoDeTituloDeAnuidade()));
            CreateMap<TituloViewModel, Titulo>();
            CreateMap<Titulo, BaixaManualViewModel>()
                .ForMember(x => x.TipoCriterioCobrancaAnuidade, y => y.MapFrom(z => (ETipoCriterioCobrancaAnuidade)z.TipoCriterioCobrancaID))
                .ForMember(x => x.Parcelas, y =>
                {
                    y.Condition(z => z.GuiasValidasParaBaixaManual.Any());
                    y.MapFrom(z => z.GuiasValidasParaBaixaManual.GroupBy(g => g.NumeroParcela).Select(g => new ParcelaBaixaManualPoco
                    {
                        NumeroParcela = g.Key,
                        NossoNumero = g.First().Boleto != null ? g.First().Boleto.NossoNumero : string.Empty,
                        DataVencimento = g.First().Boleto != null ? g.First().Boleto.DataVencimento : g.First().DataVencimento,
                        Valor = g.Sum(x => x.SaldoGuia)
                    }));
                });
            CreateMap<AnuidadeViewModel, Titulo>();
            CreateMap<Titulo, AnuidadeViewModel>()
                .ForMember(x => x.Exercicio, vm => vm.MapFrom(y => y.DataVencimento.Value.Year))
                .ForMember(x => x.SituacaoEmpresaSistema, vm =>
                {
                    vm.Condition(y => y.Pessoa is EmpresaSistema);
                    vm.MapFrom(y => (y.Pessoa as EmpresaSistema).SituacaoEmpresaSistemaValorID);
                })
                .ForMember(x => x.SituacaoProfissionalSistema, vm =>
                {
                    vm.Condition(y => y.Pessoa is ProfissionalSistema);
                    vm.MapFrom(y => (y.Pessoa as ProfissionalSistema).SituacaoProfissionalValorID);
                });

            CreateMap<Guia, ImpressaoAnuidadeParcelaViewModel>()
                .ForMember(x => x.EstaPago,
                    y => y.MapFrom(s => s.PossuiBaixaComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)));
            CreateMap<Titulo, ImpressaoAnuidadeViewModel>()
                .ForMember(x => x.NumeroParcelaParaGeracao, y =>
                {
                    y.PreCondition(t => t.Guias.Any(g => g.SituacaoValorID == ESituacaoGuia.ATIVO && !g.BoletoID.HasValue));
                    y.MapFrom(s => s.Guias.Where(g => g.SituacaoValorID == ESituacaoGuia.ATIVO && !g.BoletoID.HasValue).Min(x=>x.NumeroParcela));
                })

                .ForMember(x => x.PodeGerar2ViaAnuidadeProporcional, y => y.MapFrom(s => s.PodeGerar2ViaAnuidadeProporcional()))
                .ForMember(x => x.PodeGerarBoletoResidualDeAnuidadeParcelada, y => y.MapFrom(s => s.PodeGerarBoletoResidualDeAnuidadeParcelada()))
                .ForMember(x => x.PodeEmitirSegundaViaParcelamento, y => y.MapFrom(s => s.PodeEmitirSegundaViaParcelamentoDeAnuidade()))
                .ForMember(x => x.MenorParcelaSemPagamento, y => y.MapFrom(s => s.MenorParcelaSemPagamento()))
                .ForMember(x => x.PermiteGerarBoletoPorGuias, y => y.MapFrom(s => s.PermiteGerarBoletoDeAnuidadePorGuias()))
                .ForMember(x => x.Exercicios, y => y.MapFrom(s => s.ObterExerciciosAnuidade()))
                .ForMember(x => x.Boletos, y =>
                {
                    y.PreCondition(t => t.Guias.Any(g => g.SituacaoValorID == ESituacaoGuia.ATIVO && g.BoletoID.HasValue));
                    y.MapFrom(s => s.Guias.Where(g => g.SituacaoValorID == ESituacaoGuia.ATIVO && g.BoletoID.HasValue).Select(g => g.Boleto).Distinct());
                })

                .ForMember(x => x.Parcelas, y =>
                {
                    y.PreCondition(t => t.GuiasAtivas.Any());
                    y.MapFrom(s => s.GuiasAtivas);
                })
                .ForMember(x => x.TipoAnuidadeValorID, y =>
                {
                    y.PreCondition(z => z.ObtemTipoAnuidade() != 0);
                    y.MapFrom(z => z.ObtemTipoAnuidade());
                });


            CreateMap<Titulo, ResultadoConsultaTituloAReceberViewModel>()
                .ForMember(x => x.Cliente, y =>
                {
                    y.PreCondition(z => z.Pessoa != null);
                    y.MapFrom(z => $"{z.Pessoa.CpfCnpj.FormatarIeCpfCnpj()} - {z.Pessoa.Nome}");
                })
                .ForMember(x => x.GrupoParticionamento, y =>
                {
                    y.PreCondition(z => z.NaturezaFinanceira != null || z.GuiasAtivas.Any(g => g.NaturezaFinanceira?.GrupoParticionamento != null));
                    y.MapFrom(z => z.NaturezaFinanceira != null ? z.NaturezaFinanceira.GrupoParticionamento.Nome : string.Join(" / ", z.GuiasAtivas.Where(g => g.NaturezaFinanceira != null && g.NaturezaFinanceira.GrupoParticionamento != null).Select(g => g.NaturezaFinanceira.GrupoParticionamento.Nome).Distinct()));
                })
                .ForMember(x => x.Boletos, y =>
                {
                    y.PreCondition(z => z.GuiasAtivas.Any(g => g.Boleto != null));
                    y.MapFrom(z => z.GuiasAtivas.Where(g => g.Boleto != null).GroupBy(g => g.NumeroParcela).Select(g => g.First().Boleto));
                })
                .ForMember(x => x.PermiteAtivar, y => y.MapFrom(z => z.PermiteAtivar()))
                .ForMember(x => x.PermiteBaixaManual, y => y.MapFrom(z => z.PermiteBaixaManual()))
                .ForMember(x => x.PermiteCancelamento, y => y.MapFrom(z => z.PermiteCancelamentoPelaManutencao()));
            CreateMap<CriterioCobranca, VisualizarTituloFinanceiroCriterioViewModel>();
            CreateMap<Titulo, VisualizarTituloFinanceiroOrigemViewModel>()
                .ForMember(x => x.Ano, y => y.MapFrom(z => z.DataVencimento.HasValue ? z.DataVencimento.Value.Year : 0));
            CreateMap<TituloMovimento, VisualizarTituloFinanceiroMovimentoViewModel>()
                .ForMember(x => x.NumeroParcela, y =>
                {
                    y.PreCondition(z => z.Guia != null);
                    y.MapFrom(z => z.Guia.NumeroParcela);
                })
                .ForMember(x => x.NaturezaFinanceira, y =>
                {
                    y.PreCondition(z => z.Guia?.NaturezaFinanceira != null || z.Titulo?.NaturezaFinanceira != null);
                    y.MapFrom(z => z.GuiaID.HasValue ? z.Guia.NaturezaFinanceira : z.Titulo.NaturezaFinanceira);
                })
                .ForMember(x => x.CodigoContaContabilCredito, y =>
                {
                    y.PreCondition(z => z.ContaContabilCredito != null);
                    y.MapFrom(z => z.ContaContabilCredito.Codigo);
                })
                .ForMember(x => x.NomeContaContabilCredito, y =>
                {
                    y.PreCondition(z => z.ContaContabilCredito != null);
                    y.MapFrom(z => z.ContaContabilCredito.NomeConta);
                })
                .ForMember(x => x.CodigoContaContabilDebito, y =>
                {
                    y.PreCondition(z => z.ContaContabilDebito != null);
                    y.MapFrom(z => z.ContaContabilDebito.Codigo);
                })
                .ForMember(x => x.NomeContaContabilDebito, y =>
                {
                    y.PreCondition(z => z.ContaContabilDebito != null);
                    y.MapFrom(z => z.ContaContabilDebito.NomeConta);
                })
                .ForMember(x => x.PodeSerCancelado, y => y.MapFrom(z => z.PodeSerCancelado()));
            CreateMap<Titulo, VisualizarTituloFinanceiroViewModel>()
                .ForMember(x => x.Cliente, y =>
                {
                    y.PreCondition(z => z.Pessoa != null);
                    y.MapFrom(z => $"{z.Pessoa.CpfCnpj.FormatarIeCpfCnpj()} - {z.Pessoa.Nome}");
                })
                .ForMember(x => x.GrupoParticionamento, y =>
                {
                    y.PreCondition(z => z.NaturezaFinanceira?.GrupoParticionamento != null);
                    y.MapFrom(z => z.NaturezaFinanceira.GrupoParticionamento);
                })
                .ForMember(x => x.CreditoPlanoContasContabil, y =>
                {
                    y.PreCondition(z => z.NaturezaFinanceira?.CreditoPlanoContasContabil != null || z.CreditoPlanoContasContabil != null);
                    y.MapFrom(z => z.NaturezaFinanceira != null ? z.NaturezaFinanceira.CreditoPlanoContasContabil : z.CreditoPlanoContasContabil);
                })
                .ForMember(x => x.DebitoPlanoContasContabil, y =>
                {
                    y.PreCondition(z => z.NaturezaFinanceira?.DebitoPlanoContasContabil != null || z.DebitoPlanoContasContabil != null);
                    y.MapFrom(z => z.NaturezaFinanceira != null ? z.NaturezaFinanceira.DebitoPlanoContasContabil : z.DebitoPlanoContasContabil);
                })
                .ForMember(x => x.ValorDesconto, y =>
                {
                    y.PreCondition(z => z.GuiasAtivas.Any(g => g.ValorDesconto.HasValue));
                    y.MapFrom(z => z.GuiasAtivas.Sum(x => x.ValorDesconto ?? 0));
                })
                .ForMember(x => x.ValorMulta, y =>
                {
                    y.PreCondition(z => z.GuiasAtivas.Any(g => g.NaturezaFinanceira != null && g.NaturezaFinanceira.Descricao.ToLower().Contains("multa")));
                    y.MapFrom(z => z.GuiasAtivas.Where(g => g.NaturezaFinanceira.Descricao.ToLower().Contains("multa")).Sum(x => x.Valor));
                })
                .ForMember(x => x.ValorJuros, y =>
                {
                    y.PreCondition(z => z.GuiasAtivas.Any(g => g.NaturezaFinanceira != null && g.NaturezaFinanceira.Descricao.ToLower().Contains("juros")));
                    y.MapFrom(z => z.GuiasAtivas.Where(g => g.NaturezaFinanceira.Descricao.ToLower().Contains("juros")).Sum(x => x.Valor));
                })
                .ForMember(x => x.Criterios, y =>
                {
                    y.PreCondition(z => z.GuiasAtivas.Any(g => g.CriterioCobranca != null));
                    y.MapFrom(z => z.GuiasAtivas.GroupBy(g => g.CriterioCobrancaID).Select(g => Mapper.Map<VisualizarTituloFinanceiroCriterioViewModel>(g.First().CriterioCobranca)).Distinct());
                })
                .ForMember(x => x.TitulosOrigem, y => y.MapFrom(z => z.TitulosOrigem))
                .ForMember(x => x.TipoRestricaoValorID, y =>
                {
                    y.PreCondition(z => z.Restricao != null);
                    y.MapFrom(z => z.Restricao.Tipos.Last().ValorID);
                });
        }
    }
}