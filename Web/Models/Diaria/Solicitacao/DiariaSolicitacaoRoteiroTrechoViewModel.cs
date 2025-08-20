using Domain.Logic.ConstantTypes.Diaria;
using System;
using System.ComponentModel.DataAnnotations;

namespace Web.Models.Diaria.Solicitacao
{
    /// <summary>
    /// ViewModel para configuração de trecho de passagem aérea em roteiros de diária
    /// </summary>
    public class DiariaSolicitacaoRoteiroTrechoViewModel
    {
        public int DiariaSolicitacaoRoteiroID { get; set; }
        
        [Display(Name = "Número do Roteiro")]
        public int Numero { get; set; }
        
        [Display(Name = "Meio de Transporte")]
        public EMeioTransporte MeioTransporteValorID { get; set; }
        
        [Display(Name = "Tipo de Trecho de Passagem")]
        [Required(ErrorMessage = "Obrigatório selecionar o tipo de trecho de passagem")]
        public ETipoTrechoPassagem TipoTrechoPassagemValorID { get; set; }
        
        [Display(Name = "Data de Previsão do Voo")]
        public DateTime? DataPrevisaoVoo { get; set; }
        
        [Display(Name = "É Retorno")]
        public bool Retorno { get; set; }
        
        [Display(Name = "Justificativa")]
        [StringLength(500, ErrorMessage = "A justificativa deve ter no máximo 500 caracteres")]
        public string Justificativa { get; set; }
        
        [Display(Name = "Origem")]
        public string MunicipioOrigem { get; set; }
        
        [Display(Name = "Destino")]
        public string MunicipioDestino { get; set; }
        
        /// <summary>
        /// Indica se o roteiro requer cotação de passagem específica
        /// </summary>
        public bool RequerCotacaoEspecifica => 
            MeioTransporteValorID == EMeioTransporte.Aéreo && 
            TipoTrechoPassagemValorID != ETipoTrechoPassagem.Ida_e_Volta;
        
        /// <summary>
        /// Obtém a descrição do tipo de trecho para exibição
        /// </summary>
        public string DescricaoTipoTrecho => TipoTrechoPassagemValorID switch
        {
            ETipoTrechoPassagem.Apenas_Ida => "Apenas Ida (CREA-MS custeia ida)",
            ETipoTrechoPassagem.Apenas_Volta => "Apenas Volta (CREA-MS custeia volta)",
            ETipoTrechoPassagem.Ida_e_Volta => "Ida e Volta (CREA-MS custeia ambos)",
            _ => "Tipo não definido"
        };
        
        /// <summary>
        /// Obtém a cor do badge para exibição visual do tipo de trecho
        /// </summary>
        public string CorBadgeTipoTrecho => TipoTrechoPassagemValorID switch
        {
            ETipoTrechoPassagem.Apenas_Ida => "badge-info",
            ETipoTrechoPassagem.Apenas_Volta => "badge-warning",
            ETipoTrechoPassagem.Ida_e_Volta => "badge-success",
            _ => "badge-secondary"
        };
    }
}