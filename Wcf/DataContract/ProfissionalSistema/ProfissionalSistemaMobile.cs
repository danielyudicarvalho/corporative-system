using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Wcf.DataContract.ProfissionalSistema
{
    [DataContract]
    public class ProfissionalSistemaMobile 
    {
        [DataMember]
        public int PessoaID { get; set; }
        [DataMember]
        public string NumeroRegistro { get; set; }
        [DataMember]
        public string NumeroVisto { get; set; }
        [DataMember]
        public string UFRegistro { get; set; }
        [DataMember]
        public string Cpf { get; set; }
        [DataMember]
        public string Nome { get; set; }
        [DataMember]
        public string RegistroNacionalProfissional { get; set; }

        [DataMember]
        public IEnumerable<ProfissionalTituloMobile> Titulos { get; set; }
    }
}

