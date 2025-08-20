namespace Domain.Logic.Entities.Reuniao.Votacao
{
    using System.Collections.Generic;
    using System.Linq;
    using ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    public partial class Reuniao
    {
        internal string ObterSiglaArea()
        {
            return Pauta.Agenda.FinalidadeValorID == EFinalidadeReuniao.Plenária ? "PL" : Pauta.Agenda.FinalidadeValorID == EFinalidadeReuniao.Diretoria ? "D" :  Pauta.Agenda.Area.Sigla;
        }

        internal string ObterTituloDecisao()
        {
          return  Pauta.Agenda.FinalidadeValorID == EFinalidadeReuniao.Plenária
              ? "Decisão Plenária (PL/MS)"
              : Pauta.Agenda.FinalidadeValorID == EFinalidadeReuniao.Diretoria
              ? "Decisão da Diretoria (D/MS)"
              : $"Decisão da {Pauta.Agenda.Area.Descricao} ({ObterSiglaArea()}/MS)";
        }
        internal int ObterExercicioReuniao()
        {
            return Pauta.Agenda.Exercicio ?? 0;
        }

        internal string ObterDescricaoDecisaoOrdinaria()
        {
           return Pauta.Agenda.TipoReuniaoValorID == ETipoReuniao.Ordinária ? $"{Pauta.Agenda.Numero} RO de {ObterDataDeEncerramento():dd 'de' MMMM 'de' yyyy}" : string.Empty;
        }

        internal string ObterDescricaoDecisaoExtraordinaria()
        {
            return Pauta.Agenda.TipoReuniaoValorID == ETipoReuniao.Extraordinária ? $"{Pauta.Agenda.Numero} RE de {ObterDataDeEncerramento():dd 'de' MMMM 'de' yyyy}" : string.Empty;
        }

        public int ContarDecisoesPorTipoESituacao(ETipoProcessoReuniaoConfiguradorPauta tipoProcesso ,ESituacaoDecisaoReuniao situacao)
        {
            return Itens.Where(c=>c.Votacoes.Any(d=>d.Decisoes.Any())).Sum(x => x.Votacoes.Sum(v =>
                v.Decisoes.Count(c => c.SituacaoDecisaoValorID == situacao && c.ObterTipoProcesso() == tipoProcesso)));
        }

        public IEnumerable<ReuniaoDecisaoItem> ObterDecisoesPendentesPorTipoProcesso(ETipoProcessoReuniaoConfiguradorPauta tipoProcesso)
        {
            return ObterDecisoesPendentesPorTipoProcesso(tipoProcesso, ESituacaoDecisaoReuniao.PENDENTE);
        }

        public IEnumerable<ReuniaoDecisaoItem> ObterDecisoesGeradasPorTipoProcesso(ETipoProcessoReuniaoConfiguradorPauta tipoProcesso)
        {
            return ObterDecisoesPendentesPorTipoProcesso(tipoProcesso, ESituacaoDecisaoReuniao.GERADA);
        }

        private IEnumerable<ReuniaoDecisaoItem> ObterDecisoesPendentesPorTipoProcesso(ETipoProcessoReuniaoConfiguradorPauta tipoProcesso, ESituacaoDecisaoReuniao situacaoDecisao)
        {
            List<ReuniaoDecisaoItem> itens = new List<ReuniaoDecisaoItem>();

            foreach (var item in VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA)
                .Where(x => x.ItensVotacaoAtivos.Any(p =>
                     p.Decisoes.Any(d =>
                         d.ObterTipoProcesso() == tipoProcesso &&
                        d.SituacaoDecisaoValorID == situacaoDecisao))))
            {
                foreach (var n in item.ItensVotacaoAtivos.Where(x => x.Decisoes.Any(d => d.SituacaoDecisaoValorID == situacaoDecisao)))
                {
                    itens.AddRange(n.Decisoes.Where(d => d.ObterTipoProcesso() == tipoProcesso && d.SituacaoDecisaoValorID == situacaoDecisao).ToList());
                }
            }

            return itens;

        }

        public ReuniaoDecisaoItem ObterDecisaoPorID(int reuniaoDecisaoItemID)
        {
            return VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA)
                ?.LastOrDefault(t=>t.ItensVotacaoAtivos.Any(x=>x.Decisoes.Any(d=>d.ReuniaoDecisaoItemID == reuniaoDecisaoItemID)))
                ?.ItensVotacaoAtivos.FirstOrDefault(i => i.Decisoes.Any(x => x.ReuniaoDecisaoItemID == reuniaoDecisaoItemID))?.Decisoes.LastOrDefault();
        }

        public bool PodeInformarUltimoNumeroDecisao()
        {
            return SituacaoValorID == ESituacaoReuniao.ENCERRADA
                   && (!UltimoNumeroDecisao.HasValue || !PossuiDecisaoInformada());
        }

        public bool PodeInformarProcessoAdm()
        {
            return SituacaoValorID == ESituacaoReuniao.ENCERRADA && !ProcessoAdministrativoID.HasValue;
        }

        public bool PodeGerarDecisaoAI()
        {
            return SituacaoValorID == ESituacaoReuniao.ENCERRADA
                   && VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA)
                       .Any(x => x.ItensVotacaoAtivos.Any(v => v.Item.ProcessoAIJulgamentoID.HasValue && !v.Decisoes.Any()));

        }

        public bool PodeGerarDecisaoAtendimento()
        {
            return SituacaoValorID == ESituacaoReuniao.ENCERRADA
                   && VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA)
                       .Any(x => x.ItensVotacaoAtivos.Any(v => v.Item.ProcessoAtendimentoID.HasValue && !v.Decisoes.Any()));

        }

        public bool PodeGerarDecisaoProcessoAdm()
        {
            return SituacaoValorID == ESituacaoReuniao.ENCERRADA
                   && VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA)
                       .Any(x => x.ItensVotacaoAtivos.Any(v => v.Item.EhProcessoAdm() && !v.Decisoes.Any()));

        }

        public bool PodeGerarDecisaoGenerica()
        {
            return SituacaoValorID == ESituacaoReuniao.ENCERRADA
                   && VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA)
                       .Any(x => x.ItensVotacaoAtivos.Any(v => v.Item.EhItemGenerico() && !v.Decisoes.Any()));

        }


        internal bool PossuiDecisaoInformada()
        {
            return VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA)
                .Any(x => x.ItensVotacaoAtivos.Any(t => t.Decisoes.Any()));
        }

        public int ObterMaiorNumeroDecisao()
        {
            return VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any() ? VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA)
                .Max(x => x.ItensVotacaoAtivos.Max(t => t.ObterMaiorNumeroDeDecisao())) : 0;
        }


        internal int ObterProximoNumeroDecisao()
        {
            var numero = UltimoNumeroDecisao ?? 0;

            if (PossuiDecisaoInformada())
                numero = ObterMaiorNumeroDecisao();

            numero++;

            return numero;
        }

        internal bool ExisteDecisaoComNumero(int numero)
        {
            return VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any(x => x.ItensVotacaoAtivos.Any(i => i.Decisoes.Any(d => d.Numero == numero)));

        }

        internal void VerificaSePodeInformarNumeroDecisao()
        {
            VerificaSeEstaComSituacao(ESituacaoReuniao.ENCERRADA);

            if (PossuiDecisaoInformada())
                AdicionarQuebraDeRegra("A reunião já possui decisão informada, não é possivel alterar o número inicial!");
        }

        internal void VerificaSePodeGerarDecisaoProcessoAI()
        {
            VerificaSeASituacaoFoiEncerradaEUltimoNumeroDecisaoFoiInformado();

            if (!VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any(x => x.ItensVotacaoAtivos.Any(v => v.Item.ProcessoAIJulgamentoID.HasValue)))
                AdicionarQuebraDeRegra("Não existe votação para processos de AI!");

            if (!VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any(x => x.ItensVotacaoAtivos.Any(v => v.Item.ProcessoAIJulgamentoID.HasValue && !v.Decisoes.Any())))
                AdicionarQuebraDeRegra("As decisões dos processos AI já foram geradas!");
        }

        internal void VerificaSePodeGerarDecisaoProcessoAtendimento()
        {
            VerificaSeASituacaoFoiEncerradaEUltimoNumeroDecisaoFoiInformado();

            if (!VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any(x => x.ItensVotacaoAtivos.Any(v => v.Item.ProcessoAtendimentoID.HasValue)))
                AdicionarQuebraDeRegra("Não existe votação para processos do Atendimento!");

            if (!VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any(x => x.ItensVotacaoAtivos.Any(v => v.Item.ProcessoAtendimentoID.HasValue && !v.Decisoes.Any())))
                AdicionarQuebraDeRegra("As decisões dos processos do Atendimento já foram geradas!");
        }


        internal void VerificaSePodeGerarDecisaoProcessoAdministrativo()
        {
            VerificaSeASituacaoFoiEncerradaEUltimoNumeroDecisaoFoiInformado();

            if (!VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any(x => x.ItensVotacaoAtivos.Any(v => v.Item.EhProcessoAdm())))
                AdicionarQuebraDeRegra("Não existe votação para processos administrativos!");

            if (!VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any(x => x.ItensVotacaoAtivos.Any(v => v.Item.EhProcessoAdm() && !v.Decisoes.Any())))
                AdicionarQuebraDeRegra("As decisões dos processos administrativos já foram geradas!");
        }

        internal void VerificaSePodeGerarDecisaoGenerica()
        {
            VerificaSeASituacaoFoiEncerradaEUltimoNumeroDecisaoFoiInformado();

            VerificaSeProcessoAdmJaFoiGerado();

            if (!VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any(x => x.ItensVotacaoAtivos.Any(v => v.Item.EhItemGenerico())))
                AdicionarQuebraDeRegra("Não existe votação de itens genéricos!");

            if (!VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any(x => x.ItensVotacaoAtivos.Any(v => v.Item.EhItemGenerico() && !v.Decisoes.Any())))
                AdicionarQuebraDeRegra("As decisões dos itens genéricos já foram geradas!");
        }

        private void VerificaSeProcessoAdmJaFoiGerado()
        {
            if (!ProcessoAdministrativoID.HasValue)
                AdicionarQuebraDeRegra("O processo administrativo da reunião não foi gerado!");
        }

        private void VerificaSeASituacaoFoiEncerradaEUltimoNumeroDecisaoFoiInformado()
        {
            VerificaSeEstaComSituacao(ESituacaoReuniao.ENCERRADA);

            if (!UltimoNumeroDecisao.HasValue)
                AdicionarQuebraDeRegra("O ultimo número de decisão não foi informado!");
        }

        internal void VerificaSePodeEditarOuFinalizarDecisao(int reuniaoDecisaoItemID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniao.ENCERRADA);


            var decicaso = ObterDecisaoPorID(reuniaoDecisaoItemID);

            if (decicaso == null)
            {
                AdicionarQuebraDeRegra("A decisão não foi encontrada!");
                return;
            }

            decicaso.VerificaSeEstaComSituacao(ESituacaoDecisaoReuniao.PENDENTE);

            if(decicaso.EhValido) return;

            AdicionarQuebrasDeRegra(decicaso.ObterMensagens());
        }



        internal void FinalizarDecisao(int reuniaoDecisaoItemID,int processoAdmDocumentoID, int usuarioID)
        {
            VerificaSePodeEditarOuFinalizarDecisao(reuniaoDecisaoItemID);

            if(!EhValido) return;

            var decisao = ObterDecisaoPorID(reuniaoDecisaoItemID);

            decisao.Finalizar(processoAdmDocumentoID,usuarioID);

            if(decisao.EhValido) return;

            AdicionarQuebrasDeRegra(decisao.ObterMensagens());

        }

        internal void EditarDecisao(ReuniaoDecisaoItem decisao, int usuarioID)
        {
            VerificaSePodeEditarOuFinalizarDecisao(decisao.ReuniaoDecisaoItemID);

            if (!EhValido) return;

            var decisaoBD = ObterDecisaoPorID(decisao.ReuniaoDecisaoItemID);

            decisaoBD.Editar(decisao, usuarioID);

            if (decisaoBD.EhValido) return;

            AdicionarQuebrasDeRegra(decisaoBD.ObterMensagens());

        }


        internal void InformarUltimoNumeroDecisao(int numero, int usuarioID)
        {
            VerificaSePodeInformarNumeroDecisao();

            if (numero < 0)
                AdicionarQuebraDeRegra("Informe um número positivo!");

            if(!EhValido) return;

            UltimoNumeroDecisao = numero;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

    }
}
