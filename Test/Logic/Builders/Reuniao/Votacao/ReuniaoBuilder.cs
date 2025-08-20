namespace Test.Logic.Builders.Reuniao.Votacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Reuniao.Ata;
    using Domain.Logic.Entities.Reuniao.Pauta;
    using Domain.Logic.Entities.Reuniao.Votacao;
    using Domain.Logic.Entities.Processo.Administrativo;
    using System;
    using System.Collections.Generic;
    internal class ReuniaoBuilder
    {
        private int reuniaoID;
        private Guid codigo;
        private int reuniaoPautaID;
        private int? processoAdministrativoID;
        private int quantidadeQuorum;
        private int? ultimoNumeroDecisao;
        private ESituacaoReuniao situacaoValorID;
        private ReuniaoPauta pauta;
        private ProcessoAdministrativo processoAdministrativo;
        private readonly List<ReuniaoSituacao> situacoes = new List<ReuniaoSituacao>();
        private readonly List<ReuniaoParticipante> participantes = new List<ReuniaoParticipante>();
        private readonly List<ReuniaoItem> itens = new List<ReuniaoItem>();
        private readonly List<ReuniaoVotacao> votacoes = new List<ReuniaoVotacao>();
        private readonly IList<ReuniaoAta> atas = new List<ReuniaoAta>();

        internal static ReuniaoBuilder CriarUmaNovaReuniao()
        {
            return new ReuniaoBuilder();
        }

        internal ReuniaoBuilder ComReuniaoID(int reuniaoID)
        {
            this.reuniaoID = reuniaoID;
            return this;
        }

        internal ReuniaoBuilder ComCodigo(Guid codigo)
        {
            this.codigo = codigo;
            return this;
        }

        internal ReuniaoBuilder ComReuniaoPautaID(int reuniaoPautaID)
        {
            this.reuniaoPautaID = reuniaoPautaID;
            return this;
        }

        internal ReuniaoBuilder ComPauta(ReuniaoPauta pauta)
        {
            this.pauta = pauta;
            reuniaoPautaID = pauta.ReuniaoPautaID;
            return this;
        }

        internal ReuniaoBuilder ComProcessoAdministrativo(ProcessoAdministrativo processoAdministrativo)
        {
            this.processoAdministrativo = processoAdministrativo;
            processoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
            return this;
        }

        internal ReuniaoBuilder ComProcessoAdministrativoID(int processoAdministrativoID)
        {
            this.processoAdministrativoID = processoAdministrativoID;
            return this;
        }

        internal ReuniaoBuilder ComQuantidadeQuorum(int quantidadeQuorum)
        {
            this.quantidadeQuorum = quantidadeQuorum;
            return this;
        }

        internal ReuniaoBuilder ComUltimoNumeroDecisao(int ultimoNumeroDecisao)
        {
            this.ultimoNumeroDecisao = ultimoNumeroDecisao;
            return this;
        }

        internal ReuniaoBuilder ComSituacao(ESituacaoReuniao situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal ReuniaoBuilder AdicionarSituacao(ReuniaoSituacao situacao)
        {
            situacoes.Add(situacao);
            return this;
        }

        internal ReuniaoBuilder AdicionarParticipante(ReuniaoParticipante participante)
        {
            participantes.Add(participante);
            return this;
        }

        internal ReuniaoBuilder AdicionarItem(ReuniaoItem item)
        {
            itens.Add(item);
            return this;
        }

        internal ReuniaoBuilder AdicionarVotacao(ReuniaoVotacao votacao)
        {
            votacoes.Add(votacao);
            return this;
        }


        internal ReuniaoBuilder AdicionarAta(ReuniaoAta ata)
        {
            atas.Add(ata);
            return this;
        }

        internal Reuniao Criar()
        {
            return new Reuniao
            {
                Codigo = codigo,
                Itens = itens,
                ProcessoAdministrativoID = processoAdministrativoID,
                Participantes = participantes,
                Pauta = pauta,
                ReuniaoID = reuniaoID,
                ReuniaoPautaID = reuniaoPautaID,
                SituacaoValorID = situacaoValorID,
                Situacoes = situacoes,
                QuantidadeQuorum = quantidadeQuorum,
                UltimoNumeroDecisao = ultimoNumeroDecisao,
                Votacoes = votacoes,
                ProcessoAdministrativo =  processoAdministrativo,
                Atas =  atas
            };
        }
    }
}