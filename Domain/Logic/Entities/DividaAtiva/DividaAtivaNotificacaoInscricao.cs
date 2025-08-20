namespace Domain.Logic.Entities.DividaAtiva
{
    using System;
    using Architecture;
    using Cadastro;
    using ConstantTypes;
    using Commons.Util;
    using Processo.Administrativo.Documento;
    using Domain.Logic.Entities.Processo.Administrativo.Postagem;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Processo.Administrativo;
    using static System.DateTime;
    public class DividaAtivaNotificacaoInscricao : BaseEntity
    {
        private const int PrazoEmDiasParaInscricao = 30;

        public DividaAtivaNotificacaoInscricao() { }
        public DividaAtivaNotificacaoInscricao(int enderecoID)
        {
            DataEmissao = Now;
            EnderecoCorrespondenciaID = enderecoID;
            GeraProtocolo();
        }

        public DividaAtivaNotificacaoInscricao(Endereco endereco, int usuarioID)
        {
            DataEmissao = Now;
            AtribuirEndereco(endereco, usuarioID);
            GeraProtocolo();
        }

        public int DividaAtivaNotificacaoInscricaoID { get; set; }
        public long ProtocoloID { get; set; }
        public int? ProcessoAdmPostagemID { get; set; }
        public DateTime DataEmissao { get; set; }
        public DateTime? DataPrevisaoInscricaoDividaAtiva { get; set; }

        public int? ProcessoAdmDocumentoID { get; set; }
        public int EnderecoCorrespondenciaID { get; set; }

        public virtual Protocolo Protocolo { get; set; }
        public virtual DividaAtivaCobranca Cobranca { get; set; }
        public virtual ProcessoAdmPostagem ProcessoAdmPostagem { get; set; }
        public virtual ProcessoAdmDocumento ProcessoAdmDocumento { get; set; }
        public virtual Endereco EnderecoCorrespondencia { get; set; }


        public string ObterNumero()
        {
            return Protocolo?.ProtocoloFormatado;
        }

        internal bool DataDaPostagemPermiteGerarTermoInscricao()
        {
           return CalcularPrazoTermoInscricaoEmDivia() < Today;
        }

        internal void VerificaSeASituacaoDaPostagemEhPublicadoEmDiarioOuArRecebido()
        {
            if (ProcessoAdmPostagem == null)
            {
                AdicionarQuebraDeRegra($"A notificação nº {ObterNumero()} ainda não foi postada!");
                return;
            }

            ProcessoAdmPostagem.VerificaSeEstaComSituacaoDePostagem(new[] { ESituacaoPostagem.PUBLICADO_EM_DIÁRIO_OFICIAL, ESituacaoPostagem.RECEBIDO_AR });

            if (ProcessoAdmPostagem.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdmPostagem.ObterMensagens());
        }

        internal void VerificaSePodeGerarTermoDeInscricao()
        {
            VerificaSeASituacaoDaPostagemEhPublicadoEmDiarioOuArRecebido();

            if(!EhValido) return;

            if(!DataDaPostagemPermiteGerarTermoInscricao())
                AdicionarQuebraDeRegra($"A data da postagem {ProcessoAdmPostagem.ObterDataDeRecebimentoDoArOuPublicacaoEmDiarioOficial().DateToStr()} não transcorreu {PrazoEmDiasParaInscricao} dias!");
        }


        internal void InformarDataPrevisaoInscricaoDivida()
        {
            VerificaSeASituacaoDaPostagemEhPublicadoEmDiarioOuArRecebido();
            if (!EhValido) return;

            DataPrevisaoInscricaoDividaAtiva = CalcularPrazoTermoInscricaoEmDivia();
        }

        internal void InformarProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            VerificaSePodeInformarProcessoAdmDocumento();

            if (!EhValido) return;

            ProcessoAdmDocumentoID = processoAdmDocumentoID;
        }

        internal void CriarVinculoDePostagem(ProcessoAdministrativo processoAdm, Pessoa pessoa, int usuarioID)
        {
            VerificaSePodeCriarVinculoDePostagem();
            if (!EhValido) return;

            var postagem = new ProcessoAdmPostagem(processoAdm, pessoa, Now, ProcessoAdmDocumentoID ?? 0, usuarioID);
            if (postagem.EstadoValido())
                ProcessoAdmPostagem = postagem;
            else
                AdicionarQuebrasDeRegra(postagem.ObterMensagens());
        }


        private void VerificaSePodeCriarVinculoDePostagem()
        {
            if (ProcessoAdmPostagem != null)
                AdicionarQuebraDeRegra("Nofificação já possui vínculo de postagem!");

            if (!ProcessoAdmDocumentoID.HasValue)
                AdicionarQuebraDeRegra("Não foi anexada a Notificação de inscrição para criar o vínculo de postagem!");
        }

        internal void VerificaSePodeInformarProcessoAdmDocumento()
        {
            if (ProcessoAdmDocumentoID.HasValue)
                AdicionarQuebraDeRegra("Já existe um documento do processo administrativo vínculada a notificação de inscrição!");
        }

        public override bool EstadoValido()
        {
            if (DataEmissao == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Emissão!");

            if (EnderecoCorrespondenciaID <= 0 && EnderecoCorrespondencia == null)
                AdicionarQuebraDeRegra("Informe um endereço para notificação!");

            if (EnderecoCorrespondencia != null && !EnderecoCorrespondencia.EstadoValido())
                AdicionarQuebrasDeRegra(EnderecoCorrespondencia.ObterMensagens());

            if (Protocolo == null)
                AdicionarQuebraDeRegra("O número da notificação não foi gerada!");

            if (ProcessoAdmPostagem == null || ProcessoAdmPostagem.EstadoValido()) return EhValido;

            AdicionarQuebrasDeRegra(ProcessoAdmPostagem.ObterMensagens());
            return EhValido;
        }

        internal void LimparDataDePrevisao()
        {
            if (ProcessoAdmPostagem?.SituacaoPostagemValorID != ESituacaoPostagem.DEVOLVIDO_APÓS_ENTREGA) return;

            DataPrevisaoInscricaoDividaAtiva = null;
        }

        private void GeraProtocolo()
        {
            if (Protocolo != null) return;

            Protocolo = new Protocolo(ETipoProtocolo.Genérico);
        }

        private void AtribuirEndereco(Endereco endereco, int usuarioID)
        {
            if (EnderecoCorrespondencia != null || endereco == null) return;

            EnderecoCorrespondencia = endereco;
            EnderecoCorrespondencia.TipoEnderecoValorID = ETipoEndereco.CORRESPONDÊNCIA;
            EnderecoCorrespondencia.AtribuirSituacaoUsuarioDataCadastro(usuarioID);
        }


        private DateTime? CalcularPrazoTermoInscricaoEmDivia()
        {
            return ProcessoAdmPostagem?.ObterDataDeRecebimentoDoArOuPublicacaoEmDiarioOficial()?
                       .AddDays(PrazoEmDiasParaInscricao);
        }
    }
}
