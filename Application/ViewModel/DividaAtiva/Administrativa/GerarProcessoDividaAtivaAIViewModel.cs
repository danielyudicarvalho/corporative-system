namespace Application.ViewModel.DividaAtiva.Administrativa
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Fiscalizacao.FichaVisita;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class GerarProcessoDividaAtivaAIViewModel : BaseViewModel
    {
        public int ProcessoAdministrativoID { get; set; }
        public int ProcessoAutoInfracaoID { get; set; }
        public string IrregularidadeFiscalizadaNome { get; set; }
        public string IrregularidadeFiscalizadaPenalidadeNome { get; set; }
        public string IrregularidadeFiscalizadaInfracaoNome { get; set; }

        [Display(Name = "Número AI:")]
        public string NumeroAutoInfracao { get; set; }

        [Display(Name = "Número do Protocolo:")]
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpjAutuado { get; set; }

        [Display(Name = "Nome:")]
        public string NomeAutuado { get; set; }

        [Display(Name = "E-mail:"), EmailAddress(ErrorMessage = "Por favor, insira um e-mail com formato válido!"), StringLength(100, ErrorMessage = "Máximo 100 caracteres!")]
        public string EmailAutuado { get; set; }

        [Display(Name = "Data Autuação:")]
        public DateTime DataAutuacao { get; set; }

        [Display(Name = "Valor da Multa:")]
        public decimal ValorOriginal { get; set; }

        [Display(Name = "Fiscal Responsável pela Autuação:")]
        public string NomeFiscal { get; set; }

        [Display(Name = "Instância Julgadora:")]
        public int? ProcessoAIInstanciaJulgadoraID { get; set; }
        public ETipoInstanciaJulgadora? TipoInstanciaJulgadoraValorID { get; set; }
        public string DescricaoInstanciaJulgadora { get; set; }

        [Display(Name = "Data Decisão Instância:")]
        public DateTime? JulgamentoDataDecisaoInstancia { get; set; }

        [Display(Name = "Número Sessão:")]
        public int? JulgamentoNumeroSessao { get; set; }

        [Display(Name = "Exercício Sessão:")]
        public int? JulgamentoExercicioSessao { get; set; }

        [Display(Name = "Tipo Sessão:")]
        public ETipoSessao? JulgamentoTipoSessaoValorID { get; set; }

        [Display(Name = "Situação Penalidade:")]
        public ESituacaoPenalidade? JulgamentoSituacaoPenalidadeValorID { get; set; }

        [Display(Name = "Situação da Postagem:")]
        public ESituacaoPostagem? JulgamentoSituacaoPostagemValorID { get; set; }

        [Display(Name = "Data Recebimento AR:")]
        public DateTime? JulgamentoDataRecebimentoAR { get; set; }

        [Display(Name = "Data Publicação Diário Oficial:")]
        public DateTime? JulgamentoDataPublicaoDiarioOficial { get; set; }

        [Display(Name = "Data Termo Inicial:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataTermoInicial { get; set; }

        [Display(Name = "Data de Início do Cálculo de Juros:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataInicioJuros { get; set; }

        [Display(Name = "Data Prescrição:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataPrescricao { get; set; }

        [Display(Name = "Valor Atualizado da Multa:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public decimal? ValorAtualizadoMulta { get; set; }

        [Display(Name = "Irregularidade:")]
        public int IrregularidadeFiscalizadaID { get; set; }

        [Display(Name = "Tipo Processo:")]
        public ETipoProcessoAutoInfracao TipoProcessoAutoInfracaoValorID { get; set; }

        public EnderecoFiscalizacaoViewModel EnderecoAutuado { get; set; }
    }
}