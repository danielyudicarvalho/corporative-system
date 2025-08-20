namespace Application.ViewModel.Processo.Administrativo.Manutencao.Documento
{
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using NivelAcesso;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Processo.Administrativo.Documento;

    public class ResultadoConsultaConsultaDocumentoPorMetadadoViewModel
    {
        public int ProcessoAdmDocumentoID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string Titulo { get; set; }
        public Guid? ArquivoID { get; set; }
        public ENivelAcessoProcessoAdministrativo NivelAcessoValorID { get; set; }
        public List<ProcessoAdmNivelAcessoViewModel> NivelAcessosAtivos { get; set; } = new List<ProcessoAdmNivelAcessoViewModel>();

        public List<ProcessoAdmDocumentoMetadadoViewModel> Metadados { get; set; } = new List<ProcessoAdmDocumentoMetadadoViewModel>();

        public bool PodeSerVisualizado(int usuarioID)
        {
            if (NivelAcessoValorID != 0 && NivelAcessoValorID != ENivelAcessoProcessoAdministrativo.Restrito) return true;

            return NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Restrito && NivelAcessosAtivos.Any(na => na.UsuarioID == usuarioID);
        }
    }
}