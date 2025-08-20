namespace Core.Logic.Cadastro
{
    using Autenticacao;
    using System;
    using System.Collections.Generic;
    using RenovacaoTerco;
    using ConstantTypes.Cadastro;

    public class PessoaJuridica : Pessoa
    {
        public PessoaJuridica()
        {
            GrupoAcessos = new List<GrupoAcesso>();
            Filiais = new List<PessoaJuridica>();
            Componentes = new List<ComponenteEmpresa>();
            Modalidades = new List<EntidadeClasseModalidade>();
        }

        public int? PessoaPaiID { get; set; }
        public string RazaoSocial { get; set; }
        public string InscricaoEstadual { get; set; }
        public string InscricaoMunicipal { get; set; }
        public int? NaturezaJuridicaID { get; set; }
        public bool EhMatriz { get; set; }
        public EUF? UnidadeFederativaCartorioJuntaID { get; set; }
        public string ObjetoSocial { get; set; }
        public bool CapitalSocialInformadoNaMatriz { get; set; }
        public decimal? CapitalSocial { get; set; }
        public bool PossuiEngenhariaOuAgronomiaNaRazaoSocial { get; set; }
        public long? QuantidadeCotas { get; set; }
        public int TipoEmpresaValorID { get; set; }
        public DateTime? DataAbertura { get; set; }
        public DateTime? DataFechamento { get; set; }

        public virtual NaturezaJuridica NaturezaJuridica { get; set; }
        public virtual PessoaJuridica Matriz { get; set; }

        public virtual ICollection<GrupoAcesso> GrupoAcessos { get; set; }
        public virtual ICollection<PessoaJuridica> Filiais { get; set; }
        public virtual ICollection<ComponenteEmpresa> Componentes { get; set; }
        public virtual ICollection<AtividadeEconomicaPessoaJuridica> AtividadesEconomicas { get; set; }
        public virtual ICollection<InstituicaoCampus> Campus { get; set; }
        public virtual ICollection<EntidadeClasseModalidade> Modalidades { get; set; }
    }
}
