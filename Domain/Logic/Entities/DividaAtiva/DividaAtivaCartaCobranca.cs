namespace Domain.Logic.Entities.DividaAtiva
{
    using Architecture;
    using Cadastro;
    using Commons.Util;
    using Processo.Administrativo;
    using Processo.Administrativo.Documento;
    using Processo.Administrativo.Postagem;
    using System;
    using System.Collections.Generic;
    using static System.DateTime;

    public class DividaAtivaCartaCobranca : BaseEntity
    {
        public int DividaAtivaCartaCobrancaID { get; set; }
        public string NumeroAR { get; set; }
        public DateTime? DataRecebimentoAR { get; set; }
        public DateTime? DataPostagemAR { get; set; }
        public int? ProcessoAdmPostagemID { get; set; }
        public DateTime DataEmissao { get; set; }
        public DateTime? DataVencimento { get; set; }
        public DateTime? DataConsultaExterna { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }
        public int? EnderecoCorrespondenciaID { get; set; }

        public virtual ProcessoAdmPostagem ProcessoAdmPostagem { get; set; }
        public virtual ProcessoAdmDocumento ProcessoAdmDocumento { get; set; }
        public virtual Endereco EnderecoCorrespondencia { get; set; }

        public virtual ICollection<DividaAtivaCobranca> Cobrancas { get; set; } = new List<DividaAtivaCobranca>();

        internal bool DataEmissaoOuDataVencimentoOuNumeroAROuDataRecebimentoAREstaoPreenchidos()
        {
            return DataEmissao != MinValue || DataVencimento != null && DataVencimento != MinValue || !string.IsNullOrWhiteSpace(NumeroAR) || DataRecebimentoAR.HasValue;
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
            {
                AdicionarMensagens(postagem.ObterMensagens());
                EhValido = false;
            }
        }

        public override bool EstadoValido()
        {
            if (DataConsultaExterna.HasValue && DataConsultaExterna == MinValue)
                AdicionarQuebraDeRegra("Informe uma data válida para consulta externa!");

            if (DataConsultaExterna.HasValue && DataConsultaExterna > Today)
                AdicionarQuebraDeRegra($"A data da consulta externa não pode ser maior que {Today.ToShortDateString()}!");

            if (DataEmissao == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Emissão!");

            if (ProcessoAdmPostagem == null || ProcessoAdmPostagem.EstadoValido()) return EhValido;

            AdicionarMensagens(ProcessoAdmPostagem.ObterMensagens());
            EhValido = false;
            return EhValido;
        }

        private void VerificaSePodeCriarVinculoDePostagem()
        {
            if (ProcessoAdmPostagem != null)
                AdicionarQuebraDeRegra("Carta de cobrança já possui vínculo de postagem!");

            if (!ProcessoAdmDocumentoID.HasValue)
                AdicionarQuebraDeRegra("Não foi anexada a carta de cobrança para criar o vínculo de postagem!");
        }

        internal void VerificaSePodeInformarProcessoAdmDocumento()
        {
            if (ProcessoAdmDocumentoID.HasValue)
                AdicionarQuebraDeRegra("Já existe um documento do processo administrativo vínculada a carta de cobrança!");
        }

        internal void EstadoValidoCartaCobrancaFisica(DateTime dataRecebimento)
        {
            EstadoValidoCartaCobrancaFisicaOuDigital(dataRecebimento);
        }

        internal void EstadoValidoCartaCobrancaDigital(DateTime dataRecebimento)
        {
            EstadoValidoCartaCobrancaFisicaOuDigital(dataRecebimento);
            if (!EhValido) return;

            if (!EnderecoCorrespondenciaID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar o endereço de correspondência!");
        }

        internal void AtualizarInformacoes(DividaAtivaCartaCobranca dividaAtivaCartaCobranca)
        {
            DataEmissao = dividaAtivaCartaCobranca.DataEmissao;
            DataVencimento = dividaAtivaCartaCobranca.DataVencimento;
            NumeroAR = dividaAtivaCartaCobranca.NumeroAR;
            DataRecebimentoAR = dividaAtivaCartaCobranca.DataRecebimentoAR;
            DataPostagemAR = dividaAtivaCartaCobranca.DataPostagemAR;
        }

        internal DateTime? ObterDataRecebimentoAROuDataPublicacaoDiarioOficial()
        {
            return DataRecebimentoAR ?? ProcessoAdmPostagem?.UltimoControlePostagem?.DataRecebimento ?? ProcessoAdmPostagem?.DataPublicacao;
        }

        private void EstadoValidoCartaCobrancaFisicaOuDigital(DateTime dataRecebimento)
        {
            EstadoValido();
            if (!EhValido) return;

            if (DataVencimento == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Vencimento!");
            else
            {
                if (DataEmissao.Date > DataVencimento)
                    AdicionarQuebraDeRegra($"A data de emissão {DataEmissao.ToShortDateString()} não pode ser maior que a data de vencimento {DataVencimento.DateToStr()}!");

                if (DataVencimento < dataRecebimento.Date)
                    AdicionarQuebraDeRegra($"A Data de Vencimento não pode ser menor que a Data de Recebimento do Processo ({dataRecebimento.ToShortDateString()})!");
            }

            if (DataEmissao < dataRecebimento.Date)
                AdicionarQuebraDeRegra($"A Data de Emissão não pode ser menor que a Data de Recebimento do Processo ({dataRecebimento.ToShortDateString()})!");

            if (DataPostagemAR.HasValue)
            {
                if (DataPostagemAR < dataRecebimento.Date)
                    AdicionarQuebraDeRegra($"A Data da Postagem do AR não pode ser menor que a Data de Recebimento do Processo ({dataRecebimento.ToShortDateString()})!");

                if (string.IsNullOrWhiteSpace(NumeroAR))
                    AdicionarQuebraDeRegra("Obrigatório informar o Número do AR quando a Data da Postagem do AR for informada!");

                if (DataPostagemAR > Today)
                    AdicionarQuebraDeRegra($"A Data da Postagem do AR não pode ser maior que {Today.ToShortDateString()}!");
            }

            if (!DataRecebimentoAR.HasValue) return;

            if (!DataPostagemAR.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data da Postagem do AR quando a Data do Recebimento do AR for informada!");

            if (DataRecebimentoAR < DataPostagemAR)
                AdicionarQuebraDeRegra("A Data do Recebimento do AR não pode ser menor que a Data da Postagem do AR!");

            if (DataRecebimentoAR > Today)
                AdicionarQuebraDeRegra($"A Data do Recebimento do AR não pode ser maior que {Today.ToShortDateString()}!");
        }
    }
}