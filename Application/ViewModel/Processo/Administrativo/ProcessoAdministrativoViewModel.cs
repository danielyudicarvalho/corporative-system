namespace Application.ViewModel.Processo.Administrativo
{
    using Documento;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using NivelAcesso;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class ProcessoAdministrativoViewModel
    {
        public ProcessoAdministrativoViewModel()
        {
            NivelAcessos = new List<ProcessoAdmNivelAcessoViewModel>();
            Interessados = new List<ProcessoAdmInteressadoViewModel>();
            Documentos = new List<ProcessoAdmDocumentoViewModel>();
        }

        public int ProcessoAdministrativoID { get; set; }
        public string NumeroProtocolo { get; set; }
        public DateTime? DataGeracaoProtocolo { get; set; }
        public long? ProtocoloID { get; set; }
        public string Assunto { get; set; }
        public string AreaInteressadaDescricao { get; set; }
        public int AreaInteressadaID { get; set; }
        public int AreaAtualID { get; set; }
        public int AreaOrigemID { get; set; }
        public ESituacaoProcessoAdministrativo SituacaoValorID { get; set; }
        public ENivelAcessoProcessoAdministrativo NivelAcessoValorID { get; set; }
        public int ServicoID { get; set; }
        public int? UsuarioRecebimentoAtualID { get; set; }
        public int? UsuarioAtribuicaoID { get; set; }
        public int? ProcessoMotivoID { get; set; }
        public EAcaoProcessoAdministrativo UltimaAcaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public ENaturezaProcessoAdministrativo NaturezaProcesso { get; set; }

        public List<ProcessoAdmNivelAcessoViewModel> NivelAcessos { get; set; }
        public List<ProcessoAdmInteressadoViewModel> Interessados { get; set; }
        public List<ProcessoAdmDocumentoViewModel> Documentos { get; set; }

        public List<ProcessoAdmInteressadoViewModel> InteressadosComSituacao(ESituacao situacao) => Interessados.Where(x => x.SituacaoValorID == situacao).ToList();
    }
}