using Core.Architecture;
using System;
using System.Collections.Generic;

namespace Core.Logic.Cadastro.Curriculo
{
    public class Curriculo : Auditor
    {
        public Curriculo()
        {
            UrlsCurriculo = new List<UrlCurriculo>();
            CursosCurriculo = new List<CursoCurriculo>();
            IdiomasCurriculo = new List<IdiomaCurriculo>();
            Telefones = new List<Telefone>();
            Enderecos = new List<Endereco>();
        }

        public int CurriculoID { get; set; }
        public int ProfissionalSistemaID { get; set; }        
        public string ExperienciaProfissional { get; set; }
        public bool AutorizadoDivulgacao { get; set; }
        public string ApresentacaoPossiveisInteressados { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao{ get; set; }

        public virtual ProfissionalSistema ProfissionalSistema { get; set; }

        public virtual ICollection<Telefone> Telefones { get; set; }
        public virtual ICollection<Endereco> Enderecos { get; set; }

        public virtual ICollection<UrlCurriculo> UrlsCurriculo { get; set; }
        public virtual ICollection<CursoCurriculo> CursosCurriculo { get; set; }
        public virtual ICollection<IdiomaCurriculo> IdiomasCurriculo { get; set; }
    }
}