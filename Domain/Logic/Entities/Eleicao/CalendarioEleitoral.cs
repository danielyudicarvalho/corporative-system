namespace Domain.Logic.Entities.Eleicao
{
    using Commons.Util;
    using System.Linq;
    using System;
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using System.Collections.Generic;
    public class CalendarioEleitoral : Auditor
    {
        public int CalendarioEleitoralID { get; set; }
        public string Descricao { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public ETipoCalendarioEleitoral TipoCalendarioEleitoralValorID { get; set; }
        public ESituacaoCalendarioEleitoral SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual ICollection<LocalVotacao> LocaisVotacao { get; set; } = new List<LocalVotacao>();
        public IEnumerable<LocalVotacao> LocaisValidos => LocaisVotacao.Where(x => x.SituacaoValorID == ESituacaoLocalVotacao.ATIVO);
        public bool EstaVigente()
        {
            return DataInicio <= DateTime.Today && DataFim >= DateTime.Today;
        }
        internal void VerificaSeEstaVigente()
        {
            if (EstaVigente()) return;

            AdicionarQuebraDeRegra("O Calendário não está vigente!");
        }

        internal void VerificaSeEstaComASituacao(ESituacaoCalendarioEleitoral situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"O Calendário não está {situacao.Descricao()}!");
        }
        internal void VerificaSeEhDoTipo(ETipoCalendarioEleitoral tipoCalendario)
        {
            if (TipoCalendarioEleitoralValorID == tipoCalendario) return;

            AdicionarQuebraDeRegra($"O Calendário não é do tipo {tipoCalendario.Descricao()}!");
        }

        public void VerificaSePodeRealizarOpcaoDeLocalDeVotacao(int localVotacaoID)
        {
            VerificaSeEstaComASituacao(ESituacaoCalendarioEleitoral.ATIVO);
            VerificaSeEhDoTipo(ETipoCalendarioEleitoral.OPÇÃO_DO_LOCAL_DE_VOTAÇÃO);
            VerificaSeEstaVigente();

            if (LocaisValidos.Any(x => x.LocalVotacaoID == localVotacaoID)) return;

            AdicionarQuebraDeRegra("O Local de Votação não é válido!");
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Descricao))
                AdicionarQuebraDeRegra("Informe a Descrição!");

            if (DataInicio == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Início!");

            if (DataFim == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a Data Final!");

            if (DataInicio > DataFim)
                AdicionarQuebraDeRegra("A Data de Início deve ser menor ou igual a Final!");

            if (TipoCalendarioEleitoralValorID <= 0)
                AdicionarQuebraDeRegra("Informe o Tipo do Calendário!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");

            if (DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");

            if (!LocaisValidos.Any())
                AdicionarQuebraDeRegra("Informe ao menos um Local de Votação!");

            return EhValido;
        }
    }
}
