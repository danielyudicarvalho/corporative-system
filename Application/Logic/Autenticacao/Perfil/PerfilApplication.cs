namespace Application.Logic.Autenticacao.Perfil
{
    using System.Linq;
    using System.Collections.Generic;
    using Architecture;
    using Application.Interfaces.Modules.Autenticacao.Perfil;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using Application.ViewModel.Autenticacao.Perfil;
    using Domain.Logic.Interfaces.Service.Modules.Autenticacao;
    using global::AutoMapper;

    public class PerfilApplication : BaseApplication<Perfil>, IPerfilApplication
    {
        private readonly IPerfilRepository repository;
        private readonly IPerfilService service;

        public PerfilApplication(IPerfilRepository repository, IPerfilService service)
        {
            this.repository = repository;
            this.service = service;
        }

        public PerfilViewModel ObterPorID(int id)
        {
            Entidade = service.ObterPorID(id);
            var viewModel = Mapper.Map<PerfilViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public PerfilViewModel Inserir(PerfilViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Inserir(Mapper.Map<Perfil>(viewModel), usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public PerfilViewModel Editar(PerfilViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Editar(Mapper.Map<Perfil>(viewModel),usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;

        }

        public PerfilViewModel Cancelar(int id, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Cancelar(id, usuarioLogado);
            var viewModel = Mapper.Map<PerfilViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }


        public IList<Select2> ObterAtivos()
        {
            return repository.ObterAtivos().OrderBy(p=>p.Nome).ToList().Select(x => new Select2(x.PerfilID, x.Nome)).ToList();
        }

        public IList<ResultadoConsultaPerfilViewModel> ObterTodosAtivos()
        {
            return Mapper.Map<List<ResultadoConsultaPerfilViewModel>>(repository.ObterAtivos().OrderBy(p => p.Nome));
        }

        public AssociarPerfilMetodoViewModel ObterParaAssociarMetodos(int perfilID)
        {
            Entidade = service.ObterPorID(perfilID);
            var viewModel = Mapper.Map<AssociarPerfilMetodoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}
