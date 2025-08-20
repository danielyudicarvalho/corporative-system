namespace Application.ViewModel.Receituario.Externa
{
    using System.Runtime.Serialization;

    [DataContract]
    public class ConsultaReceitaAgroExternaWbsViewModel
    {
        [DataMember]
        public string ChaveAcesso { get; set; }

        [DataMember]
        public string CpfProfissional { get; set; }

        [DataMember]
        public string NumeroReceitaExterna { get; set; }
    }
}