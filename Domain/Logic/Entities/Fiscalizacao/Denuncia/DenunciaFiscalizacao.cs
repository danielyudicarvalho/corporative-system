namespace Domain.Logic.Entities.Fiscalizacao.Denuncia
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.PF;
    using Autenticacao;
    using Cadastro;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Entities.Cadastro;
    public class DenunciaFiscalizacao : BaseEntity
    {
        public int DenunciaFiscalizacaoID { get; set; }
        public long ProtocoloID { get; set; }
        public string CPFDenunciante { get; set; }
        public string NomeDenunciante { get; set; }
        public string EmailDenunciante { get; set; }
        public string Descricao { get; set; }
        public int? FiscalPessoaID { get; set; }
        public int? DenunciantePessoaID { get; set; }
        public int EnderecoFiscalizacaoID { get; set; }
        public bool? Deferiu { get; set; }
        public DateTime? DataDeferimentoIndeferimento { get; set; }
        public string JustificativaIndeferimento { get; set; }
        public int? MotivoFiscalizacaoIndeferimentoID { get; set; }
        public bool Anonima { get; set; }
        public ESituacaoDenuncia SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public string Ip { get; set; }

        public virtual MotivoFiscalizacao MotivoFiscalizacaoIndeferimento { get; set; }
        public virtual Protocolo Protocolo { get; set; }
        public virtual PessoaFisica Denunciante { get; set; }
        public virtual PessoaFisica Fiscal { get; set; }
        public virtual EnderecoFiscalizacao EnderecoLocalDenuncia { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<ApontamentoDenunciaFiscalizacao> Apontamentos { get; set; } = new List<ApontamentoDenunciaFiscalizacao>();
        public virtual ICollection<HistoricoDenunciaFiscalizacao> Historico { get; set; } = new List<HistoricoDenunciaFiscalizacao>();
        public List<Anexo> Anexos { get; set; } = new List<Anexo>();

        public bool PodeSerDistribuida => new[] { ESituacaoDenuncia.AGUARDANDO_DISTRIBUIÇÃO, ESituacaoDenuncia.EM_ANDAMENTO }.Contains(SituacaoValorID);


        public void Nova(string ip, long protocoloID, int usuarioID)
        {
            if(DenunciaFiscalizacaoID > 0) return;

            Ip = ip;
            ProtocoloID = protocoloID;
            UsuarioCadastroID = usuarioID;
            DataCadastro = DateTime.Now;
            SituacaoValorID = ESituacaoDenuncia.AGUARDANDO_APROVAÇÃO;

            AdicionarHistorico(new HistoricoDenunciaFiscalizacao(ESituacaoDenuncia.AGUARDANDO_APROVAÇÃO,usuarioID));
        }

        public void AdicionarHistorico(HistoricoDenunciaFiscalizacao historico)
        {
            if (historico.EstadoValido())
                Historico.Add(historico);
            else
                AdicionarQuebrasDeRegra(historico.ObterMensagens());
        }

        public override bool EstadoValido()
        {

            if (!Anonima)
            {
                if (string.IsNullOrWhiteSpace(CPFDenunciante))
                    AdicionarQuebraDeRegra("Informe o Cpf!");

                if (string.IsNullOrWhiteSpace(NomeDenunciante))
                    AdicionarQuebraDeRegra("Informe o Nome!");
            }

            if (!string.IsNullOrWhiteSpace(CPFDenunciante) && !CPFDenunciante.ValidarCPF())
                AdicionarQuebraDeRegra($"O Cpf {CPFDenunciante.FormatarCPF()} está inválido!");

            if (string.IsNullOrWhiteSpace(Descricao?.RemoveTagHtml()))
                AdicionarQuebraDeRegra("Informe a Descrição!");

            if (!string.IsNullOrWhiteSpace(EmailDenunciante) && !EmailDenunciante.ValidaEmail())
                AdicionarQuebraDeRegra($"O E-mail {EmailDenunciante} está inválido!");

            if (EnderecoLocalDenuncia == null)
                AdicionarQuebraDeRegra("Informe o Endereço!");
            else if (!EnderecoLocalDenuncia.EstadoValido())
                AdicionarQuebrasDeRegra(EnderecoLocalDenuncia.ObterMensagens());

            return EhValido;
        }

        public bool ValidaAnalisarDenuncia()
        {

            if (Deferiu == null)
            {
                AdicionarQuebraDeRegra("Informe a decisão!");
                return false;
            }

            if (Deferiu.Value) return EhValido;

            if (string.IsNullOrEmpty(JustificativaIndeferimento))
            {
                AdicionarQuebraDeRegra("Informe a justificativa do indeferimento!");
                return false;
            }

            if (!MotivoFiscalizacaoIndeferimentoID.HasValue)
            {
                AdicionarQuebraDeRegra("Informe o motivo do indeferimento!");
                return false;
            }

            return EhValido;
        }
    }
}