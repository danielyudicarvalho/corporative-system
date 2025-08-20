namespace Wcf.DataContract.CorreiosService
{
    using System.Runtime.Serialization;
    using Wcf.DataContract.Architecture;

    [DataContract]
    public class ConsultaCep : RetornoBase
    {
        [DataMember]
        public string Bairro { get; set; }

        [DataMember]
        public string Cep { get; set; }

        [DataMember]
        public string Cidade { get; set; }

        [DataMember]
        public string Logradouro { get; set; }

        [DataMember]
        public string UF { get; set; }       
        

        private string localidade; 

        [DataMember]
        public string Localidade  
        {
            get { return localidade; }
            set { 
                localidade = value;
                Cidade = value;
            }
        }
    }    
}