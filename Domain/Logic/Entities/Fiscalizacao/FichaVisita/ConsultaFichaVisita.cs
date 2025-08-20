namespace Domain.Logic.Entities.Fiscalizacao.FichaVisita
{
    using ConstantTypes;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using System;

    public class ConsultaFichaVisita
    {
        public int? FichaVisitaID { get; set; }
        public string NumeroFichaVisitaMobile { get; set; }
        public int? FiscalPessoaID { get; set; }
        public int? UsuarioCadastroID { get; set; }
        public string CpfCnpjProprietario { get; set; }
        public string NomeProprietario { get; set; }
        public string CpfCnpjContratante { get; set; }
        public string NomeContratante { get; set; }
        public string CpfCnpjResponsavel { get; set; }
        public string NomeResponsavel { get; set; }
        public string Logradouro { get; set; }
        public string Cep { get; set; }
        public bool NaoEncontradoNoGoogle { get; set; }
        public int? MunicipioID { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public DateTime? DataInicioVisita { get; set; }
        public DateTime? DataFinalVisita { get; set; }
        public int? TipoLocalMotivoFiscalizacaoID { get; set; }
        public ESituacaoFichaVisita? SituacaoValorID { get; set; }
        public EModalidadeCurso? ModalidadeValorID { get; set; }
        public ETipoResponsavelFiscalizacao? TipoResponsavelValorID { get; set; }        
        public int? IrregularidadeFiscalizadaID { get; set; }

    }
}
