namespace Application.ViewModel.Processo.AutoInfracao.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using System;
    using System.Collections.Generic;

    public class VisualizarProcessoAIRecursoViewModel
    {
        public int ProcessoAIRecursoID { get; set; }
        public string DescricaoInstancia { get; set; }
        public int DefesaRecursoID { get; set; }
        public DateTime DataDefesa { get; set; }
        public string CpfCnpjAutuadoNotificado { get; set; }
        public string NomeAutuadoNotificado { get; set; }
        public string CpfCnpjApresentouDefesa { get; set; }
        public string NomeApresentouDefesa { get; set; }
        public ESituacaoProcessoAIRecurso SituacaoValorID { get; set; }

        public List<Anexo> AnexosDefesaRecurso { get; set; } = new List<Anexo>();
    }
}