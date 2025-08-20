using Core.Logic.ConstantTypes.Atendimento;
using Core.Logic.ConstantTypes.Cadastro;

namespace Core.Logic.Atendimento
{
    using Autenticacao;
    using Cadastro;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class CertidaoPessoaFisica
    {
        public CertidaoPessoaFisica()
        {
            Cats = new List<CertidaoAcervoTecnico>();
            Titulos = new List<TituloCertidaoPessoaFisica>();
        }

        public int CertidaoPessoaFisicaID { get; set; }
        public Guid Numero { get; set; }
        public ETipoCertidaoPF TipoCertidaoPFValorID { get; set; }
        public int ProfissionalPessoaID { get; set; }
        public string Nome { get; set; }
        public string RG { get; set; }
        public EUF UFRgID { get; set; }
        public string Titulo { get; set; }
        public string Endereco { get; set; }
        public string InformacoesComplementares { get; set; }
        public int? SeloInicial { get; set; }
        public int? SeloFinal { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime DataValidade { get; set; }
        public int UsuarioCadastroID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public int? ProcessoID { get; set; }
        
        //Não mapeado
        public string NumeroProtocolo { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual Processo Processo { get; set; }
        public virtual ICollection<CertidaoAcervoTecnico> Cats { get; set; }
        public virtual ICollection<TituloCertidaoPessoaFisica> Titulos { get; set; }
    }
}
