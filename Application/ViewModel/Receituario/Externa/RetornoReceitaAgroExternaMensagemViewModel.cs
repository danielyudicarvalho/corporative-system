namespace Application.ViewModel.Receituario.Externa
{
    using System.Runtime.Serialization;

    [DataContract]
    public class RetornoReceitaAgroExternaMensagemViewModel
    {
        [DataMember]
        public int Codigo { get; set; }

        [DataMember]
        public string Mensagem { get; set; }
    }
}