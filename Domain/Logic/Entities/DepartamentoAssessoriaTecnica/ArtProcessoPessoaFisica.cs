namespace Domain.Logic.Entities.DepartamentoAssessoriaTecnica
{
    using Art;
    using Atendimento;
    using Autenticacao;
    using ConstantTypes;
    using Galera;
    using System;
    using System.Linq;
    using static System.DateTime;

    public class ArtProcessoPessoaFisica
    {
        public ArtProcessoPessoaFisica() { }

        public ArtProcessoPessoaFisica(SolicitacaoItemArt item, int usuarioID)
        {
            NumeroArt = item.NumeroArt;
            TipoArt = item.TipoArt;
            Contratante = item.Contratante;
            ArtID = item.ArtID;
            SolicitacaoItemArtID = item.SolicitacaoItemArtID;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoArtProcessoPessoaFisica.ATIVA;
        }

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
        public ArtSistemaLegado ArtSistemaLegado { get; set; }

        public bool ArtPodeSerImpressa => Art != null && new[] { ESituacaoART.ATIVA, ESituacaoART.BAIXADA, ESituacaoART.CONCLUÍDA }.Contains(Art.SituacaoValorID);

        public void Substituir(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
            SituacaoValorID = ESituacaoArtProcessoPessoaFisica.SUBSTITUÍDA;
        }

        public string ObterNumeroParaSerExibido()
        {
            if (!ArtID.HasValue) return NumeroArt;

            return Art.ObterSituacoesQuePermitemVisualizarNumeroART().Contains(Art.SituacaoValorID) ? NumeroArt : Art.NumeroArtFormatado;
        }
    }
}