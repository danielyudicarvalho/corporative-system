namespace Domain.Logic.Entities.Fiscalizacao.Comunicado
{
    using System;
    using ConstantTypes;
    using ConstantTypes.Fiscalizacao;
    using Architecture;
    using Commons.Util;

    public class ConsultaComunicadoFiscalizacao : BaseEntity
    {
        public string NumeroProtocolo { get; set; }
        public int? FichaVisitaID { get; set; }
        public int? ComunicadoFiscalizacaoID { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public int? FiscalPessoaID { get; set; }
        public string CpfCnpjContratante { get; set; }
        public string NomeContratante { get; set; }
        public string CpfCnpjResponsavel { get; set; }
        public string NomeResponsavel { get; set; }
        public string RegistroVistoResponsavel { get; set; }
        public int? MunicipioID { get; set; }
        public int? TipoLocalMotivoFiscalizacaoID { get; set; }
        public ESituacaoComunicado? SituacaoValorID { get; set; }
        public ESituacaoEnvioComunicado? SituacaoEnvioValorID { get; set; }
        public EFiltroComunicadoAcao? FiltroComunicadoAcao { get; set; }
        public ComunicadoFiscalizacao ComunicadoFiscalizacao { get; set; }

        public void ValidarConsultaPublica()
        {
            CpfCnpjResponsavel = CpfCnpjResponsavel.RemoveMascara();
            NumeroProtocolo = NumeroProtocolo.RemoveMascara();

            if (string.IsNullOrWhiteSpace(NumeroProtocolo))
            {
                AdicionarMensagem("Informe o Número do Protocolo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
        }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}
