namespace Application.AutoMapper.DividaAtiva
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Entities.Fiscalizacao;
    using global::AutoMapper;
    using System.Collections.Generic;
    using ViewModel.Cadastro.Componentes.Endereco;
    using ViewModel.DividaAtiva.Administrativa.Passo2;
    using ViewModel.Fiscalizacao.FichaVisita;
    using static System.DateTime;

    public partial class DividaAtivaMapper
    {
        public void MapearPasso2()
        {
            CreateMap<DividaAtivaAnuidadeFisicaPasso2ViewModel, DividaAtivaAnuidade>()
                .ForMember(x => x.Exercicio, y => y.MapFrom(z => z.ExercicioAnuidade))
                .ForMember(x => x.ValorDevido, y => y.MapFrom(z => z.ValorDevidoAnuidade));
            CreateMap<DividaAtivaAnuidade, DividaAtivaAnuidadeFisicaPasso2ViewModel>()
                .ForMember(x => x.ExercicioAnuidade, y => y.MapFrom(z => z.Exercicio))
                .ForMember(x => x.ValorDevidoAnuidade, y => y.MapFrom(z => z.ValorDevido))
                .ForMember(x => x.DataRecebimento, y =>
                {
                    y.Condition(z => z.DividaAtiva != null);
                    y.MapFrom(z => z.DividaAtiva.DataRecebimento);
                });
            CreateMap<DividaAtiva, DividaAtivaFisicaPasso2ViewModel>()
                .ForMember(x => x.EnderecosEcrea, y =>
                {
                    y.Condition(z => z.ObterInteressado() != null);
                    y.MapFrom(z => Mapper.Map<List<VisualizarEnderecoViewModel>>(z.ObterInteressado().Pessoa.EnderecosValidos));
                })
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
                .ForMember(x => x.Anuidades, y =>
                {
                    y.PreCondition(z => z.TipoProcessoValorID == ETipoProcessoDividaAtiva.Anuidade);
                    y.MapFrom(z => Mapper.Map<List<DividaAtivaAnuidadeFisicaPasso2ViewModel>>(z.AnuidadesAtivas));
                })
                .ForMember(x => x.TipoProcessoAutoInfracaoValorID, y =>
                {
                    y.PreCondition(z => z.TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração && z.DividaAtivaAI != null);
                    y.MapFrom(z => z.DividaAtivaAI.TipoProcessoValorID);
                })
                .ForMember(x => x.Resumo, y =>
                {
                    y.PreCondition(z => z.TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração && z.DividaAtivaAI != null);
                    y.MapFrom(z => z.DividaAtivaAI.Resumo);
                })
                .ForMember(x => x.ProcessoAIInstanciaJulgadoraID, y =>
                {
                    y.PreCondition(z => z.TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração && z.DividaAtivaAI != null);
                    y.MapFrom(z => z.DividaAtivaAI.ProcessoAIInstanciaJulgadoraID);
                })
                .ForMember(x => x.DataAutuacao, y =>
                {
                    y.PreCondition(z => z.TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração && z.DividaAtivaAI != null);
                    y.MapFrom(z => z.DividaAtivaAI.DataAutuacao);
                })
                .ForMember(x => x.ValorOriginal, y =>
                {
                    y.PreCondition(z => z.TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração && z.DividaAtivaAI != null);
                    y.MapFrom(z => z.DividaAtivaAI.ValorOriginal);
                })
                .ForMember(x => x.ValorDevido, y =>
                {
                    y.PreCondition(z => z.TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração && z.DividaAtivaAI != null);
                    y.MapFrom(z => z.DividaAtivaAI.ValorDevido);
                })
                .ForMember(x => x.IrregularidadeFiscalizadaID, y =>
                {
                    y.PreCondition(z => z.TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração && z.DividaAtivaAI != null);
                    y.MapFrom(z => z.DividaAtivaAI.IrregularidadeFiscalizadaID);
                })
                .ForMember(x => x.SituacaoPenalidadeValorID, y =>
                {
                    y.PreCondition(z => z.TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração && z.DividaAtivaAI != null);
                    y.MapFrom(z => z.DividaAtivaAI.SituacaoPenalidadeValorID);
                })
                .ForMember(x => x.AREnviado, y =>
                {
                    y.PreCondition(z => z.TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração && z.DividaAtivaAI != null);
                    y.MapFrom(z => !string.IsNullOrWhiteSpace(z.DividaAtivaAI.NumeroAR));
                })
                .ForMember(x => x.NumeroAR, y =>
                {
                    y.PreCondition(z => z.TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração && z.DividaAtivaAI != null);
                    y.MapFrom(z => z.DividaAtivaAI.NumeroAR);
                })
                .ForMember(x => x.DataRecebimentoAR, y =>
                {
                    y.PreCondition(z => z.TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração && z.DividaAtivaAI != null);
                    y.MapFrom(z => z.DividaAtivaAI.DataRecebimentoAR);
                })
                .ForMember(x => x.PublicadoEmDiarioOficial, y =>
                {
                    y.PreCondition(z => z.TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração && z.DividaAtivaAI != null);
                    y.MapFrom(z => z.DividaAtivaAI.DataPublicacaoDiarioOficial.HasValue);
                })
                .ForMember(x => x.DataPublicacaoDiarioOficial, y =>
                {
                    y.PreCondition(z => z.TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração && z.DividaAtivaAI != null);
                    y.MapFrom(z => z.DividaAtivaAI.DataPublicacaoDiarioOficial);
                })
                .ForMember(x => x.TipoPublicacaoDiarioOficialValorID, y =>
                {
                    y.PreCondition(z => z.TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração && z.DividaAtivaAI != null);
                    y.MapFrom(z => z.DividaAtivaAI.TipoPublicacaoDiarioOficialValorID);
                })
                .ForMember(x => x.DataTermoInicial, y =>
                {
                    y.PreCondition(z => z.TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração && z.DividaAtivaAI != null);
                    y.MapFrom(z => z.DividaAtivaAI.DataTermoInicial);
                })
                .ForMember(x => x.DataPrescricao, y =>
                {
                    y.PreCondition(z => z.TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração && z.DividaAtivaAI != null);
                    y.MapFrom(z => z.DividaAtivaAI.DataPrescricao.ToShortDateString());
                })
                .ForMember(x => x.CadastrarCaixaPostal, y =>
                {
                    y.PreCondition(z => z.TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração && z.DividaAtivaAI != null);
                    y.MapFrom(z => !string.IsNullOrWhiteSpace(z.DividaAtivaAI.EnderecoAutuado.CaixaPostal));
                })
                .ForMember(x => x.EnderecoAutuado, y =>
                {
                    y.PreCondition(z => z.TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração && z.DividaAtivaAI != null);
                    y.MapFrom(z => Mapper.Map<EnderecoFiscalizacaoViewModel>(z.DividaAtivaAI.EnderecoAutuado));
                });
            CreateMap<DividaAtivaFisicaPasso2ViewModel, DividaAtiva>()
                .ForMember(x => x.Anuidades, y =>
                {
                    y.PreCondition(z => z.TipoProcessoValorID == ETipoProcessoDividaAtiva.Anuidade);
                    y.MapFrom(z => Mapper.Map<List<DividaAtivaAnuidade>>(z.Anuidades));
                })
                .ForMember(x => x.DividaAtivaAI, y =>
                {
                    y.PreCondition(z => z.TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração);
                    y.MapFrom(z => new DividaAtivaAI
                    {
                        TipoProcessoValorID = z.TipoProcessoAutoInfracaoValorID ?? 0,
                        Resumo = z.Resumo,
                        ProcessoAIInstanciaJulgadoraID = z.ProcessoAIInstanciaJulgadoraID ?? 0,
                        NumeroAR = z.NumeroAR.RemoveMascara().RemoveEspacoVazio(),
                        DataPublicacaoDiarioOficial = z.DataPublicacaoDiarioOficial,
                        TipoPublicacaoDiarioOficialValorID = z.TipoPublicacaoDiarioOficialValorID,
                        DataRecebimentoAR = z.DataRecebimentoAR,
                        DataAutuacao = z.DataAutuacao ?? MinValue,
                        DataTermoInicial = z.DataTermoInicial ?? MinValue,
                        DataInicioJuros = z.DataInicioJuros ?? MinValue,
                        EnderecoAutuado = Mapper.Map<EnderecoFiscalizacao>(z.EnderecoAutuado),
                        IrregularidadeFiscalizadaID = z.IrregularidadeFiscalizadaID ?? 0,
                        SituacaoPenalidadeValorID = z.SituacaoPenalidadeValorID ?? 0,
                        ValorOriginal = z.ValorOriginal ?? 0,
                        ValorDevido = z.ValorDevido ?? 0
                    });
                });
        }
    }
}