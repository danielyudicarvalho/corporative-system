namespace Domain.Logic.Entities.DepartamentoAssessoriaTecnica
{
    using Administracao;
    using ConstantTypes;
    using System.Collections.Generic;
    using System.Linq;
    using Cadastro.PF.Profissional;
    public class Relato
    {
        public int RelatoID { get; set; }
        public string DescricaoRelato { get; set; }
        public string Voto { get; set; }
        public ESituacaoRelato? SituacaoRelatoValorID { get; set; }
        public bool? AprovacaoAdReferendum { get; set; }
        public int? PessoaAreaID { get; set; }
        public int? ProfissionalSistemaConselheiroRelatorID { get; set; }
        public int? PessoaAreaAprovadorDelegacaoCompetenciaID { get; set; }

        public virtual PessoaArea PessoaArea { get; set; }
        public virtual PessoaArea AprovadorDelegacaoCompetneciaPessoaArea { get; set; }
        public virtual RelatoPessoaFisica RelatoPessoaFisica { get; set; }
        public virtual RelatoPessoaJuridica RelatoPessoaJuridica { get; set; }
        public virtual ProfissionalSistemaConselheiro ConselheiroRelator { get; set; }
        public virtual ICollection<RestricaoRelato> Restricoes { get; set; } = new List<RestricaoRelato>();
        public virtual ICollection<HistoricoRelato> Historicos { get; set; } = new List<HistoricoRelato>();

        internal bool ProcessoEstaAguardandoRelato()
        {
            return Historicos.Any(h => !h.HistoricoRelatoProximoID.HasValue
                && new[] { ESituacaoHistoricoRelato.Relatando, ESituacaoHistoricoRelato.Aguardando_Relato }.Contains(h.SituacaoValorID)
                && (!h.AreaResponsavelProcesso.SituacaoValorID.HasValue || !new[] { ESituacaoAreaResponsavelProcessoAtendimento.TRAMITADO, ESituacaoAreaResponsavelProcessoAtendimento.SUBSTITUÍDO, ESituacaoAreaResponsavelProcessoAtendimento.EXCLUÍDO }.Contains(h.AreaResponsavelProcesso.SituacaoValorID.Value))
                && new[] { ESituacaoProcessoAtendimento.GERADO, ESituacaoProcessoAtendimento.DISTRIBUÍDO }.Contains(h.AreaResponsavelProcesso.Processo.SituacaoValorID));
        }
    }
}