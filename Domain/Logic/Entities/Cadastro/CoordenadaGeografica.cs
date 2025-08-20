namespace Domain.Logic.Entities.Cadastro
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes.Cadastro;
    using System;

    public class CoordenadaGeografica : BaseEntity
    {
        public CoordenadaGeografica() { }

        public CoordenadaGeografica(string latitude, string longitude)
        {
            if (!string.IsNullOrWhiteSpace(latitude) && !string.IsNullOrWhiteSpace(longitude))
                ConverterCoordenadaDDemDMS(latitude.Replace(".", ",").StrToDecimalNull() ?? 0, longitude.Replace(".", ",").StrToDecimalNull() ?? 0);
        }

        public int CoordenadaGeograficaID { get; set; }
        public short LatitudeGrau { get; set; }
        public short LatitudeMinuto { get; set; }
        public decimal LatitudeSegundo { get; set; }
        public short LongitudeGrau { get; set; }
        public short LongitudeMinuto { get; set; }
        public decimal LongitudeSegundo { get; set; }
        public ETipoLatitude TipoPosicaoGeograficaLatitudeValorID { get; set; }
        public ETipoLongitude TipoPosicaoGeograficaLongitudeValorID { get; set; }

        public string Latitude => $"{TipoPosicaoGeograficaLatitudeValorID}: {Math.Abs(LatitudeGrau).ToString().PadLeft(2, '0')}° {Math.Abs(LatitudeMinuto).ToString().PadLeft(2, '0')}' -{Math.Abs(LatitudeSegundo)}";
        public string Longitude => $"{TipoPosicaoGeograficaLongitudeValorID}: {Math.Abs(LongitudeGrau).ToString().PadLeft(3, '0')}° {Math.Abs(LongitudeMinuto).ToString().PadLeft(2, '0')}' -{Math.Abs(LongitudeSegundo)}";

        public decimal LatitudeDecimal => ConverterLatitudeDecimal(); //LatitudeGrau + (LatitudeMinuto * (1m / 60m)) + (LatitudeSegundo * (1m / 60m) * (1m / 60m));

        public decimal LongitudeDecimal => ConverterLongitudeDecimal();//LongitudeGrau + (LongitudeMinuto * (1m / 60m)) + (LongitudeSegundo * (1m / 60m) * (1m / 60m));

        public void Atualizar(CoordenadaGeografica coordenada)
        {
            LatitudeGrau = coordenada.LatitudeGrau;
            LatitudeMinuto = coordenada.LatitudeMinuto;
            LatitudeSegundo = coordenada.LatitudeSegundo;
            LongitudeGrau = coordenada.LongitudeGrau;
            LongitudeMinuto = coordenada.LongitudeMinuto;
            LongitudeSegundo = coordenada.LongitudeSegundo;
        }

        public override string ToString()
        {
            return $"{Latitude} {Longitude}";
        }

        public CoordenadaGeografica Clone()
        {
            return new CoordenadaGeografica
            {
                LatitudeSegundo = LatitudeSegundo,
                LatitudeMinuto = LatitudeMinuto,
                LatitudeGrau = LatitudeGrau,
                TipoPosicaoGeograficaLatitudeValorID = TipoPosicaoGeograficaLatitudeValorID,
                LongitudeSegundo = LongitudeSegundo,
                LongitudeMinuto = LongitudeMinuto,
                LongitudeGrau = LongitudeGrau,
                TipoPosicaoGeograficaLongitudeValorID = TipoPosicaoGeograficaLongitudeValorID
            };
        }

        public void ConverterCoordenadaDDemDMS(decimal latitude, decimal longitude)
        {
            if (!ValidarCoordenadaDD(latitude, longitude)) return;

            AtribuirCoordenadaDMS(latitude, longitude);
            EstadoValido();
        }

        public override bool EstadoValido()
        {
            if (TipoPosicaoGeograficaLatitudeValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Latitude!");

            if (LatitudeGrau > 90)
                AdicionarQuebraDeRegra("Latitude Grau não pode ser maior que 90º!");

            if (LatitudeMinuto > 59)
                AdicionarQuebraDeRegra("Latitude Minuto não pode ser maior que 59 minutos!");

            if (LatitudeSegundo > 59.99M)
                AdicionarQuebraDeRegra("Latitude Segundo não pode ser maior que 59 segundos!");

            if (LatitudeGrau == 0 && LatitudeMinuto == 0 && LatitudeSegundo == 0)
                AdicionarQuebraDeRegra("Latitude não informada!");

            if (TipoPosicaoGeograficaLongitudeValorID == 0)
                AdicionarQuebraDeRegra("Informe a Longitude!");

            if (LongitudeGrau > 180)
                AdicionarQuebraDeRegra("Longitude Grau não pode ser maior que 180º!");

            if (LongitudeMinuto > 59)
                AdicionarQuebraDeRegra("Longitude Minuto não pode ser maior que 59 minutos!");

            if (LongitudeSegundo > 59.99M)
                AdicionarQuebraDeRegra("Longitude Segundo não pode ser maior que 59 segundos!");

            if (LongitudeGrau == 0 && LongitudeMinuto == 0 && LongitudeSegundo == 0)
                AdicionarQuebraDeRegra("Longitude não informada!");

            return EhValido;
        }

        public bool GetHashcode(Object obj)
        {
            if (!(obj is CoordenadaGeografica coordenadaGeografica)) return false;

            return LatitudeGrau == coordenadaGeografica.LatitudeGrau
                && LatitudeMinuto == coordenadaGeografica.LatitudeMinuto
                && LatitudeSegundo == coordenadaGeografica.LatitudeSegundo
                && LongitudeGrau == coordenadaGeografica.LongitudeGrau
                && LongitudeMinuto == coordenadaGeografica.LongitudeMinuto
                && LongitudeSegundo == coordenadaGeografica.LongitudeSegundo
                && TipoPosicaoGeograficaLatitudeValorID == coordenadaGeografica.TipoPosicaoGeograficaLatitudeValorID
                && TipoPosicaoGeograficaLongitudeValorID == coordenadaGeografica.TipoPosicaoGeograficaLongitudeValorID;
        }

        internal void CopiarDadosTela(CoordenadaGeografica coordenadaGeograficaTela)
        {
            TipoPosicaoGeograficaLatitudeValorID = coordenadaGeograficaTela.TipoPosicaoGeograficaLatitudeValorID;
            LatitudeGrau = coordenadaGeograficaTela.LatitudeGrau;
            LatitudeMinuto = coordenadaGeograficaTela.LatitudeMinuto;
            LatitudeSegundo = coordenadaGeograficaTela.LatitudeSegundo;
            TipoPosicaoGeograficaLongitudeValorID = coordenadaGeograficaTela.TipoPosicaoGeograficaLongitudeValorID;
            LongitudeGrau = coordenadaGeograficaTela.LongitudeGrau;
            LongitudeMinuto = coordenadaGeograficaTela.LongitudeMinuto;
            LongitudeSegundo = coordenadaGeograficaTela.LongitudeSegundo;
        }

        private decimal ConverterLatitudeDecimal()
        {
            var graus = TipoPosicaoGeograficaLatitudeValorID == ETipoLatitude.SUL && LatitudeGrau > 0 ? LatitudeGrau * -1 : LatitudeGrau;
            var minutos = TipoPosicaoGeograficaLatitudeValorID == ETipoLatitude.SUL && LatitudeMinuto > 0 ? LatitudeMinuto * -1 : LatitudeMinuto;
            var segundos = TipoPosicaoGeograficaLatitudeValorID == ETipoLatitude.SUL && LatitudeSegundo > 0 ? LatitudeSegundo * -1 : LatitudeSegundo;

            return ConverterCoordenadaDD((short)graus, (short)minutos, segundos);
        }
        private decimal ConverterLongitudeDecimal()
        {
            var graus = TipoPosicaoGeograficaLongitudeValorID == ETipoLongitude.OESTE && LongitudeGrau > 0 ? LongitudeGrau * -1 : LongitudeGrau;
            var minutos = TipoPosicaoGeograficaLongitudeValorID == ETipoLongitude.OESTE && LongitudeMinuto > 0 ? LongitudeMinuto * -1 : LongitudeMinuto;
            var segundos = TipoPosicaoGeograficaLongitudeValorID == ETipoLongitude.OESTE && LongitudeSegundo > 0 ? LongitudeSegundo * -1 : LongitudeSegundo;

            return ConverterCoordenadaDD((short)graus, (short)minutos, segundos);
        }
        private decimal ConverterCoordenadaDD(short grau, short minuto, decimal segundo)
        {
            return grau + minuto * (1m / 60m) + segundo * (1m / 60m) * (1m / 60m);
        }
        private bool ValidarCoordenadaDD(decimal latitude, decimal longitude)
        {
            if (latitude == 0)
                AdicionarQuebraDeRegra("Informe a latitude!");

            if (longitude != 0) return EhValido;

            AdicionarQuebraDeRegra("Informe a longitude!");
            return EhValido;
        }
        private short ObterGraus(decimal valor)
        {
            return Convert.ToInt16(Math.Truncate(valor));
        }
        private short ObterMinutos(decimal valor)
        {
            return Convert.ToInt16(Math.Truncate((valor - ObterGraus(valor)) * 60));
        }
        private decimal ObterSegundos(decimal valor)
        {
            return ((valor - ObterGraus(valor)) * 60 - ObterMinutos(valor)) * 60;
        }
        private void AtribuirCoordenadaDMS(decimal latitude, decimal longitude)
        {
            TipoPosicaoGeograficaLatitudeValorID = latitude >= 0 ? ETipoLatitude.NORTE : ETipoLatitude.SUL;
            TipoPosicaoGeograficaLongitudeValorID = longitude >= 0 ? ETipoLongitude.LESTE : ETipoLongitude.OESTE;

            LatitudeGrau = ObterGraus(latitude);
            LatitudeMinuto = ObterMinutos(latitude);
            LatitudeSegundo = ObterSegundos(latitude);
            LongitudeGrau = ObterGraus(longitude);
            LongitudeMinuto = ObterMinutos(longitude);
            LongitudeSegundo = ObterSegundos(longitude);
        }
    }
}