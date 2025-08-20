namespace Application.ViewModel.Art
{
    using Base;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Autenticacao;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using Visualizar;

    public class PesquisaArtViewModel : BaseViewModel
    {
        public EServicoPessoaJuridica? ServicoID { get; set; }
        public int ContratanteID { get; set; }

        [Display(Name = "Id. Pagamento ART:")]
        public int? ArtID { get; set; }

        [Display(Name = "Número da ART:"), StringLength(13, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string Numero { get; set; }

        [Display(Name = "Nosso Número:"), StringLength(18, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string NossoNumero { get; set; }

        [Display(Name = "CPF do Profissional:")]
        public string CpfProfissional { get; set; }
        public int ProfissionalID { get; set; }

        [Display(Name = "Nome do Profissional:")]
        public string NomeProfissional { get; set; }

        [Display(Name = "Número do Registro/Visto do Profissional:")]
        public string NumeroRegistroVistoProfissional { get; set; }

        [Display(Name = "CPF/CNPJ Contratante:")]
        public string CpfCnpjContratante { get; set; }

        [Display(Name = "Nome Contratante:")]
        public string NomeContratante { get; set; }

        [Display(Name = "Logradouro:")]
        public string Logradouro { get; set; }

        [Display(Name = "Bairro:")]
        public string Bairro { get; set; }

        [Display(Name = "Número:"), StringLength(20, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string NumeroLogradouro { get; set; }

        [Display(Name = "UF:")]
        public EUF? UFID { get; set; }

        [Display(Name = "Município:")]
        public int? MunicipioID { get; set; }

        [Display(Name = "Cep:")]
        public string Cep { get; set; }

        [Display(Name = "Obra/Serviço:")]
        public int? TipoObraServicoArtID { get; set; }

        [Display(Name = "Atividade:")]
        public int? AtividadeArtID { get; set; }
        public IEnumerable<SelectListItem> AtividadesArt { get; set; }

        [Display(Name = "Período de Conclusão:")]
        public DateTime? DataConclusaoInicial { get; set; }

        [Display(Name = "Período de Conclusão:")]
        public DateTime? DataConclusaoFinal { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoART? SituacaoValorID { get; set; }

        [Display(Name = "Tipo:")]
        public ETipoArt? TipoArtValorID { get; set; }

        [Display(Name = "ART a Posteriori?")]
        public bool EhAposteriori { get; set; }
        [Display(Name = "CNPJ Contratada:")]
        public string CnpjContratada { get; set; }

        [Display(Name = "Nome Contratada:")]
        public string NomeContratada { get; set; }

        [Display(Name = "CPF/CNPJ Proprietário:")]
        public string CpfCnpjProprietario { get; set; }

        [Display(Name = "Nome Proprietário:")]
        public string NomeProprietario { get; set; }

        [Display(Name = "Número do Convênio:")]
        public string NumeroConvenio { get; set; }

        public List<VisualizarArtViewModel> Pesquisa { get; set; } = new List<VisualizarArtViewModel>();
        public List<ResultadoPesquisaARTViewModel> Arts { get; set; } = new List<ResultadoPesquisaARTViewModel>();
        public List<ResultadoConsultaArtSolicitacaoViewModel> Resultado { get; set; } = new List<ResultadoConsultaArtSolicitacaoViewModel>();

        internal void ValidarPesquisaArtSolicitacao(UsuarioLogado usuarioLogado)
        {
            if (usuarioLogado == null)
            {
                AdicionarQuebraDeRegra("Usuário não informado!");
                return;
            }           

            if(usuarioLogado.EhFuncionarioDoCrea && string.IsNullOrWhiteSpace(NomeProfissional) && string.IsNullOrWhiteSpace(CpfProfissional.RemoveMascara()))
            {
                AdicionarMensagem("Informe o CPF ou Nome do profissional para realizar a pesquisa!", ETipoMensagem.AVISO);
                EhValido = false;
            }
        }
    }
}