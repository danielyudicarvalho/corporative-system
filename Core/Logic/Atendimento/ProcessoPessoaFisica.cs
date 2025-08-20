namespace Core.Logic.Atendimento
{
    using System.Collections.Generic;
    using DepartamentoAssessoriaTecnica;
    using System.Linq;
    using ConstantTypes;

    public class ProcessoPessoaFisica : Processo
    {
        public ProcessoPessoaFisica()
        {
            Titulos = new List<TituloProcessoPessoaFisica>();
            Arts = new List<ArtProcessoPessoaFisica>();
        }

        public string RegistroNacionalProfissional { get; set; }
        public bool EhSecai { get; set; }

        public virtual ICollection<TituloProcessoPessoaFisica> Titulos { get; set; }
        public virtual ICollection<ArtProcessoPessoaFisica> Arts { get; set; }
        public IEnumerable<ArtProcessoPessoaFisica> ArtsValidas => Arts.Where(x => x.SituacaoValorID == ESituacaoArtProcessoPessoaFisica.ATIVA
            && (x.Art == null || !new[] { ESituacaoART.CANCELADA, ESituacaoART.SUBSTITUÍDA, ESituacaoART.NULA }.Contains(x.Art.SituacaoValorID)));
    }
}