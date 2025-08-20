namespace Domain.Logic.Entities.Cadastro
{
    using Administracao;
    using Architecture;
    using Commons.Util;
    using ConstantTypes.Cadastro;
    using Diaria.DeslocamentoTerrestre;
    using PF;
    using System;
    using System.Collections.Generic;

    [Serializable]
    public class Municipio : BaseEntity
    {
        public int MunicipioID { get; set; }
        public int UnidadeFederativaID { get; set; }
        public string Nome { get; set; }
        public int MunicipioIBGE { get; set; }
        public int? MunicipioIDGalera { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string Descricao => !string.IsNullOrEmpty(Nome) ? $"{Nome} - {UnidadeFederativa?.UF}" : string.Empty;

        public EUF UF => UnidadeFederativaID > 0 ? (EUF)UnidadeFederativaID : 0; 


        public virtual UnidadeFederativa UnidadeFederativa { get; set; }

        public virtual ICollection<Endereco> Enderecos { get; set; } = new List<Endereco>();
        public virtual ICollection<PessoaFisica> PessoaFisicas { get; set; } = new List<PessoaFisica>();
        public virtual ICollection<Area> Areas { get; set; } = new List<Area>();
        public virtual ICollection<MunicipioAgrupador> LocaisVotacao { get; set; } = new List<MunicipioAgrupador>();
        public virtual ICollection<DiariaDeslocamentoTerrestre> DiariasDeslocamentoTerrestreDestino { get; set; } = new List<DiariaDeslocamentoTerrestre>();
        public virtual ICollection<DiariaDeslocamentoTerrestre> DiariasDeslocamentoTerrestreOrigem { get; set; } = new List<DiariaDeslocamentoTerrestre>();

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public override string ToString()
        {
            return Descricao;
        }

        public void VerificaSePertenceAoEstado(EUF uf)
        {
            if (UnidadeFederativa?.UnidadeFederativaID == (int)uf) return;

            AdicionarQuebraDeRegra($"O município {Nome} não pertence a unidade federativa do {uf.Descricao()}!");
        }
    }
}