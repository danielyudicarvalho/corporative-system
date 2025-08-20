namespace Domain.Logic.Entities.DepartamentoAssessoriaTecnica
{

    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Galera;
    using System;    
    using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
    using System.Linq;
    using Entities.Art;
    using static System.DateTime;
    public class ArtProcessoPessoaJuridica
    {
        public ArtProcessoPessoaJuridica() { }

        public ArtProcessoPessoaJuridica(SolicitacaoItemArt item, int usuarioID)
        {
            NumeroArt = item.NumeroArt;
            TipoArt = item.TipoArt;
            Contratante = item.Contratante;
            ArtID = item.ArtID;
            SolicitacaoItemArtID = item.SolicitacaoItemArtID;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoArtProcessoPessoaJuridica.ATIVA;
        }

        public int ArtProcessoPessoaJuridicaID { get; set; }
        public int ProcessoID { get; set; }
        public string NumeroArt { get; set; }
        public string TipoArt { get; set; }
        public string Contratante { get; set; }
        public int? ArtID { get; set; }
        public int? SolicitacaoItemArtID { get; set; }
        public int? ArtProcessoPessoaJuridicaAnteriorID { get; set; }
        public ESituacaoArtProcessoPessoaJuridica SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ProcessoPessoaJuridica ProcessoPessoaJuridica { get; set; }
        public virtual Art Art { get; set; }
        public virtual SolicitacaoItemArt SolicitacaoItemArt { get; set; }
        public virtual ArtProcessoPessoaJuridica ArtProcessoPessoaJuridicaAnterior { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public ArtSistemaLegado ArtSistemaLegado { get; set; }

        public bool ArtPodeSerImpressa => Art != null && new[] { ESituacaoART.ATIVA, ESituacaoART.BAIXADA }.Contains(Art.SituacaoValorID);

        public void Substituir(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
            SituacaoValorID = ESituacaoArtProcessoPessoaJuridica.SUBSTITUÍDA;
        }

        public string ObterNumeroParaSerExibido()
        {
            if (!ArtID.HasValue) return NumeroArt;

            return Art.ObterSituacoesQuePermitemVisualizarNumeroART().Contains(Art.SituacaoValorID) ? NumeroArt : Art.NumeroArtFormatado;
        }
    }
}
