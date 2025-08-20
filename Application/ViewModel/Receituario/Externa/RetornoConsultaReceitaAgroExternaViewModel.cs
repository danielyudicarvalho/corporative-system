namespace Application.ViewModel.Receituario.Externa
{
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    [DataContract]
    public class RetornoConsultaReceitaAgroExternaViewModel
    {
        public RetornoConsultaReceitaAgroExternaViewModel()
        {
            Mensagens = new List<RetornoReceitaAgroExternaMensagemViewModel>();
        }

        [DataMember]
        public string NumeroReceita { get; set; }

        [DataMember]
        public string Situacao { get; set; }

        [DataMember]
        public List<RetornoReceitaAgroExternaMensagemViewModel> Mensagens { get; set; }
    }
}