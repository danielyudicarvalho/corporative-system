namespace Application.ViewModel.Processo.Administrativo
{
    using Autenticacao.Usuario;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using System;
    using System.Linq;

    public class ProcessoAdmMonitorViewModel
    {
        public int ProcessoAdmMonitorID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public int UsuarioID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public UsuarioViewModel Usuario { get; set; }

        public bool PodeSerExcluido { get; set; }
        public bool UsuarioLogadoPodeExcluirMonitor(UsuarioLogado usuarioLogado, int areaAtualID) => PodeSerExcluido && (usuarioLogado.PessoaAreas.Any(pa => pa.AreaID == areaAtualID) || usuarioLogado.UsuarioID == UsuarioID);
    }
}