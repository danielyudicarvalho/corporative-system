using System.Collections.Generic;
using Application.Interfaces.Architecture;
using Application.ViewModel.Processo.Administrativo.Classificacao;
using Domain.Logic.Entities;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Processo.Administrativo.Classificacao;

namespace Application.Interfaces.Modules.Processo.Administrativo.Classificacao
{
    public interface IClassificacaoProcessoAdmApplication : IBaseApplication<ClassificacaoProcessoAdm>
    {
        NovaClassificacaoProcessoAdmViewModel Nova(NovaClassificacaoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado);
        List<ClassificacaoProcessoAdmViewModel> ObterClassificacoesPorServicoID(int servicoID);

        List<Select2> ObterClassificacoesPorServicoIDSelect2(int servicoID);
    }
}
