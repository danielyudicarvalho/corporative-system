using System;
using Core.Architecture;
using Core.Logic.Autenticacao;
using Core.Logic.ConstantTypes;

namespace Core.Logic.Cadastro.RenovacaoTerco
{
    public class EntidadeClasseCalendarioRenovacaoTerco : Auditor
    {
        public int EntidadeClasseCalendarioRenovacaoTercoID { get; set; }
        public int CalendarioRenovacaoTercoID { get; set; }
        public int EntidadeClassePessoaID { get; set; }

        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public bool EstaAtiva => SituacaoValorID == ESituacao.ATIVO;

        //Não mapeado
        public bool Selecionado { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual PessoaJuridica EntidadeClasse { get; set; }
        public virtual CalendarioRenovacaoTerco CalendarioRenovacaoTerco { get; set; }

    }
}
