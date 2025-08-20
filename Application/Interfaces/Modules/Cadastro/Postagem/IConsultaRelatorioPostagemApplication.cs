namespace Application.Interfaces.Modules.Cadastro.Postagem
{
    using System.Collections.Generic;
    using Architecture;
    using Domain.Architecture;
    using ViewModel.Cadastro.Postagem;
    public interface IConsultaRelatorioPostagemApplication: IBasePaginacaoApplication<ConsultaRelatorioPostagemViewModel>
    {
        EmissorDeRelatorio EmitirRelatorio(int relatorioPostagemID);
        EmissorDeRelatorio EmitirRelatorioAR(int relatorioPostagemID, string enderecoAplicacao);
        IList<int> ObterAutosIDs(int relatorioPostagemID);
    }
}