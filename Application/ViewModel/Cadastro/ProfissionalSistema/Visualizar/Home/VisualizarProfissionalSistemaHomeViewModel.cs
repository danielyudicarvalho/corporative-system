namespace Application.ViewModel.Cadastro.ProfissionalSistema.Visualizar.Home
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    public class VisualizarProfissionalSistemaHomeViewModel
    {
        public int PessoaID { get; set; }

        [Display(Name = "Nome Completo:"), Required(ErrorMessage = "Informe o nome!"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Nome { get; set; }

        [Display(Name = "Número do Registro:")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "Número do Visto:")]
        public string NumeroVisto { get; set; }

        [Display(Name = "RNP (Registro Nacional do Profissional):")]
        public string RegistroNacionalProfissional { get; set; }

        [Display(Name = "UF Registro")]
        public EUF UFRegistroID { get; set; }

        [Display(Name = "Emite RA?")]
        public bool EmiteRA { get; set; }

        [Display(Name = "Dt. Registro:")]
        public DateTime? DataRegistro { get; set; }

        [Display(Name = "Dt. Início Desconto:")]
        public DateTime? DataInicioDesconto { get; set; }

        [Display(Name = "Tipo Data Desconto:")]
        public ETipoDataDeDescontoProfissional? TipoDataDeDescontoValorID { get; set; }

        [Display(Name = "Situação Profissional:")]
        public ESituacaoProfissionalSistema SituacaoProfissionalValorID { get; set; }

        [Display(Name = "Motivo Situação:")]
        public EMotivoSituacaoProfissionalSistema? MotivoSituacaoValorID { get; set; }

        public IEnumerable<ProfissionalTituloVisualizacaoViewModel> TitulosValidos { get; set; }
    }
}
