namespace Core.Logic.Fiscalizacao.Comunicado
{
    using System;
    using Autenticacao;
    using ConstantTypes;
    using Cadastro;
    using System.Linq;
    using ConstantTypes.Fiscalizacao;

    public class HistoricoComunicadoFiscalizacao
    {
        public int HistoricoComunicadoFiscalizacaoID { get; set; }
        public int ComunicadoFiscalizacaoID { get; set; }
        public int? DefesaRecursoComunicadoFiscalizacaoID { get; set; }
        public ESituacaoComunicado? SituacaoValorID { get; set; }
        public ESituacaoEnvioComunicado? SituacaoEnvioValorID { get; set; }
        public int? DiasPrazoDefesa { get; set; }
        public int? EnderecoFiscalizacaoID { get; set; }
        public string Email { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataHistorico { get; set; }
        public EAcaoHistoricoComunicado AcaoHistoricoValorID { get; set; }
        public string ObservacaoJustificativaArquivamento { get; set; }
        public int? MotivoFiscalizacaoArquivamentoID { get; set; }

        public virtual MotivoFiscalizacao MotivoFiscalizacaoArquivamento { get; set; }
        public virtual ComunicadoFiscalizacao ComunicadoFiscalizacao { get; set; }
        public virtual DefesaRecursoComunicadoFiscalizacao DefesaRecursoComunicadoFiscalizacao { get; set; }
        public virtual EnderecoFiscalizacao EnderecoComunicado { get; set; }
        public virtual Usuario Usuario { get; set; }

        public bool AcaoPodeSerDetalhada => !new[] { EAcaoHistoricoComunicado.DEFESA_APRESENTADA, EAcaoHistoricoComunicado.DEFESA_JULGADA }.Contains(AcaoHistoricoValorID);
    }
}
