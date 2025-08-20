namespace Application.ViewModel.Fiscalizacao.FichaVisita.Auto
{
    using Comunicado;
    using Domain.Logic.ConstantTypes;
    using System;

    public class AutoInfracaoViewModel
    {
        public int AutoInfracaoID { get; set; }
        public int IrregularidadeAtividadeID { get; set; }
        public long ProtocoloID { get; set; }
        public int FiscalPessoaID { get; set; }
        public bool EhDoSistema { get; set; }
        public int? PessoaAutuadoID { get; set; }
        public string NomeAutuado { get; set; }
        public string CpfCnpj { get; set; }
        public string Email { get; set; }
        public int EnderecoAutuadoFiscalizacaoID { get; set; }
        public int? EnderecoObraServicoFiscalizacaoID { get; set; }
        public string EnderecoPropriedadeRural { get; set; }
        public Guid Numero { get; set; }
        public bool EhGrauMaximo { get; set; }
        public ESituacaoAutoInfracao SituacaoValorID { get; set; }
        public ESituacaoPostagem SituacaoPostagemValorID { get; set; }
        public DateTime? DataEnvio { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? AutoInfracaoPaiID { get; set; }
        public int? ControlePostagemAutoInfracaoID { get; set; }
        public int? ComunicadoFiscalizacaoID { get; set; }
        public bool EmailEnviado { get; set; }
        public int? TituloID { get; set; }
        public int CriterioCobrancaID { get; set; }
        public DateTime? DataLeituraECrea { get; set; }
        public int? UsuarioLeituraECreaID { get; set; }
        public string JustificativaArquivamento { get; set; }
        public int? MotivoFiscalizacaoID { get; set; }

        public ComunicadoFiscalizacaoViewModel ComunicadoFiscalizacao { get; set; }
        public IrregularidadeAtividadeResponsavelFichaVisitaViewModel IrregularidadeAtividadeResponsavelFichaVisita { get; set; }

        public bool AutoJaFoiAssinado { get; set; }
    }
}