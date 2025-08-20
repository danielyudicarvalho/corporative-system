namespace Application.ViewModel.Receituario.Externa
{
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    [DataContract]
    public class RetornoReceitaAgroExternaViewModel
    {
        public RetornoReceitaAgroExternaViewModel()
        {
            Mensagens = new List<RetornoReceitaAgroExternaMensagemViewModel>();
        }

        [DataMember]
        public string Status { get; set; }

        [DataMember]
        public string Situacao { get; set; }

        [DataMember]
        public List<RetornoReceitaAgroExternaMensagemViewModel> Mensagens { get; set; }
    }
}