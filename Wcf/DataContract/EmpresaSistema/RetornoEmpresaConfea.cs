namespace Wcf.DataContract.EmpresaSistema
{
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using Architecture;
    public class RetornoEmpresaConfea : RetornoBase
    {
        [DataMember]
        public IEnumerable<EmpresaSistemaConfea> Empresas { get; set; } = new List<EmpresaSistemaConfea>();

        [DataMember]
        public int TotalDeRegistros { get; set; }
    }
}