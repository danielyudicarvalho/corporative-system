namespace Application.ViewModel.Processo.AutoInfracao.Confissao
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using Base;
    using Cadastro.Arquivo.Anexo;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;

    public class ConfissaoDividaProcessoAIViewModel : BaseViewModel
    {
        public ConfissaoDividaProcessoAIViewModel()
        {
            Parcelas = new List<ParcelaConfissaoDividaProcessoAIViewModel>();
            SelectListParcelas = new List<SelectListItem>();
            SelectListUsuariosEmpresa = new List<SelectListItem>();
            SelectListUsuariosCrea = new List<SelectListItem>();
            ConfigurarDropDeParcelas();
        }

        public int PessoaAutuadaID { get; set; }
        public int ProcessoAutoInfracaoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Valor:")]
        public decimal ValorJulgamento { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpjAutuado { get; set; }
        [Display(Name = "Nome:")]
        public string NomeAutuado { get; set; }
        public NovoAnexoViewModel Anexo { get; set; }

        [Display(Name = "Data geração termo confissão:"), Required(ErrorMessage = "Selecione a data que foi gerado o termo de confissão.")]
        public DateTime? DataGeracao { get; set; }

        [Display(Name = "Quantidade de parcelas:"), Required(ErrorMessage = "Selecione a quantidade de parcelas.")]
        public int? QuantidadeParcela { get; set; }

        [Display(Name = "Usuário Empresa:"), Required(ErrorMessage = "Selecione um usuário para assinar o termo.")]
        public int? UsuarioRepresentanteAutuadoID { get; set; }

        [Display(Name = "Usuário Crea:"), Required(ErrorMessage = "Selecione um usuário para assinar o termo.")]
        public int UsuarioRepresentanteCreaID { get; set; }

        public List<SelectListItem> SelectListParcelas { get; set; }
        public List<SelectListItem> SelectListUsuariosEmpresa { get; set; }
        public List<SelectListItem> SelectListUsuariosCrea { get; set; }

        public List<ParcelaConfissaoDividaProcessoAIViewModel> Parcelas { get; set; }

        public void AdicionarRelatorioConfissao(byte[] relatorio)
        {
            Anexo = new NovoAnexoViewModel
            {
                Arquivo = relatorio,
                NomeArquivo = $"Termo_de_Confissao_de_Divida_{ProcessoAutoInfracaoID}.pdf"

            };
        }

        //public void ConfigurarParaInformaConfissaoDivida(ProcessoAutoInfracaoViewModel processoAIViewModel)
        //{
        //    ConfigurarDropDeParcelas();

        //    ProcessoAutoInfracaoID = processoAIViewModel.ProcessoAutoInfracaoID;
        //    CpfCnpjAutuado = processoAIViewModel.CpfCnpjAutuado;
        //    PessoaAutuadaID = processoAIViewModel.PessoaAutuadaID;
        //    NomeAutuado = processoAIViewModel.NomeAutuado;
        //    NumeroProtocoloFormatado = processoAIViewModel.ProcessoAdministrativo.NumeroProtocoloFormatado;
        //}

        public void ConfigurarParcelas(int quantidade)
        {
            Parcelas.Clear();

            for (var i = 1; i < quantidade + 1; i++)
                Parcelas.Add(new ParcelaConfissaoDividaProcessoAIViewModel { Numero = i });
        }
        private void ConfigurarDropDeParcelas()
        {
            SelectListParcelas.Clear();
            for (var i = (int)ELimiteParcelaConfissaoDivida.Mínimo; i <= (int)ELimiteParcelaConfissaoDivida.Máximo; i++)
                SelectListParcelas.Add(new SelectListItem { Text = i.ToString(), Value = i.ToString() });
        }


    }
}