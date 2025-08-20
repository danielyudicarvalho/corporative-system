namespace Domain.Logic.Entities.Reuniao.Agenda
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using Diaria.Solicitacao;
    using Pauta;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public class AgendaReuniao : BaseEntity
    {
        public int AgendaReuniaoID { get; set; }
        public EFinalidadeReuniao FinalidadeValorID { get; set; }
        public int? AreaID { get; set; }
        public ETipoReuniao? TipoReuniaoValorID { get; set; }
        public string Numero { get; set; }
        public int? Exercicio { get; set; }
        public DateTime DataHoraInicio { get; set; }
        public DateTime DataHoraPrevisaoFim { get; set; }
        public ESituacaoAgendaReuniao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Area Area { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<AgendaReuniaoHistorico> Historicos { get; set; } = new List<AgendaReuniaoHistorico>();
        public virtual ICollection<DiariaSolicitacao> SolicitacoesDiarias { get; set; } = new List<DiariaSolicitacao>();

        public virtual ICollection<ReuniaoPauta> Pautas { get; set; } = new List<ReuniaoPauta>();

        public IEnumerable<ReuniaoPauta> PautasComSituacao(ESituacaoReuniaoPauta situacao) => Pautas.Where(x => x.SituacaoValorID == situacao);


        internal string ObterFinalidadeEArea()
        {
            return $"{FinalidadeValorID.Descricao()} - {Area?.DescricaoComSigla}";
        }


        internal EFinalidadeReuniao[] ObterFinalidadesQuePodemGerarPauta()
        {
            return new[] { EFinalidadeReuniao.Comissão, EFinalidadeReuniao.Plenária, EFinalidadeReuniao.Câmara_especializada, EFinalidadeReuniao.Diretoria };
        }

        public bool PodeGerarPauta()
        {
            return SituacaoValorID == ESituacaoAgendaReuniao.ATIVO 
                   && ObterFinalidadesQuePodemGerarPauta().Contains(FinalidadeValorID) 
                   && TipoReuniaoValorID.HasValue && !PautasComSituacao(ESituacaoReuniaoPauta.ATIVA).Any() && DataHoraInicio > Today;
        }

        public int? ObterReuniaoPautaIDAtiva()
        {
            return PautasComSituacao(ESituacaoReuniaoPauta.ATIVA).LastOrDefault()?.ReuniaoPautaID;
        }

        internal void VerificaSePodeGerarPauta()
        {
            VerificaSeEstaComSituacao(ESituacaoAgendaReuniao.ATIVO);

            if(!ObterFinalidadesQuePodemGerarPauta().Contains(FinalidadeValorID))
                AdicionarQuebraDeRegra($"Não é permitido gerar pauta para esta finalidade {FinalidadeValorID.Descricao()}!");

            if (PautasComSituacao(ESituacaoReuniaoPauta.ATIVA).Any())
                AdicionarQuebraDeRegra($"Já existe uma pauta Ativa para {ObterDescricao()}!");

            if (DataHoraInicio <= Today)
                AdicionarQuebraDeRegra($"A Data / hora de início da agenda é menor que {Today.ToShortDateString()}!");

            if (!TipoReuniaoValorID.HasValue)
                AdicionarQuebraDeRegra("A agenda não possui tipo de reunião!");
        }

        internal void VerificaSeEstaComSituacao(ESituacaoAgendaReuniao situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A Agenda da Reunião não está {situacao.Descricao()}!");
        }

        internal void Editar(AgendaReuniao agendaReuniao, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoAgendaReuniao.ATIVO);
            VerificaSeNaoPossuiReuniaoValidaVinculada();

            if (!EhValido) return;

            //Não mudar a ordem para historico ficar correto.
            AdicionarHistorico(new AgendaReuniaoHistorico(this, agendaReuniao, usuarioID));
            TipoReuniaoValorID = agendaReuniao.TipoReuniaoValorID;
            Numero = agendaReuniao.Numero;
            Exercicio = agendaReuniao.Exercicio;
            DataHoraInicio = agendaReuniao.DataHoraInicio;
            DataHoraPrevisaoFim = agendaReuniao.DataHoraPrevisaoFim;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        private void VerificaSePodeCancelar()
        {
            VerificaSeEstaComSituacao(ESituacaoAgendaReuniao.ATIVO);

            VerificaSeNaoPossuiReuniaoValidaVinculada();

            if (Pautas.Any(x => x.SituacaoValorID != ESituacaoReuniaoPauta.CANCELADA))
                AdicionarQuebraDeRegra("Não é permitido cancelar a agenda pois a mesma possui pauta com situação diferente de cancelada!");
        }

        private void VerificaSeNaoPossuiReuniaoValidaVinculada()
        {
            if (Pautas.Any(x => x.PossuiReuniaoValida()))
                AdicionarQuebraDeRegra("Não é permitido alterar a agenda pois a mesma possui reunião válida vinculada!");
        }

        internal void Cancelar(int usuarioID)
        {
            VerificaSePodeCancelar();
            
            if (!EhValido) return;

            SituacaoValorID = ESituacaoAgendaReuniao.CANCELADA;
            InformarUsuarioDataAtualizacao(usuarioID);
            AdicionarHistorico(new AgendaReuniaoHistorico(ESituacaoAgendaReuniao.CANCELADA, usuarioID));
        }

        internal void InformarSituacaoUsuarioDataCadastroHistorico(int usuarioID)
        {
            if (AgendaReuniaoID != 0) return;

            SituacaoValorID = ESituacaoAgendaReuniao.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            AdicionarHistorico(new AgendaReuniaoHistorico(this));
        }

        public override bool EstadoValido()
        {
            if (FinalidadeValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Finalidade!");

            ValidarArea();

            ValidarTipoReuniaoExercicioNumero();

            if (DataHoraInicio == MinValue)
                AdicionarQuebraDeRegra("Informe a Data / hora de início!");
            else if (DataHoraInicio < Now)
                AdicionarQuebraDeRegra("A Data / hora de início não pode ser retroativa!");

            if (DataHoraPrevisaoFim == MinValue)
                AdicionarQuebraDeRegra("Informe a Previsão de término Data / hora!");
            else if (DataHoraInicio > DataHoraPrevisaoFim)
                AdicionarQuebraDeRegra("A data de Início deve ser menor que a Previsão de término!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");

            if (!Historicos.Any())
                AdicionarQuebraDeRegra("O Histórico não foi informado!");

            return EhValido;
        }

        public string ObterDescricao()
        {
            var area = AreaID.HasValue ? Area?.ToString() : FinalidadeValorID.Descricao();

            var descricao = $"{area} - Período {DataHoraInicio.DateTimeToStr()} a {DataHoraPrevisaoFim.DateTimeToStr()}";

            return !new[] { EFinalidadeReuniao.Comissão, EFinalidadeReuniao.Plenária, EFinalidadeReuniao.Câmara_especializada, EFinalidadeReuniao.Diretoria }.Contains(FinalidadeValorID) ? $"{descricao}." : $"{descricao} - Nº {Numero} de {Exercicio}.";
        }

        private void ValidarTipoReuniaoExercicioNumero()
        {
            var finalidades = new[] { EFinalidadeReuniao.Comissão, EFinalidadeReuniao.Plenária, EFinalidadeReuniao.Câmara_especializada, EFinalidadeReuniao.Diretoria };

            if (!finalidades.Contains(FinalidadeValorID)) return;

            if (string.IsNullOrEmpty(Numero))
                AdicionarQuebraDeRegra("Informe o Número");

            if (!Exercicio.HasValue || Exercicio <= 0)
                AdicionarQuebraDeRegra("Informe o Exercício!");

            if (!TipoReuniaoValorID.HasValue || TipoReuniaoValorID <= 0)
                AdicionarQuebraDeRegra("Tipo de reunião !");
        }
        private void ValidarArea()
        {
            var finalidades = new[] { EFinalidadeReuniao.Comissão, EFinalidadeReuniao.Câmara_especializada };

            if (finalidades.Contains(FinalidadeValorID) && (!AreaID.HasValue || AreaID <= 0))
                AdicionarQuebraDeRegra("Informe a Área!");
        }
        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
        private void AdicionarHistorico(AgendaReuniaoHistorico historico)
        {
            if (historico.EstadoValido())
            {
                Historicos.Add(historico);
                return;
            }

            AdicionarQuebrasDeRegra(historico.ObterMensagens());
        }
    }
}