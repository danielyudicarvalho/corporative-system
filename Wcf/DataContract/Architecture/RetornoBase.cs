namespace Wcf.DataContract.Architecture
{
    using System.Runtime.Serialization;

    [DataContract]
    public class RetornoBase
    {
        public RetornoBase()
        {
            EhValido = true;
        }

        [DataMember]
        public bool EhValido { get; set; }

        [DataMember]
        public string Mensagem { get; set; }

        [DataMember]
        public int CodigoMensagem { get; set; }


        public void AdicionarQuebraDeRegra(string mensagem)
        {
            AdicionarQuebraDeRegra(mensagem,0);
        }

        public void AdicionarQuebraDeRegra(string mensagem, int codigoMensagem)
        {
            EhValido = false;
            Mensagem = mensagem;
            CodigoMensagem = codigoMensagem;
        }
    }
}