using Core.Logic.ConstantTypes;
using System;
using System.Collections.Generic;
using Core.Logic.ConstantTypes.Autenticacao;

namespace Core.Logic.Autenticacao
{
    public partial class Metodo
    {
        public Metodo()
        {
            this.MetodosFilhos = new List<Metodo>();
            this.Perfils = new List<Perfil>();
        }

        public int MetodoID { get; set; }
        public int? MetodoPaiID { get; set; }
        public string NomeApresentacao { get; set; }
        public string Acao { get; set; }
        public string Controle { get; set; }
        public string UrlAcesso { get; set; }

        public EOperacao OperacaoID { get; set; }

        public ESituacao SituacaoID { get; set; }
        public int Ordem { get; set; }
        public bool Visivel { get; set; }
        public int UsuarioID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int ModuloID { get; set; }

        public virtual Metodo MetodoPai { get; set; }
        public virtual Modulo Modulo { get; set; }
        public virtual ICollection<Metodo> MetodosFilhos { get; set; }
        public virtual ICollection<Perfil> Perfils { get; set; }
    }
}
