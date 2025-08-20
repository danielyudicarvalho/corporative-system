namespace Domain.Logic.Entities.Reuniao.Votacao
{
    using System;
    using Architecture;
    using ConstantTypes;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Processo;
    using Autenticacao;
    using Domain.Logic.ConstantTypes.Reuniao;
    using Processo.Administrativo.Documento;
    using static System.DateTime;
    public class ReuniaoDecisaoItem : BaseEntity
    {
        private readonly int menorExercicio = Today.AddYears(-1).Year;

        public ReuniaoDecisaoItem() { }

        public ReuniaoDecisaoItem(int numero, int exercicio, string texto, int participanteAssinadorID, int usuarioID)
        {
            Numero = numero;
            Exercicio = exercicio;
            Texto = texto;
            ReuniaoVotacaoParticipanteAssinadorID = participanteAssinadorID;
            ConfigurarSituacaoUsuarioDataCadastro(usuarioID);
        }

        public int ReuniaoDecisaoItemID { get; set; }
        public int ReuniaoVotacaoItemID { get; set; }
        public int Numero { get; set; }
        public int Exercicio { get; set; }
        public string Texto { get; set; }
        public int ReuniaoVotacaoParticipanteAssinadorID { get; set; }
        public ESituacaoDecisaoReuniao SituacaoDecisaoValorID { get; set; }
        public ESituacaoPenalidade? SituacaoPenalidadeValorID { get; set; }
        public int? ProcessoMotivoID { get; set; }
        public int? ProcessoAdmDocumentoDecisaoID { get; set; }


        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ReuniaoVotacaoParticipante Assinador { get; set; }
        public virtual ReuniaoVotacaoItem Item { get; set; }
        public virtual ProcessoMotivo Motivo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual ProcessoAdmDocumento DocumentoDecisao { get; set; }


        public ETipoProcessoReuniaoConfiguradorPauta ObterTipoProcesso()
        {
            if (Item?.Item?.ProcessoAIJulgamentoID != null)
                return ETipoProcessoReuniaoConfiguradorPauta.Auto_Infração;

            if (Item?.Item?.ProcessoAtendimentoID != null)
                return ETipoProcessoReuniaoConfiguradorPauta.Processo_do_Atendimento;

            if (Item?.Item?.ProcessoAdministrativoID != null)
                return ETipoProcessoReuniaoConfiguradorPauta.Processo_Administrativo;

            if (Item?.Item?.ProcessoAdmDocumentoID != null)
                return ETipoProcessoReuniaoConfiguradorPauta.Documento_do_Processo_ADM;

            return ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica;
        }

        internal int ObterUsuarioAssinadorID()
        {
            return Assinador?.Participante?.UsuarioID ?? 0;
        }

        internal void VerificaSeEstaComSituacao(ESituacaoDecisaoReuniao situacao)
        {
            if (SituacaoDecisaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A decisão nº {Numero}  não está com a situação {situacao.Descricao()}!");

        }

        internal void VerificaSePodeFinalizar()
        {
            VerificaSeEstaComSituacao(ESituacaoDecisaoReuniao.PENDENTE);

            if(Texto.Contains(Item.TextoInteressadoGenerico))
                AdicionarQuebraDeRegra($"Informe o interessado da decisão nº {Numero}!");

            if (Texto.Contains(Item.TextoEmentaGenerico))
                AdicionarQuebraDeRegra($"Informe a ementa da decisão nº {Numero}!");

            if (Texto.Contains(Item.TextoReferenciaGenerico))
                AdicionarQuebraDeRegra($"Informe a referência da decisão nº {Numero}!");
        }


        internal void Editar(ReuniaoDecisaoItem item, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDecisaoReuniao.PENDENTE);
            if (!EhValido) return;

            Texto = item.Texto;
            Numero = item.Numero;
            SituacaoPenalidadeValorID = item.SituacaoPenalidadeValorID;
            ProcessoMotivoID = item.ProcessoMotivoID;

            if(EstadoValido())
               InformarUsuarioEDataAtualizacao(usuarioID);
        }

        internal void Finalizar(int processoAdmDocumentoID, int usuarioID)
        {
            VerificaSePodeFinalizar();

            if (!EhValido) return;

            SituacaoDecisaoValorID = ESituacaoDecisaoReuniao.GERADA;
            ProcessoAdmDocumentoDecisaoID = processoAdmDocumentoID;
            InformarUsuarioEDataAtualizacao(usuarioID);
        }

        public override bool EstadoValido()
        {
            if (Numero <= 0)
                AdicionarQuebraDeRegra("Informe o número da decisão!");

            if (string.IsNullOrEmpty(Texto))
                AdicionarQuebraDeRegra("Informe o texto da decisão!");

            if (Exercicio > Today.Year)
                AdicionarQuebraDeRegra($"O exercício não pode ser maior que {Today.Year}!");

            if (Exercicio < menorExercicio)
                AdicionarQuebraDeRegra($"O exercício não pode ser menor que {menorExercicio}!");

            if (ReuniaoVotacaoParticipanteAssinadorID <= 0)
                AdicionarQuebraDeRegra("Informe o assinador da decisão!");

            if (SituacaoDecisaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            return EhValido;
        }

        private void InformarUsuarioEDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }

        private void ConfigurarSituacaoUsuarioDataCadastro(int usuarioID)
        {
            SituacaoDecisaoValorID = ESituacaoDecisaoReuniao.PENDENTE;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }
    }
}
