namespace Application.ViewModel.DepartamentoAssessoriaTecnica.Processo
{
    using Administracao;
    using Domain.Logic.ConstantTypes;
    using System;

    public class AreaDiligenciaViewModel
    {
        public int AreaDiligenciaID { get; set; }
        public int AreaID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public string DescricaoArea { get; protected set; }

        public AreaViewModel Area { get; set; }
    }
}