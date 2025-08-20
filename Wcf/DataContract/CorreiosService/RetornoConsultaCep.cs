namespace Wcf.DataContract.CorreiosService
{
    using System.Collections.Generic;
    public class RetornoConsultaCep
    {
        public List<ConsultaCep> itens { get; set; }
        public List<string>  msgs {get;set;} = new List<string>();
    }
}
