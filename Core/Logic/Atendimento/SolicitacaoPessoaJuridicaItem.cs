using Core.Logic.ConstantTypes.Atendimento;

namespace Core.Logic.Atendimento
{
    using Art;
    using Cadastro;
    using ConstantTypes;
    using System.Collections.Generic;

    public class SolicitacaoPessoaJuridicaItem
    {
        public SolicitacaoPessoaJuridicaItem()
        {
            Anexos = new List<SolicitacaoItem>();
        }

        public int SolicitacaoPessoaJuridicaItemID { get; set; }
        public int SolicitacaoPessoaJuridicaID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public int? TituloProfissionalID { get; set; }
        public int? CargaHorariaTrabalhoDiaria { get; set; }
        public EFormaContratacao? FormaContratacaoValorID { get; set; }
        public decimal? ProlaboreRemuneracao { get; set; }
        public ECargoDesempenho? CargoDesempenhoValorID { get; set; }
        public EVinculoEmpregaticio? VinculoEmpregaticioValorID { get; set; }
        public int? ArtID { get; set; }
        public string NumeroArt { get; set; }
        public bool ConstaComoResponsavelNaCertidao { get; set; }
        public bool RequerExcepcionalidade { get; set; }
        public int? SolicitacaoExcepcionalidadeID { get; set; }
        public bool VincularSolicitacaoExcepcionalidade { get; set; }

        public virtual SolicitacaoPessoaJuridica SolicitacaoPessoaJuridica { get; set; }
        public virtual ProfissionalSistema ResponsavelTecnico { get; set; }
        public virtual TituloProfissional TituloProfissional { get; set; }
        public virtual Art Art { get; set; }
        public virtual Solicitacao SolicitacaoExcepcionalidade { get; set; }

        public virtual List<SolicitacaoItem> Anexos { get; set; }

        /// <summary>
        /// Campo utilizado na solicitação do serviço de regularização da PJ
        /// </summary>
        public bool ProfissionalParaExclusao => !CargaHorariaTrabalhoDiaria.HasValue && !FormaContratacaoValorID.HasValue && !ProlaboreRemuneracao.HasValue;
    }
}
