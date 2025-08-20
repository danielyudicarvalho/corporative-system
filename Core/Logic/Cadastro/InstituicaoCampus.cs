namespace Core.Logic.Cadastro
{
    using ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class InstituicaoCampus
    {
        public InstituicaoCampus()
        {
            Enderecos = new List<Endereco>();
            Telefones = new List<Telefone>();
            CursosCampus = new List<InstituicaoCurso>();
        }

        public int InstituicaoCampusID { get; set; }
        public int PessoaJuridicaID { get; set; }
        public int MunicipioID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual PessoaJuridica Instituicao { get; set; }
        public virtual Municipio Municipio { get; set; }

        public virtual ICollection<Endereco> Enderecos { get; set; }
        public virtual ICollection<Telefone> Telefones { get; set; }
        public virtual ICollection<InstituicaoCurso> CursosCampus { get; set; }

    }
}
