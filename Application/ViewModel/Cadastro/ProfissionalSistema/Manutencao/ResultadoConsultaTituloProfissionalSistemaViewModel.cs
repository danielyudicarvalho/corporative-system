namespace Application.ViewModel.Cadastro.ProfissionalSistema.Manutencao
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using System;

    public class ResultadoConsultaTituloProfissionalSistemaViewModel
    {
        public string DescricaoTitulo { get; set; }
        public EModalidadeCurso ModalidadeCursoValorID { get; set; }
        public DateTime? DataFim { get; set; }

        public string Tipo => $"{(DataFim.HasValue ? $"Provisório - Data Final: {DataFim.DateToStr()}" : "Definitivo")}";
    }
}