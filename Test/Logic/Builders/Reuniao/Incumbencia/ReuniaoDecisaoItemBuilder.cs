namespace Test.Logic.Builders.Reuniao.Incumbencia
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.Entities.Reuniao.Votacao;
    using Domain.Logic.Entities.Processo;
    public class ReuniaoDecisaoItemBuilder
    {

        private int reuniaoDecisaoItemID;
        private int reuniaoVotacaoItemID;
        private int numero;
        private int exercicio;
        private string texto;
        private int reuniaoVotacaoParticipanteAssinadorID;
        private ESituacaoDecisaoReuniao situacaoDecisaoValorID;
        private ESituacaoPenalidade? situacaoPenalidadeValorID;
        private int? processoMotivoID;
        private int usuarioCadastroID;
        private DateTime dataCadastro;
        private int? usuarioAtualizacaoID;
        private DateTime? dataAtualizacao;

        private ReuniaoVotacaoParticipante assinador;
        private ReuniaoVotacaoItem item;
        private ProcessoMotivo motivo;

        public static ReuniaoDecisaoItemBuilder CriarUmaNovaDecisao()
        {
            return new ReuniaoDecisaoItemBuilder();
        }

        public ReuniaoDecisaoItemBuilder ComReuniaoDecisaoItemID(int reuniaoDecisaoItemID)
        {
            this.reuniaoDecisaoItemID = reuniaoDecisaoItemID;
            return this;
        }

        public ReuniaoDecisaoItemBuilder ComReuniaoVotacaoItemID(int reuniaoVotacaoItemID)
        {
            this.reuniaoVotacaoItemID = reuniaoVotacaoItemID;
            return this;
        }
        public ReuniaoDecisaoItemBuilder ComNumero(int numero)
        {
            this.numero = numero;
            return this;
        }
        public ReuniaoDecisaoItemBuilder ComExercicio(int exercicio)
        {
            this.exercicio = exercicio;
            return this;
        }

        public ReuniaoDecisaoItemBuilder ComTexto(string texto)
        {
            this.texto = texto;
            return this;
        }

        public ReuniaoDecisaoItemBuilder ComReuniaoVotacaoParticipanteAssinadorID(int reuniaoVotacaoParticipanteAssinadorID)
        {
            this.reuniaoVotacaoParticipanteAssinadorID = reuniaoVotacaoParticipanteAssinadorID;
            return this;
        }

        public ReuniaoDecisaoItemBuilder ComSituacaoPenalidadeValorID(ESituacaoPenalidade situacaoPenalidadeValorID)
        {
            this.situacaoPenalidadeValorID = situacaoPenalidadeValorID;
            return this;
        }


        public ReuniaoDecisaoItemBuilder ComSituacaoDecisaoValorID(ESituacaoDecisaoReuniao situacaoDecisaoValorID)
        {
            this.situacaoDecisaoValorID = situacaoDecisaoValorID;
            return this;
        }


        public ReuniaoDecisaoItemBuilder ComProcessoMotivoID(int processoMotivoID)
        {
            this.processoMotivoID = processoMotivoID;
            return this;
        }


        public ReuniaoDecisaoItemBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        public ReuniaoDecisaoItemBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        public ReuniaoDecisaoItemBuilder ComDataCadastro()
        {
            return ComDataCadastro(DateTime.Now);
        }


        public ReuniaoDecisaoItemBuilder ComAssinador(ReuniaoVotacaoParticipante assinador)
        {
            this.assinador = assinador;
            return this;
        }

        public ReuniaoDecisaoItemBuilder ComItem(ReuniaoVotacaoItem item)
        {
            this.item = item;
            return this;
        }

        public ReuniaoDecisaoItemBuilder ComMotivo(ProcessoMotivo motivo)
        {
            this.motivo = motivo;
            return this;
        }

        public ReuniaoDecisaoItem Criar()
        {
            return new ReuniaoDecisaoItem
            {
                ReuniaoDecisaoItemID = reuniaoDecisaoItemID,
                ReuniaoVotacaoItemID = reuniaoVotacaoItemID,
                Numero = numero,
                Exercicio = exercicio,
                Texto = texto,
                ReuniaoVotacaoParticipanteAssinadorID = reuniaoVotacaoParticipanteAssinadorID,
                SituacaoDecisaoValorID = situacaoDecisaoValorID,
                SituacaoPenalidadeValorID = situacaoPenalidadeValorID,
                ProcessoMotivoID = processoMotivoID,
                UsuarioCadastroID = usuarioCadastroID,
                DataCadastro = dataCadastro,
                UsuarioAtualizacaoID = usuarioAtualizacaoID,
                DataAtualizacao = dataAtualizacao,
                Assinador = assinador,
                Item = item,
                Motivo = motivo
            };
        }
    }
}
