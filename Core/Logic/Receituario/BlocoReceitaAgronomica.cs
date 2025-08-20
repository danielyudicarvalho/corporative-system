namespace Core.Logic.Receituario
{
    using Art;
    using Autenticacao;
    using Cadastro;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class BlocoReceitaAgronomica
    {
        public BlocoReceitaAgronomica()
        {
            Numeros = new List<NumeroBlocoReceitaAgronomica>();
        }

        public int BlocoReceitaAgronomicaID { get; set; }
        public int ProfissionalID { get; set; }
        public string CpfProfissional { get; set; }
        public string NomeProfissional { get; set; }
        public string NumeroRegistroVisto { get; set; }
        public string NumeroArt { get; set; }
        public int? ArtID { get; set; }
        public DateTime PeriodoEmissao { get; set; }
        public ESituacaoBlocoReceitaAgronomica SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual Art Art { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<NumeroBlocoReceitaAgronomica> Numeros { get; set; }
    }
}
