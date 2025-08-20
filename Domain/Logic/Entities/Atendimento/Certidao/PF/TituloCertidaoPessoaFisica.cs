namespace Domain.Logic.Entities.Atendimento.Certidao.PF
{
    using Architecture;
    using Cadastro.PF.Profissional;
    using System;
    public class TituloCertidaoPessoaFisica : BaseEntity, IEquatable<TituloCertidaoPessoaFisica>
    {
        public TituloCertidaoPessoaFisica() { }
        public TituloCertidaoPessoaFisica(ProfissionalTitulo titulo)
        {
            Titulo = titulo.DescricaoTitulo;
            Atribuicao = titulo.Atribuicao;
            Restricao = titulo.Restricao;
            DataColacaoFormacao = titulo.DataColacaoConclusaoCurso;
            DataFim = titulo.DataFim;
            InstituicaoCampus = titulo.InstituicaoCursoID.HasValue ? titulo.InstituicaoCurso.InstituicaoCampus.Nome : null;
            TipoTitulo = titulo.DataFim.HasValue ? "Provisório" : "Definitivo";
        }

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

        public TituloCertidaoPessoaFisica Clone()
        {
            return new TituloCertidaoPessoaFisica
            {
                Titulo = Titulo,
                Atribuicao = Atribuicao,
                Restricao = Restricao,
                DataColacaoFormacao = DataColacaoFormacao,
                InstituicaoCampus = InstituicaoCampus,
                DataFim = DataFim,
                TipoTitulo = TipoTitulo,
            };
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Titulo))
                AdicionarQuebraDeRegra("Informe o Título!");

            if (DataColacaoFormacao == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a Data da Colação!");

            if (DataFim != null && DataFim < DataColacaoFormacao)
                AdicionarQuebraDeRegra("Data de Vencimento do Título Inválida!");

            if (string.IsNullOrEmpty(TipoTitulo))
                AdicionarQuebraDeRegra("Informe o Tipo do Título!");

            return EhValido;
        }

        public bool Equals(TituloCertidaoPessoaFisica tituloCertidaoPessoaFisica) =>
            Titulo == tituloCertidaoPessoaFisica.Titulo &&
            Atribuicao == tituloCertidaoPessoaFisica.Atribuicao &&
            Restricao == tituloCertidaoPessoaFisica.Restricao &&
            DataColacaoFormacao == tituloCertidaoPessoaFisica.DataColacaoFormacao &&
            InstituicaoCampus == tituloCertidaoPessoaFisica.InstituicaoCampus &&
            DataFim == tituloCertidaoPessoaFisica.DataFim &&
            TipoTitulo == tituloCertidaoPessoaFisica.TipoTitulo;

        public override bool Equals(object obj) =>
            obj is TituloCertidaoPessoaFisica tituloCertidaoPessoaFisica && Equals(tituloCertidaoPessoaFisica);

        //public override int GetHashCode() => (Titulo, Atribuicao, Restricao, DataColacaoFormacao, InstituicaoCampus,
        //    DataFim, TipoTitulo).

    }
}