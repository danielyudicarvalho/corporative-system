namespace Domain.Logic.Entities.DividaAtiva
{
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using ConstantTypes;
    using Executiva;
    using Processo.Administrativo.Documento;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class DividaAtivaCertidao : BaseEntity
    {
        public const int QtdMaximaCaracteresNumero = 17;

        public DividaAtivaCertidao() { }

        public DividaAtivaCertidao(int processoAdmDocumentoID,  int dividaAtivaTermoInscricaoID, Protocolo protocolo, int usuarioID)
        {
            Protocolo = protocolo;
            Numero = protocolo.NumeroProtocolo;
            DataEmissao = Now;
            DividaAtivaTermoInscricaoID = dividaAtivaTermoInscricaoID;
            ProcessoAdmDocumentoID = processoAdmDocumentoID;
            PreencherCamposInsercao(usuarioID);
        }

        public int DividaAtivaCertidaoID { get; set; }
        public int? DividaAtivaCertidaoAnteriorID { get; set; }
        public int? DividaAtivaTermoInscricaoID { get; set; }

        public string Numero { get; set; }
        public DateTime DataEmissao { get; set; }
        public DateTime? DataEnvioProtesto { get; set; }
        public DateTime? DataProtesto { get; set; }
        public DateTime? DataPagamentoCartorio { get; set; }
        public int? CartorioID { get; set; }
        public int? DividaAtivaCobrancaExecucaoFiscalID { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }
        public long? ProtocoloID { get; set; }
        public int? UsuarioAssinaturaID { get; set; }
        public ESituacaoCertidaoDividaAtiva SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ProcessoAdmDocumento ProcessoAdmDocumento { get; set; }
        public virtual Protocolo Protocolo { get; set; }
        public virtual DividaAtivaCertidao CertidaoDividaAtivaAnterior { get; set; }
        public virtual DividaAtivaTermoInscricao TermoInscricao { get; set; }

        public virtual Cartorio Cartorio { get; set; }
        public virtual Usuario UsuarioAssinatura { get; set; }
        public virtual DividaAtivaCobrancaExecucaoFiscal DividaAtivaCobrancaExecucaoFiscal { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<DividaAtivaCobranca> Cobrancas { get; set; } = new List<DividaAtivaCobranca>();

        public string NumeroFormatado => Protocolo?.ProtocoloFormatado ?? Numero;

        public decimal ObterValor()
        {
            return Cobrancas.FirstOrDefault()?.Valor ?? 0;
        }

        internal bool NumeroOuDataEmissaoEstaoPreenchidos()
        {
            return !string.IsNullOrWhiteSpace(Numero) || DataEmissao != MinValue;
        }

        public override bool EstadoValido()
        {
            if (UsuarioAssinaturaID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário da Assinatura!");

            if (Protocolo == null)
                AdicionarQuebraDeRegra("Obrigatório informar o protocolo!");

            EstadoValidoCDA(Today);
            return EhValido;
        }

        internal void EstadoValidoCDAFisica(DateTime dataRecebimento)
        {
            EstadoValidoCDA(dataRecebimento);
        }

        internal void EstadoValidoProtesto()
        {
            EstadoValidoInformarDataEnvioProtesto();
            EstadoValidoInformarCartorioEDataProtesto();
        }

        internal void PreencherCamposInsercao(int usuarioID)
        {
            SituacaoValorID = ESituacaoCertidaoDividaAtiva.ATIVA;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        internal void Cancelar(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoCertidaoDividaAtiva.CANCELADA) return;

            AtualizarSituacao(ESituacaoCertidaoDividaAtiva.CANCELADA, usuarioID);
        }

        internal void Ativar(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoCertidaoDividaAtiva.ATIVA) return;

            AtualizarSituacao(ESituacaoCertidaoDividaAtiva.ATIVA, usuarioID);
        }

        internal void AtualizarInformacaoProtesto(DateTime? dataEnvioProtesto, DateTime? dataProtesto, int? cartorioID, int usuarioID)
        {
            DataEnvioProtesto = dataEnvioProtesto;
            DataProtesto = dataProtesto;
            CartorioID = cartorioID;
            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }

        internal void InformarDataEnvioProtesto(DateTime dataEnvioProtesto, int usuarioID)
        {
            DataEnvioProtesto = dataEnvioProtesto;
            EstadoValidoInformarDataEnvioProtesto();
            if (!EhValido) return;

            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }

        internal void InformarCartorioEDataProtesto(DateTime dataProtesto, int cartorioID, int usuarioID)
        {
            DataProtesto = dataProtesto;
            CartorioID = cartorioID;
            EstadoValidoInformarCartorioEDataProtesto();
            if (!EhValido) return;

            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }

        internal void AtualizarInformacoesCDA(DividaAtivaCertidao certidaoDividaAtiva, int usuarioID)
        {
            Numero = certidaoDividaAtiva.Numero;
            DataEmissao = certidaoDividaAtiva.DataEmissao;
            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }

        internal void InformarAnexo(ProcessoAdmDocumento processoAdmDocumento, int usuarioID)
        {
            ProcessoAdmDocumento = processoAdmDocumento;
            ProcessoAdmDocumentoID = processoAdmDocumento.ProcessoAdmDocumentoID;
            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }

        internal void InformarDataPagamentoCartorio(DateTime dataPagamentoCartorio, int usuarioID)
        {
            DataPagamentoCartorio = dataPagamentoCartorio;
            EstadoValidoInformarDataPagamentoCartorio();
            if (!EhValido) return;

            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }

        internal DividaAtivaCertidao Clone()
        {

            return new DividaAtivaCertidao
            {
                DividaAtivaTermoInscricaoID = DividaAtivaTermoInscricaoID,
                Numero = Numero,
                DataEmissao = DataEmissao,
                DataEnvioProtesto = DataEnvioProtesto,
                DataProtesto =DataEnvioProtesto,
                DataPagamentoCartorio = DataPagamentoCartorio,
                CartorioID = CartorioID,
                DividaAtivaCobrancaExecucaoFiscalID = DividaAtivaCobrancaExecucaoFiscalID,
                ProcessoAdmDocumentoID = ProcessoAdmDocumentoID,
                ProtocoloID = ProtocoloID,
                UsuarioAssinaturaID =  UsuarioAssinaturaID,
                SituacaoValorID = SituacaoValorID,
                UsuarioCadastroID =  UsuarioCadastroID,
                DataCadastro = DataCadastro

            };
        }



        private void AtualizarSituacao(ESituacaoCertidaoDividaAtiva situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }
        private void AtualizarUsuarioEDataDeAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
        private void EstadoValidoCDA(DateTime dataRecebimento)
        {
            if (DataEmissao == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data da Emissão!");
            else if (DataEmissao.Date > Today)
                AdicionarQuebraDeRegra($"A Data da Emissão não pode ser maior que {Today.ToShortDateString()}!");
            else if (DataEmissao.Date < dataRecebimento.Date)
                AdicionarQuebraDeRegra($"A Data da Emissão não pode ser menor que a Data de Recebimento do Processo ({dataRecebimento.ToShortDateString()})!");

            if (string.IsNullOrWhiteSpace(Numero))
                AdicionarQuebraDeRegra("Obrigatório informar o Número!");
            else if (Numero.Length > QtdMaximaCaracteresNumero)
                AdicionarQuebraDeRegra($"O Número deve possuir no máximo {QtdMaximaCaracteresNumero} caracteres!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");
        }
        private void EstadoValidoInformarDataEnvioProtesto()
        {
            if (!DataEnvioProtesto.HasValue || DataEnvioProtesto == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data do Envio para Protesto!");
            else
            {
                if (DataEnvioProtesto < DataEmissao.Date)
                    AdicionarQuebraDeRegra($"A Data do Envio para Protesto não pode ser menor que a Data de Emissão da CDA ({DataEmissao.ToShortDateString()})!");

                if (DataEnvioProtesto > Today)
                    AdicionarQuebraDeRegra($"A Data do Envio para Protesto não pode ser maior que {Today.ToShortDateString()}!");
            }
        }
        private void EstadoValidoInformarCartorioEDataProtesto()
        {
            if (!DataProtesto.HasValue || DataProtesto == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data do Protesto!");
            else
            {
                if (DataProtesto < DataEnvioProtesto)
                    AdicionarQuebraDeRegra("A Data do Protesto não pode ser menor que a Data do Envio para Protesto!");

                if (DataProtesto > Today)
                    AdicionarQuebraDeRegra($"A Data do Protesto não pode ser maior que {Today.ToShortDateString()}!");
            }

            if (!CartorioID.HasValue || CartorioID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Cartório!");

            if (DataPagamentoCartorio.HasValue)
                AdicionarQuebraDeRegra("Não é permitido informar data do protesto quando possuir data de pagamento em cartório!");
        }
        private void EstadoValidoInformarDataPagamentoCartorio()
        {
            if (!DataPagamentoCartorio.HasValue || DataPagamentoCartorio == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data do Pagamento em Cartório!");

            if (DataProtesto.HasValue)
                AdicionarQuebraDeRegra("Não é permitido informar Data do Pagamento em Cartório quando possuir data de protesto!");

            if (DataPagamentoCartorio > Today)
                AdicionarQuebraDeRegra($"A Data do Pagamento em Cartório não pode ser maior que {Today.ToShortDateString()}!");

        }
    }
}