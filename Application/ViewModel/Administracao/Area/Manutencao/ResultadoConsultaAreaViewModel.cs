namespace Application.ViewModel.Administracao.Area.Manutencao
{
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;

    public class ResultadoConsultaAreaViewModel
    {
        public int AreaID { get; set; }
        public string Sigla { get; set; }
        public string Descricao { get; set; }
        public string Email { get; set; }
        public int? AreaPaiID { get; set; }
        public string DescricaoAreaPai { get; set; }
        public int? MunicpioID { get; set; }
        public string NomeMunicipio { get; set; }
        public ESituacaoArea SituacaoValorID { get; set; }
        public bool PodeCancelar { get; internal set; }
        public bool PodeEditar { get; internal set; }

        public List<string> RamaisAtivos { get; set; } = new List<string>();
    }
}