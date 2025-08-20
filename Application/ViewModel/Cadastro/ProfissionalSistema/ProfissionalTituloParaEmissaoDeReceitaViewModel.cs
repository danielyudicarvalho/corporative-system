namespace Application.ViewModel.Cadastro.ProfissionalSistema
{
    public class ProfissionalTituloParaEmissaoDeReceitaViewModel
    {
        public long CodigoConfea { get; set; }
        public string DescricaoTitulo { get; set; }
        public string ProvisorioOuDefinitivo { get; set; }
        public string DataValidadeProvisorio { get; set; }
        public bool HabilitadoParaEmissaoReceituario { get; set; }
    }
}
