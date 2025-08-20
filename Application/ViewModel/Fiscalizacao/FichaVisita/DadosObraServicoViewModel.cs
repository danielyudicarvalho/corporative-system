namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;

    public class DadosObraServicoViewModel
    {
        public DadosObraServicoViewModel()
        {
            ListaEhPropriedadeRural.Add(new SelectListItem { Text = "Sim", Value = "true" });
            ListaEhPropriedadeRural.Add(new SelectListItem { Text = "Não", Value = "false" });

            AbasMenuInserirViewModel = new AbasMenuInserirViewModel { EAbasFichaVisitaAtual = EAbasFichaVisita.DadosObraServico };
            SalvarConcluir = ESalvarConcluir.Salvar;
        }

        public AbasMenuInserirViewModel AbasMenuInserirViewModel { get; set; }
        public int FichaVisitaID { get; set; }
        public ESalvarConcluir SalvarConcluir { get; set; }

        [Display(Name = "Data Visita:")]
        public DateTime? DataVisita { get; set; }

        [Display(Name = "Tipo Local:")]
        public int? TipoLocalMotivoFiscalizacaoID { get; set; }
        public List<MotivoFiscalizacao> LocaisObraServicoMotivoFiscalizacao { get; set; } = new List<MotivoFiscalizacao>();

        [Display(Name = "Número da Decisão:"), StringLength(50, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string NumeroDecisaoCamaraPlenario { get; set; }

        [Display(Name = "É Propriedade Rural?")]
        public bool? EhPropriedadeRural { get; set; }
        public List<SelectListItem> ListaEhPropriedadeRural { get; set; } = new List<SelectListItem>();

        [Display(Name = "Município:")]
        public int? PropriedadeRuralMunicipioID { get; set; }
        public List<SelectListItem> MunicipiosMs { get; set; } = new List<SelectListItem>();




        [Display(Name = "Nome:"), StringLength(200, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string NomePropriedadeRural { get; set; }

        [Display(Name = "Endereço:"), StringLength(200, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string EnderecoPropriedadeRural { get; set; }

        [Display(Name = "Latitude:")]
        public string LatitudePropriedadeRural { get; set; }

        [Display(Name = "Longitude:")]
        public string LongitudePropriedadeRural { get; set; }

        [Display(Name = "Inscrição Estadual Propriedade Rural:"), StringLength(20, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string InscricaoEstadualPropriedadeRural { get; set; }

        [Display(Name = "Número da Cédula Rural:"), StringLength(50, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string CartorioNumeroCedulaRural { get; set; }

        [Display(Name = "Valor da Cédula Rural:")]
        public string CartorioValorCedulaRural { get; set; }

        [Display(Name = "Nome do Local:"), StringLength(200, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string CartorioNomeLocal { get; set; }

        [Display(Name = "Número Registro Cartório:"), StringLength(30, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string CartorioNumeroRegistroCedula { get; set; }

        [Display(Name = "Nome Cartório:"), StringLength(200, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string CartorioNomeCartorio { get; set; }

        [Display(Name = "Instituição Financeira:")]
        public int? CartorioInstituicaoFinanceiraID { get; set; }
        public List<Banco> InstituicoesFinanceiras { get; set; } = new List<Banco>();

        [Display(Name = "Município Cartório:")]
        public int? CartorioMunicipioID { get; set; }
        public List<Municipio> Municipios { get; set; } = new List<Municipio>();

        [Display(Name = "Data de Emissão:")]
        public DateTime? CartorioDataEmissao { get; set; }

        [Display(Name = "Data de Validade:")]
        public DateTime? CartorioDataValidade { get; set; }

        [Display(Name = "Observação:"), AllowHtml, StringLength(5000, ErrorMessage = "A {0} deve possuir no máximo {1} caracteres!")]
        public string Observacao { get; set; }

        [Display(Name = "Ano da Safra:")]
        public int? AnoInicialSafra { get; set; }

        [Display(Name = "Ano da Safra:")]
        public int? AnoFinalSafra { get; set; }

        public List<EnderecoFiscalizacaoViewModel> EnderecosObraServico { get; set; } = new List<EnderecoFiscalizacaoViewModel>();
        public List<FichaVisitaCedulaRuralItemViewModel> ItensCedulaRural { get; set; } = new List<FichaVisitaCedulaRuralItemViewModel>();
        public List<TipoFinalidade> TiposCedulaRural { get; set; } = new List<TipoFinalidade>();

        public bool TipoLocalPodeInformarAnoSafra => TipoLocalMotivoFiscalizacaoID.HasValue && new[] { ETipoLocalObraServico.Cartório, ETipoLocalObraServico.Lavoura, ETipoLocalObraServico.Receituário_Agronômico, ETipoLocalObraServico.Revendas_de_Defensivos_Agricolas }.Contains((ETipoLocalObraServico)TipoLocalMotivoFiscalizacaoID);
    }
}