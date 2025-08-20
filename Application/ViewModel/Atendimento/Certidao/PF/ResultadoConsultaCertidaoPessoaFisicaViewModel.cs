namespace Application.ViewModel.Atendimento.Certidao.PF
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using System;

    public class ResultadoConsultaCertidaoPessoaFisicaViewModel
    {
        public int CertidaoPessoaFisicaID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string Numero { get; set; }
        public string CpfProfissional { get; set; }
        public string NomeProfissional { get; set; }
        public ETipoCertidaoPF TipoCertidaoPFValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataValidade { get; set; }
        public DateTime? DataEnvio { get; set; }
        public ESituacaoCertidaoPessoaFisica SituacaoValorID { get; set; }
        public bool EstaValida { get; set; }
        public bool TituloFinanceiroFoiPago { get; set; }
        public bool PermiteImpressaoRegistroDesatualizada { get; set; }
        public bool PodeEnviarEmailCat { get; set; }
        public bool PodeSubstituir { get; set; }
        public Guid? ArquivoID { get; set; }
        public ETipoSelo? TipoSeloValorID { get; set; }
        public int? CertidaoPessoaFisicaSubstituidaID { get; set; }

        public int? CertidaoPessoaFisicaSubstitutaID { get; set; }

        public bool PodeImprimirPorTipo(ETipoCertidaoPF tipoCertidaoPF)
        {
            return SituacaoValorID == ESituacaoCertidaoPessoaFisica.ATIVA && TipoCertidaoPFValorID == tipoCertidaoPF && !ArquivoID.HasValue && TipoSeloValorID != ETipoSelo.Digital;
        }

        public bool PodeImprimirPorTipoEValidade(ETipoCertidaoPF tipoCertidaoPF)
        {
            return PodeImprimirPorTipo(tipoCertidaoPF) && EstaValida;
        }

        public bool PodeInformarIntervaloSelos(bool ehFuncionarioCrea)
        {
            return SituacaoValorID == ESituacaoCertidaoPessoaFisica.PENDENTE
                && TipoCertidaoPFValorID == ETipoCertidaoPF.Acervo_Técnico_com_registro
                && ehFuncionarioCrea
                && TituloFinanceiroFoiPago;
        }

        public bool PodeGerarPdfCatDigital(bool ehFuncionarioCrea)
        {
            return ehFuncionarioCrea && SituacaoValorID == ESituacaoCertidaoPessoaFisica.ATIVA
                   && TipoCertidaoPFValorID == ETipoCertidaoPF.Acervo_Técnico_com_registro
                   && TipoSeloValorID == ETipoSelo.Digital && !ArquivoID.HasValue;
        }

        public string ObterSituacaoFormatada()
        {
            var situacao = SituacaoValorID.Descricao();

            if(SituacaoValorID == ESituacaoCertidaoPessoaFisica.SUBSTITUÍDA)
               return  $"{situacao} por Nº {CertidaoPessoaFisicaSubstitutaID}";

            if(DataEnvio.HasValue)
                return $"{situacao} (E-mail notificador enviado em {DataEnvio.DateToStr()})";

            return situacao; 
        }
    }
}