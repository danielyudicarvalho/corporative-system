namespace Wcf.DataContract.ConfeaService
{
    using Architecture;
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using Commons.Util;

    [DataContract]
    public class EnviarAnuidadeEParcelaDoProfissional : RetornoBase
    {
        public EnviarAnuidadeEParcelaDoProfissional()
        {
            Mensagens = new List<Mensagem>();
        }

        [DataMember]
        public List<Mensagem> Mensagens { get; set; }
    }
}