namespace Wcf.DataContract.EmpresaSistema
{
    using Architecture;
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    public class RetornoEmpresaMobile : RetornoBase
    {
        [DataMember]
        public int TotalDeRegistros { get; set; }

        [DataMember]
        public IEnumerable<EmpresaSistemaMobile> Empresas { get; set; } = new List<EmpresaSistemaMobile>();
    }
}