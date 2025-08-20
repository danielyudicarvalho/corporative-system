namespace Domain.Logic.Entities.Cadastro.PF.Profissional
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using System;
    using static System.DateTime;

    public class ProfissionalSistemaAnotacaoCurso : BaseEntity
    {
        public ProfissionalSistemaAnotacaoCurso() { }

        public ProfissionalSistemaAnotacaoCurso(string nomeCurso, string instituicaoEnsino, ETipoAnotacaoCurso tipoValorID, string descricao, DateTime dataInicio, DateTime dataConclusao, int usuarioID)
        {
            NomeCurso = nomeCurso;
            InstituicaoEnsino = instituicaoEnsino;
            TipoValorID = tipoValorID;
            Descricao = descricao;
            DataInicio = dataInicio;
            DataConclusao = dataConclusao;
            SituacaoValorID = ESituacaoProfissionalSistemaAnotacaoCurso.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public int ProfissionalSistemaAnotacaoCursoID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public string NomeCurso { get; set; }
        public string InstituicaoEnsino { get; set; }
        public ETipoAnotacaoCurso TipoValorID { get; set; }
        public string Descricao { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataConclusao { get; set; }
        public ESituacaoProfissionalSistemaAnotacaoCurso SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(NomeCurso))
                AdicionarQuebraDeRegra("Obrigatório informar o nome do curso!");

            if (string.IsNullOrWhiteSpace(InstituicaoEnsino))
                AdicionarQuebraDeRegra("Obrigatório informar a instituição de ensino!");

            if (TipoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo!");

            if (string.IsNullOrWhiteSpace(Descricao))
                AdicionarQuebraDeRegra("Obrigatório informar a descrição!");

            if (DataInicio == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data inicial!");
            else if (DataInicio > Today)
                AdicionarQuebraDeRegra("A data inicial não pode ser futura!");

            if (DataConclusao == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data da conclusão!");
            else
            {
                if (DataConclusao > Today)
                    AdicionarQuebraDeRegra("A data da conclusão não pode ser futura!");

                if (DataInicio != MinValue && DataConclusao < DataInicio)
                    AdicionarQuebraDeRegra("A data da conclusão não pode ser menor que a data inicial!");
            }

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }

        public void Cancelar(int usuarioID)
        {
            VerificaSePodeSerCancelado();
            if (!EhValido) return;

            SituacaoValorID = ESituacaoProfissionalSistemaAnotacaoCurso.CANCELADO;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        private void VerificaSePodeSerCancelado()
        {
            if (SituacaoValorID == ESituacaoProfissionalSistemaAnotacaoCurso.ATIVO) return;

            AdicionarQuebraDeRegra($"Não é possível cancelar anotação de curso com a situação {SituacaoValorID.Descricao()}!");
        }
    }
}