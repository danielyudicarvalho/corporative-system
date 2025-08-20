namespace Commons.Util
{
    using System;
    public enum ETipoMensagem
    {
        INFORMATIVO = 1,
        SUCESSO,
        AVISO,
        ERRO,
        ERRO_DE_VALIDAÇÃO
    }
    [Serializable]
    public class Mensagem
    {

        public Mensagem(string mensagem, ETipoMensagem tipo)
        {
            Texto = mensagem;
            Tipo = tipo;
        }

        public Mensagem(int codigoMensagem, string mensagem, ETipoMensagem tipo)
        {
            CodigoMensagem = codigoMensagem;
            Texto = mensagem;
            Tipo = tipo;
        }

        public override string ToString()
        {
            return Texto;
        }

        public string Texto { get; set; }
        public int CodigoMensagem { get; set; }
        public ETipoMensagem Tipo { get; set; }
    }
}
