namespace Core.Logic.Fiscalizacao.Denuncia
{
    using Autenticacao;
    using Cadastro;
    using ConstantTypes;
    using Logic.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class DenunciaFiscalizacao
    {
        public DenunciaFiscalizacao()
        {
            Apontamentos = new List<ApontamentoDenunciaFiscalizacao>();
            Historico = new List<HistoricoDenunciaFiscalizacao>();
            Anexos = new List<Anexo>();
        }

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

        public virtual ICollection<ApontamentoDenunciaFiscalizacao> Apontamentos { get; set; }
        public virtual ICollection<HistoricoDenunciaFiscalizacao> Historico { get; set; }
        public List<Anexo> Anexos { get; set; }

        public bool PodeSerDistribuida => new[] { ESituacaoDenuncia.AGUARDANDO_DISTRIBUIÇÃO, ESituacaoDenuncia.EM_ANDAMENTO }.Contains(SituacaoValorID);
    }
}