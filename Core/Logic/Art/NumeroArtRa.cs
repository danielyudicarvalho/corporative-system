namespace Core.Logic.Art
{
    using Autenticacao;
    using System;

    public partial class NumeroArtRa
    {
        public string Numero { get; set; }
        public int Exercicio { get; set; }
        public int Sequencial { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }

        public Usuario Usuario { get; set; }
    }
}
