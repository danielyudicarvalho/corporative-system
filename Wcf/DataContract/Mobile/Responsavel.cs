namespace Wcf.DataContract.Mobile
{
    using Architecture;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using Poco;

    [Serializable, DataContract]
    public class Responsavel : RetornoBase
    {
        public Responsavel()
        {
            Profissionais = new List<ProfissionalPoco>();
            Empresas = new List<EmpresaPoco>();
        }

        [DataMember(Order = 1, IsRequired = false, EmitDefaultValue = false, Name = "Profissionais")]
        public List<ProfissionalPoco> Profissionais { get; set; }

        [DataMember(Order = 1, IsRequired = false, EmitDefaultValue = false, Name = "Empresas")]
        public List<EmpresaPoco> Empresas { get; set; }
    }
}
