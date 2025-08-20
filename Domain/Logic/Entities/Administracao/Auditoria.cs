using System;
using Domain.Logic.Entities.Autenticacao;

namespace Domain.Logic.Entities.Administracao
{
    public class Auditoria
    {
        public long AuditoriaID { get; set; }
       
        public DateTime Data { get; set; }
        public string Operacao { get; set; }
        public string Tabela { get; set; }
        public string ValorOriginal { get; set; }
        public string NovoValor { get; set; }
        public string Ip { get; set; }
        public int GrupoAcessoPerfilID { get; set; }
        public int UsuarioID { get; set; }

        public virtual Usuario Usuario { get; set; }
        public virtual GrupoAcessoPerfil GrupoAcessoPerfil { get; set; }

        public DateTime? DataFinal { get; set; }

    }
}
