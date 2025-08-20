namespace Application.ViewModel.Cadastro.Componentes
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class CoordenadaViewModel
    {
        public int? CoordenadaGeograficaID { get; set; }
        public ELongitudeGrau? LongitudeGrau { get; set; }
        public EMinutoCoordenada? LongitudeMinuto { get; set; }
        public decimal? LongitudeSegundo { get; set; }
        public ELatitudeGrau? LatitudeGrau { get; set; }
        public EMinutoCoordenada? LatitudeMinuto { get; set; }
        public decimal? LatitudeSegundo { get; set; }
        public decimal LatitudeDecimal { get; set; }
        public decimal LongitudeDecimal { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }

        [Display(Name = "Posição Geográfica:")]
        public ETipoLatitude? TipoPosicaoGeograficaLatitudeValorID { get; set; }

        [Display(Name = "Posição Geográfica:")]
        public ETipoLongitude? TipoPosicaoGeograficaLongitudeValorID { get; set; }

        public override string ToString()
        {
            return Latitude + " " + Longitude;
        }

        public bool GetHashCode(Object obj)
        {
            if (!(obj is CoordenadaViewModel coordenadaGeografica)) return false;

            return LatitudeGrau == coordenadaGeografica.LatitudeGrau
                   && LatitudeMinuto == coordenadaGeografica.LatitudeMinuto
                   && LatitudeSegundo == coordenadaGeografica.LatitudeSegundo
                   && LongitudeGrau == coordenadaGeografica.LongitudeGrau
                   && LongitudeMinuto == coordenadaGeografica.LongitudeMinuto
                   && LongitudeSegundo == coordenadaGeografica.LongitudeSegundo
                   && TipoPosicaoGeograficaLatitudeValorID == coordenadaGeografica.TipoPosicaoGeograficaLatitudeValorID
                   && TipoPosicaoGeograficaLongitudeValorID == coordenadaGeografica.TipoPosicaoGeograficaLongitudeValorID;
        }
    }
}