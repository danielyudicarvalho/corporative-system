namespace Core.Logic.DepartamentoAssessoriaTecnica
{
    using System;
    using Art;
    using Autenticacao;
    using ConstantTypes;
    using Atendimento;

    public class ArtProcessoPessoaFisica
    {
        public int ArtProcessoPessoaFisicaID { get; set; }
        public int ProcessoID { get; set; }
        public string NumeroArt { get; set; }
        public string TipoArt { get; set; }
        public string Contratante { get; set; }
        public int? ArtID { get; set; }
        public int? SolicitacaoItemArtID { get; set; }
        public int? ArtProcessoPessoaFisicaAnteriorID { get; set; }
        public ESituacaoArtProcessoPessoaFisica SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ProcessoPessoaFisica ProcessoPessoaFisica { get; set; }
        public virtual Art Art { get; set; }
        public virtual SolicitacaoItemArt SolicitacaoItemArt { get; set; }
        public virtual ArtProcessoPessoaFisica ArtProcessoPessoaFisicaAnterior { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
    }
}
