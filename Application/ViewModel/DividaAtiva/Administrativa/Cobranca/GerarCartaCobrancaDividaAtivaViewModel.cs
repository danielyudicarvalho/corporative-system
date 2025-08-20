namespace Application.ViewModel.DividaAtiva.Administrativa.Cobranca
{
    using Base;
    using Cadastro.Componentes.Endereco;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Visualizar;

    public class GerarCartaCobrancaDividaAtivaViewModel : BaseViewModel
    {
        public int DividaAtivaID { get; set; }
        public VisualizarDividaAtivaMemoriaCalculoViewModel MemoriaCalculo { get; set; }

        [Display(Name = "Data de vencimento:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataVencimento { get; set; }

        [Display(Name = "Foi realizada consulta em sistema externo?")]
        public bool RealizouConsultaExterna { get; set; }

        [Display(Name = "Data da consulta:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataConsultaExterna { get; set; }

        [Display(Name = "Endereço Correspondência:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? EnderecoCorrespondenciaID { get; set; }

        public List<VisualizarEnderecoViewModel> Enderecos { get; set; } = new List<VisualizarEnderecoViewModel>();

        public DateTime? ObterDataConsultaExterna()
        {
            return RealizouConsultaExterna ? DataConsultaExterna : null;
        }

        public void AtribuirDataSugestaoVinteDiasParaDataVencimento()
        {
            DataVencimento = DateTime.Today.AddDays(20);
        }
    }
}