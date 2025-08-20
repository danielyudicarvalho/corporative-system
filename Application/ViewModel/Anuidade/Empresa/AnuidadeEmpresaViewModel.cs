namespace Application.ViewModel.Anuidade.Empresa
{
    using Base;
    using Cadastro.EmpresaSistema;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Anuidade;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Financeiro;
    using Financeiro.TitulosReceber;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public class AnuidadeEmpresaViewModel : BaseViewModel
    {
        public int AnuidadeEmpresaID { get; set; }
        public int EmpresaSistemaID { get; set; }
        public int Ano { get; set; }
        public DateTime? DataPagamento { get; set; }
        public int FaixaCriterioCobrancaID { get; set; }
        public bool EhParcelamento { get; set; }
        public int TotalParcelas { get; set; }
        public int? TotalParcelasPagas { get; set; }
        public int TituloID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public ETipoAnuidade TipoAnuidadeValorID { get; set; }
        public ETipoDescontoAnuidade? TipoDescontoValorID { get; set; }
        public ESituacaoAnuidade SituacaoValorID { get; set; }
        public bool ExisteParcelamentoEmAtraso { get; internal set; }
        public bool ExisteParcelamentoPagoComValorMenor { get; internal set; }
        public bool QuitouTodasAsParcelas { get; internal set; }
        public bool AnuidadeEmAbertoSemPagamento { get; internal set; }
        public int QuantidadeExerciciosEmAberto { get; internal set; }
        public bool PodeImprimir { get; protected set; }
        public string FaixaCapitalSocial { get; protected set; }
        public int? QuantidadeDuodecimo { get; set; }
        public DateTime? DataSolicitacao { get; set; }
        public bool PermiteGerarBoletoPorGuias { get; protected set; }

        public EmpresaSistemaViewModel EmpresaSistema { get; set; }
        public FaixaCriterioCobrancaViewModel FaixaCriterioCobranca { get; set; }
        public TituloViewModel Titulo { get; set; }

        public IEnumerable<AnuidadeEmpresaParcelaViewModel> Parcelas { get; set; } = new List<AnuidadeEmpresaParcelaViewModel>();
        public bool EhDivida => !Titulo.Guias.Any() || !Titulo.GuiasAtivas.Any() || Titulo.GuiasAtivas.All(x=>x.EstaVencidaSemPagamento());

        public bool PermiteCancelamentoRenegociacao => Titulo.EhRenegociacao
            && !DataPagamento.HasValue
            && SituacaoValorID == ESituacaoAnuidade.ATIVA
            && Titulo.SituacaoValorID == ESituacaoTitulo.ATIVO;

        public bool PermiteCancelamento => !Titulo.EhRenegociacao
            && !DataPagamento.HasValue
            && SituacaoValorID == ESituacaoAnuidade.ATIVA;

        public bool PermiteParcelamento(DateTime? dataInicioMultaAnuidade) => SituacaoValorID == ESituacaoAnuidade.ATIVA
            && !DataPagamento.HasValue
            && (dataInicioMultaAnuidade.HasValue && Today < new DateTime(Ano, dataInicioMultaAnuidade.Value.Month, dataInicioMultaAnuidade.Value.Day) || TipoAnuidadeValorID != ETipoAnuidade.Proporcional_de_Interrupção && Ano > Today.Year)
            && Titulo.GuiasAtivas.Any()
            && Titulo.GuiasAtivas.All(g => g.Boleto == null || g.Boleto.SituacaoValorID == ESituacaoBoleto.CANCELADO);

        public bool AnuidadeDeveSerRenegociada(DateTime? dataInicioMultaAnuidade) =>
            !DataPagamento.HasValue
            && !Titulo.EhRenegociacao
            && (Ano < Today.Year || QuantidadeExerciciosEmAberto > 1 || dataInicioMultaAnuidade.HasValue && Today >= new DateTime(Ano, dataInicioMultaAnuidade.Value.Month, dataInicioMultaAnuidade.Value.Day))
            && (TipoAnuidadeValorID == ETipoAnuidade.Integral || TipoAnuidadeValorID != ETipoAnuidade.Proporcional_de_Interrupção && Ano < Today.Year);

        public bool DividaPodeSerAtualizada(DateTime? dataInicioMultaAnuidade) => EhDivida
            && SituacaoValorID == ESituacaoAnuidade.ATIVA
            && (!dataInicioMultaAnuidade.HasValue || new DateTime(Ano, dataInicioMultaAnuidade.Value.Month, dataInicioMultaAnuidade.Value.Day) > Today)
            && Ano == Today.Year;
    }
}