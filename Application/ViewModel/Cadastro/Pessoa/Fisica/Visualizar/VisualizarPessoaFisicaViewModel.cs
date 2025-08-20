namespace Application.ViewModel.Cadastro.Pessoa.Fisica.Visualizar
{
    using Base;
    using Componentes.Endereco;
    using Componentes.Telefone;
    using DividaAtiva.Administrativa.Manutencao;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Financeiro.ContaBancaria;
    using Financeiro.Pix;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using ViewModel.RecuperacaoCredito.Visualizar;

    public class VisualizarPessoaFisicaViewModel : BaseViewModel
    {
        public int PessoaID { get; set; }

        [Display(Name = "Nome Completo:"), Required(ErrorMessage = "Informe o nome!"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Nome { get; set; }

        [Display(Name = "CPF:"), Required(ErrorMessage = "Informe o CPF!"), StringLength(18, ErrorMessage = "Máximo 18 caracteres!")]
        public string CpfCnpj { get; set; }

        [Display(Name = "E-mail:"), Required(ErrorMessage = "Informe o e-mail!"), EmailAddress(ErrorMessage = "Por favor, insira um e-mail com formato válido!"), StringLength(100, ErrorMessage = "Máximo 100 caracteres!")]
        public string Email { get; set; }

        [Display(Name = "RG:"), Required(ErrorMessage = "Informe o RG."), StringLength(30, ErrorMessage = "Máximo 30 caracteres!")]
        public string RG { get; set; }

        [Display(Name = "Órgão Emissor RG:"), Required(ErrorMessage = "Informe o órgão emissor!")]
        public int? OrgaoEmissorID { get; set; }
        public string NomeOrgaoEmissor { get; set; }

        [Display(Name = "UF:"), Required(ErrorMessage = "Informe o UF.")]
        public EUF? EUFRG { get; set; }

        [Display(Name = "Data Emissão RG:")]
        public DateTime? DataEmissaoRG { get; set; }

        [Display(Name = "Estado Civil:")]
        public ETipoEstadoCivil? TipoEstadoCivilID { get; set; }

        [Display(Name = "Sexo:")]
        public ETipoSexo? TipoSexoID { get; set; }

        [Display(Name = "Data Nascimento:"), Required(ErrorMessage = "Informe a Data de Nascimento.")]
        public DateTime? DataNascimento { get; set; }

        [Display(Name = "Naturalidade:"), StringLength(20, ErrorMessage = "Máximo 20 caracteres!")]
        public string Naturalidade { get; set; }

        [Display(Name = "Naturalidade:")]
        public int? MunicipioNaturalidadeID { get; set; }
        public string NomeMunicipioNaturalidade { get; set; }

        [Display(Name = "UF Naturalidade:")]
        public EUF? UFNaturalidadeID { get; set; }

        [Display(Name = "Nome do Pai:")]
        public string NomePai { get; set; }

        [Display(Name = "Nome da Mãe:")]
        public string NomeMae { get; set; }

        [Display(Name = "País de Nacionalidade:")]
        public EPais? PaisNacionalidadeID { get; set; }

        [Display(Name = "País de Naturalidade:")]
        public EPais? PaisNaturalidadeID { get; set; }

        [Display(Name = "Necessidade Especial:")]
        public ETipoNecessidadeEspecial? TipoNecessidadeEspecialValorID { get; set; }

        [Display(Name = "Tipo Sanguíneo:")]
        public ETipoSanguineo? TipoSanguineoValorID { get; set; }

        [Display(Name = "Fator RH:")]
        public EFatorRH? FatorRHValorID { get; set; }

        [Display(Name = "Número Título Eleitoral:")]
        public string NumeroTituloEleitoral { get; set; }

        [Display(Name = "Zona Eleitoral:")]
        public int? ZonaEleitoral { get; set; }

        [Display(Name = "Seção Eleitoral:")]
        public int? SecaoEleitoral { get; set; }

        [Display(Name = "Município:")]
        public int? MunicipioEleitoralID { get; set; }
        public string NomeMunicipioEleitoral { get; set; }

        [Display(Name = "UF:")]
        public EUF? UFEleitoralID { get; set; }

        [Display(Name = "Idade:")]
        public int Idade { get; set; }

        public List<VisualizarPessoaAreaViewModel> PessoasAreasValidas { get; set; } = new List<VisualizarPessoaAreaViewModel>();
        public List<ResultadoConsultaDividaAtivaAdministrativaViewModel> DividasAtiva { get; set; } = new List<ResultadoConsultaDividaAtivaAdministrativaViewModel>();
        public List<VisualizarSolicitacaoPessoaViewModel> Solicitacoes { get; set; } = new List<VisualizarSolicitacaoPessoaViewModel>();
        public List<VisualizarProcessoAtendimentoPessoaViewModel> ProcessosAtendimento { get; set; } = new List<VisualizarProcessoAtendimentoPessoaViewModel>();
        public List<ResultadoConsultaContaBancariaViewModel> ContasBancarias { get; set; } = new List<ResultadoConsultaContaBancariaViewModel>();
        public List<ResultadoConsultaChavePixViewModel> ChavesPix { get; set; } = new List<ResultadoConsultaChavePixViewModel>();
        public List<VisualizarEnderecoViewModel> Enderecos { get; set; } = new List<VisualizarEnderecoViewModel>();
        public List<VisualizarTelefoneViewModel> Telefones { get; set; } = new List<VisualizarTelefoneViewModel>();
        public List<VisualizarRecuperacaoCreditoSimplificadoViewModel> RecuperacoesCredito { get; set; } = new List<VisualizarRecuperacaoCreditoSimplificadoViewModel>();
        public List<VisualizarPessoaAtualizacaoCadastralViewModel> AtualizacoesCadastraisAtivas { get; set; } = new List<VisualizarPessoaAtualizacaoCadastralViewModel>();
    }
}