namespace Application.ViewModel.Receituario.Externa.Visualizar
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarReceitaAgroExternaViewModel : BaseViewModel
    {
        public VisualizarReceitaAgroExternaViewModel()
        {
            Recomendacoes = new List<VisualizarReceitaAgroExternaRecomendacaoTecnicaViewModel>();
            Situacoes = new List<VisualizarReceitaAgroExternaSituacaoViewModel>();
        }

        public int ReceitaAgroExternaID { get; set; }
        public int ReceitaAgroCredenciamentoProfissionalID { get; set; }

        [Display(Name = "CPF/CNPJ do Interessado:")]
        public string CpfCnpjInteressado { get; set; }

        [Display(Name = "Nome do Interessado:")]
        public string NomeInteressado { get; set; }

        [Display(Name = "CPF do Profissional:")]
        public string CpfProfissional { get; set; }

        [Display(Name = "Nome do Profissional:")]
        public string NomeProfissional { get; set; }

        [Display(Name = "Data de Cadastro:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoReceitaAgroExterna SituacaoValorID { get; set; }

        [Display(Name = "Data de Atualização:")]
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Número da Receita:")]
        public string NumeroReceita { get; set; }

        [Display(Name = "Data da Emissão:")]
        public DateTime DataEmissao { get; set; }

        [Display(Name = "Local de Descarte da Embalagem:")]
        public int LocalDescarteEmbalagemID { get; set; }

        [Display(Name = "Cultura IAGRO:")]
        public int CulturaIDIAGRO { get; set; }
        public string CulturaDescricao { get; set; }

        [Display(Name = "Nome do Produtor:")]
        public string NomeProdutor { get; set; }

        [Display(Name = "CPF/CNPJ do Produtor:")]
        public string CpfCnpjProdutor { get; set; }

        [Display(Name = "Localização da Propriedade Rural:")]
        public string LocalizacaoPropriedadeRural { get; set; }

        [Display(Name = "Código IBGE:")]
        public int CodigoIBGE { get; set; }

        [Display(Name = "Inscrição Estadual:")]
        public string InscricaoEstadual { get; set; }

        [Display(Name = "Nome da Propriedade:")]
        public string NomePropriedade { get; set; }

        public List<VisualizarReceitaAgroExternaRecomendacaoTecnicaViewModel> Recomendacoes { get; set; }
        public List<VisualizarReceitaAgroExternaSituacaoViewModel> Situacoes { get; set; }
    }
}