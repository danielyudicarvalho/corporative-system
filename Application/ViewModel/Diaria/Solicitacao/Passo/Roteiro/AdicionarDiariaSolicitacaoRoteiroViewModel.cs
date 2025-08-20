namespace Application.ViewModel.Diaria.Solicitacao.Passo.Roteiro
{
    using Base;
    using Cadastro.Municipio;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Diaria;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    [Serializable]
    public class AdicionarDiariaSolicitacaoRoteiroViewModel : BaseViewModel
    {
        public int DiariaSolicitacaoRoteiroID { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public int Numero { get; set; }
        public int? PrimeiroMunicipioOrigemID { get; set; }
        public bool AuxilioTrasladoJaInformado { get; set; }
        public DateTime? DataHoraFimRoteiroAnterior { get; set; }
        public DateTime? DataHoraFim => DataFim.HasValue && HoraFim.HasValue ? DataFim + HoraFim : null;
        public DateTime? DataHoraInicio => DataInicio.HasValue && HoraInicio.HasValue ? DataInicio + HoraInicio : null;
        public DateTime? DataHoraPrevisaoVoo => DataPrevisaoVoo.HasValue && HoraPrevisaoVoo.HasValue ? DataPrevisaoVoo + HoraPrevisaoVoo : null;

        [Display(Name = "Início da Permanência:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataInicio { get; set; }

        [Required(ErrorMessage = "Campo obrigatório!")]
        public TimeSpan? HoraInicio { get; set; }

        [Display(Name = "UF Origem:"), Required(ErrorMessage = "Campo obrigatório!")]
        public EUF? UFOrigemID { get; set; }

        [Display(Name = "Local de Origem:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? MunicipioOrigemID { get; set; }
        public string MunicipioOrigem { get; set; }
        public List<MunicipioViewModel> MunicipiosOrigem { get; set; } = new List<MunicipioViewModel>();

        [Display(Name = "Final da Permanência:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataFim { get; set; }

        [Required(ErrorMessage = "Campo obrigatório!")]
        public TimeSpan? HoraFim { get; set; }

        [Display(Name = "UF Destino:"), Required(ErrorMessage = "Campo obrigatório!")]
        public EUF? UFDestinoID { get; set; }

        [Display(Name = "Local de Destino:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? MunicipioDestinoID { get; set; }
        public string MunicipioDestino { get; set; }
        public List<MunicipioViewModel> MunicipiosDestino { get; set; } = new List<MunicipioViewModel>();

        [Display(Name = "Meio de Transporte:"), Required(ErrorMessage = "Campo obrigatório!")]
        public EMeioTransporte? MeioTransporteValorID { get; set; }

        [Display(Name = "Data PrevisãoVoo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataPrevisaoVoo { get; set; }

        [Required(ErrorMessage = "Campo obrigatório!")]
        public TimeSpan? HoraPrevisaoVoo { get; set; }

        [Display(Name = "Auxílio Traslado?"), Required(ErrorMessage = "Campo obrigatório!")]
        public bool AuxilioTraslado { get; set; }

        [Display(Name = "Util. Iní. Permanência?")]
        public bool UtilizarInicioPermanenciaPrevisaoVoo { get; set; }

        [Display(Name = "Retorno?"), Required(ErrorMessage = "Campo obrigatório!")]
        public bool Retorno { get; set; }

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(500, ErrorMessage = "A {0} deve possuir no máximo {2} caracteres!"), AllowHtml]
        public string Justificativa { get; set; }

        [Display(Name = "Deslocamento Terrestre?"), Required(ErrorMessage = "Campo obrigatório!")]
        public bool ComDeslocamentoTerrestre { get; set; }

        [Display(Name = "Distância:")]
        public string Distancia { get; set; }

        public string StyleDivMeioTransporteAereo => MeioTransporteValorID == EMeioTransporte.Aéreo ? string.Empty : "style=display:none";
        public string StyleDivMeioTransporteTerrestre => MeioTransporteValorID == EMeioTransporte.Veículo_Próprio ? string.Empty : "style=display:none";
        public string StyleDivRetorno => PrimeiroMunicipioOrigemID.HasValue ? string.Empty : "style=display:none";
        public string StyleDivJustificativaRetorno => Retorno && PrimeiroMunicipioOrigemID.HasValue && MunicipioDestinoID.HasValue && MunicipioDestinoID != PrimeiroMunicipioOrigemID ? string.Empty : "style=display:none";

        public override string ToString()
        {
            return $"{DataHoraInicio.DateTimeToStr()} - {MunicipioOrigem} / {DataHoraFim.DateTimeToStr()} - {MunicipioDestino}";
        }
    }
}