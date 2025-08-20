namespace Core.Logic.Financeiro
{
    using Autenticacao;
    using Cadastro;
    using System;

    public class AnuidadeAutomaticaMensagem
    {
        public int AnuidadeAutomaticaMensagemID { get; set; }
        public string Mensagem { get; set; }
        public string TipoMensagem { get; set; }
        public int Exercicio { get; set; }
        public int PessoaID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual Pessoa Pessoa { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
    }
}
