namespace Domain.Logic.Entities.Atendimento.Certidao.PJ
{
    using Architecture;
    using ConstantTypes.Cadastro;
    using Entities.Cadastro.PJ;
    using System;
    using System.Linq;

    public class CertidaoPessoaJuridicaComponenteEmpresa : BaseEntity, IEquatable<CertidaoPessoaJuridicaComponenteEmpresa>
    {
        public CertidaoPessoaJuridicaComponenteEmpresa() { }

        public CertidaoPessoaJuridicaComponenteEmpresa(ComponenteEmpresa componenteEmpresa)
        {
            if (componenteEmpresa.ProfissionalSistemaID.HasValue)
            {
                CpfCnpj = componenteEmpresa.ProfissionalSistema.CpfCnpj;
                Nome = componenteEmpresa.ProfissionalSistema.Nome;
                Formacao = string.Join(",", componenteEmpresa.ProfissionalSistema.TitulosValidos.Select(x => x.DescricaoTitulo));
            }
            else if (componenteEmpresa.EmpresaSistemaID.HasValue)
            {
                CpfCnpj = componenteEmpresa.EmpresaSistema.CpfCnpj;
                Nome = componenteEmpresa.EmpresaSistema.Nome;
            }
            else
            {
                CpfCnpj = componenteEmpresa.CpfCnpj;
                Nome = componenteEmpresa.Nome;
                Formacao = componenteEmpresa.Formacao;
            }

            QualificaoPJID = componenteEmpresa.QualificacaoPJID;
            QuantidadeCotas = componenteEmpresa.QuantidadeCotas;
        }

        public int ComponenteID { get; set; }
        public string Nome { get; set; }
        public string CpfCnpj { get; set; }
        public string Formacao { get; set; }
        public EQualificacaoPJ? QualificaoPJID { get; set; }
        public long QuantidadeCotas { get; set; }
        public int CertidaoPessoaJuridicaID { get; set; }

        public virtual CertidaoPessoaJuridica CertidaoPessoaJuridica { get; set; }

        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Nome))
                AdicionarQuebraDeRegra("Informe o Nome do componente.");

            if (string.IsNullOrEmpty(CpfCnpj))
                AdicionarQuebraDeRegra("Informe o CPF do componente.");

            if (QuantidadeCotas == 0)
                AdicionarQuebraDeRegra("Informe a Qunatidade de Cotas do componente.");

            return EhValido;
        }

        public override bool Equals(object certidaoPessoaJuridicaComponenteEmpresa)
        {
            return Equals(certidaoPessoaJuridicaComponenteEmpresa as CertidaoPessoaJuridicaComponenteEmpresa);
        }

        public bool Equals(CertidaoPessoaJuridicaComponenteEmpresa certidaoPessoaJuridicaComponenteEmpresa)
        {
            return certidaoPessoaJuridicaComponenteEmpresa != null 
                && Nome == certidaoPessoaJuridicaComponenteEmpresa.Nome 
                && CpfCnpj == certidaoPessoaJuridicaComponenteEmpresa.CpfCnpj 
                && Formacao == certidaoPessoaJuridicaComponenteEmpresa.Formacao 
                && QuantidadeCotas == certidaoPessoaJuridicaComponenteEmpresa.QuantidadeCotas 
                && QualificaoPJID == certidaoPessoaJuridicaComponenteEmpresa.QualificaoPJID;
        }
    }
}