namespace Application.ViewModel.Cadastro.RenovacaoTerco.OpcaoProfissionalRenovacaoTerco
{
    using Domain.Logic.ConstantTypes;
    using System;

    public class VisualizarOpcaoProfissionalRenovacaoTercoRealizadaViewModel 
    {
        public int OpcaoProfissionalRenovacaoTercoID { get; set; }
        public int CalendarioRenovacaoTercoID { get; set; }
        public int? ProfissionalTituloRenovacaoTercoID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public int? EntidadeClasseCalendarioRenovacaoTercoID { get; set; }
        public long ProtocoloID { get; set; }
        public DateTime DataCadastro { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public string Calendario { get; set; }
        public string Titulo { get; set; }
        public string EntidadeClasse { get; set; }
        public string Protocolo { get; set; }
    }
}