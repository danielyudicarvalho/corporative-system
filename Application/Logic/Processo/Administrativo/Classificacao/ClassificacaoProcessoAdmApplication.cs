using System.Collections.Generic;
using System.Linq;
using Application.Architecture;
using Application.Interfaces.Modules.Processo.Administrativo.Classificacao;
using Application.ViewModel.Processo.Administrativo.Classificacao;
using AutoMapper;
using Domain.Logic.Entities;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Processo.Administrativo.Classificacao;
using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo.Classificacao;
using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo.Classificacao;

namespace Application.Logic.Processo.Administrativo.Classificacao
{
    public class ClassificacaoProcessoAdmApplication : BaseApplication<ClassificacaoProcessoAdm>, IClassificacaoProcessoAdmApplication
    {
        private readonly IClassificacaoProcessoAdmRepository repository;
        private readonly IClassificacaoProcessoAdmService service;

        public ClassificacaoProcessoAdmApplication(IClassificacaoProcessoAdmRepository repository, IClassificacaoProcessoAdmService service)
        {
            this.repository = repository;
            this.service = service;
        }

        public NovaClassificacaoProcessoAdmViewModel Nova(NovaClassificacaoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Nova(Mapper.Map<ClassificacaoProcessoAdm>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());

            return viewModel;
        }

        public List<ClassificacaoProcessoAdmViewModel> ObterClassificacoesPorServicoID(int servicoID)
        {
            return Mapper.Map<List<ClassificacaoProcessoAdmViewModel>>(repository.ObterClassificacoesPorServicoID(servicoID));
        }

        public List<Select2> ObterClassificacoesPorServicoIDSelect2(int servicoID)
        {
            return repository.ObterClassificacoesPorServicoID(servicoID)
                .Select(x => new Select2 {id = x.ClassificacaoProcessoAdmID.ToString(), text = x.Descricao}).ToList();
        }
    }
}
