namespace Domain.Logic.Entities.Cadastro.PF.Profissional
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using System;
    using Architecture;
    using Autenticacao;
    using static System.DateTime;
    public class ProfissionalSistemaAnalistaTecnico : BaseEntity
    {
        public ProfissionalSistemaAnalistaTecnico() { }

        public ProfissionalSistemaAnalistaTecnico(ETipoAutorizacaoAnalistaTecnico autorizacao, int usuarioID)
        {
            TipoAutorizacaoValorID = autorizacao;
            UsuarioCadastroID = usuarioID;
            DataInicio = Today;
            DataCadastro = Now;
        }

        public int ProfissionalSistemaAnalistaTecnicoID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public ETipoAutorizacaoAnalistaTecnico TipoAutorizacaoValorID { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual ProfissionalSistema AnalistaTecnico { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public bool EstaFinalizada()
        {
            return DataFinal.HasValue;
        }

        internal void Finalizar(DateTime dataFinal, int usuarioID)
        {
            if (EstaFinalizada()) return;

            DataFinal = dataFinal;
            InformarUsuarioDataAtualizacao(usuarioID);

            ValidarFinalizar();
        }

        public override bool EstadoValido()
        {
            if(TipoAutorizacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe o Tipo de autorização!");

            if (DataInicio == MinValue)
                AdicionarQuebraDeRegra("Informe a data de inicio!");

            if (DataInicio > Today)
                AdicionarQuebraDeRegra("A data de inicio não pode ser maior que a data atual!");

            if (DataInicio > DataFinal)
                AdicionarQuebraDeRegra("A data de final não pode ser menor que a data de início!");

            VerificaSeDataFinalEhMenorQueDataInicio();

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            return EhValido;
        }

        private void ValidarFinalizar()
        {
            if (DataFinal == null || DataFinal == MinValue)
                AdicionarQuebraDeRegra("A Data Final não foi informada!");

            VerificaSeDataFinalEhMenorQueDataInicio();

            VerificaSeDataAtualizacaoEUsuarioAtualizacaoForamInformados();

        }

        private void VerificaSeDataAtualizacaoEUsuarioAtualizacaoForamInformados()
        {
            if (!UsuarioAtualizacaoID.HasValue || UsuarioAtualizacaoID <= 0)
                AdicionarQuebraDeRegra("Usuário de Atualização não foi informado!");

            if (DataAtualizacao == null || DataAtualizacao == MinValue)
                AdicionarQuebraDeRegra("Data de atualização não foi informado!");
        }

        private void VerificaSeDataFinalEhMenorQueDataInicio()
        {
            if (DataInicio > DataFinal)
                AdicionarQuebraDeRegra("A data de final não pode ser menor que a data de início!");
        }

        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
    }
}
