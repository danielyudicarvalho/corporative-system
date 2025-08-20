namespace Application.ViewModel.DividaAtiva.Executiva.Visualizar
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Financeiro.Boleto;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using ViewModel.DividaAtiva.Administrativa.Manutencao;
    using ViewModel.DividaAtiva.Visualizar;

    public class VisualizarDividaAtivaCobrancaExecucaoFiscalViewModel : BaseViewModel
    {
        public int DividaAtivaID { get; set; }
        public int DividaAtivaCobrancaExecucaoFiscalID { get; set; }
        public int? ProcessoAdministrativoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public int? DividaAtivaMemoriaCalculoID { get; set; }
        public int? OrgaoJulgadorID { get; set; }
        public ETipoProcessoDividaAtiva? TipoProcessoValorID { get; set; }
        public int? UltimaMemoriaCalculoPagamentoID { get; set; }
        public VisualizarDividaAtivaCobrancaExecFiscMemoriaPagViewModel UltimaMemoriaCalculoPagamento { get; set; }
        public VisualizarDividaAtivaCobrancaViewModel DividaAtivaCobranca { get; set; }
        public bool PodeGerarMemoriaCalculoPagamento { get; protected set; }
        public bool PodeGerarBoleto { get; protected set; }
        public bool PodeGerarBoletoHonorariosSucumbencia { get; protected set; }
        public bool PodeCancelarPagamento { get; protected set; }
        public bool PodeAlterarSituacao { get; protected set; }

        [Display(Name = "Situação:")]
        public ESituacaoDividaAtivaExecutiva SituacaoValorID { get; set; }

        [Display(Name = "Data do Pagamento:")]
        public DateTime? DataPagamento { get; set; }

        [Display(Name = "Valor Pago:")]
        public decimal? ValorPago { get; set; }

        public int UsuarioCadastroID { get; set; }

        public int? PessoaInteressadoID { get; set; }

        [Display(Name = "CPF/CNPJ Executado:")]
        public string CpfCnpjInteressado { get; set; }

        [Display(Name = "Nome Executado:")]
        public string NomeInteressado { get; set; }

        [Display(Name = "Valor Original:")]
        public decimal MemoriaCalculoValorOriginal { get; set; }

        [Display(Name = "Valor Atualizado:")]
        public decimal MemoriaCalculoValorAtualizado { get; set; }

        [Display(Name = "Cálculo:")]
        public string MemoriaCalculoCalculo { get; set; }

        [Display(Name = "Data:")]
        public DateTime MemoriaCalculoData { get; set; }

        [Display(Name = "Número do Processo Judicial:")]
        public string NumeroProcessoJudicial { get; set; }

        [Display(Name = "Data da Distribuição:")]
        public DateTime? DataDistribuicao { get; set; }

        [Display(Name = "Data da Petição Inicial:")]
        public DateTime? DataPeticao { get; set; }

        [Display(Name = "Foro:")]
        public string OrgaoJulgadorDescricao { get; set; }

        [Display(Name = "Usuário de Cadastro:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Data de Cadastro:")]
        public DateTime DataCadastro { get; set; }

        public VisualizarBoletoViewModel BoletoAcaoJudicial { get; set; }
        public VisualizarBoletoViewModel BoletoHonorarios { get; set; }

        public List<ResultadoConsultaDividaAtivaAdministrativaViewModel> Dividas { get; set; } = new List<ResultadoConsultaDividaAtivaAdministrativaViewModel>();
        public List<VisualizarDividaAtivaCertidaoViewModel> CDAs { get; set; } = new List<VisualizarDividaAtivaCertidaoViewModel>();
        public List<VisualizarDividaAtivaCobrancaExecucaoFiscalMovimentoViewModel> Movimentos { get; set; } = new List<VisualizarDividaAtivaCobrancaExecucaoFiscalMovimentoViewModel>();
        public List<VisualizarDividaAtivaExecucaoFiscalAcompanhamentoViewModel> Acompanhamentos { get; set; } = new List<VisualizarDividaAtivaExecucaoFiscalAcompanhamentoViewModel>();
        public List<VisualizarDividaAtivaCobrancaExecFiscMemoriaPagViewModel> MemoriasDeCalculoPagamento { get; set; } = new List<VisualizarDividaAtivaCobrancaExecFiscMemoriaPagViewModel>();
    }
}