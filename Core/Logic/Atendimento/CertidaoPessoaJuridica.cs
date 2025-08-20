using Core.Logic.ConstantTypes.Atendimento;

namespace Core.Logic.Atendimento
{
    using Autenticacao;
    using Cadastro;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class CertidaoPessoaJuridica
    {
        public CertidaoPessoaJuridica()
        {
            AtividadesEconomicas = new List<CertidaoPessoaJuridicaAtividadeEconomica>();
            ComponentesEmpresa = new List<CertidaoPessoaJuridicaComponenteEmpresa>();
        }

        public int CertidaoPessoaJuridicaID { get; set; }
        public Guid Numero { get; set; }
        public ETipoCertidaoPJ TipoCertidaoPJValorID { get; set; }
        public int EmpresaPessoaID { get; set; }
        public string RazaoSocial { get; set; }
        public string ObjetoSocial { get; set; }
        public string Endereco { get; set; }
        public string Cep { get; set; }
        public decimal CapitalSocial { get; set; }
        public string NaturezaJuridica { get; set; }
        public string Restricao { get; set; }
        public string ProfissionalEmOutraEmpresa { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime DataValidade { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public int? ProcessoID { get; set; }
        public string NumeroProtocolo { get; set; }

        public virtual EmpresaSistema EmpresaSistema { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Processo Processo { get; set; }
        public virtual ICollection<CertidaoPessoaJuridicaAtividadeEconomica> AtividadesEconomicas { get; set; }
        public virtual ICollection<CertidaoPessoaJuridicaComponenteEmpresa> ComponentesEmpresa { get; set; }
    }
}
