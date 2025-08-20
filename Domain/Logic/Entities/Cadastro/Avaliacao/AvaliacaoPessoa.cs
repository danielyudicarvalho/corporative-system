namespace Domain.Logic.Entities.Cadastro.Avaliacao
{
    using System.Linq;
    using PF;
    using System.Collections.Generic;
    using Architecture;
    using ConstantTypes;
    public class AvaliacaoPessoa : Auditor
    {
        public AvaliacaoPessoa()
        {
            RespostasPares = new List<AvaliacaoRespostaPessoa>();
        }

        public int AvaliacaoPessoaID { get; set; }
        public int AvaliacaoID { get; set; }
        public int PessoaAvaliadorID { get; set; }
        public int PessoaAvaliadoID { get; set; }

        public virtual Avaliacao Avaliacao { get; set; }
        public virtual PessoaFisica Avaliador { get; set; }
        public virtual PessoaFisica Avaliado { get; set; }

        public virtual ICollection<AvaliacaoRespostaPessoa> RespostasPares { get; set; }

        public bool PodeSerEditadoOuRemovido => Avaliacao.SituacaoValorID != ESituacaoAvaliacao.ATIVO;

        public bool JaAvaliou => RespostasPares.Any(x => x.SituacaoValorID == ESituacao.ATIVO && x.AvaliacaoPessoaID == AvaliacaoPessoaID);

    }
}
