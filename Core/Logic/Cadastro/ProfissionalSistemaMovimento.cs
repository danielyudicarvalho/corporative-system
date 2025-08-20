namespace Core.Logic.Cadastro
{
    using System;
    using Autenticacao;
    using ConstantTypes;

    public class ProfissionalSistemaMovimento
    {
        public int ProfissionalSistemaMovimentoID { get; set; }
        public int PessoaID { get; set; }
        public ESituacaoProfissionalSistema SituacaoProfissionalValorID { get; set; }
        public EMotivoSituacaoProfissionalSistema? MotivoSituacaoValorID { get; set; }
        public DateTime? DataInicioDesconto { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual ProfissionalSistema Profissional { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
    }
}
