namespace Domain.Logic.Entities.Reuniao.Votacao
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Reuniao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using static System.DateTime;
    public class ReuniaoVotacao : BaseEntity
    {
        public ReuniaoVotacao() { }

        public ReuniaoVotacao(ETipoVotacaoReuniao tipoVotacao, List<ReuniaoItem> itens, int usuarioID)
        {
            foreach (var item in itens)
                AdicionarItem(item, usuarioID);

            TipoVotacaoValorID = tipoVotacao;
            SituacaoValorID = ESituacaoReuniaoVotacao.AGUARDANDO_VOTAÇÃO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int ReuniaoVotacaoID { get; set; }
        public int ReuniaoID { get; set; }
        public int? QtdParticipantes { get; set; }
        public int? QtdQuorum { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public int? QtdFavoravel { get; set; }
        public int? QtdContrario { get; set; }
        public int? QtdAbstencao { get; set; }
        public int? QtdNaoParticipou { get; set; }
        public int? ReuniaoVotacaoOpcaoMaisVotadaID { get; set; }
        public EResultadoVotacao? ResultadoVotacaoValorID { get; set; }
        public EResultadoVotacao? ResultadoFinalVotacaoValorID { get; set; }
        public ETipoVotacaoReuniao TipoVotacaoValorID { get; set; }
        public ESituacaoReuniaoVotacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Reuniao Reuniao { get; set; }
        public virtual ReuniaoVotacaoOpcao OpcaoMaisVotada { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<ReuniaoVotacaoItem> ItensVotacao { get; set; } = new List<ReuniaoVotacaoItem>();
        public virtual ICollection<ReuniaoVotacaoParticipante> ParticipantesVotacao { get; set; } = new List<ReuniaoVotacaoParticipante>();
        public virtual ICollection<ReuniaoVotacaoOpcao> Opcoes { get; set; } = new List<ReuniaoVotacaoOpcao>();

        public IEnumerable<ReuniaoVotacaoItem> ItensVotacaoAtivos => ItensVotacao.Where(x => x.SituacaoValorID == ESituacaoReuniaoVotacaoItem.ATIVO);
        public IEnumerable<ReuniaoVotacaoParticipante> ParticipantesComSituacao(ESituacaoReuniaoVotacaoParticipante situacao) => ParticipantesVotacao.Where(x => x.SituacaoValorID == situacao);
        public IEnumerable<ReuniaoVotacaoOpcao> OpcoesAtivas => Opcoes.Where(x => x.SituacaoValorID == ESituacaoReuniaoVotacaoOpcao.ATIVA);
        public IEnumerable<ReuniaoVotacaoOpcao> OpcoesPorResultado(EResultadoVotacao resultado) => OpcoesAtivas.Where(x => x.ResultadoVotacaoValorID == resultado);

        public bool EhVotacaoPorOpcao()
        {
            return new[] { ETipoVotacaoReuniao.Por_Opção, ETipoVotacaoReuniao.Por_Opção________Secreta }.Contains(TipoVotacaoValorID);
        }



        internal IEnumerable<ReuniaoVotacaoItem> ObterItensAtivosParaGerarDecisaoDeProcessoAI()
        {
            return ItensVotacaoAtivos.Where(x=> !x.Decisoes.Any() && x.Item.ProcessoAIJulgamentoID.HasValue);
        }

        internal IEnumerable<ReuniaoVotacaoItem> ObterItensAtivosParaGerarDecisaoDeProcessoAtendimento()
        {
            return ItensVotacaoAtivos.Where(x => !x.Decisoes.Any() && x.Item.ProcessoAtendimentoID.HasValue);
        }

        internal IEnumerable<ReuniaoVotacaoItem> ObterItensAtivosParaGerarDecisaoDeProcessoAdministrativo()
        {
            return ItensVotacaoAtivos.Where(x => !x.Decisoes.Any() && x.Item.EhProcessoAdm());
        }

        internal IEnumerable<ReuniaoVotacaoItem> ObterItensAtivosParaGerarDecisaoDosItensGenericos()
        {
            return ItensVotacaoAtivos.Where(x => !x.Decisoes.Any() && x.Item.EhItemGenerico());
        }


        internal ReuniaoVotacaoParticipante ObterParticipantePorUsuarioID(int usuarioID)
        {
            return ParticipantesVotacao.LastOrDefault(x => x.Participante.UsuarioID == usuarioID);
        }

        internal ReuniaoVotacaoParticipante ObterParticipanteQuePresidiu()
        {
            return ParticipantesVotacao.LastOrDefault(x => x.AcaoValorID == EAcaoParticipanteReuniao.Preside && x.SituacaoValorID  != ESituacaoReuniaoVotacaoParticipante.CANCELADO);
        }

        internal string ObterDescricaoResultadoParaDecisao()
        {
            switch (ResultadoFinalVotacaoValorID)
            {
                case EResultadoVotacao.Aprovado:
                    return "aprovar";
                case EResultadoVotacao.Rejeitado:
                    return "rejeitar";
                default:
                    return null;
            }
        }

        internal string ObterDescricaoParticipantesParaDecisao()
        {
            var str = new StringBuilder();

            str.Append($"{(Reuniao.Pauta.Agenda.FinalidadeValorID == EFinalidadeReuniao.Plenária || Reuniao.Pauta.Agenda.FinalidadeValorID == EFinalidadeReuniao.Diretoria ? "Presidiu" : "Coordenou") } a votação o(a) {ObterParticipanteQuePresidiu()?.ObterParticipanteComCargoETitulo()}.");

            if(QtdFavoravel > 0)
                str.Append($" Votaram favoravelmente os senhores(as) conselheiros(as): {string.Join(", ",ParticipantesComSituacao(ESituacaoReuniaoVotacaoParticipante.VOTOU).Where(x=>x.VotoValorID == ETipoOpcaoVotoReuniao.Favorável).Select(x=>x.NomeParticipante)).SubstituirUltimaOcorrencia(","," e")}.");

            if (QtdContrario > 0)
                str.Append($" Votaram contrariamente os senhores(as) conselheiros(as): {string.Join(", ", ParticipantesComSituacao(ESituacaoReuniaoVotacaoParticipante.VOTOU).Where(x => x.VotoValorID == ETipoOpcaoVotoReuniao.Contrário).Select(x => x.NomeParticipante)).SubstituirUltimaOcorrencia(",", " e")}.");

            if (QtdAbstencao > 0)
                str.Append($" Abstiveram-se de votar os senhores(as) conselheiros(as): {string.Join(", ", ParticipantesComSituacao(ESituacaoReuniaoVotacaoParticipante.VOTOU).Where(x => x.VotoValorID == ETipoOpcaoVotoReuniao.Abster___se).Select(x => x.NomeParticipante)).SubstituirUltimaOcorrencia(",", " e")}.");

            return str.ToString();
        }

        internal string ObterDescricaoParticipantesQueNaoVotaram()
        {
            return QtdNaoParticipou > 0 ? $" Não participou da votação os senhores(as) conselheiros(as): {string.Join(", ", ParticipantesComSituacao(ESituacaoReuniaoVotacaoParticipante.NÃO_PARTICIPOU).Where(x => x.AcaoValorID == EAcaoParticipanteReuniao.Vota).Select(x => x.NomeParticipante)).SubstituirUltimaOcorrencia(",", " e")}." : null;
        }

        internal bool SituacaoNaoPermiteEncerrarReuniao()
        {
            return new[] { ESituacaoReuniaoVotacao.AGUARDANDO_VOTAÇÃO, ESituacaoReuniaoVotacao.EM_VOTAÇÃO }.Contains(SituacaoValorID);
        }

        internal bool RequerDesenpateDoPresidente()
        {
            return SituacaoValorID == ESituacaoReuniaoVotacao.ENCERRADA && ResultadoVotacaoValorID == EResultadoVotacao.Empate && ResultadoFinalVotacaoValorID == null;
        }

        internal int ObterTotalDeVotosPorTipo(ETipoOpcaoVotoReuniao tipoVoto)
        {
            return ParticipantesComSituacao(ESituacaoReuniaoVotacaoParticipante.VOTOU).Count(p => p.VotoValorID == tipoVoto);
        }

        internal void VerificaSeEstaComSituacao(ESituacaoReuniaoVotacao situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A situação da votação não é {situacaoValorID.Descricao()}!");
        }

        internal void VerificaSeVotacaoEhDoTipo(ETipoVotacaoReuniao tipoVotacao)
        {
            if (TipoVotacaoValorID == tipoVotacao) return;

            AdicionarQuebraDeRegra($"O tipo da votação não é {tipoVotacao.Descricao()}!");
        }

        internal void VerificaSeVotacaoEhDoTipo(ETipoVotacaoReuniao[] tipos)
        {
            if (tipos.Contains(TipoVotacaoValorID)) return;

            AdicionarQuebraDeRegra($"O tipo da votação é {TipoVotacaoValorID.Descricao()}!");
        }

        internal void VerificaSeOpcaoEhValida(int reuniaoVotacaoOpcaoID)
        {
            if (OpcoesAtivas.All(x => x.ReuniaoVotacaoOpcaoID != reuniaoVotacaoOpcaoID))
            {
                AdicionarQuebraDeRegra("A opção escolhida não é válida para votaçao!");
                return;
            }

            if(ResultadoVotacaoValorID == EResultadoVotacao.Empate && OpcoesAtivas.Any(x => x.ResultadoVotacaoValorID != EResultadoVotacao.Empate && x.ReuniaoVotacaoOpcaoID == reuniaoVotacaoOpcaoID))
                AdicionarQuebraDeRegra("A opção escolhida não está empatada para permitir votar o desempate!");
        }

        public void AdicionarItem(ReuniaoItem item, int usuarioID)
        {
            item.VerificaSeEstaComSituacao(ESituacaoReuniaoItem.ATIVO);

            if (item.EhValido)
                item.AtualizarSituacao(ESituacaoReuniaoItem.AGUARDANDO_VOTAÇÃO, usuarioID);

            if (!item.EhValido)
            {
                AdicionarQuebrasDeRegra(item.ObterMensagens());
                return;
            }

            var itemVotacao = new ReuniaoVotacaoItem(item, usuarioID);

            if (itemVotacao.EstadoValido())
                ItensVotacao.Add(itemVotacao);
            else
                AdicionarQuebrasDeRegra(itemVotacao.ObterMensagens());
        }

        public override bool EstadoValido()
        {
            if (TipoVotacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe o tipo de votação!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (SituacaoValorID == ESituacaoReuniaoVotacao.EM_VOTAÇÃO && !ParticipantesVotacao.Any())
                AdicionarQuebraDeRegra("Obrigatório informar os participantes da votação!");

            if (!ItensVotacao.Any())
                AdicionarQuebraDeRegra("Obrigatório informar ao menos um item para votação!");

            return EhValido;
        }

        internal bool PossuiQtdAptosParaVotar()
        {
            return (new[] { ETipoVotacaoReuniao.Maioria_Simples, ETipoVotacaoReuniao.Por_Opção, ETipoVotacaoReuniao.Por_Opção________Secreta, ETipoVotacaoReuniao.Secreta }.Contains(TipoVotacaoValorID) && Reuniao.ObterParticipantesAptosVotar().Count >= Reuniao.ObterQuantidadeQuorumParaVotar())
                || TipoVotacaoValorID == ETipoVotacaoReuniao.______________2__3 && Reuniao.ObterParticipantesAptosVotar().Count >= Reuniao.QuantidadeDoisTercosDosParticipantesAptosAVotar();
        }

        internal void IniciarVotacao(int usuarioID)
        {
            ItensVotacaoAtivos.ToList().ForEach(item =>
            {
                item.Item.AtualizarSituacao(ESituacaoReuniaoItem.EM_VOTAÇÃO, usuarioID);
                if (!item.EhValido) AdicionarQuebrasDeRegra(item.Item.ObterMensagens());
            });
            if (!EhValido) return;

            Reuniao.ObterParticipantesAptosVotar().ForEach(participante => AdicionarParticipante(participante, usuarioID));
            if (!EhValido) return;

            AdicionarParticipante(Reuniao.ParticipantesAtivos.First(p => p.AcaoValorID == EAcaoParticipanteReuniao.Preside), usuarioID);
            if (!EhValido) return;

            DataInicio = Now;
            QtdParticipantes = ParticipantesVotacao.Count(p => p.AcaoValorID == EAcaoParticipanteReuniao.Vota);
            QtdQuorum = new[] { ETipoVotacaoReuniao.Maioria_Simples, ETipoVotacaoReuniao.Por_Opção, ETipoVotacaoReuniao.Por_Opção________Secreta, ETipoVotacaoReuniao.Secreta }.Contains(TipoVotacaoValorID) ? Reuniao.ObterQuantidadeQuorumParaVotar() : Reuniao.QuantidadeDoisTercosDosParticipantesAptosAVotar();
            AtualizarSituacao(ESituacaoReuniaoVotacao.EM_VOTAÇÃO, usuarioID);
        }

        internal void EncerrarVotacao(int usuarioID)
        {
            VerificaSePodeEncerrarVotacao();
            if (!EhValido) return;

            EncerrarParticipantesVotacao(usuarioID);
            if (!EhValido) return;

            EncerrarItensVotacao(usuarioID);
            if (!EhValido) return;

            GerarResultadoVotacao(usuarioID);
            if (!EhValido) return;

            DataFinal = Now;
            AtualizarSituacao(ESituacaoReuniaoVotacao.ENCERRADA, usuarioID);
        }

        internal void VerificaSeParticipantePodeVotar(int usuarioID, EAcaoParticipanteReuniao acaoValorID)
        {
            var participante = ParticipantesVotacao.FirstOrDefault(p => p.Participante.UsuarioID == usuarioID);
            if (participante == null)
            {
                AdicionarQuebraDeRegra($"O participante não está apto para participar da votação!");
                return;
            }

            participante.VerificaSePodeVotar(acaoValorID);
            if (participante.EhValido) return;

            AdicionarQuebrasDeRegra(participante.ObterMensagens());
        }

        internal void Cancelar(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoReuniaoVotacao.CANCELADA)
            {
                AdicionarQuebraDeRegra("A votação já foi cancelada!");
                return;
            }

            foreach (var item in ItensVotacaoAtivos)
            {
                item.Item.AtualizarSituacao(ESituacaoReuniaoItem.ATIVO, usuarioID);
                if (item.Item.EhValido) continue;

                AdicionarQuebrasDeRegra(item.Item.ObterMensagens());
            }

            if (!EhValido) return;

            AtualizarSituacao(ESituacaoReuniaoVotacao.CANCELADA, usuarioID);
        }

        internal void CancelarItem(int reuniaoVotacaoItemID, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoVotacao.AGUARDANDO_VOTAÇÃO);
            if (!EhValido) return;

            if (ItensVotacaoAtivos.Count() < 2)
                AdicionarQuebraDeRegra("Só existe um item em votação neste caso a votação deve ser cancelada!");

            if (!EhValido) return;

            var item = ItensVotacaoAtivos.FirstOrDefault(x => x.ReuniaoVotacaoItemID == reuniaoVotacaoItemID);

            if (item == null)
            {
                AdicionarQuebraDeRegra("Item não encontrado!");
                return;
            }

            item.Cancelar(usuarioID);
            if (item.EhValido)
                InformarUsuarioDataAtualizacao(usuarioID);
            else
                AdicionarQuebrasDeRegra(item.ObterMensagens());
        }

        internal void Votar(ETipoOpcaoVotoReuniao votoValorID, string senha, EAcaoParticipanteReuniao acaoValorID, int usuarioID)
        {
            VerificaSeParticipantePodeVotar(usuarioID, acaoValorID);
            VerificaSeVotacaoEhDoTipo(new[] { ETipoVotacaoReuniao.Secreta, ETipoVotacaoReuniao.Maioria_Simples, ETipoVotacaoReuniao.______________2__3 });

            if (!EhValido) return;

            var participante = ObterParticipantePorUsuarioID(usuarioID);
            participante.Votar(votoValorID, senha);

            if (!participante.EhValido)
            {
                AdicionarQuebrasDeRegra(participante.ObterMensagens());
                return;
            }

            if (acaoValorID != EAcaoParticipanteReuniao.Preside) return;

            ResultadoFinalVotacaoValorID = votoValorID == ETipoOpcaoVotoReuniao.Favorável
                ? EResultadoVotacao.Aprovado
                : EResultadoVotacao.Rejeitado;
        }

        internal void VotarPorOpcao(int reuniaoVotacaoOpcaoID, string senha, EAcaoParticipanteReuniao acaoValorID, int usuarioID)
        {
            VerificaSeParticipantePodeVotar(usuarioID, acaoValorID);
            VerificaSeOpcaoEhValida(reuniaoVotacaoOpcaoID);
            VerificaSeVotacaoEhDoTipo(new[] { ETipoVotacaoReuniao.Por_Opção, ETipoVotacaoReuniao.Por_Opção________Secreta });
            if (!EhValido) return;

            var participante = ObterParticipantePorUsuarioID(usuarioID);
            participante.VotarPorOpcao(reuniaoVotacaoOpcaoID, senha);

            if (!participante.EhValido)
            {
                AdicionarQuebrasDeRegra(participante.ObterMensagens());
                return;
            }

            if (acaoValorID != EAcaoParticipanteReuniao.Preside) return;

            ReuniaoVotacaoOpcaoMaisVotadaID = reuniaoVotacaoOpcaoID;
            ResultadoFinalVotacaoValorID = EResultadoVotacao.Aprovado;
        }

        internal void AdicionarOpcao(string descricao, int usuarioID)
        {
            VerificaSeVotacaoEhDoTipo(new[] { ETipoVotacaoReuniao.Por_Opção, ETipoVotacaoReuniao.Por_Opção________Secreta });
            if (!EhValido) return;

            if (Opcoes.Any(o => o.SituacaoValorID == ESituacaoReuniaoVotacaoOpcao.ATIVA && o.Descricao == descricao))
            {
                AdicionarQuebraDeRegra($"A opção {descricao} já foi adicionada!");
                return;
            }

            var opcao = new ReuniaoVotacaoOpcao(descricao, usuarioID);
            if (opcao.EstadoValido())
            {
                Opcoes.Add(opcao);
                return;
            }

            AdicionarQuebrasDeRegra(opcao.ObterMensagens());
        }

        internal void CancelarOpcaoVotacao(int reuniaoVotacaoOpcaoID, int usuarioID)
        {
            VerificaSeVotacaoEhDoTipo(new[] { ETipoVotacaoReuniao.Por_Opção, ETipoVotacaoReuniao.Por_Opção________Secreta });
            if (!EhValido) return;

            var opcao = Opcoes.FirstOrDefault(o => o.ReuniaoVotacaoOpcaoID == reuniaoVotacaoOpcaoID);
            if (opcao == null)
            {
                AdicionarQuebraDeRegra($"Não foi encontrada a opção informada para cancelamento!");
                return;
            }

            opcao.Cancelar(usuarioID);
            if (opcao.EhValido) return;

            AdicionarQuebrasDeRegra(opcao.ObterMensagens());
        }

        internal void VerificaSeEhDoTipo(ETipoVotacaoReuniao tipoVotacaoValorID)
        {
            if (TipoVotacaoValorID == tipoVotacaoValorID) return;

            AdicionarQuebraDeRegra($"O tipo da votação não é {tipoVotacaoValorID.Descricao()}!");
        }

        private void GerarResultadoVotacao(int usuarioID)
        {
            QtdNaoParticipou = ParticipantesComSituacao(ESituacaoReuniaoVotacaoParticipante.NÃO_PARTICIPOU).Count();

            if (EhVotacaoPorOpcao())
            {
                GerarResultadoVotacaoPorOpcao(usuarioID);
                return;
            }

            QtdFavoravel = ObterTotalDeVotosPorTipo(ETipoOpcaoVotoReuniao.Favorável);
            QtdContrario = ObterTotalDeVotosPorTipo(ETipoOpcaoVotoReuniao.Contrário);
            QtdAbstencao = ObterTotalDeVotosPorTipo(ETipoOpcaoVotoReuniao.Abster___se);

            if (TipoVotacaoValorID == ETipoVotacaoReuniao.______________2__3)
                GerarResultadoVotacaoDoisTercos();
            else
                GerarResultadoVotacaoMaioriaSimplesOuSecreta();

            if (ResultadoVotacaoValorID == EResultadoVotacao.Empate) return;

            ResultadoFinalVotacaoValorID = ResultadoVotacaoValorID;
            ParticipantesComSituacao(ESituacaoReuniaoVotacaoParticipante.ATIVO).First(p => p.AcaoValorID == EAcaoParticipanteReuniao.Preside).AtualizarSituacao(ESituacaoReuniaoVotacaoParticipante.NÃO_PARTICIPOU, usuarioID);
        }
        private void GerarResultadoVotacaoPorOpcao(int usuarioID)
        {
            OpcoesAtivas.ToList().ForEach(opcao => opcao.GerarQuantidadeDeVotos(usuarioID));
            var qtdVotoOpcaoMaisVotada = OpcoesAtivas.Select(o => o.QtdVoto).Max();
            var opcoesMaisVotadas = OpcoesAtivas.Where(o => o.QtdVoto == qtdVotoOpcaoMaisVotada).ToList();
            OpcoesAtivas.Except(opcoesMaisVotadas).ToList().ForEach(opcao => opcao.ResultadoVotacaoValorID = EResultadoVotacao.Rejeitado);

            if (opcoesMaisVotadas.Count == 1)
            {
                opcoesMaisVotadas.First().ResultadoVotacaoValorID = EResultadoVotacao.Aprovado;
                OpcaoMaisVotada = opcoesMaisVotadas.First();
                ReuniaoVotacaoOpcaoMaisVotadaID = opcoesMaisVotadas.First().ReuniaoVotacaoOpcaoID;
                ResultadoVotacaoValorID = EResultadoVotacao.Aprovado;
                ResultadoFinalVotacaoValorID = EResultadoVotacao.Aprovado;
                ParticipantesComSituacao(ESituacaoReuniaoVotacaoParticipante.ATIVO).First(p => p.AcaoValorID == EAcaoParticipanteReuniao.Preside).AtualizarSituacao(ESituacaoReuniaoVotacaoParticipante.NÃO_PARTICIPOU, usuarioID);
                return;
            }

            ResultadoVotacaoValorID = EResultadoVotacao.Empate;
            opcoesMaisVotadas.ForEach(opcao => opcao.ResultadoVotacaoValorID = EResultadoVotacao.Empate);
        }
        private void GerarResultadoVotacaoMaioriaSimplesOuSecreta()
        {
            if (!new[] { ETipoVotacaoReuniao.Maioria_Simples, ETipoVotacaoReuniao.Secreta }.Contains(TipoVotacaoValorID)) return;

            if (QtdFavoravel > QtdContrario)
                ResultadoVotacaoValorID = EResultadoVotacao.Aprovado;
            else if (QtdContrario > QtdFavoravel)
                ResultadoVotacaoValorID = EResultadoVotacao.Rejeitado;
            else
                ResultadoVotacaoValorID = EResultadoVotacao.Empate;
        }
        private void GerarResultadoVotacaoDoisTercos()
        {
            if (TipoVotacaoValorID != ETipoVotacaoReuniao.______________2__3) return;

            ResultadoVotacaoValorID = QtdFavoravel >= Reuniao.QuantidadeDoisTercosDosParticipantesAptosAVotar()
                ? EResultadoVotacao.Aprovado
                : EResultadoVotacao.Rejeitado;
        }
        private void EncerrarParticipantesVotacao(int usuarioID)
        {
            foreach (var participante in ParticipantesComSituacao(ESituacaoReuniaoVotacaoParticipante.ATIVO).Where(x => x.AcaoValorID == EAcaoParticipanteReuniao.Vota))
            {
                participante.AtualizarSituacao(
                    participante.DataVoto.HasValue
                        ? ESituacaoReuniaoVotacaoParticipante.VOTOU
                        : ESituacaoReuniaoVotacaoParticipante.NÃO_PARTICIPOU, usuarioID);

                if (participante.EhValido) continue;

                AdicionarQuebrasDeRegra(participante.ObterMensagens());
                break;
            }
        }
        private void EncerrarItensVotacao(int usuarioID)
        {
            foreach (var item in ItensVotacaoAtivos)
            {
                item.Item.AtualizarSituacao(ESituacaoReuniaoItem.ENCERRADO, usuarioID);
                if (item.EhValido) continue;

                AdicionarQuebrasDeRegra(item.ObterMensagens());
                break;
            }
        }
        private void VerificaSePodeEncerrarVotacao()
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoVotacao.EM_VOTAÇÃO);
            if (!EhValido) return;

            if (QtdQuorum > ObterTotalDeVotosParcialParaReuniaoEmVotacao())
                AdicionarQuebraDeRegra($"Somente {ObterTotalDeVotosParcialParaReuniaoEmVotacao()} participantes votaram para encerrar a reuinião é necessário no mínimo {QtdQuorum} votos!");
        }
        private int ObterTotalDeVotosParcialParaReuniaoEmVotacao()
        {
            return ParticipantesComSituacao(ESituacaoReuniaoVotacaoParticipante.VOTOU).Count(x => x.DataVoto.HasValue);
        }
        private void AtualizarSituacao(ESituacaoReuniaoVotacao situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            InformarUsuarioDataAtualizacao(usuarioID);
        }
        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
        private void AdicionarParticipante(ReuniaoParticipante participante, int usuarioID)
        {
            var participanteVotacao = new ReuniaoVotacaoParticipante(participante, usuarioID);
            if (participanteVotacao.EstadoValido())
            {
                ParticipantesVotacao.Add(participanteVotacao);
                return;
            }

            AdicionarQuebrasDeRegra(participanteVotacao.ObterMensagens());
        }
    }
}