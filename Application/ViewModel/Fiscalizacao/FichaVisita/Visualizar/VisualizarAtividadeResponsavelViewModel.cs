namespace Application.ViewModel.Fiscalizacao.FichaVisita.Visualizar
{
    using Administracao;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using System;
    using System.Collections.Generic;

    public class VisualizarAtividadeResponsavelViewModel
    {
        public int AtividadeResponsavelFichaVisitaID { get; set; }
        public int ResponsavelFichaVisitaID { get; set; }
        public int? AtividadeFiscalizadaID { get; set; }
        public ETipoExecucao? TipoExecucaoValorID { get; set; }
        public int? FaseExecucaoFiscalizacaoID { get; set; }
        public decimal? Area { get; set; }
        public int? UnidadeMedidaAreaID { get; set; }
        public int? NumeroPavimentos { get; set; }
        public EModalidadeCurso? ModalidadeValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public IEnumerable<AreaViewModel> AreasModalidade { get; set; } = new List<AreaViewModel>();
        public IEnumerable<VisualizarArtRrtAtividadeResponsavelFichaVisitaViewModel> ArtsRrtsAtividadeResponsavelFichaVisita { get; set; } = new List<VisualizarArtRrtAtividadeResponsavelFichaVisitaViewModel>();
        public IEnumerable<VisualizarIrregularidadeAtividadeResponsavelFichaVisitaViewModel> IrregularidadesFiscalizadas { get; set; } = new List<VisualizarIrregularidadeAtividadeResponsavelFichaVisitaViewModel>();
    }
}