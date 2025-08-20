namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Processo.Administrativo.Documento;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Financeiro.Boleto;
    public class VisualizarDividaAtivaTermoConfissaoViewModel : BaseViewModel
    {
        public int DividaAtivaTermoConfissaoID { get; set; }
        public string Numero { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public bool PodeSolicitarAssinatura { get; internal set; }
        public int? ColaboradorID { get; set; }
        public int? UsuarioPrimeiraTestemunhaID { get; set; }
        public int? UsuarioSegundaTestemunhaID { get; set; }
        public int? UsuarioProcuradorEmpresaID { get; set; }
        public bool PodeCancelar { get; internal set; }
        public bool PodeRescindir { get; internal set; }
        public bool PodeGerarBoletoUnico { get; internal set; }
        public int PessoaInteressadoID { get; set; }

        [Display(Name = "CPF/CNPJ Interessado/Autuado:")]
        public string CpfCnpjInteressado { get; set; }

        [Display(Name = "Nome Interessado/Autuado:")]
        public string NomeInteressado { get; set; }

        [Display(Name = "Quantidade de Parcelas:")]
        public int QuantidadeParcela { get; set; }

        [Display(Name = "Total de Parcelas Pagas:")]
        public int TotalParcelasPagas { get; set; }

        [Display(Name = "Valor:")]
        public decimal Valor { get; set; }

        [Display(Name = "Data da Assinatura:")]
        public DateTime? DataAssinatura { get; set; }

        public int DividaAtivaMemoriaCalculoID { get; set; }

        [Display(Name = "Colaborador:")]
        public string NomeColaborador { get; set; }

        [Display(Name = "Primeira Testemunha:")]
        public string NomePrimeiraTestemunha { get; set; }

        [Display(Name = "Segunda Testemunha:")]
        public string NomeSegundaTestemunha { get; set; }

        [Display(Name = "Procurador Empresa:")]
        public string NomeProcuradoEmpresa { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDividaAtivaTermoConfissao SituacaoValorID { get; set; }

        [Display(Name = "Situação Pagamento:")]
        public ESituacaoPagamentoDividaAtivaCobrancaTermoConfissao? SituacaoPagamentoValorID { get; set; }
        public bool PossuiDesconto { get; set; }

        [Display(Name = "Calendário:")]
        public string CalendarioRecuperacaoCredito { get; set; }
        public VisualizarDividaAtivaMemoriaCalculoViewModel MemoriaCalculo { get; set; }
        public VisualizarDividaAtivaCobrancaExecucaoFiscalViewModel ExecucaoFiscal { get; set; }
        public VisualizarBoletoViewModel BoletoHonorarios { get; set; }

        public ProcessoAdmDocumentoViewModel DocumentoTermoConfissao { get; set; }

        public List<VisualizarDividaAtivaTermoConfissaoParcelaViewModel> ParcelasAtivas { get; set; } = new List<VisualizarDividaAtivaTermoConfissaoParcelaViewModel>();
        public List<VisualizarDividaAtivaTermoConfissaoProcessoViewModel> Processos { get; set; } = new List<VisualizarDividaAtivaTermoConfissaoProcessoViewModel>();
        public List<VisualizarDividaAtivaTermoConfissaoHistoricoViewModel> Historicos { get; set; } = new List<VisualizarDividaAtivaTermoConfissaoHistoricoViewModel>();
    }
}