namespace Application.ViewModel.Anuidade.Profissional
{
    using BaixaAnuidadeOutroCrea;
    using Base;
    using Cadastro.ProfissionalSistema;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Anuidade;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Financeiro;
    using Financeiro.TitulosReceber;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using static System.DateTime;

    public class AnuidadeProfissionalViewModel : BaseViewModel
    {
        public int AnuidadeProfissionalID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public int? TituloID { get; set; }
        public int? SolicitacaoBaixaAnuidadeID { get; set; }
        public int TotalDeParcelasEnviadas { get; internal set; }
        public bool ExisteParcelamentoEmAtraso { get; internal set; }
        public bool ExisteParcelamentoPagoComValorMenor { get; internal set; }
        public bool QuitouTodasAsParcelas { get; internal set; }
        public bool AnuidadeEmAbertoSemPagamento { get; internal set; }
        public int QuantidadeExerciciosEmAberto { get; internal set; }
        public bool PodeImprimir { get; protected set; }
        public bool PermiteGerarBoletoPorGuias { get; protected set; }

        [Display(Name = "Exercício:")]
        public int Ano { get; set; }

        [Display(Name = "Dt de Pagamento:")]
        public DateTime? DataPagamento { get; set; }

        [Display(Name = "Tipo:")]
        public ETipoCriterioCobrancaAnuidadeProfissional TipoCriterioCobrancaID { get; set; }

        [Display(Name = "É parcelamento?")]
        public bool EhParcelamento { get; set; }

        [Display(Name = "Total de parcelas:")]
        public int TotalParcelas { get; set; }

        [Display(Name = "Total de parcelas pagas:")]
        public int? TotalParcelasPagas { get; set; }

        [Display(Name = "Dt Recebimento CONFEA:")]
        public DateTime? DataEnvioRecebimento { get; set; }

        [Display(Name = "Situação CONFEA:")]
        public ESituacaoEnvioRecebimento SituacaoEnvioRecebimentoValorID { get; set; }

        [Display(Name = "Situação Pagamento CONFEA:")]
        public ESituacaoPagamento? SituacaoPagamentoValorID { get; set; }

        [Display(Name = "Local Pagamento:")]
        public EConselhoRegional? CodigoCreaPagamento { get; set; }

        [Display(Name = "Usuário:")]
        public int UsuarioCadastroID { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public int? UsuarioAtualizacaoID { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Tipo Anuidade:")]
        public ETipoAnuidade TipoAnuidadeValorID { get; set; }

        [Display(Name = "Tipo Desconto:")]
        public ETipoDescontoAnuidade? TipoDescontoValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoAnuidade SituacaoValorID { get; set; }

        [Display(Name = "Qtd Duodécimo:")]
        public int? QuantidadeDuodecimo { get; set; }

        [Display(Name = "Data Solicitação:")]
        public DateTime? DataSolicitacao { get; set; }

        public ProfissionalSistemaViewModel ProfissionalSistema { get; set; }
        public TituloViewModel Titulo { get; set; }
        public SolicitacaoBaixaAnuidadeViewModel SolicitacaoBaixaAnuidade { get; set; }
        public TipoCriterioCobrancaViewModel TipoCriterioCobranca { get; set; }
        public IEnumerable<AnuidadeProfissionalParcelaViewModel> Parcelas { get; set; } = new List<AnuidadeProfissionalParcelaViewModel>();
        public bool PermiteCancelamento => (!TituloID.HasValue || !Titulo.EhRenegociacao) && !DataPagamento.HasValue && SituacaoValorID == ESituacaoAnuidade.ATIVA;
        public bool EhDivida => Titulo != null && (!Titulo.Guias.Any() || !Titulo.GuiasAtivas.Any());

        public bool PermiteCancelamentoRenegociacao => Titulo != null
            && Titulo.EhRenegociacao
            && !DataPagamento.HasValue
            && SituacaoValorID == ESituacaoAnuidade.ATIVA
            && Titulo.SituacaoValorID == ESituacaoTitulo.ATIVO;

        public bool PermiteParcelamento(DateTime? dataInicioMultaAnuidade) => SituacaoValorID == ESituacaoAnuidade.ATIVA
            && !DataPagamento.HasValue
            && (dataInicioMultaAnuidade.HasValue && Today < new DateTime(Ano, dataInicioMultaAnuidade.Value.Month, dataInicioMultaAnuidade.Value.Day) || TipoAnuidadeValorID != ETipoAnuidade.Proporcional_de_Interrupção && Ano > Today.Year)
            && Titulo != null
            && Titulo.GuiasAtivas.Any()
            && Titulo.GuiasAtivas.All(g => g.Boleto == null || g.Boleto.SituacaoValorID == ESituacaoBoleto.CANCELADO);

        public bool AnuidadeDeveSerRenegociada(DateTime? dataInicioMultaAnuidade) =>
            !DataPagamento.HasValue
            && Titulo != null
            && !Titulo.EhRenegociacao
            && (Ano < Today.Year || QuantidadeExerciciosEmAberto > 1 || dataInicioMultaAnuidade.HasValue && Today >= new DateTime(Ano, dataInicioMultaAnuidade.Value.Month, dataInicioMultaAnuidade.Value.Day))
            && (TipoAnuidadeValorID == ETipoAnuidade.Integral || TipoAnuidadeValorID != ETipoAnuidade.Proporcional_de_Interrupção && Ano < Today.Year);

        public bool DividaPodeSerAtualizada(DateTime? dataInicioMultaAnuidade) => EhDivida
            && SituacaoValorID == ESituacaoAnuidade.ATIVA
            && (!dataInicioMultaAnuidade.HasValue || new DateTime(Ano, dataInicioMultaAnuidade.Value.Month, dataInicioMultaAnuidade.Value.Day) > Today)
            && Ano == Today.Year;
    }
}