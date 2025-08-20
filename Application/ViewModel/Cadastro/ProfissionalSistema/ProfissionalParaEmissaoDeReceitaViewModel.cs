namespace Application.ViewModel.Cadastro.ProfissionalSistema
{
    using System.ComponentModel.DataAnnotations;
    using Base;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System;
    using System.Collections.Generic;
    public class ProfissionalParaEmissaoDeReceitaViewModel : BaseViewModel
    {
        public ProfissionalParaEmissaoDeReceitaViewModel()
        {
            TitulosValidos = new List<ProfissionalTituloParaEmissaoDeReceitaViewModel>();
            EnderecosAtivos = new List<ProfissionalEnderecoParaEmissaoDeReceitaViewModel>();
            Telefones = new List<ProfissionalTelefoneParaEmissaoDeReceitaViewModel>();
        }

        [Display(Name = "Quantidade de receitas já utilizada:")]
        public int QuantidadeUtilizada { get; set; }

        [Display(Name = "Quantidade de receitas disponíveis para emissão:")]
        public int Saldo { get; set; }

        public string Nome { get; set; }
        public string Cpf { get; set; }
        public string RG { get; set; }
        public string RGOrgaoExpeditor { get; set; }
        public EUF? RGOrgaoExpeditorUF { get; set; }
        public DateTime? DataNascimento { get; set; }
        public string Email { get; set; }
        public string Nacionalidade { get; set; }
        public string RNP { get; set; }
        public bool HabilitadoEmissaoReceitaPorMandadoSeguranca { get; set; }
        public EUF UFCrea { get; set; }
        public string NumeroRegistro { get; set; }
        public string NumeroVisto { get; set; }
        public List<ProfissionalTituloParaEmissaoDeReceitaViewModel> TitulosValidos { get; set; }
        public List<ProfissionalEnderecoParaEmissaoDeReceitaViewModel> EnderecosAtivos { get; set; }
        public List<ProfissionalTelefoneParaEmissaoDeReceitaViewModel> Telefones { get; set; }
    }
}