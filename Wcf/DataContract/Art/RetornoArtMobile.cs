namespace Wcf.DataContract.Art
{
    using Architecture;
    using Domain.Logic.Entities.Art.SincronizacaoMobile;
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    public class RetornoArtMobile : RetornoBase
    {
        public RetornoArtMobile()
        {
            EhValido = true;
        }

        [DataMember]
        public int TotalDeRegistros { get; set; }

        [DataMember]
        public List<ArtJsonSincronizacaoMobile> Arts { get; set; } = new List<ArtJsonSincronizacaoMobile>();
    }
}