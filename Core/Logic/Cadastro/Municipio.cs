using Core.Logic.Administracao;
using System;
using System.Collections.Generic;

namespace Core.Logic.Cadastro
{

    [Serializable]
    public class Municipio
    {

        public Municipio()
        {
            Enderecoes = new List<Endereco>();
            PessoaFisicas = new List<PessoaFisica>();            
            Areas = new List<Area>();
            LocaisVotacao = new List<MunicipioAgrupador>();
        }

        public int MunicipioID { get; set; }
        public int UnidadeFederativaID { get; set; }
        public string Nome { get; set; }
        public int MunicipioIBGE { get; set; }
        public int? MunicipioIDGalera { get; set; }

        public string Descricao => !string.IsNullOrEmpty(Nome) ? Nome + " - " + UnidadeFederativa.UF : "";

        public virtual UnidadeFederativa UnidadeFederativa { get; set; }
        public virtual ICollection<Endereco> Enderecoes { get; set; }
        public virtual ICollection<PessoaFisica> PessoaFisicas { get; set; }        
        public virtual ICollection<Area> Areas { get; set; }
        public virtual ICollection<MunicipioAgrupador> LocaisVotacao { get; set; }
    }
}