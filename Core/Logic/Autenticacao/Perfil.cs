using System;
using System.Collections.Generic;
using Core.Logic.ConstantTypes;
using Core.Logic.ConstantTypes.Autenticacao;

namespace Core.Logic.Autenticacao
{
    public partial class Perfil
    {
        public Perfil()
        {
            this.GrupoAcessoPerfils = new List<GrupoAcessoPerfil>();
            this.Metodoes = new List<Metodo>();
        }

        public int PerfilID { get; set; }
        public string Nome { get; set; }
        public ESituacao SituacaoID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int Peso { get; set; }
        public EGrupoPerfil GrupoPerfilID { get; set; }

        public virtual ICollection<GrupoAcessoPerfil> GrupoAcessoPerfils { get; set; }
       
        public virtual ICollection<Metodo> Metodoes { get; set; }


    }
}
