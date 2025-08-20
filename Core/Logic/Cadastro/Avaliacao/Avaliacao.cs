using System;
using System.Collections.Generic;
using Core.Architecture;
using Core.Logic.Autenticacao;
using Core.Logic.ConstantTypes;

namespace Core.Logic.Cadastro.Avaliacao
{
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

        public bool Finalizada =>  SituacaoValorID == ESituacaoAvaliacao.ATIVO && DataInicial <= DateTime.Today && DataFinal < DateTime.Today;

        public bool PodeImprimir => SituacaoValorID == ESituacaoAvaliacao.ATIVO && DateTime.Today > DataFinal.Date;
    }
}