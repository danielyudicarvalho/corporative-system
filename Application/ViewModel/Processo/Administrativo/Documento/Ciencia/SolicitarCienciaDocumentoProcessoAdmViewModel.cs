namespace Application.ViewModel.Processo.Administrativo.Documento.Ciencia
{
    using Administracao;
    using Base;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Interfaces.Modules.Administracao.Area;
    using Interfaces.Modules.Autenticacao;
    using Interfaces.Modules.Processo.Administrativo;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    public class SolicitarCienciaDocumentoProcessoAdmViewModel : BaseViewModel
    {
        public SolicitarCienciaDocumentoProcessoAdmViewModel()
        {
            UsuariosSolicitarCiencia = new List<int>();
            AreasSolicitarCiencia = new List<int>();
            Areas = new List<AreaViewModel>();
            Usuarios = new List<UsuarioSolicitarCienciaViewModel>();
        }

        public int ProcessoAdministrativoID { get; set; }
        public int ProcessoAdmDocumentoID { get; set; }
        public string Titulo { get; set; }
        public bool FoiSolicitadoParaTodosOsUsuarios { get; set; }
        public bool FoiSolicitadoParaTodasAsAreas { get; set; }
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Todas as Áreas?")]
        public bool TodasAsAreas { get; set; }

        [Display(Name = "Todos os Usuários?")]
        public bool TodosOsUsuarios { get; set; }

        [Display(Name = "Usuários?")]
        public List<int> UsuariosSolicitarCiencia { get; set; }
        public List<UsuarioSolicitarCienciaViewModel> Usuarios { get; set; }

        [Display(Name = "Áreas?")]
        public List<int> AreasSolicitarCiencia { get; set; }
        public List<AreaViewModel> Areas { get; set; }

        [Display(Name = "Área:")]
        public int? AreaUsuarioID { get; set; }

        [Display(Name = "Usuário:")]
        public int? UsuarioID { get; set; }

        public void ConfigurarViewModel(ICienciaDocumentoProcessoAdministrativoApplication cienciaDocumentoProcessoAdministrativoApp, IAreaApplication areaApp, IUsuarioApplication usuarioApp, IProcessoAdministrativoApplication processoAdministrativoApp)
        {
            var documento = cienciaDocumentoProcessoAdministrativoApp.ValidarParaSolicitarCiencia(ProcessoAdmDocumentoID, UsuarioLogado);
            Areas = areaApp.ObterAreasAtivasQueContenhamPessoaAreaValidaComUsuarioAtivo();
            Usuarios = usuarioApp.ObterUsuariosLotadosEmAreasAtivasParaSolicitarCiencia();

            if (!documento.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(documento.ObterMensagens());
            }
            else
            {
                Titulo = documento.Titulo;
                NumeroProtocoloFormatado = documento.NumeroProtocoloFormatado;
            }

            Areas = Areas.Where(a => documento.CienciasComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO).All(c => c.AreaNotificadaID != a.AreaID)).ToList();
            Usuarios = Usuarios.Where(u => documento.CienciasComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO).All(c => c.UsuarioNotificadoID != u.UsuarioID)).ToList();
            FoiSolicitadoParaTodasAsAreas = documento.CienciasComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO).Any(c => c.AreaNotificadaID.HasValue) && !Areas.Any();
            FoiSolicitadoParaTodosOsUsuarios = documento.CienciasComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO).Any(c => c.UsuarioNotificadoID.HasValue) && !Usuarios.Any();

            if (FoiSolicitadoParaTodasAsAreas && FoiSolicitadoParaTodosOsUsuarios)
            {
                EhValido = false;
                AdicionarMensagem("A ciência já foi solicitada para todas as áreas e usuários!", ETipoMensagem.INFORMATIVO);
                return;
            }

            if (FoiSolicitadoParaTodasAsAreas)
                AdicionarMensagem("A ciência já foi solicitada para todas as áreas!", ETipoMensagem.INFORMATIVO);

            if (FoiSolicitadoParaTodosOsUsuarios)
                AdicionarMensagem("A ciência já foi solicitada para todos os usuários!", ETipoMensagem.INFORMATIVO);
        }
    }
}