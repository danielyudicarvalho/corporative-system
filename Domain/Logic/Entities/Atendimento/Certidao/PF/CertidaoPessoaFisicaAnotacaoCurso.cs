namespace Domain.Logic.Entities.Atendimento.Certidao.PF
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System;
    using static System.DateTime;

    public class CertidaoPessoaFisicaAnotacaoCurso : BaseEntity
    {
        public CertidaoPessoaFisicaAnotacaoCurso() { }
        public CertidaoPessoaFisicaAnotacaoCurso(ProfissionalSistemaAnotacaoCurso curso)
        {
            NomeCurso = curso.NomeCurso;
            InstituicaoEnsino = curso.InstituicaoEnsino;
            Tipo = curso.TipoValorID.Descricao();
            Descricao = curso.Descricao;
            DataInicio = curso.DataInicio;
            DataConclusao = curso.DataConclusao;
        }

        public int CertidaoPessoaFisicaAnotacaoCursoID { get; set; }
        public int CertidaoPessoaFisicaID { get; set; }
        public string NomeCurso { get; set; }
        public string InstituicaoEnsino { get; set; }
        public string Tipo { get; set; }
        public string Descricao { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataConclusao { get; set; }

        public virtual CertidaoPessoaFisica CertidaoPessoaFisica { get; set; }

        internal CertidaoPessoaFisicaAnotacaoCurso Clone()
        {
            return new CertidaoPessoaFisicaAnotacaoCurso
            {
                NomeCurso = NomeCurso,
                InstituicaoEnsino = InstituicaoEnsino,
                Tipo = Tipo,
                Descricao = Descricao,
                DataInicio = DataInicio,
                DataConclusao = DataConclusao,
            };
        }


        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(NomeCurso))
                AdicionarQuebraDeRegra("Obrigatório informar o nome do curso!");

            if (string.IsNullOrWhiteSpace(InstituicaoEnsino))
                AdicionarQuebraDeRegra("Obrigatório informar a instituição de ensino!");

            if (string.IsNullOrWhiteSpace(Tipo))
                AdicionarQuebraDeRegra("Obrigatório informar o tipo!");

            if (string.IsNullOrWhiteSpace(Descricao))
                AdicionarQuebraDeRegra("Obrigatório informar a descrição!");

            if (DataInicio == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data inicial!");

            if (DataConclusao == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data da conclusão!");

            return EhValido;
        }

        public bool Equals(CertidaoPessoaFisicaAnotacaoCurso certidaoPessoaFisicaAnotacaoCurso) =>
            NomeCurso == certidaoPessoaFisicaAnotacaoCurso.NomeCurso &&
            InstituicaoEnsino == certidaoPessoaFisicaAnotacaoCurso.InstituicaoEnsino &&
            Tipo == certidaoPessoaFisicaAnotacaoCurso.Tipo &&
            Descricao == certidaoPessoaFisicaAnotacaoCurso.Descricao &&
            DataInicio == certidaoPessoaFisicaAnotacaoCurso.DataInicio &&
            DataConclusao == certidaoPessoaFisicaAnotacaoCurso.DataConclusao;

        public override bool Equals(object obj) => obj is CertidaoPessoaFisicaAnotacaoCurso certidaoPessoaFisicaAnotacaoCurso && Equals(certidaoPessoaFisicaAnotacaoCurso);
    }
}