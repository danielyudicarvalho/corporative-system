namespace Application.ViewModel.Cadastro.ProfissionalSistema.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaProfissionalSistemaViewModel : BaseViewModel
    {
        [Display(Name = "Nome:"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Nome { get; set; }

        [Display(Name = "CPF:"), StringLength(18, ErrorMessage = "Máximo 18 caracteres!")]
        public string Cpf { get; set; }

        [Display(Name = "Número do Registro/Visto:")]
        public string NumeroRegistroVisto { get; set; }

        [Display(Name = "RNP (Registro Nacional do Profissional):")]
        public string RegistroNacionalProfissional { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoProfissionalSistema? SituacaoProfissionalValorID { get; set; }

        [Display(Name = "Motivo Situação:")]
        public EMotivoSituacaoProfissionalSistema? MotivoSituacaoValorID { get; set; }

        [Display(Name = "Data Início Registro:")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data Fim Registro:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Tipo Registro/Visto:")]
        public ETipoProfissional? TipoProfissional { get; set; }

        [Display(Name = "Título:")]
        public int? TituloProfissionalID { get; set; }

        [Display(Name = "Sexo:")]
        public ETipoSexo? TipoSexoValorID { get; set; }

        [Display(Name = "Tipo Definitivo/Provisório:")]
        public ETipoProfissionalProvisorioDefinitivo? TipoProfissionalProvisorioDefinitivoID { get; set; }

        [Display(Name = "Modalidade:")]
        public EModalidadeCurso? ModalidadeCursoValorID { get; set; }

        [Display(Name = "UF:")]
        public EUF? Uf { get; set; }

        [Display(Name = "Município:")]
        public int? MunicipioID { get; set; }

        public List<ResultadoConsultaProfissionalSistemaViewModel> Profissionais { get; set; } = new List<ResultadoConsultaProfissionalSistemaViewModel>();
    }

    public enum ETipoProfissionalProvisorioDefinitivo
    {
        Definitivo = 1,
        Provisório_valido = 2,
        Provisório_vencido = 3
    }
}