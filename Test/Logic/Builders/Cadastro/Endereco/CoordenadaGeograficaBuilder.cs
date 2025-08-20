namespace Test.Logic.Builders.Cadastro.Endereco
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;

    internal class CoordenadaGeograficaBuilder
    {
        private int _coordenadaGeograficaID;
        private short _latitudeGrau;
        private short _latitudeMinuto;
        private decimal _latitudeSegundo;
        private short _longitudeGrau;
        private short _longitudeMinuto;
        private decimal _longitudeSegundo;
        private ETipoLatitude _tipoPosicaoGeograficaLatitudeValorID;
        private ETipoLongitude _tipoPosicaoGeograficaLongitudeValorID;

        internal static CoordenadaGeograficaBuilder CriarUmaNovaCoordenadaGeografica()
        {
            return new CoordenadaGeograficaBuilder();
        }

        internal CoordenadaGeograficaBuilder ComCoordenadaGeograficaID(int coordenadaGeograficaID)
        {
            _coordenadaGeograficaID = coordenadaGeograficaID;
            return this;
        }

        internal CoordenadaGeograficaBuilder ComLatitudeGrau(short latitudeGrau)
        {
            _latitudeGrau = latitudeGrau;
            return this;
        }

        internal CoordenadaGeograficaBuilder ComLatitudeMinuto(short latitudeMinuto)
        {
            _latitudeMinuto = latitudeMinuto;
            return this;
        }

        internal CoordenadaGeograficaBuilder ComLatitudeSegundo(decimal latitudeSegundo)
        {
            _latitudeSegundo = latitudeSegundo;
            return this;
        }

        internal CoordenadaGeograficaBuilder ComLongitudeGrau(short longitudeGrau)
        {
            _longitudeGrau = longitudeGrau;
            return this;
        }

        internal CoordenadaGeograficaBuilder ComLongitudeMinuto(short longitudeMinuto)
        {
            _longitudeMinuto = longitudeMinuto;
            return this;
        }

        internal CoordenadaGeograficaBuilder ComLongitudeSegundo(decimal longitudeSegundo)
        {
            _longitudeSegundo = longitudeSegundo;
            return this;
        }

        internal CoordenadaGeograficaBuilder ComTipoPosicaoGeograficaLatitude(ETipoLatitude tipoPosicaoGeograficaLatitudeValorID)
        {
            _tipoPosicaoGeograficaLatitudeValorID = tipoPosicaoGeograficaLatitudeValorID;
            return this;
        }

        internal CoordenadaGeograficaBuilder ComTipoPosicaoGeograficaLongitude(ETipoLongitude tipoPosicaoGeograficaLongitudeValorID)
        {
            _tipoPosicaoGeograficaLongitudeValorID = tipoPosicaoGeograficaLongitudeValorID;
            return this;
        }

        internal CoordenadaGeografica Criar()
        {
            return new CoordenadaGeografica
            {
                CoordenadaGeograficaID = _coordenadaGeograficaID,
                LatitudeGrau = _latitudeGrau,
                LatitudeMinuto = _latitudeMinuto,
                LatitudeSegundo = _latitudeSegundo,
                LongitudeGrau = _longitudeGrau,
                LongitudeMinuto = _longitudeMinuto,
                LongitudeSegundo = _longitudeSegundo,
                TipoPosicaoGeograficaLatitudeValorID = _tipoPosicaoGeograficaLatitudeValorID,
                TipoPosicaoGeograficaLongitudeValorID = _tipoPosicaoGeograficaLongitudeValorID
            };
        }
    }
}