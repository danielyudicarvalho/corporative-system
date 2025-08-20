namespace Domain.Logic.Entities.Reuniao.Pauta
{
    using Administracao;
    using Agenda;
    using Architecture;
    using Autenticacao;
    using Cadastro.PF.Profissional;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using Convocacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Votacao;
    using static System.DateTime;

    public partial class ReuniaoPauta : BaseEntity
    {
        public ReuniaoPauta() { }

        public ReuniaoPauta(AgendaReuniao agenda, int usuarioID)
        {
            AgendaReuniaoID = agenda?.AgendaReuniaoID ?? 0;
            Agenda = agenda;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoReuniaoPauta.ATIVA;
            DataCadastro = Now;
        }

        public int ReuniaoPautaID { get; set; }
        public int AgendaReuniaoID { get; set; }
        public int? ReuniaoConvocacaoValidaID { get; set; }
        public int? ReuniaoValidaID { get; set; }
        public ESituacaoReuniaoPauta SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual AgendaReuniao Agenda { get; set; }
        public virtual ReuniaoConvocacao ConvocacaoValida { get; set; }
        public virtual Reuniao ReuniaoValida { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<ReuniaoPautaItem> Itens { get; set; } = new List<ReuniaoPautaItem>();
        public virtual ICollection<ReuniaoConvocacao> Convocacoes { get; set; } = new List<ReuniaoConvocacao>();
        public virtual ICollection<Reuniao> Reunioes { get; set; } = new List<Reuniao>();

        public IEnumerable<ReuniaoPautaItem> ItensAtivos => Itens.Where(x => x.SituacaoValorID == ESituacaoReuniaoPautaItem.ATIVO);

        public bool PossuiReuniaoValida()
        {
            return Reunioes.Any(x => x.SituacaoValorID != ESituacaoReuniao.CANCELADA);
        }

        internal string ObterAssunto()
        {
            return $"{(Agenda.FinalidadeValorID == EFinalidadeReuniao.Plenária ? "Sessão" : "Reunião de")} {Agenda.FinalidadeValorID.Descricao()} {Agenda.TipoReuniaoValorID.Descricao()} N° {Agenda.Numero}{(Agenda.AreaID.HasValue ? $" da {Agenda.Area.DescricaoComSigla}" : string.Empty)}";
        }

        internal int ObterAreaID()
        {
            return Agenda.AreaID ?? 
                   (Agenda.FinalidadeValorID == EFinalidadeReuniao.Plenária ? EArea.PLENÁRIO.ToInt32() : 
                       Agenda.FinalidadeValorID == EFinalidadeReuniao.Diretoria ? EArea.DIRETORIA.ToInt32() : 
                    Agenda.FinalidadeValorID == EFinalidadeReuniao.Presidência ? EArea.PRESIDÊNCIA.ToInt32() : 0);
        }

        internal void ValidarAgenda()
        {
            if (AgendaReuniaoID <= 0 || Agenda == null)
                AdicionarQuebraDeRegra("Informe a Agenda!");
            else
            {
                Agenda.VerificaSePodeGerarPauta();
                if (Agenda.EhValido) return;

                AdicionarQuebrasDeRegra(Agenda.ObterMensagens());
            }
        }

        internal void VerificaSePossuiReuniaoValidaDiferenteDeCancelada()
        {
            if (!PossuiReuniaoValida()) return;

            AdicionarQuebraDeRegra($"A situação da reunião é {ReuniaoValida.SituacaoValorID.Descricao()}!");
        }

        private void VerificaSePodeCancelar()
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoPauta.ATIVA);
            if (!EhValido) return;

            if (PossuiReuniaoValida())
                AdicionarQuebraDeRegra($"A pauta não pode ser cancelada pois existe uma reunião com a situação {ReuniaoValida?.SituacaoValorID.Descricao()}!");
        }

        internal void Cancelar(int usuarioID)
        {
            VerificaSePodeCancelar();

            if (!EhValido) return;

            if (ConvocacaoValida?.SituacaoValorID == ESituacaoReuniaoConvocacao.ATIVA)
            {
                ConvocacaoValida.Cancelar(usuarioID);
                if (!ConvocacaoValida.EhValido)
                {
                    AdicionarQuebrasDeRegra(ConvocacaoValida.ObterMensagens());
                    return;
                }
            }

            SituacaoValorID = ESituacaoReuniaoPauta.CANCELADA;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        public override bool EstadoValido()
        {
            ValidarAgenda();

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");

            if (!Itens.Any())
                AdicionarQuebraDeRegra("A pauta deve possuir ao menos um item!");

            return EhValido;
        }

        internal void VerificaSeEstaComSituacao(ESituacaoReuniaoPauta situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A situação da pauta não é {situacaoValorID.Descricao()}!");
        }

        public bool PodeIniciarReuniao()
        {
            return Agenda.DataHoraInicio.Date == Today
                && SituacaoValorID == ESituacaoReuniaoPauta.ATIVA
                && ConvocacaoValida?.SituacaoValorID == ESituacaoReuniaoConvocacao.ATIVA
                && (!ReuniaoValidaID.HasValue || ReuniaoValida.SituacaoValorID == ESituacaoReuniao.CANCELADA);
        }

        internal void IniciarReuniaoPlenaria(int usuarioID, ProfissionalSistema preseidenteOuVicePresidente, List<ProfissionalSistemaConselheiro> conselheiros)
        {
            VerificaSePodeIniciarReuniao();
            if (!EhValido) return;

            var reuniao = new Reuniao(this, preseidenteOuVicePresidente, conselheiros, usuarioID);
            if (!reuniao.EstadoValido())
            {
                AdicionarQuebrasDeRegra(reuniao.ObterMensagens());
                return;
            }

            ReuniaoValida = reuniao;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void IniciarReuniaoCamaraEspecializada(int usuarioID, List<ProfissionalSistemaConselheiro> conselheiros)
        {
            VerificaSePodeIniciarReuniao();
            if (!EhValido) return;

            var reuniao = new Reuniao(this, conselheiros, usuarioID);
            if (!reuniao.EstadoValido())
            {
                AdicionarQuebrasDeRegra(reuniao.ObterMensagens());
                return;
            }

            ReuniaoValida = reuniao;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void IniciarReuniaoComissao(int usuarioID, List<PessoaArea> pessoasArea)
        {
            VerificaSePodeIniciarReuniao();
            if (!EhValido) return;

            var reuniao = new Reuniao(this, pessoasArea, usuarioID);
            if (!reuniao.EstadoValido())
            {
                AdicionarQuebrasDeRegra(reuniao.ObterMensagens());
                return;
            }

            ReuniaoValida = reuniao;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void IniciarReuniaoDiretoria(int usuarioID, ProfissionalSistema preseidenteOuVicePresidente, List<PessoaArea> pessoasArea)
        {
            VerificaSePodeIniciarReuniao();
            if (!EhValido) return;

            var reuniao = new Reuniao(this, preseidenteOuVicePresidente, pessoasArea, usuarioID);
            if (!reuniao.EstadoValido())
            {
                AdicionarQuebrasDeRegra(reuniao.ObterMensagens());
                return;
            }

            ReuniaoValida = reuniao;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
        private void VerificaSePodeIniciarReuniao()
        {
            if (PodeIniciarReuniao()) return;

            VerificaSeEstaComSituacao(ESituacaoReuniaoPauta.ATIVA);
            if (!EhValido) return;

            if (Agenda.DataHoraInicio.Date != Today)
            {
                AdicionarQuebraDeRegra($"Não é permitido iniciar uma reunião com a data de início diferente de {Today.ToShortDateString()}, a data da reunião informada é {Agenda.DataHoraInicio.ToShortDateString()}!");
                return;
            }

            if (ConvocacaoValida == null)
            {
                AdicionarQuebraDeRegra($"Não é permitido iniciar uma reunião de uma pauta sem comvocação!");
                return;
            }

            ConvocacaoValida.VerificaSeEstaComSituacao(ESituacaoReuniaoConvocacao.ATIVA);
            if (!ConvocacaoValida.EhValido)
            {
                AdicionarQuebrasDeRegra(ConvocacaoValida.ObterMensagens());
                return;
            }

            AdicionarQuebraDeRegra($"Não é permitido iniciar uma reunião para está pauta, a mesma já possui uma com a situação {ReuniaoValida.SituacaoValorID.Descricao()}!");
        }
    }
}