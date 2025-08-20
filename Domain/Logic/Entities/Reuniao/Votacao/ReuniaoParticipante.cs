namespace Domain.Logic.Entities.Reuniao.Votacao
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using Cadastro.PF.Profissional;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Reuniao;
    using Convocacao;
    using System;
    using System.Text;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class ReuniaoParticipante : BaseEntity
    {
        public ReuniaoParticipante() { }

        public ReuniaoParticipante(ProfissionalSistema presidenteOuVicePresidente, ReuniaoConvocado convocado, int usuarioID)
        {
            PessoaArea = presidenteOuVicePresidente?.PessoasAreasValidas?.FirstOrDefault(pa => new[] { (int)ECargo.PRESIDENTE, (int)ECargo._1º_VICE___PRESIDENTE, (int)ECargo._2º_VICE___PRESIDENTE }.Contains((int)pa.CargoID));
            PessoaAreaID = PessoaArea?.PessoaAreaID;
            Convocado = convocado;
            ReuniaoConvocadoID = convocado?.ReuniaoConvocadoID;
            Usuario = presidenteOuVicePresidente?.Usuarios?.FirstOrDefault() ?? convocado?.Usuario;
            UsuarioID = Usuario?.UsuarioID ?? 0;
            EhEfetivo = true;

            Codigo = Guid.NewGuid();
            AcaoValorID = EAcaoParticipanteReuniao.Não_Vota;
            SituacaoValorID = ESituacaoReuniaoParticipante.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public ReuniaoParticipante(ReuniaoParticipante participanteEfetivo, ProfissionalSistemaConselheiro conselheiro, ReuniaoConvocado convocado,int areaID, int usuarioID)
        {
            Efetivo = participanteEfetivo;
            ReuniaoParticipanteEfetivoID = participanteEfetivo?.ReuniaoParticipanteID;
            Conselheiro = conselheiro;
            ProfissionalSistemaConselheiroID = conselheiro?.ProfissionalSistemaConselheiroID;
            Convocado = convocado;
            ReuniaoConvocadoID = convocado?.ReuniaoConvocadoID;
            Usuario = conselheiro.Profissional?.Usuarios?.FirstOrDefault() ?? convocado?.Usuario;
            UsuarioID = Usuario?.UsuarioID ?? 0;
            EhEfetivo = Efetivo == null;
            PessoaArea = conselheiro?.Profissional?.ObterPessoaAreaPorAreaID(areaID);
            PessoaAreaID = PessoaArea?.PessoaAreaID;

            Codigo = Guid.NewGuid();
            AcaoValorID = EAcaoParticipanteReuniao.Não_Vota;
            SituacaoValorID = ESituacaoReuniaoParticipante.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public ReuniaoParticipante(PessoaArea pessoaArea, ReuniaoConvocado convocado, EFinalidadeReuniao finalidadeValorID, int usuarioID)
        {
            PessoaArea = pessoaArea;
            PessoaAreaID = pessoaArea?.PessoaAreaID;
            Convocado = convocado;
            ReuniaoConvocadoID = convocado?.ReuniaoConvocadoID;
            Usuario = pessoaArea?.Pessoa?.Usuarios?.FirstOrDefault() ?? convocado?.Usuario;
            UsuarioID = Usuario?.UsuarioID ?? 0;
            EhEfetivo = finalidadeValorID == EFinalidadeReuniao.Diretoria || new[] { ECargo.CONSELHEIRO, ECargo.COORDENADOR }.Contains((ECargo)(pessoaArea?.CargoID ?? 0));

            Codigo = Guid.NewGuid();
            AcaoValorID = EAcaoParticipanteReuniao.Não_Vota;
            SituacaoValorID = ESituacaoReuniaoParticipante.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int ReuniaoParticipanteID { get; set; }
        public Guid Codigo { get; set; }
        public int ReuniaoID { get; set; }
        public bool EhEfetivo { get; set; }
        public int? ReuniaoParticipanteEfetivoID { get; set; }
        public int? ProfissionalSistemaConselheiroID { get; set; }
        public int? PessoaAreaID { get; set; }
        public int? ReuniaoConvocadoID { get; set; }
        public EAcaoParticipanteReuniao AcaoValorID { get; set; }
        public int UsuarioID { get; set; }
        public DateTime? DataConfirmacaoPresenca { get; set; }
        public DateTime? DataListaPresenca { get; set; }
        public int QuantidadeDeParticipacoesVotacoesValidas { get; set; }
        public decimal PercentualParticipacaoVotacao { get; set; }

        public ESituacaoQuorumParticipante? SituacaoQuorumValorID { get; set; }
        public ESituacaoReuniaoParticipante SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Reuniao Reuniao { get; set; }
        public virtual ReuniaoParticipante Efetivo { get; set; }
        public virtual ProfissionalSistemaConselheiro Conselheiro { get; set; }
        public virtual PessoaArea PessoaArea { get; set; }
        public virtual ReuniaoConvocado Convocado { get; set; }
        public virtual Usuario Usuario { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<ReuniaoItem> ItensVistas { get; set; } = new List<ReuniaoItem>();
        public virtual ICollection<ReuniaoVotacaoParticipante> Votacoes { get; set; } = new List<ReuniaoVotacaoParticipante>();

        public IEnumerable<ReuniaoVotacaoParticipante> VotacoesEncerradas => 
            Votacoes.Where(x => x.SituacaoValorID != ESituacaoReuniaoVotacaoParticipante.CANCELADO  &&  x.Votacao.SituacaoValorID == ESituacaoReuniaoVotacao.ENCERRADA);


        public DateTime? ObterPrimeiraDataPresidiu()
        {
            return VotacoesEncerradas.Any(x=>x.AcaoValorID == EAcaoParticipanteReuniao.Preside) ? VotacoesEncerradas.Where(v => v.AcaoValorID == EAcaoParticipanteReuniao.Preside).Min(x => x.DataCadastro) : (DateTime?)null;
        }


        public DateTime? ObterPrimeiraDataVotacao()
        {
            return VotacoesEncerradas.Any() ? VotacoesEncerradas.Where(v=>v.SituacaoValorID == ESituacaoReuniaoVotacaoParticipante.VOTOU).Min(x => x.DataVoto) : null;
        }

        public int ObterTotalDeParticipacao()
        {
            return VotacoesEncerradas.Any() ?  VotacoesEncerradas.Count(v => v.SituacaoValorID == ESituacaoReuniaoVotacaoParticipante.VOTOU || v.AcaoValorID == EAcaoParticipanteReuniao.Preside) : 0;
        }


        public string ObterNomeCargo()
        {
            return PessoaArea?.Cargo?.ObterNomeCargoDeAcordoComSexo(PessoaArea?.Pessoa?.TipoSexoID) ?? Conselheiro?.Profissional?.ColaboradoresAtivos?.FirstOrDefault()?.EnquadramentoFuncional?.Cargo?.ObterNomeCargoDeAcordoComSexo(Conselheiro?.Profissional?.TipoSexoID);
        }

        public string ObterNome()
        {
            return Usuario?.Nome.FormataNomePrimeirasLetrasUpperCase();
        }

        internal string ObterParticipanteComTitulo()
        {
            var str = new StringBuilder();

            if (Usuario?.PessoaFisica is ProfissionalSistema sistema)
                str.Append($" {sistema.ObterAbreviacaoTitulo()}");

            str.Append($" {ObterNome()}");

            return str.ToString();
        }

        internal string ObterParticipanteComCargoETitulo()
        {
            var str = new StringBuilder($"{ObterNomeCargo()}");

            if (Usuario?.PessoaFisica is ProfissionalSistema sistema)
                str.Append($" {sistema.ObterAbreviacaoTitulo()}");

            str.Append($" {ObterNome()}");

            return str.ToString();
        }

        public override bool EstadoValido()
        {
            if (UsuarioID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário!");

            if (AcaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a ação!");

            if (Codigo == Guid.Empty)
                AdicionarQuebraDeRegra("Obrigatório informar o código!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (PessoaArea == null && Conselheiro == null)
                AdicionarQuebraDeRegra("Obrigatório informar o conselheiro ou o integrante!");

            if (Conselheiro != null && PessoaArea == null)
                AdicionarQuebraDeRegra($"O conselheiro {Conselheiro?.Profissional?.Nome} não está lotado na área!");

            return EhValido;
        }

        internal void VerificaSeEstaAptoAVotar()
        {
            if (AcaoValorID == EAcaoParticipanteReuniao.Vota) return;

            AdicionarQuebraDeRegra($"{Usuario?.Nome} não está apto a votar!");
        }

        internal void VerificaSePodeRegistrarPresenca() 
        {
            if (new[] { EFinalidadeReuniao.Plenária, EFinalidadeReuniao.Diretoria }.Contains(Reuniao.ObterFinalidade()) && AcaoValorID == EAcaoParticipanteReuniao.Vota)
                return;

            if (!new[] { EFinalidadeReuniao.Plenária, EFinalidadeReuniao.Diretoria }.Contains(Reuniao.ObterFinalidade()) && (AcaoValorID == EAcaoParticipanteReuniao.Vota || AcaoValorID == EAcaoParticipanteReuniao.Preside)) return;

            AdicionarQuebraDeRegra($"{Usuario?.Nome} não está apto a votar!");
        }

        internal void VerificaSeNaoConfirmouPresensa()
        {
            if (!DataConfirmacaoPresenca.HasValue) return;

            AdicionarQuebraDeRegra($"{Usuario?.Nome} já confirmou sua presença!");
        }

        public bool PodePresidirOuParticiparReuniao()
        {
            return Reuniao != null
                && new[] { ESituacaoReuniao.INICIADA, ESituacaoReuniao.EM_ANDAMENTO }.Contains(Reuniao.SituacaoValorID)
                && !Reuniao.Itens.Any(i => i.SituacaoValorID == ESituacaoReuniaoItem.EM_VOTAÇÃO);
        }

        internal void ConfirmarPresenca(int usuarioID)
        {
            //VerificaSeEstaAptoAVotar();
            VerificaSePodeRegistrarPresenca();
            VerificaSeNaoConfirmouPresensa();
            VerificaSeEstaComSituacao(ESituacaoReuniaoParticipante.ATIVO);

            if (!EhValido) return;

            SituacaoQuorumValorID = ESituacaoQuorumParticipante.PRESENTE;
            DataConfirmacaoPresenca = Now;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void InformarAusenciaVerificacaoQuorum(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoParticipante.ATIVO);
            if (!EhValido) return;

            SituacaoQuorumValorID = ESituacaoQuorumParticipante.NÃO_PARTICIPOU;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void PermitirParticiparVotacao(bool participar, int usuarioID)
        {
            AcaoValorID = participar ? EAcaoParticipanteReuniao.Vota : EAcaoParticipanteReuniao.Não_Vota;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void PresidirReuniao(bool presideReuniao, int usuarioID)
        {
            if (presideReuniao && AcaoValorID == EAcaoParticipanteReuniao.Vota)
            {
                AdicionarQuebraDeRegra("Não é permitido presidir e participar da reunião ao mesmo tempo!");
                return;
            }

            AcaoValorID = presideReuniao ? EAcaoParticipanteReuniao.Preside : EAcaoParticipanteReuniao.Não_Vota;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void RegistrarParticipacao()
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoParticipante.ATIVO);
            if(!EhValido) return;

            DataListaPresenca = DataConfirmacaoPresenca ?? (ObterPrimeiraDataVotacao() ?? ObterPrimeiraDataPresidiu());
            QuantidadeDeParticipacoesVotacoesValidas = ObterTotalDeParticipacao();
            PercentualParticipacaoVotacao = QuantidadeDeParticipacoesVotacoesValidas > 0 ? decimal.Round(QuantidadeDeParticipacoesVotacoesValidas * 100 / Reuniao.TotalDeVotacoesValidas,2) :0;
        }


        internal void AtualizarSituacao(ESituacaoReuniaoParticipante situacaoValorID, int usuarioID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            SituacaoValorID = situacaoValorID;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void VerificaSeEstaComSituacao(ESituacaoReuniaoParticipante situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A situação do {Usuario?.Nome} não é {situacaoValorID.Descricao()}!");
        }

        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
    }
}