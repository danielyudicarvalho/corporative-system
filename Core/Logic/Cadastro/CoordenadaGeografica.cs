using Core.Logic.ConstantTypes.Cadastro;

namespace Core.Logic.Cadastro
{
    using ConstantTypes;

    public class CoordenadaGeografica
    {
        public int CoordenadaGeograficaID { get; set; }

        public short LatitudeGrau { get; set; }
        public short LatitudeMinuto { get; set; }
        public decimal LatitudeSegundo { get; set; }

        public short LongitudeGrau { get; set; }
        public short LongitudeMinuto { get; set; }
        public decimal LongitudeSegundo { get; set; }

        public ETipoLatitude TipoPosicaoGeograficaLatitudeValorID { get; set; }
        public ETipoLongitude TipoPosicaoGeograficaLongitudeValorID { get; set; }

        public string Latitude => TipoPosicaoGeograficaLatitudeValorID + ": " + LatitudeGrau.ToString().PadLeft(2, '0') + "° " + LatitudeMinuto.ToString().PadLeft(2, '0') + "' -" + LatitudeSegundo;
        public string Longitude => TipoPosicaoGeograficaLongitudeValorID + ": " + LongitudeGrau.ToString().PadLeft(3, '0') + "° " + LongitudeMinuto.ToString().PadLeft(2, '0') + "' -" + LongitudeSegundo;

        public override string ToString()
        {
            return Latitude + " " + Longitude;
        }

        public CoordenadaGeografica Clone()
        {
            return new CoordenadaGeografica
            {
                LatitudeSegundo = LatitudeSegundo,
                LatitudeMinuto = LatitudeMinuto,
                LatitudeGrau =  LatitudeGrau,
                TipoPosicaoGeograficaLatitudeValorID = TipoPosicaoGeograficaLatitudeValorID,
                LongitudeSegundo = LongitudeSegundo,
                LongitudeMinuto = LongitudeMinuto,
                LongitudeGrau =  LongitudeGrau,
                TipoPosicaoGeograficaLongitudeValorID =  TipoPosicaoGeograficaLongitudeValorID
            };
        }
    }

}
