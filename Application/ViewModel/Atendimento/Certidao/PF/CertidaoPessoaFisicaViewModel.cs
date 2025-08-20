namespace Application.ViewModel.Atendimento.Certidao.PF
{
    using System.Collections.Generic;
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    public class CertidaoPessoaFisicaViewModel
    {
        public int CertidaoPessoaFisicaID { get; set; }
        public Guid Numero { get; set; }
        public ETipoCertidaoPF TipoCertidaoPFValorID { get; set; }
        public int ProfissionalPessoaID { get; set; }
        public string Nome { get; set; }
        public string RG { get; set; }
        public EUF UFRgID { get; set; }
        public string NumeroRegistro { get; set; }
        public string NumeroVisto { get; set; }
        public string RegistroNacionalProfissional { get; set; }
        public EUF UFRegistroValorID { get; set; }
        public string Titulo { get; set; }
        public string Endereco { get; set; }
        public string InformacoesComplementares { get; set; }
        public int? SeloInicial { get; set; }
        public int? SeloFinal { get; set; }
        public DateTime? DataRegistro { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataValidade { get; set; }
        public string UsuarioCadastro { get; set; }
        public ESituacaoCertidaoPessoaFisica SituacaoValorID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioAtualizacao{ get; set; }
        public int? ProcessoID { get; set; }
        public int? ContraprovaCertidaoPessoaFisicaID { get; set; }
        public bool EstaValida { get; protected set; }
        public bool EhCat { get; protected set; }
        public Guid? ArquivoID { get; set; }
        public List<CertidaoAcervoTecnicoViewModel> Cats { get; set; } = new List<CertidaoAcervoTecnicoViewModel>();


    }
}
