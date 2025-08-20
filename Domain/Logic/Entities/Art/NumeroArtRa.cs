namespace Domain.Logic.Entities.Art
{
    using Autenticacao;
    using System;
    using static System.DateTime;

    public class NumeroArtRa
    {
        public NumeroArtRa() { }

        public NumeroArtRa(string numero, int sequencial, int exercicio, int usuarioID)
        {
            Numero = numero;
            Sequencial = sequencial;
            Exercicio = exercicio;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public string Numero { get; set; }
        public int Exercicio { get; set; }
        public int Sequencial { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }

        public Usuario Usuario { get; set; }
    }
}