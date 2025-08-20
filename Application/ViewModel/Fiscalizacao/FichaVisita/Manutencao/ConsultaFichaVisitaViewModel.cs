namespace Application.ViewModel.Fiscalizacao.FichaVisita.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Fiscalizacao.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;

    public class ConsultaFichaVisitaViewModel : BaseViewModel
    {
        [Display(Name = "Nº FV:")]
        public int? FichaVisitaID { get; set; }

        [Display(Name = "Nº FV Mobile:")]
        public string NumeroFichaVisitaMobile { get; set; }

        [Display(Name = "Fiscal:")]
        public int? FiscalPessoaID { get; set; }
        public IQueryable<PessoaFisica> Fiscais { get; set; } = new List<PessoaFisica>().AsQueryable();

        [Display(Name = "Usuário Cadastro:")]
        public int? UsuarioCadastroID { get; set; }

        public IQueryable<Usuario> UsuariosCadastro { get; set; } = new List<Usuario>().AsQueryable();

        [Display(Name = "CPF/CNPJ Proprietário:")]
        public string CpfCnpjProprietario { get; set; }

        [Display(Name = "Proprietário:")]
        public string NomeProprietario { get; set; }

        [Display(Name = "CPF/CNPJ Contratante:")]
        public string CpfCnpjContratante { get; set; }

        [Display(Name = "Contratante:")]
        public string NomeContratante { get; set; }

        [Display(Name = "CPF/CNPJ Responsável:")]
        public string CpfCnpjResponsavel { get; set; }

        [Display(Name = "Responsável:")]
        public string NomeResponsavel { get; set; }

        [StringLength(100, ErrorMessage = "Máximo 100 caracteres!"), Display(Name = "Logradouro:")]
        public string Logradouro { get; set; }

        [StringLength(10, ErrorMessage = "Máximo 9 caracteres!"), Display(Name = "CEP:")]
        public string Cep { get; set; }

        [Display(Name = "Município:")]
        public int? MunicipioID { get; set; }
        public IQueryable<Municipio> Municipios { get; set; } = new List<Municipio>().AsQueryable();

        [Display(Name = "Data Início:")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Tipo Local da Obra:")]
        public int? TipoLocalMotivoFiscalizacaoID { get; set; }
        public IQueryable<MotivoFiscalizacao> LocaisObraServicoMotivoFiscalizacao { get; set; } = new List<MotivoFiscalizacao>().AsQueryable();

        [Display(Name = "Situação:")]
        public ESituacaoFichaVisita? SituacaoValorID { get; set; }

        [Display(Name = "Início da Visita:")]
        public DateTime? DataInicioVisita { get; set; }

        [Display(Name = "Término da Visita:")]
        public DateTime? DataFinalVisita { get; set; }

        [Display(Name = "Endereço não localizado no GoogleMaps?")]
        public bool NaoEncontradoNoGoogle { get; set; }

        [Display(Name = "Modalidade:")]
        public EModalidadeCurso? ModalidadeValorID { get; set; }

        [Display(Name = "Tipo do Responsável:")]
        public ETipoResponsavelFiscalizacao? TipoResponsavelValorID { get; set; }

        [Display(Name = "Irregularidade:")]
        public int? IrregularidadeFiscalizadaID { get; set; }
        public IList<SelectListItem> Irregularidades { get; set; } = new List<SelectListItem>();



        public List<ResultadoConsultaFichaVisitaViewModel> FichasVisitas { get; set; } = new List<ResultadoConsultaFichaVisitaViewModel>();
    }
}