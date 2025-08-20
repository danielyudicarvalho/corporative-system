namespace Core.Logic.Atendimento
{
    using System.Collections.Generic;
    using DepartamentoAssessoriaTecnica;
    using System;
    using System.Linq;
    using ConstantTypes;

    public class ProcessoPessoaJuridica : Processo
    {
        public ProcessoPessoaJuridica()
        {
            ResponsaveisTecnicoProcessoPessoaJuridica = new List<ResponsavelTecnicoProcessoPessoaJuridica>();
        }

        public DateTime? DataValidadeVisto { get; set; }
        public string Restricao { get; set; }

        public virtual ICollection<ResponsavelTecnicoProcessoPessoaJuridica> ResponsaveisTecnicoProcessoPessoaJuridica { get; set; }

        public IEnumerable<ResponsavelTecnicoProcessoPessoaJuridica> ResponsaveisTecnicoProcessoPessoaJuridicaValidos =>
            ResponsaveisTecnicoProcessoPessoaJuridica.Where(x => x.SituacaoValorID == ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO);
    }
}
