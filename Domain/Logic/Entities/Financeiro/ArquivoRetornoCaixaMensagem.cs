namespace Domain.Logic.Entities.Financeiro
{
    using Autenticacao;
    using System;
    using static System.DateTime;

    public class ArquivoRetornoCaixaMensagem
    {
        public ArquivoRetornoCaixaMensagem()
        {
        }

        public ArquivoRetornoCaixaMensagem(string mensagem, int usuarioID)
        {
            Mensagem = mensagem;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int ArquivoRetornoMensagemID { get; set; }
        public int ArquivoRetornoID { get; set; }
        public string Mensagem { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }

        public virtual ArquivoRetornoCaixa ArquivoRetornoCaixa { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
    }
}