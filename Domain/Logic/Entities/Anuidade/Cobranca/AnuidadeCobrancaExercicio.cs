namespace Domain.Logic.Entities.Anuidade.Cobranca
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using System;
    using static System.DateTime;

    public class AnuidadeCobrancaExercicio : BaseEntity
    {
        private decimal? _valorOriginal;
        private decimal? _valorDevido;
        private decimal? _valorPago;
        private int? _totalParcelasPagas;
        private int? _totalParcelasEmAberto;

        public AnuidadeCobrancaExercicio() { }

        internal AnuidadeCobrancaExercicio(int exercicio, int usuarioID)
        {
            Exercicio = exercicio;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoAnuidadeCobrancaExercicio.ATIVO;
            DataCadastro = Now;
        }

        public int AnuidadeCobrancaExercicioID { get; set; }
        public int AnuidadeCobrancaID { get; set; }
        public int Exercicio { get; set; }
        public ESituacaoAnuidadeCobrancaExercicio SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual AnuidadeCobranca AnuidadeCobranca { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if (Exercicio == 0)
                AdicionarQuebraDeRegra("Informe o Exercício!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de cadastro!");

            return EhValido;
        }

        internal ETipoCriterioCobranca ObterTipoCriterioCobrancaAnuidade()
        {
            return (ETipoCriterioCobranca)(AnuidadeCobranca?.ProfissionalSistema?.TipoCriterioCobrancaAnuidade ?? ETipoCriterioCobrancaAnuidade.Anuidade_PJ);
        }

        public void ValidarExercicio()
        {
            var exercicioLimiteMaximo = Today.AddYears(-1).Year;
            //var exercicioLimiteMinimo = Today.AddYears(-2).Year;

            if (Exercicio > exercicioLimiteMaximo)
                AdicionarQuebraDeRegra($"Não é permitido informar exercício maior que {exercicioLimiteMaximo}!");

            //if (Exercicio < exercicioLimiteMinimo)
            //    AdicionarQuebraDeRegra($"Não é permitido informar exercício menor que {exercicioLimiteMinimo}!");
        }

        internal void AtribuirValorOriginalValorDevidoValorPago(decimal valorOriginal, decimal valorDevido, decimal valorPago)
        {
            _valorOriginal = valorOriginal;
            _valorDevido = valorDevido;
            _valorPago = valorPago;
        }

        public decimal ObterValorOriginal()
        {
            return _valorOriginal ?? 0;
        }

        public decimal ObterValorDevido()
        {
            return _valorDevido ?? 0;
        }

        public decimal ObterValorPago()
        {
            return _valorPago ?? 0;
        }

        internal void AtribuirTotalParcelasPagasTotalParcelasEmAberto(int totalParcelasPagas, int totalParcelasEmAberto)
        {
            _totalParcelasPagas = totalParcelasPagas;
            _totalParcelasEmAberto = totalParcelasEmAberto;
        }

        public decimal ObterTotalParcelasPagas()
        {
            return _totalParcelasPagas ?? 0;
        }

        public decimal ObterTotalParcelasEmAberto()
        {
            return _totalParcelasEmAberto ?? 0;
        }
    }
}