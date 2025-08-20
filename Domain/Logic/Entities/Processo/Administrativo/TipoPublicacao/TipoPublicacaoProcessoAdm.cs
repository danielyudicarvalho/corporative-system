using System;
using System.Collections.Generic;
using Domain.Architecture;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Autenticacao;

namespace Domain.Logic.Entities.Processo.Administrativo.TipoPublicacao
{
    public class TipoPublicacaoProcessoAdm : BaseEntity
    {
        public TipoPublicacaoProcessoAdm()
        {
            TipoPublicacoes = new List<ProcessoAdmTipoPublicacao>();
        }

        public int TipoPublicacaoProcessoAdmID { get; set; }
        public string Descricao { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<ProcessoAdmTipoPublicacao> TipoPublicacoes { get; set; }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}