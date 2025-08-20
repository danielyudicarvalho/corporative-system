namespace Application.ViewModel.DividaAtiva.Administrativa.Passo2
{
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Fiscalizacao.FichaVisita;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using Cadastro.Componentes.Endereco;

    public partial class DividaAtivaFisicaPasso2ViewModel : DividaAtivaAdmFisicaPassoViewModel
    {
        public EPassoDividaAtiva PassoValorID = EPassoDividaAtiva.Passo_2________Informações_sobre_o_Processo;

        [Display(Name = "Data da Autuação:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataAutuacao { get; set; }

        [Display(Name = "Valor da Multa:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public decimal? ValorOriginal { get; set; }

        [Display(Name = "Valor Atualizado da Multa:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public decimal? ValorDevido { get; set; }

        [Display(Name = "Irregularidade:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? IrregularidadeFiscalizadaID { get; set; }
        public List<SelectListItem> Irregularidades { get; set; } = new List<SelectListItem>();

        [Display(Name = "Instância Julgadora:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? ProcessoAIInstanciaJulgadoraID { get; set; }
        public List<SelectListItem> InstanciasJulgadoras { get; set; } = new List<SelectListItem>();

        [Display(Name = "Tipo Processo:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public ETipoProcessoAutoInfracao? TipoProcessoAutoInfracaoValorID { get; set; }

        [Display(Name = "Situação Penalidade:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public ESituacaoPenalidadeDividaAtiva? SituacaoPenalidadeValorID { get; set; }

        [Display(Name = "AR Enviado?")]
        public bool AREnviado { get; set; }

        [Display(Name = "Número AR:")]
        public string NumeroAR { get; set; }

        [Display(Name = "Resumo:")]
        public string Resumo { get; set; }

        [Display(Name = "Data Recebimento AR:")]
        public DateTime? DataRecebimentoAR { get; set; }

        [Display(Name = "Publicado em Diário Oficial?")]
        public bool PublicadoEmDiarioOficial { get; set; }

        [Display(Name = "Data Publicação:")]
        public DateTime? DataPublicacaoDiarioOficial { get; set; }

        [Display(Name = "Tipo Publicação:")]
        public ETipoPublicacaoDiarioOficial? TipoPublicacaoDiarioOficialValorID { get; set; }

        [Display(Name = "Data Termo Inicial:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataTermoInicial { get; set; }

        [Display(Name = "Data de Início do Cálculo de Juros:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataInicioJuros { get; set; }

        [Display(Name = "Data Prescrição:")]
        public string DataPrescricao { get; set; }

        [Display(Name = "Cadastrar Caixa Postal?")]
        public bool CadastrarCaixaPostal { get; set; }
        public EnderecoFiscalizacaoViewModel EnderecoAutuado { get; set; }

        public List<VisualizarEnderecoViewModel> EnderecosEcrea { get; set; } = new List<VisualizarEnderecoViewModel>();

        public string StyleDivEnviouAR => AREnviado ? string.Empty : "style=display:none";
        public string StyleDivDataPublicacaoDiarioOficial => PublicadoEmDiarioOficial ? string.Empty : "style=display:none";
    }
}