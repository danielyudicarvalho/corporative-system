namespace Application.ViewModel.Processo.AutoInfracao.Visualizar
{
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using System;

    public class VisualizarProcessoAIJulgamentoOficioViewModel
    {
        public int ProcessoAIJulgamentoOficioID { get; set; }
        public int ProcessoAdmDocumentoID { get; set; }
        public string NumeroOficio { get; set; }
        public string NomeUsuarioDeveAssinar { get; set; }
        public ETipoAssinaturaDocumento? TipoAssinaturaValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public string Oficio { get; set; }
        public string TituloOficio { get; set; }
        public bool AssinouOficio { get; set; }
        public bool OficioEmitido { get; set; }
    }
}