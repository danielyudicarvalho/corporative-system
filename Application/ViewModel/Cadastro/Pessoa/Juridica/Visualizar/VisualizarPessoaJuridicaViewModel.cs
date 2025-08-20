namespace Application.ViewModel.Cadastro.Pessoa.Juridica.Visualizar
{
    using Autenticacao.Usuario;
    using Base;
    using Componentes.Endereco;
    using Componentes.Telefone;
    using DividaAtiva.Administrativa.Manutencao;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Financeiro.ContaBancaria;
    using Financeiro.Pix;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using ViewModel.RecuperacaoCredito.Visualizar;

    public class VisualizarPessoaJuridicaViewModel : BaseViewModel
    {
        public int PessoaID { get; set; }
        public int? PessoaPaiID { get; set; }

        [Display(Name = "UF da Junta Comercial/Cartório de Registro:")]
        public EUF? UnidadeFederativaCartorioJuntaID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacao SituacaoValorID { get; set; }

        [Display(Name = "Nome Fantasia:")]
        public string Nome { get; set; }

        [Display(Name = "CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "E-mail:")]
        public string Email { get; set; }

        [Display(Name = "Razão Social:")]
        public string RazaoSocial { get; set; }

        [Display(Name = "Inscrição Estadual:")]
        public string InscricaoEstadual { get; set; }

        [Display(Name = "Inscrição Municipal:")]
        public string InscricaoMunicipal { get; set; }

        [Display(Name = "Tipo:")]
        public ETipoAtividadeEconomica? TipoAtividadeEconomicaID { get; set; }

        [Display(Name = "Atividade Econômica:")]
        public int? CnaeID { get; set; }

        [Display(Name = "É Matriz?")]
        public bool EhMatriz { get; set; }

        [Display(Name = "Objeto Social:")]
        public string ObjetoSocial { get; set; }

        [Display(Name = "Capital Social informado na Matriz?")]
        public bool CapitalSocialInformadoNaMatriz { get; set; }

        [Display(Name = "Capital Social:")]
        public decimal CapitalSocial { get; set; }

        [Display(Name = "Na Razão Social e/ou Nome Fantasia possui em sua denominação a palavra \"Engenharia\" Ou \"Agronomia\"?")]
        public bool PossuiEngenhariaOuAgronomiaNaRazaoSocial { get; set; }

        [Display(Name = "Quantidade de Cotas:")]
        public long? QuantidadeCotas { get; set; }

        [Display(Name = "Tipo da Empresa:")]
        public ETipoEmpresa TipoEmpresaValorID { get; set; }

        [Display(Name = "Data de Abertura:")]
        public DateTime? DataAbertura { get; set; }

        [Display(Name = "Data de Fechamento:")]
        public DateTime? DataFechamento { get; set; }

        [Display(Name = "Matriz")]
        public string NomeMatriz { get; set; }

        [Display(Name = "CNPJ")]
        public string CpfCnpjMatriz { get; set; }

        [Display(Name = "Capital Social:")]
        public decimal CapitalSocialMatriz { get; set; }

        [Display(Name = "Natureza Jurídica:")]
        public string NomeNaturezaJuridica { get; set; }

        [Display(Name = "Grupo Natureza Jurídica:")]
        public EGrupoNaturezaJuridica? GrupoNaturezaValorID { get; set; }

        public List<ResultadoConsultaDividaAtivaAdministrativaViewModel> DividasAtiva { get; set; } = new List<ResultadoConsultaDividaAtivaAdministrativaViewModel>();
        public List<VisualizarSolicitacaoPessoaViewModel> Solicitacoes { get; set; } = new List<VisualizarSolicitacaoPessoaViewModel>();
        public List<VisualizarProcessoAtendimentoPessoaViewModel> ProcessosAtendimento { get; set; } = new List<VisualizarProcessoAtendimentoPessoaViewModel>();
        public List<VisualizarAtividadeEconomicaPessoaJuridicaViewModel> AtividadesEconomicas { get; set; } = new List<VisualizarAtividadeEconomicaPessoaJuridicaViewModel>();
        public List<VisualizarEnderecoViewModel> Enderecos { get; set; } = new List<VisualizarEnderecoViewModel>();
        public List<VisualizarTelefoneViewModel> Telefones { get; set; } = new List<VisualizarTelefoneViewModel>();
        public List<VisualizarRecuperacaoCreditoSimplificadoViewModel> RecuperacoesCredito { get; set; } = new List<VisualizarRecuperacaoCreditoSimplificadoViewModel>();
        public List<VisualizarComponenteEmpresaViewModel> Componentes { get; set; } = new List<VisualizarComponenteEmpresaViewModel>();
        public List<VisualizarUsuarioGrupoAcessoPerfilViewModel> Usuarios { get; set; } = new List<VisualizarUsuarioGrupoAcessoPerfilViewModel>();
        public List<ResultadoConsultaContaBancariaViewModel> ContasBancarias { get; set; } = new List<ResultadoConsultaContaBancariaViewModel>();
        public List<ResultadoConsultaChavePixViewModel> ChavesPix { get; set; } = new List<ResultadoConsultaChavePixViewModel>();
        public List<VisualizarPessoaJuridicaMovimentoViewModel> MovimentosPessoaJuridica { get; set; } = new List<VisualizarPessoaJuridicaMovimentoViewModel>();
    }
}