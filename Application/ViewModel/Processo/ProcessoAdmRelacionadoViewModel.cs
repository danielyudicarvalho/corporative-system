namespace Application.ViewModel.Processo
{
    using Domain.Logic.ConstantTypes;
    using System;
    public class ProcessoAdmRelacionadoViewModel
    {
        public int ProcessoAdmRelacionadoID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public string NumeroProtocolo { get; set; }
        public string Assunto { get; set; }
        public int ProcessoAdministrativoRelacionadoID { get; set; }
        public string NumeroProtocoloRelacionado { get; set; }
        public string AssuntoRelacionado { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public string NomeUsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public string NomeUsuarioAtualizacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public int ObterProcessoIDParaVisualizacao(int id)
        {
            return ProcessoAdministrativoRelacionadoID != id ? ProcessoAdministrativoRelacionadoID : ProcessoAdministrativoID;
        }

        public string ObterProtocoloProcessoParaVisualizacao(int id)
        {
            return ProcessoAdministrativoRelacionadoID != id ? NumeroProtocoloRelacionado : NumeroProtocolo;
        }

        public string ObterAssuontoProcessoParaVisualizacao(int id)
        {
            return ProcessoAdministrativoRelacionadoID != id ? AssuntoRelacionado : Assunto;
        }
    }
}