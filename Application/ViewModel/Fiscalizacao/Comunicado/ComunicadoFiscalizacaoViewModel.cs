namespace Application.ViewModel.Fiscalizacao.Comunicado
{
    using Domain.Logic.ConstantTypes;
    using System;

    public class ComunicadoFiscalizacaoViewModel
    {
        public int ComunicadoFiscalizacaoID { get; set; }
        public int IrregularidadeAtividadeID { get; set; }
        public long ProtocoloID { get; set; }
        public string Email { get; set; }
        public ESituacaoComunicado SituacaoValorID { get; set; }
        public ESituacaoEnvioComunicado? SituacaoEnvioValorID { get; set; }
        public DateTime? DataEnvioEmail { get; set; }
        public DateTime? DataLeituraEmail { get; set; }
        public DateTime? DataEnvioCorreio { get; set; }
        public DateTime? DataControleDefesa { get; set; }
        public int? DiasPrazoDefesa { get; set; }
        public int? EnderecoFiscalizacaoID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public DateTime? DataLeituraECrea { get; set; }
        public Guid Numero { get; set; }
        public string JustificativaArquivamento { get; set; }
        public int? MotivoFiscalizacaoArquivamentoID { get; set; }
        public string CpfCnpj { get; set; }
        public string Nome { get; set; }
        public int? PessoaID { get; set; }
        public bool EhDoSistema { get; set; }
        public int FichaVisitaID { get; set; }
    }
}