namespace Application.ViewModel.Receituario.Visualizar
{
    using Base;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Cadastro.Componentes.Endereco;
    public class VisualizarReceitaAgronomicaViewModel : BaseViewModel
    {

        //profissional
        public bool EhProfissional => UsuarioLogado != null && UsuarioLogado.PessoaID == ProfissionalID;

        [Display(Name = "Quantidade de receitas já utilizada:")]
        public int QuantidadeUtilizada { get; set; }

        [Display(Name = "Quantidade de receitas disponíveis para emissão:")]
        public int Saldo { get; set; }

        [Display(Name = "Número do Registro:")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "Número do Visto:")]
        public string NumeroVisto { get; set; }

        [Display(Name = "RNP (Registro Nacional do Profissional):")]
        public string RegistroNacionalProfissional {get; set; }

        [Display(Name = "UF:")]
        public EUF UFRegistroID { get; set; }

        [Display(Name = "Nome:")]
        public string NomeProfissional { get; set; }

        [Display(Name = "Títulos:")]
        public string TituloProfissional { get; set; }

        [Display(Name = "CPF:")]
        public string  CpfProfissional { get; set; }


        //produtor

        [Display(Name = "Nome produtor:")]
        public string NomeProdutor { get; set; }

        [Display(Name = "Propriedade:")]
        public string Propriedade { get; set; }

        [Display(Name = "CPF/CNPJ produtor:")]
        public string CpfCnpjProdutor { get; set; }

        [Display(Name = "Localização:")]
        public string Localizacao { get; set; }

        [Display(Name = "Município:")]
        public string MunicipioProdutor { get; set; }

        [Display(Name = "Inscrição Estadual:")]
        public string InscricaoEstadual { get; set; }
        //

        public int ReceitaAgronomicaID { get; set; }
        public int ProfissionalID { get; set; }
        public int? CodigoCulturaIagroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public ESituacaoReceituario SituacaoValorID { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string NumeroReceita { get; set; }

        [Display(Name = "Número ART:")]
        public string NumeroArt { get; set; }

        public int? ArtID { get; set; }
        public string NumeroReceitaExterno { get; set; }
        public DateTime DataEmissao { get; set; }
        public int? LocalDescarteEmbalagemID { get; set; }

        [Display(Name = "Local de Descarte:")]
        public string LocalDescarte { get; set; }

        [Display(Name = "Cultura:")]
        public int? CulturaIDIAGRO { get; set; }
        public string CulturaDescricao { get; set; }
        public bool Excluido { get; set; }
        public DateTime? DataExclusao { get; set; }
        public string MotivoCancelamento { get; set; }
        public DateTime? DataCancelamento { get; set; }
        public string UsuarioCancelamento { get; set; }
        public IEnumerable<VisualizarReceitaAgronomicaRecomendacaoTecnicaViewModel> RecomendacoesTecnicas { get; set; }

        public VisualizarEnderecoViewModel EnderecoCorrespondencia { get; set; }
    }
}
