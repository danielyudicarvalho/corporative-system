using Application.ViewModel.DividaAtiva.Visualizar.Interessado;
using Domain.Logic.Entities.Cadastro;

namespace Application.AutoMapper.DividaAtiva
{
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.DividaAtiva;
    using global::AutoMapper;
    using System.Linq;
    using ViewModel.DividaAtiva.Livro;
    using ViewModel.DividaAtiva.Livro.Manutencao;
    using ViewModel.Anuidade.Cobranca.EnviarDividaAtiva;
    using ViewModel.DividaAtiva.Administrativa;
    using ViewModel.DividaAtiva.Administrativa.Manutencao;
    public partial class DividaAtivaMapper : Profile
    {
        public DividaAtivaMapper()
        {

            CreateMap<Pessoa, VisualizarDividaAtivaInteressadoViewModel>();

            CreateMap<DividaAtivaLivro, VisualizarDividaAtivaLivroViewModel>()

                 .ForMember(x => x.TotalDeTermos, y => y.MapFrom(z => z.Termos.Count()))
                 .ForMember(p => p.Termos, o =>
                 {
                     o.PreCondition(x => x.Termos.Count() < 150);
                     o.MapFrom(x => x.Termos);
                 })
                .ForMember(p => p.NumeroProtocolo, o =>
                {
                    o.PreCondition(x => x.ProcessoAdministrativo != null);
                    o.MapFrom(x => x.ProcessoAdministrativo.NumeroProtocoloFormatado);
                });

            CreateMap<DividaAtivaLivro, ResultadoConsultaDividaAtivaLivroViewModel>()
                .ForMember(p => p.NumeroProtocolo, o =>
                {
                    o.PreCondition(x => x.ProcessoAdministrativo != null);
                    o.MapFrom(x => x.ProcessoAdministrativo.NumeroProtocoloFormatado);
                });


            CreateMap<DividaAtiva, VisualizarDividaAtivaAdmInteressadoViewModel>()

               .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.ProcessoAdministrativo != null ? z.ProcessoAdministrativo.NumeroProtocoloFormatado : string.Empty))

               .ForMember(x => x.Boleto, y =>
               {
                   y.PreCondition(z => z.DividaAtivaCobrancaValida?.ControlePagamentoValido?.Pagamento?.Titulo != null && z.DividaAtivaCobrancaValida?.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO);
                   y.MapFrom(z => z.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.ObterBoletoBoletoDaPrimeiraParcela());
               });


            CreateMap<DividaAtiva, ResultadoConsultaDividaAtivaAdministrativaViewModel>()
                .ForMember(x => x.DataTermoInicial, y => y.MapFrom(z => z.ObterDataTermoInicial()))
                .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.ProcessoAdministrativo != null ? z.ProcessoAdministrativo.NumeroProtocoloFormatado : string.Empty))
                .ForMember(x => x.DatasPrescricaoAnuidade, y => y.MapFrom(x => x.AnuidadesAtivas.Any() ? $"<ul>{string.Join(string.Empty, x.AnuidadesAtivas.Select(a => $"<li>{a.ObterDataPrescricaoFormatada()}</li>"))}</ul>" : string.Empty))
                .ForMember(p => p.CpfCnpjInteressado, o =>
                {
                    o.PreCondition(x => x.ObterInteressado() != null);
                    o.MapFrom(x => x.ObterInteressado().CpfCnpj);
                })
                .ForMember(p => p.PessoaInteressadoID, o =>
                {
                    o.PreCondition(x => x.ObterInteressado() != null);
                    o.MapFrom(x => x.ObterInteressado().PessoaID);
                })
                 .ForMember(p => p.NaturezaProcesso, o =>
                 {
                     o.PreCondition(x => x.ProcessoAdministrativo != null);
                     o.MapFrom(x => x.ProcessoAdministrativo.NaturezaProcesso);
                 })

                 .ForMember(p => p.SituacaoProcessoAdministrativoValorID, o =>
                 {
                     o.PreCondition(x => x.ProcessoAdministrativo != null);
                     o.MapFrom(x => x.ProcessoAdministrativo.SituacaoValorID);
                 })
                   .ForMember(p => p.MotivoProcessoAdm, o =>
                   {
                       o.PreCondition(x => x.ProcessoAdministrativo != null && x.ProcessoAdministrativo.ProcessoMotivoID.HasValue);
                       o.MapFrom(x => x.ProcessoAdministrativo.ProcessoMotivo.Descricao);
                   })

                 .ForMember(p => p.NomeInteressado, o =>
                {
                    o.PreCondition(x => x.ObterInteressado() != null);
                    o.MapFrom(x => x.ObterInteressado().Nome);
                })
                .ForMember(p => p.DataPrescricao, o =>
                {
                    o.PreCondition(x => x.TipoProcessoValorID != ETipoProcessoDividaAtiva.Anuidade);
                    o.MapFrom(x => x.ObterDataPrescricao());
                })
                .ForMember(p => p.Exercicios, o =>
                {
                    o.PreCondition(x => x.TipoProcessoValorID == ETipoProcessoDividaAtiva.Anuidade);
                    o.MapFrom(x => x.ObterExercicios());
                })
                .ForMember(x => x.DividaAtivaCobrancaExecucaoFiscalID, y =>
                {
                    y.PreCondition(z => z.DividaAtivaCobrancaValida?.ExecucaoFiscal != null);
                    y.MapFrom(z => z.DividaAtivaCobrancaValida.ExecucaoFiscal.DividaAtivaCobrancaExecucaoFiscalID);
                })
                .ForMember(x => x.NumeroProcessoJudicial, y =>
                {
                    y.PreCondition(z => z.DividaAtivaCobrancaValida?.ExecucaoFiscal != null);
                    y.MapFrom(z => z.DividaAtivaCobrancaValida.ExecucaoFiscal.NumeroProcessoJudicial);
                })
                .ForMember(x => x.SituacaoPostagemValorID, y =>
                {
                    y.PreCondition(z => z.DividaAtivaCobrancaValida?.NotificacaoInscricao?.ProcessoAdmPostagem != null);
                    y.MapFrom(z => z.DividaAtivaCobrancaValida.NotificacaoInscricao.ProcessoAdmPostagem.SituacaoPostagemValorID);
                })

                .ForMember(x => x.SituacaoPagamentoValorID, y =>
                {
                    y.PreCondition(z => z.DividaAtivaCobrancaValida?.SituacaoPagamentoValorID != null);
                    y.MapFrom(z => z.DividaAtivaCobrancaValida.SituacaoPagamentoValorID);
                });
            CreateMap<DividaAtiva, DividaAtivaAdmFisicaPassoViewModel>()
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
                });
            CreateMap<DividaAtiva, DividaAtivaAdmFisicaMenuViewModel>()
                .ForMember(p => p.PassosCadastrados, o =>
                {
                    o.PreCondition(x => x.Passos != null && x.Passos.Any());
                    o.MapFrom(x => x.Passos.Select(u => u.PassoValorID).Distinct().ToList());
                });
            CreateMap<DividaAtivaAnuidade, AnuidadeCobrancaExercicioViewModel>()
                .ForMember(x => x.ValorAnuidade, y => y.MapFrom(z => z.ValorOriginal));
            CreateMap<AtualizarSituacaoDividaAtivaViewModel, DividaAtiva>()
                .ForMember(x => x.Descricao, y => y.MapFrom(z => z.Justificativa))
                .ForMember(x => x.SituacaoValorID, y => y.MapFrom(z => z.SituacaoValorIDAnuidade.HasValue ? (ESituacaoDividaAtiva)z.SituacaoValorIDAnuidade.Value : z.SituacaoValorIDAutoInfracao.HasValue ? (ESituacaoDividaAtiva)z.SituacaoValorIDAutoInfracao.Value : 0));

            MapearVisualizacao();
            MapearPasso1();
            MapearPasso2();
            MapearPasso3();
            MapearPasso4();
            MapearPasso5();
            MapearPasso6();
            MapearPasso7();
            MapearTermoConfissao();
            MapearFaseExecutiva();
            MapearFaseAdministrativa();
        }
    }
}