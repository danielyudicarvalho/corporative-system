namespace Domain.Logic.Entities.Administracao
{
    using Architecture;
    using Cadastro;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Diaria;
    using Diaria;
    using Diaria.AlcadaAprovacao;
    using GestaoPessoal.Colaborador;
    using System.Collections.Generic;
    using System.Linq;

    public class Cargo : BaseEntity
    {
        public int CargoID { get; set; }
        public string Nome { get; set; }
        public string NomeFeminino { get; set; }
        public bool PertenceEstruturaBasica { get; set; }
        public bool RequerRegistroCREA { get; set; }
        public ETipoBeneficiario TipoBeneficiarioDiariaValorID { get; set; }
        public ESituacaoCargo SituacaoValorID { get; set; }
        public virtual ICollection<PessoaArea> PessoasAreas { get; set; } = new List<PessoaArea>();
        public virtual ICollection<AreaCargo> Areas { get; set; } = new List<AreaCargo>();
        public virtual ICollection<ColaboradorEnquadramentoFuncional> Enquadramentos { get; set; } = new List<ColaboradorEnquadramentoFuncional>();
        public virtual ICollection<Valor> TiposConselho { get; set; } = new List<Valor>();
        public virtual ICollection<DiariaAutorizador> AutorizadoresDiarias { get; set; } = new List<DiariaAutorizador>();
        public virtual ICollection<DiariaAlcadaAprovacaoAprovador> AprovadoresDiarias { get; set; } = new List<DiariaAlcadaAprovacaoAprovador>();


        public IEnumerable<AreaCargo> AreasAtivas(int areaID) => Areas.Where(x => x.SituacaoValorID == ESituacaoCargo.ATIVO && x.AreaID == areaID);

        internal void VerificaSeEstaComSituacao(ESituacaoCargo situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"O cargo {Nome} não está {situacaoValorID.Descricao()}!");
        }

        public bool PossuiSuplente(int areaID)
        {
            return AreasAtivas(areaID).Any(x => x.PossuiFilhosAtivos());
        }

        public bool EnquadramentoFuncionalExigeInfoConselho()
        {
            return TiposConselho.Any();
        }

        public override bool EstadoValido()
        {
            throw new System.NotImplementedException();
        }

        public override string ToString()
        {
            return Nome;
        }

        public string ObterNomeCargoDeAcordoComSexo(ETipoSexo? sexo)
        {
            return !sexo.HasValue || sexo == ETipoSexo.MASCULINO ? Nome : NomeFeminino;
        }
    }
}