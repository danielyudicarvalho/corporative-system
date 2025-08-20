namespace Domain.Logic.Entities.RecuperacaoCredito
{
    using System;
    using Architecture;
    using ConstantTypes;
    using Autenticacao;
    public class RecuperacaoCreditoCalendario : BaseEntity
    {
        public int RecuperacaoCreditoCalendarioID { get; set; }
        public int Exercicio { get; set; }
        public DateTime DataLimiteDebito { get; set; }
        public int QuantidadeMaximaParcelas { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public ESituacaoRecuperacaoCreditoCalendario SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        const int ExercicioLimite = 2019;

        public void VerificaSeExigeRenegociacaoPeloProgramaDeRecuperacao(int exercicioDivida)
        {
            if (exercicioDivida > DataLimiteDebito.Year) return;

            AdicionarQuebraDeRegra($"A dívida do exercício {exercicioDivida} deve ser renegociada pelo programa de Recuperação de Crédito - {Exercicio}!");
        }

        public override bool EstadoValido()
        {
            if (Exercicio < ExercicioLimite)
                AdicionarQuebraDeRegra($"O Exercício não pode ser menor que {ExercicioLimite}!");

            if (DataLimiteDebito == DateTime.MinValue)
                AdicionarQuebraDeRegra("A Data Limite do Débioto não foi informada!");

            if (QuantidadeMaximaParcelas < 1)
                AdicionarQuebraDeRegra($"O Quantidade de parcelas não pode ser menor que {1}!");

            if (DataInicio == DateTime.MinValue)
                AdicionarQuebraDeRegra("A Data de Início não foi informada!");
            else if (DataInicio.Year < ExercicioLimite)
                AdicionarQuebraDeRegra($"A o ano da Data de Início não pode ser memor que {ExercicioLimite} !");

            if (DataFim == DateTime.MinValue)
                AdicionarQuebraDeRegra("A Data Final não foi informada!");
            else if (DataFim.Year < ExercicioLimite)
                AdicionarQuebraDeRegra($"A o ano da Data Final não pode ser memor que {ExercicioLimite} !");

            if (DataInicio > DataFim)
                AdicionarQuebraDeRegra("A Data de Início não pode ser maior que a Data Final!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Situação não informada!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Usuário de Cadastro não informado!");

            if (DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("A Data de Cadastro não foi informada!");

            return EhValido;

        }

    }
}
