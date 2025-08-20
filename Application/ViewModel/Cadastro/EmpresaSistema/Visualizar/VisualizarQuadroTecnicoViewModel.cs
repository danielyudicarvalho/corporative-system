namespace Application.ViewModel.Cadastro.EmpresaSistema.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using System;

    public class VisualizarQuadroTecnicoViewModel
    {
        public int QuadroTecnicoID { get; set; }
        public int ProfissionalPessoaID { get; set; }
        public string NomeProfissionalSistema { get; set; }
        public string CpfProfissionalSistema { get; set; }
        public string DescricaoTituloProfissionalResponsavelTecnicoProcessoPessoaJuridica { get; set; }
        public bool ProfissionalSistemaEhSocioDeUmaEmpresaEireli { get; set; }
        public int EmpresaPessoaID { get; set; }
        public string CnpjEmpresaSistema { get; set; }
        public string NomeEmpresaSistema { get; set; }
        public int PontuacaoEmpresaSistema { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string NumeroART { get; set; }
        public int? ArtID { get; set; }
        public int? EmpresaSistemaMovimentoID { get; set; }
        public int? ResponsavelTecnicoProcessoPessoaJuridicaID { get; set; }
        public int? ProcessoID { get; set; }
    }
}