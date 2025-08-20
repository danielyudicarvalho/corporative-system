namespace Domain.Logic.Entities.Cadastro.RenovacaoTerco
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using PJ;
    using System;

    public class EntidadeClasseModalidade : Auditor
    {
        public int EntidadeClasseModalidadeID { get; set; }
        public int PessoaJuridicaID { get; set; }
        public EModalidadeCurso ModalidadeCursoValorID { get; set; }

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
    }
}