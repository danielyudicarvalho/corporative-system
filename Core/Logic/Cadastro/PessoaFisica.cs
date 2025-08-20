namespace Core.Logic.Cadastro
{
    using Autenticacao;
    using System;
    using System.Collections.Generic;
    using Fiscalizacao.FichaVisita;
    using System.Linq;
    using ConstantTypes.Administracao;
    using ConstantTypes.Cadastro;
    using Fiscalizacao.Denuncia;

    public class PessoaFisica : Pessoa
    {
        public PessoaFisica()
        {
            Usuarios = new List<Usuario>();
            FichasDeVisitasFiscalizadas = new List<FichaVisita>();
            Denuncias = new List<DenunciaFiscalizacao>();
        }

        public string RG { get; set; }
        public EUF? UFRG { get; set; }
        public ETipoEstadoCivil? TipoEstadoCivilID { get; set; }
        public ETipoSexo? TipoSexoID { get; set; }
        public DateTime? DataNascimento { get; set; }
        public string Naturalidade { get; set; }
        public int? MunicipioNaturalidadeID { get; set; }
        public int? MunicipioEleitoralID { get; set; }
        public string NomePai { get; set; }
        public string NomeMae { get; set; }
        public EPais? PaisNaturalidadeID { get; set; }
        public EPais? PaisNacionalidadeID { get; set; }
        public ETipoNecessidadeEspecial? TipoNecessidadeEspecialValorID { get; set; }
        public ETipoSanguineo? TipoSanguineoValorID { get; set; }
        public EFatorRH? FatorRHValorID { get; set; }
        public DateTime? DataEmissaoRG { get; set; }
        public int? OrgaoEmissorID { get; set; }
        public string NumeroTituloEleitoral { get; set; }
        public short? ZonaEleitoral { get; set; }
        public short? SecaoEleitoral { get; set; }

        public virtual Municipio Municipio { get; set; }
        public virtual Municipio MunicipioEleitoral { get; set; }
        public virtual OrgaoEmissor OrgaoEmissor { get; set; }
        public virtual ICollection<Usuario> Usuarios { get; set; }
        public virtual ICollection<FichaVisita> FichasDeVisitasFiscalizadas { get; set; }
        public virtual ICollection<DenunciaFiscalizacao> Denuncias { get; set; }

        public string NomeAbreviado
            => !string.IsNullOrEmpty(Nome) && Nome.Length > 3 ? Nome.Substring(0, 3).ToUpper() + PessoaID : Nome;

        public int Idade => !DataNascimento.HasValue ? 0 : DateTime.Now.Month < DataNascimento.Value.Month || (DateTime.Now.Month == DataNascimento.Value.Month && DateTime.Now.Day < DataNascimento.Value.Day) ? DateTime.Now.Year - DataNascimento.Value.Year - 1 : DateTime.Now.Year - DataNascimento.Value.Year;
        public bool EhAgenteFiscalDaFiscalizacao => PessoasAreas.Any() && PessoasAreas.Any(pa => pa.CargoID == (int)ECargo.AGENTE_FISCAL && !pa.DataFinal.HasValue);
    }
}
