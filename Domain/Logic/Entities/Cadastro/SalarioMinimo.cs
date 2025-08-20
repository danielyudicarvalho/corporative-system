namespace Domain.Logic.Entities.Cadastro
{
    using Autenticacao;
    using ConstantTypes;
    using System;

    public class SalarioMinimo
    {
        public int SalarioMinimoID { get; set; }
        public decimal Valor { get; set; }
        public int Exercicio { get; set; }
        public ESituacaoSalarioMinimo SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
    }
}