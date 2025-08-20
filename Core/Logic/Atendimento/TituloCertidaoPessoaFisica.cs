namespace Core.Logic.Atendimento
{
    using System;

    public class TituloCertidaoPessoaFisica
    {
        public int TituloCertidaoPessoaFisicaID { get; set; }
        public int CertidaoPessoaFisicaID { get; set; }
        public string Titulo { get; set; }
        public string Atribuicao { get; set; }
        public string Restricao { get; set; }
        public DateTime DataColacaoFormacao { get; set; }
        public string InstituicaoCampus { get; set; }
        public DateTime? DataFim { get; set; }
        public string TipoTitulo { get; set; }

        public virtual CertidaoPessoaFisica CertidaoPessoaFisica { get; set; }
    }
}
