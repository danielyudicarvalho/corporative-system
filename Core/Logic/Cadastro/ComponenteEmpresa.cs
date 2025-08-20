using Core.Logic.ConstantTypes.Cadastro;

namespace Core.Logic.Cadastro
{
    using ConstantTypes;

    public class ComponenteEmpresa
    {
        public int ComponenteEmpresaID { get; set; }
        public int PessoaID { get; set; }
        public int? ProfissionalSistemaID { get; set; }
        public int? EmpresaSistemaID { get; set; }
        public string Nome { get; set; }
        public string CpfCnpj { get; set; }
        public EQualificacaoPJ? QualificacaoPJID { get; set; }
        public string Formacao { get; set; }
        public int? GrauInstrucaoValorID { get; set; }
        public long QuantidadeCotas { get; set; }

        public virtual PessoaJuridica PessoaJuridica { get; set; }
        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual EmpresaSistema EmpresaSistema { get; set; }

        public string NomeComponente => PessoaJuridica.TipoEmpresaValorID == (int)ETipoEmpresa.Consórcio ?
            (EmpresaSistemaID.HasValue ? EmpresaSistema.Nome : Nome) : ProfissionalSistema == null ? Nome : ProfissionalSistema.Nome;
        public string CpfCnpjComponente => PessoaJuridica.TipoEmpresaValorID == (int)ETipoEmpresa.Consórcio ?
            (EmpresaSistemaID.HasValue ? EmpresaSistema.CpfCnpj : CpfCnpj) : ProfissionalSistema == null ? CpfCnpj : ProfissionalSistema.CpfCnpj;
    }
}
