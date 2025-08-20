namespace Wcf.DataContract.Mobile
{
    using Architecture;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using Poco;

    [Serializable, DataContract]
    public class Contratante : RetornoBase
    {
        public Contratante()
        {
            Contratantes = new List<PessoaPoco>();
        }
        [DataMember(Order = 1, IsRequired = false, EmitDefaultValue = false, Name = "Contratantes")]
        public List<PessoaPoco> Contratantes { get; set; }
    }
}
