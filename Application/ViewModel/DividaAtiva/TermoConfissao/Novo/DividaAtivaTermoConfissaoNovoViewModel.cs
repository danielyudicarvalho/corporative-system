namespace Application.ViewModel.DividaAtiva.TermoConfissao.Novo
{
    using Domain.Logic.Entities.Poco.DividaAtiva.TermoConfissao;
    using Administrativa.Manutencao;
    using Base;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Financeiro.Boleto;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using Visualizar;

    public class DividaAtivaTermoConfissaoNovoViewModel : BaseViewModel
    {
        public  int TermoID { get; set; }

        [Display(Name = "Número do Processo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "CPF/CNPJ Interessado:")]
        public string CpfCnpjInteressado { get; set; }

        [Display(Name = "Nome Interessado:")]
        public string NomeInteressado { get; set; }

        [Display(Name = "Tipo do Processo:")]
        public ETipoProcessoDividaAtivaFisica? TipoProcessoValorID { get; set; }

        [Display(Name = "Parcelamento Já Realizado?")]
        public bool ParcelamentoJaRealizado { get; set; }

        [Display(Name = "Parcelamento Realizado no Sistema Legado?")]
        public bool ParcelamentoRealizadoNoSistemaLegado { get; set; }

        [Display(Name = "Nosso Número:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string NossoNumero { get; set; }

        [Display(Name = "Boleto Honorários de sucumbência:")]
        public int? BoletoHonorarioSucumbenciaID { get; set; }
        public IList<SelectListItem> BoletosHonorarioSucumbencia { get; set; } = new List<SelectListItem>();

        [Display(Name = "Número do Termo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string NumeroTermoConfissao { get; set; }

        [Display(Name = "Valor do Termo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string ValorTermoConfissao { get; set; }

        [Display(Name = "Data da Celebração do Termo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataCelebracaoTermoConfissao { get; set; }

        [Display(Name = "Data vencimento 1ª parcela:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataVencimentoPrimeiraParcela { get; set; }

        [Display(Name = "Quantidade de Parcelas:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? QuantidadeParcelas { get; set; }
        public List<SelectListItem> SelectListParcelas { get; set; } = new List<SelectListItem>();

        public List<VisualizarDividaAtivaTermoConfissaoParcelaViewModel> Parcelas { get; set; } = new List<VisualizarDividaAtivaTermoConfissaoParcelaViewModel>();
        public List<int> IdsProcessos { get; set; } = new List<int>();
        public List<ResultadoConsultaDividaAtivaAdministrativaViewModel> Processos { get; set; } = new List<ResultadoConsultaDividaAtivaAdministrativaViewModel>();
        public List<ResultadoConsultaBoletoViewModel> ParcelasNossoNumero { get; set; } = new List<ResultadoConsultaBoletoViewModel>();
        public List<DividaAtivaTermoConfissaoParcelaNovoViewModel> ParcelasSistemaLegado { get; set; } = new List<DividaAtivaTermoConfissaoParcelaNovoViewModel>();
        public List<ResumoValorRecuperacaoCreidito> ResumoValorresRecuperacaoDeCredito { get; set; } = new List<ResumoValorRecuperacaoCreidito>();

        public void ConfigurarDropDeParcelas(int quantidadeMaxima)
        {
            SelectListParcelas.Clear();
            for (var i = (int)ELimiteParcelaConfissaoDivida.Mínimo; i <= quantidadeMaxima; i++)
                SelectListParcelas.Add(new SelectListItem { Text = i.ToString(), Value = i.ToString() });
        }

        public void ConfigurarDropDeParcelasRecuperacaoCredito(int quantidadeMaxima)
        {
            SelectListParcelas.Clear();
            for (var i = 1; i <= quantidadeMaxima; i++)
                SelectListParcelas.Add(new SelectListItem { Text = i.ToString(), Value = i.ToString() });
        }



        public void ValidarFiltrosPesquisa()
        {
            if(string.IsNullOrEmpty(NomeInteressado) && string.IsNullOrEmpty(CpfCnpjInteressado) && string.IsNullOrEmpty(NumeroProtocolo))
                AdicionarQuebraDeRegra("Informe ao menos um destes filtros de pesquisa: Número do Processo ou CPF/CNPJ Interessado ou Nome Interessado!");
        }
    }
}