namespace Wcf.DataContract.Cadastro.Municipio
{
    using Architecture;
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    public class RetornoMunicipioMobile : RetornoBase
    {
        [DataMember]
        public int TotalDeRegistros { get; set; }

        [DataMember]
        public List<MunicipioMobile> Municipios { get; set; } = new List<MunicipioMobile>();
    }
}