namespace Domain.Logic.Entities.Cadastro.Avaliacao
{
    using System.Linq;
    using System;
    using System.Collections.Generic;
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using  static  System.DateTime;
    public class Avaliacao : Auditor
    {
        public Avaliacao()
        {
            AvaliacaoPerguntas = new List<AvaliacaoPergunta>();
            ParesAvaliacao = new List<AvaliacaoPessoa>();
        }

        public int AvaliacaoID { get; set; }
        public string Descricao { get; set; }
        public DateTime DataInicial { get; set; }
        public DateTime DataFinal { get; set; }
        public ESituacaoAvaliacao SituacaoValorID { get; set; }
        public ETipoAvaliacao TipoAvaliacaoID  { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<AvaliacaoPergunta> AvaliacaoPerguntas { get; set; }
        public virtual ICollection<AvaliacaoPessoa> ParesAvaliacao { get; set; }

        public bool PodeAlterar => SituacaoValorID == ESituacaoAvaliacao.PENDENTE;

        public bool Finalizada =>  SituacaoValorID == ESituacaoAvaliacao.ATIVO && DataInicial <= Today && DataFinal < Today;

        public bool PodeImprimir => SituacaoValorID == ESituacaoAvaliacao.ATIVO && Today > DataFinal.Date;


        public bool PodeCancelar()
        {
            return SituacaoValorID != ESituacaoAvaliacao.CANCELADO && !ParesAvaliacao.Any(p => p.RespostasPares.Any());
        }

        public void Cancelar(int usuarioID)
        {
            if(!PodeCancelar()) return;
            
            SituacaoValorID = ESituacaoAvaliacao.CANCELADO;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
    }
}