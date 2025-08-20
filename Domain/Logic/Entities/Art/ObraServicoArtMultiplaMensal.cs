namespace Domain.Logic.Entities.Art
{
    using Architecture;
    using Cadastro;
    using Cadastro.PF.Profissional;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using System;
    using static System.DateTime;

    public class ObraServicoArtMultiplaMensal : BaseEntity
    {
        public int ContratanteArtID { get; set; }
        public ETipoDocumento TipoDocumentoValorID { get; set; }
        public string NumeroDocumento { get; set; }
        public int? ConvenioID { get; set; }
        public decimal ValorContrato { get; set; }
        public decimal? ValorArtIndividual { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime PrevisaoTermino { get; set; }
        public ETipoAcaoInstitucional? TipoAcaoInstitucionalValorID { get; set; }
        public string NumeroConvenio { get; set; }

        public virtual ContratanteArt ContratanteArt { get; set; }
        public virtual Convenio Convenio { get; set; }

        public bool PossuiConvenioValido()
        {
            return Convenio != null && Convenio.PodeSerUtilizado();
        }

        public ObraServicoArtMultiplaMensal Clone()
        {
            return new ObraServicoArtMultiplaMensal
            {
                DataInicio = DataInicio,
                NumeroConvenio = NumeroConvenio,
                ConvenioID = ConvenioID,
                Convenio = Convenio,
                NumeroDocumento = NumeroDocumento,
                PrevisaoTermino = PrevisaoTermino,
                TipoAcaoInstitucionalValorID = TipoAcaoInstitucionalValorID,
                TipoDocumentoValorID = TipoDocumentoValorID,
                ValorContrato = ValorContrato
            };
        }

        public void ValidarConvenio()
        {
            if (!ConvenioID.HasValue || Convenio.VerificaSePodeUtilizarPorArt(ContratanteArt.Art)) return;

            AdicionarMensagens(Convenio.ObterMensagens());
            EhValido = false;
        }

        public void ValidarDatasContrato(DateTime decimoDiaUtil, EPais localObraServicoPaisID, ProfissionalSistema profissional)
        {
            if (profissional == null)
            {
                AdicionarQuebraDeRegra("Informe o Profissional!");
                return;
            }

            if (Today > decimoDiaUtil)
            {
                if (Today.Year != DataInicio.Year || Today.Month != DataInicio.Month)
                {
                    AdicionarQuebraDeRegra("O mês de referência é o atual.");
                    return;
                }
            }
            else
            {
                //  Permite informar atividades contratadas no mês de anterior quando a data atual for até o décimo dia do mês subsequente.
                var data = Today.AddMonths(-1);
                var dataTeste = new DateTime(data.Year, data.Month, 1);
                if (DataInicio < dataTeste)
                {
                    AdicionarQuebraDeRegra("A ART múltipla deve ser registrada até o décimo dia útil do mês subsequente à execução da obra ou prestação do serviço de rotina! (RESOLUÇÃO Nº 1.025)");
                    return;
                }
            }

            if (profissional.DataRegistro.HasValue && Compare(DataInicio, profissional.DataRegistro.Value.Date) < 0)
                AdicionarQuebraDeRegra($"A Data de Início não pode ser anterior à Data de Registro do Profissional! (Data início: {DataInicio.DateToStr()}) (Data de Registro: {profissional.DataRegistro.DateToStr()})");

            //A data do início da obra/serviço realizado no exterior não poderá ser anterior à data da colação degrau do profissional.
            if (localObraServicoPaisID != EPais.Brasil && Compare(DataInicio, profissional.DataColacaoMaisAntiga.Date) < 0)
                AdicionarQuebraDeRegra($"A Data de Início não pode ser anterior à Data da Colação de Grau do Profissional! (Data início: {DataInicio.DateToStr()}) (Data Colação: {profissional.DataColacaoMaisAntiga.DateToStr()})");
        }

        public override bool EstadoValido()
        {
            if (TipoDocumentoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo do documento!");

            if (string.IsNullOrWhiteSpace(NumeroDocumento))
                AdicionarQuebraDeRegra("Obrigatório informar o número do documento!");

            if (ValorContrato <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o valor do contrato!");

            if (DataInicio == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de início!");
            else if (DataInicio > Today)
                AdicionarQuebraDeRegra("A data de início não pode ser data futura!");

            if (PrevisaoTermino == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de previsão término");
            else if (PrevisaoTermino < DataInicio)
                AdicionarQuebraDeRegra("A data de início não pode ser posterior a data previsão de término!");

            if (!TipoAcaoInstitucionalValorID.HasValue) return EhValido;

            if (string.IsNullOrWhiteSpace(NumeroConvenio))
                AdicionarQuebraDeRegra("Obrigatório informar o número do convênio quando o tipo de ação institucional for informado!");
            else
            {
                if (Convenio == null)
                    AdicionarQuebraDeRegra("Convênio não é válido!");
                else
                {
                    Convenio.VerificaSePodeUtilizarPorArt(ContratanteArt.Art);
                    if (!Convenio.EhValido) AdicionarQuebrasDeRegra(Convenio.ObterMensagens());
                }
            }

            return EhValido;
        }

        internal void CopiarDadosTela(ObraServicoArtMultiplaMensal obraServicoArtMultiplaMensal)
        {
            TipoDocumentoValorID = obraServicoArtMultiplaMensal?.TipoDocumentoValorID ?? 0;
            NumeroDocumento = obraServicoArtMultiplaMensal?.NumeroDocumento;
            ValorContrato = obraServicoArtMultiplaMensal?.ValorContrato ?? 0;
            TipoAcaoInstitucionalValorID = obraServicoArtMultiplaMensal?.TipoAcaoInstitucionalValorID;
            NumeroConvenio = obraServicoArtMultiplaMensal?.NumeroConvenio;
            Convenio = obraServicoArtMultiplaMensal?.Convenio;
            ConvenioID = obraServicoArtMultiplaMensal?.ConvenioID;
            DataInicio = obraServicoArtMultiplaMensal?.DataInicio ?? MinValue;
            PrevisaoTermino = obraServicoArtMultiplaMensal?.PrevisaoTermino ?? MinValue;
        }
    }
}