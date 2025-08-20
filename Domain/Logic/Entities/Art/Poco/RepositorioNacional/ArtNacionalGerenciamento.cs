namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional
{
    using Commons.Util;
    using ConstantTypes.Art;
    using ConstantTypes.Art.RepositorioNacional;

    public class ArtNacionalGerenciamento
    {
        public ArtNacionalGerenciamento(Art art)
        {
            ConfigurarCampos(art);
        }

        public int acao { get; set; }
        public string numero { get; set; }
        public string dataSolicitacao { get; set; }
        public string datapagto { get; set; }
        public decimal? valorpago { get; set; }
        public decimal? valor { get; set; }
        public bool insenta { get; set; }
        public bool subjudice { get; set; }
        public int motivo { get; set; }
        public string data { get; set; }
        public string dataInicio { get; set; }
        public string dataTermino { get; set; }
        public string observacao { get; set; }

        private void ConfigurarCampos(Art art)
        {
            numero = art.Numero;

            switch (art.SituacaoValorID)
            {
                case ConstantTypes.ESituacaoART.BAIXADA:
                    ConfigurarBaixa(art);
                    break;
                case ConstantTypes.ESituacaoART.CANCELADA:
                    ConfigurarCancelamento(art);
                    break;
                case ConstantTypes.ESituacaoART.NULA:
                    ConfigurarNulidade(art);
                    break;
            }
        }
        private void ConfigurarBaixa(Art art)
        {
            acao = (int)EAcaoArtNacional.Baixa;
            data = (art.DataBaixa ?? art.DataAtualizacao).ConverterDataFormatoDDMMYYY();
            //Caso o Crea não possua em sua tabela de motivo de baixa um que se adeque aos motivos ao lado, poderá utilizar o código 7.
            motivo = (int)EMotivoArtNacional.Baixa_de_ART_____Outros_Motivos______;
        }
        private void ConfigurarCancelamento(Art art)
        {
            acao = (int)EAcaoArtNacional.Cancelamento;
            data = (art.DataCancelamento ?? art.DataAtualizacao).ConverterDataFormatoDDMMYYY();
            motivo = ObterMotivoCancelamento(art.MotivoCancelamentoValorID ?? 0);
        }
        private void ConfigurarNulidade(Art art)
        {
            acao = (int)EAcaoArtNacional.Anulação;
            data = art.DataAtualizacao.ConverterDataFormatoDDMMYYY();
            motivo = (int)EMotivoArtNacional.Art_Nula_____ART_25________RES_1025_CONFEA______;
        }
        private int ObterMotivoCancelamento(EMotivosCancelamentoART motivo)
        {
            switch (motivo)
            {
                case EMotivosCancelamentoART.O_contrato_não_foi_executado:
                    return (int)EMotivoArtNacional.O_contrato_não_foi_executado_____cancelamento______;
                case EMotivosCancelamentoART.Nenhuma_das_atividades_técnicas_descritas_na_ART_foram_executadas:
                    return (int)EMotivoArtNacional.As_Atividades_Técnicas_descritas_no_contrato_não_foram_executadas_____cancelamento______;
                default:
                    return (int)EMotivoArtNacional.Art_Cancelada_____ART_21________RES_1025_CONFEA______;
            }
        }
    }
}