using System;
using Core.Logic.Autenticacao;
using Core.Logic.ConstantTypes;

namespace Core.Logic.Administracao.Notificacao
{
    public class NotificacaoLida
    {
        public int UsuarioID { get; set; }
        public int NotificacaoID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public virtual Notificacao Notificacao { get; set; }
        public virtual Usuario Usuario { get; set; }

    }
}
