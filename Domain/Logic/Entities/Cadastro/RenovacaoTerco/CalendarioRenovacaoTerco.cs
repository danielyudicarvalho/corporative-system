namespace Domain.Logic.Entities.Cadastro.RenovacaoTerco
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using PF.Profissional;
    using PJ;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class CalendarioRenovacaoTerco : Auditor
    {
        public int CalendarioRenovacaoTercoID { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public ETipoRenovacaoTerco TipoOpcaoValorID { get; set; }
        public ESituacaoCalendarioRenovacaoTerco SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int ExercicioQuitacaoAnuidade { get; set; }
        public DateTime DataLimiteQuitacaoAnuidade { get; set; }
        public DateTime? DataInicioMandato { get; set; }
        public DateTime? DataFimMandato { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<OpcaoProfissionalRenovacaoTerco> OpcoesProfissionalRenovacaoTerco { get; set; } = new List<OpcaoProfissionalRenovacaoTerco>();
        public virtual ICollection<ProfissionalTituloRenovacaoTerco> Titulos { get; set; } = new List<ProfissionalTituloRenovacaoTerco>();
        public virtual ICollection<ProfissionalSistemaConselheiro> Conselheiros { get; set; } = new List<ProfissionalSistemaConselheiro>();
        public virtual ICollection<EntidadeClasseCalendarioRenovacaoTerco> EntidadesDeClasse { get; set; } = new List<EntidadeClasseCalendarioRenovacaoTerco>();

        public bool PodeEditar => DataFim >= Today;
        public IEnumerable<EntidadeClasseCalendarioRenovacaoTerco> EntidadesDeClasseAtivas => EntidadesDeClasse.Where(e => e.SituacaoValorID == ESituacaoEntidadeClasseCalendarioRenovacaoTerco.ATIVA);
        public IEnumerable<EntidadeClasseCalendarioRenovacaoTerco> EntidadesDeClasseCanceladas => EntidadesDeClasse.Where(e => e.SituacaoValorID == ESituacaoEntidadeClasseCalendarioRenovacaoTerco.CANCELADA);

        public void VerificaSeEstaComSituacao(ESituacaoCalendarioRenovacaoTerco situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"O calendário {ToString()} não está {situacao.Descricao()}!");
        }

        internal void VerificaSePodeSerUtilizado()
        {
            VerificaSeEstaComSituacao(ESituacaoCalendarioRenovacaoTerco.ATIVO);
            if (!EhValido) return;

            if (DataFim >= Today) return;

            AdicionarQuebraDeRegra($"O calendário {TipoOpcaoValorID.Descricao().ToLower()} já foi encerrado!");
        }

        public override string ToString()
        {
            return $"{TipoOpcaoValorID.Descricao()} período {DataInicio.ToShortDateString()} a {DataFim.ToShortDateString()}.";
        }

        public string ObterPeriodoDeMandato()
        {
            return $"Período do mandato {DataInicioMandato.DateToStr()} a {DataFimMandato.DateToStr()}.";
        }

        public void Editar(CalendarioRenovacaoTerco calendarioTela, int usuarioID)
        {
            if (!PodeEditar)
            {
                AdicionarQuebraDeRegra("O calendário ultrapassou o prazo da vigência e não pode mais ser editado!");
                return;
            }

            DataInicio = calendarioTela.DataInicio;
            DataFim = calendarioTela.DataFim;
            DataLimiteQuitacaoAnuidade = calendarioTela.DataLimiteQuitacaoAnuidade;
            ExercicioQuitacaoAnuidade = calendarioTela.ExercicioQuitacaoAnuidade;
            TipoOpcaoValorID = calendarioTela.TipoOpcaoValorID;
            DataInicioMandato = calendarioTela.DataInicioMandato;
            DataFimMandato = calendarioTela.DataFimMandato;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        public void Cancelar(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoCalendarioRenovacaoTerco.CANCELADO)
            {
                AdicionarQuebraDeRegra("Calendário ja foi cancelado!");
                return;
            }

            if (OpcoesProfissionalRenovacaoTerco.Any())
            {
                AdicionarQuebraDeRegra("O calendário não pode ser cancelado, pois existem opções realizadas!");
                return;
            }

            UsuarioAtualizacaoID = usuarioID;
            SituacaoValorID = ESituacaoCalendarioRenovacaoTerco.CANCELADO;
            DataAtualizacao = Now;
        }

        public bool MandatoEstaVigente()
        {
            return DataInicioMandato <= Today && DataFimMandato >= Today;
        }

        public void VerificaSePodeAssociarEntidadesDeClasse()
        {
            VerificaSeEstaComSituacao(ESituacaoCalendarioRenovacaoTerco.ATIVO);
            if (!EhValido) return;

            if (TipoOpcaoValorID == ETipoRenovacaoTerco.OPÇÃO_DA_ENTIDADE_DE_CLASSE) return;

            AdicionarQuebraDeRegra($"O calendário {ToString()} não é do tipo {ETipoRenovacaoTerco.OPÇÃO_DA_ENTIDADE_DE_CLASSE.Descricao()}!");
        }

        public void AssociarEntidadesDeClasse(List<PessoaJuridica> entidades, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeAssociarEntidadesDeClasse();
            if (!EhValido) return;

            if (!entidades.Any())
            {
                AdicionarQuebraDeRegra("Obrigatório informar ao menos uma entidade de classe!");
                return;
            }

            EntidadesDeClasseAtivas.Where(entidade => !entidades.Any(e => e.PessoaID == entidade.EntidadeClassePessoaID)).ToList().ForEach(entidade =>
            {
                entidade.Cancelar(usuarioLogado);
                if (!entidade.EhValido) AdicionarQuebrasDeRegra(entidade.ObterMensagens());
            });
            if (!EhValido) return;

            foreach (var entidadeClassePJ in entidades.Where(e => !EntidadesDeClasseAtivas.Any(ent => ent.EntidadeClassePessoaID == e.PessoaID)))
            {
                var entidade = new EntidadeClasseCalendarioRenovacaoTerco(entidadeClassePJ, usuarioLogado);
                entidade.EstadoValido();
                if (entidade.EhValido)
                {
                    EntidadesDeClasse.Add(entidade);
                    continue;
                }

                AdicionarQuebrasDeRegra(entidade.ObterMensagens());
                break;
            }
        }

        public override bool EstadoValido()
        {
            if (DataInicio == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de início!");
            else if (DataInicio.Year != Today.Year)
                AdicionarQuebraDeRegra("A data de início deve pertencer ao ano atual!");

            if (DataFim == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data final!");
            else if (DataFim.Year != Today.Year)
                AdicionarQuebraDeRegra("A data final deve pertencer ao ano atual!");
            else if (DataFim < DataInicio)
                AdicionarQuebraDeRegra("A data final deve ser maior que a data inicial!");

            if (DataLimiteQuitacaoAnuidade == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data limite da quitação da anuidade!");

            if (ExercicioQuitacaoAnuidade <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o exercício da quitação da anuidade!");

            if (TipoOpcaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo de opção!");
            
            if (TipoOpcaoValorID == ETipoRenovacaoTerco.OPÇÃO_DA_ENTIDADE_DE_CLASSE)
            {
                if (DataInicioMandato == MinValue)
                    AdicionarQuebraDeRegra("Obrigatório informar a data de início mandato!");
                else if (DataInicioMandato < DataFim)
                    AdicionarQuebraDeRegra("A data de início do mandato deve ser maior que a data final do calendário!");

                if (DataFimMandato == MinValue)
                    AdicionarQuebraDeRegra("Obrigatório informar a data final do mandato!");
                else if (DataFimMandato < DataInicioMandato)
                    AdicionarQuebraDeRegra("A data final do mandato deve ser maior que a data inicial do mandato!");
            }

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            return EhValido;
        }
    }
}