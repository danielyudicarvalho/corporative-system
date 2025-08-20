namespace Application.ViewModel.Home
{
    using Cadastro.Noticia;
    using Domain.Logic.Entities.Autenticacao;
    using GestaoDocumento;
    using System.Collections.Generic;
    using Cadastro.Pessoa.Fisica;
    using Application.ViewModel.Cadastro.ProfissionalSistema.Visualizar.Home;
    using Application.ViewModel.Cadastro.EmpresaSistema.Visualizar.Home;
    public class HomeViewModel
    {
        public UsuarioLogado UsuarioLogado { get; set; }
        public List<AniversarianteViewModel> Aniversariantes { get; set; } = new List<AniversarianteViewModel>();
        public int PessoaID => UsuarioLogado.EhEmpresaSistema ? UsuarioLogado.PessoaJuridicaID ?? 0 : UsuarioLogado.PessoaID;
        public bool PodeRealizarOpcaoRenovacaoTerco { get; set; }
        public bool PodeRealizarOpcaoLocalVotacao { get; set; }
        public ConsultaNoticiaViewModel NoticiaViewModel { get; set; }
        public VisualizarProfissionalSistemaHomeViewModel Profissional { get; set; }
        public VisualizarEmpresaSistemaHomeViewModel Empresa { get; set; }
        public List<ProcedimentoOuManualAcessoRapidoViewModel> ProcedimentosOuManuais { get; set; } = new List<ProcedimentoOuManualAcessoRapidoViewModel>();
    }
}