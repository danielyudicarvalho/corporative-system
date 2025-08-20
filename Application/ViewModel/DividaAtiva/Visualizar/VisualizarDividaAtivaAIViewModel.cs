namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Fiscalizacao.Endereco;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarDividaAtivaAIViewModel : BaseViewModel
    {
        public int DividaAtivaID { get; set; }
        public int EnderecoAutuadoID { get; set; }
        public int QtdDiasAposTermoinicialnicioJuros { get; protected set; }

        [Display(Name = "Data da Autuação:")]
        public DateTime DataAutuacao { get; set; }

        [Display(Name = "Valor Original:")]
        public decimal ValorOriginal { get; set; }

        [Display(Name = "Valor Devido:")]
        public decimal ValorDevido { get; set; }

        [Display(Name = "Irregularidade:")]
        public int IrregularidadeFiscalizadaID { get; set; }
        public string NomeIrregularidadeFiscalizada { get; set; }
        public string NomePenalidadeIrregularidadeFiscalizada { get; set; }
        public string NomeInfracaoIrregularidadeFiscalizada { get; set; }

        [Display(Name = "Situação Penalidade:")]
        public ESituacaoPenalidadeDividaAtiva SituacaoPenalidadeValorID { get; set; }

        [Display(Name = "Tipo Processo:")]
        public ETipoProcessoAutoInfracao TipoProcessoValorID { get; set; }

        [Display(Name = "Instância Julgadora:")]
        public int ProcessoAIInstanciaJulgadoraID { get; set; }
        public string NomeInstanciaJulgadora { get; set; }

        [Display(Name = "Número AR:")]
        public string NumeroAR { get; set; }

        [Display(Name = "Resumo:")]
        public string Resumo { get; set; }

        [Display(Name = "Data Recebimento AR:")]
        public DateTime? DataRecebimentoAR { get; set; }

        [Display(Name = "Data Publicação:")]
        public DateTime? DataPublicacaoDiarioOficial { get; set; }

        [Display(Name = "Tipo Publicação:")]
        public ETipoPublicacaoDiarioOficial? TipoPublicacaoDiarioOficialValorID { get; set; }

        [Display(Name = "Data Termo Inicial:")]
        public DateTime DataTermoInicial { get; set; }

        [Display(Name = "Data de Início do Cálculo de Juros:")]
        public DateTime DataInicioJuros { get; set; }

        [Display(Name = "Data Prescrição:")]
        public DateTime DataPrescricao { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDividaAtivaAI SituacaoValorID { get; set; }

        public VisualizarEnderecoFiscalizacaoViewModel EnderecoAutuado { get; set; }
    }
}