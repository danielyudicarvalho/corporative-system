namespace Application.ViewModel.DividaAtiva.Administrativa.Manutencao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using System;
    public class ResultadoConsultaDividaAtivaAdministrativaViewModel
    {
        public int DividaAtivaID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public ETipoProcessoDividaAtiva TipoProcessoValorID { get; set; }
        public EFaseDividaAtiva FaseValorID { get; set; }
        public int? DividaAtivaCobrancaExecucaoFiscalID { get; set; }
        public string NumeroProcessoJudicial { get; set; }
        public int PessoaInteressadoID { get; set; }
        public string CpfCnpjInteressado { get; set; }
        public string NomeInteressado { get; set; }
        public ESituacaoDividaAtiva SituacaoValorID { get; set; }
        public ESituacaoPagamentoDividaAtivaCobranca? SituacaoPagamentoValorID { get; set; }
        public ESituacaoPostagem? SituacaoPostagemValorID { get; set; }
        public DateTime? DataPrescricao { get; set; }
        public DateTime? DataTermoInicial { get; set; }
        public string DatasPrescricaoAnuidade { get; set; }
        public string Exercicios { get; set; }
        public bool PodeSerAlterado => SituacaoValorID == ESituacaoDividaAtiva.PRÉ_CADASTRO;
        public ENaturezaProcessoAdministrativo NaturezaProcesso { get; set; }
        public ESituacaoProcessoAdministrativo? SituacaoProcessoAdministrativoValorID { get; set; }
        public string MotivoProcessoAdm { get; set; }
        public DateTime DataCadastro { get; set; }
        public string  UsuarioCadastro { get; set; }
        
    }
}