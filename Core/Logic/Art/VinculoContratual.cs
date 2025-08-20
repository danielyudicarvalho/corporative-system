using Core.Logic.ConstantTypes.Atendimento;

namespace Core.Logic.Art
{
    using ConstantTypes;
    using System;

    public class VinculoContratual
    {
        public int ContratanteArtID { get; set; }
        public virtual ContratanteArt ContratanteArt { get; set; }

        public DateTime DataInicio { get; set; }
        public DateTime? PrevisaoTermino { get; set; }
        public ETipoVinculo TipoVinculoValorID { get; set; }
        public string DesignacaoCargoFuncao { get; set; }

        public int? UnidadeAdministrativaID { get; set; }
        public virtual UnidadeAdministrativa UnidadeAdministrativa { get; set; }

        public int EnderecoArtID { get; set; }
        public virtual EnderecoArt EnderecoArt { get; set; }
        //public virtual ICollection<AtividadeTecnicaArt> AtividadesTecnicasArt { get; set; }
    }
}
