namespace Application.Logic.Autenticacao
{
    using System.Collections.Generic;
    using System.Linq;
    using Domain.Logic.Entities;
    using Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Service.Modules.Autenticacao;
    using global::AutoMapper;
    using Interfaces.Modules.Autenticacao;
    using ViewModel.Autenticacao.Metodo;

    public class MetodoApplication : BaseApplication<Metodo>, IMetodoApplication
    {
        private readonly IMetodoService _service;
        private readonly IMetodoRepository repository;

        public MetodoApplication(IMetodoService service, IMetodoRepository repository)
        {
            _service = service;
            this.repository = repository;
        }

        public AtribuirAliasMetodoViewModel AtribuirAlias(AtribuirAliasMetodoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AtribuirAlias(Mapper.Map<Metodo>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public IList<Select2> ObterPorPerfilID(int perfilID)
        {
            return repository.ObterPorPerfilID(perfilID).ToList()
                .Select(m => new Select2(m.MetodoID, m.ControleComNomeApresentacao())).OrderBy(a=>a.text).ToList();
        }
    }
}