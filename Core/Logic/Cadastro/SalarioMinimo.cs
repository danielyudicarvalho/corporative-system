namespace Core.Logic.Cadastro
{
    using Autenticacao;
    using System;

    public class SalarioMinimo
    {
        public int SalarioMinimoID { get; set; }
        public decimal Valor { get; set; }
        public int Exercicio { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public Usuario UsuarioCadastro { get; set; }
        public Usuario UsuarioAtualizacao { get; set; }
    }
}
