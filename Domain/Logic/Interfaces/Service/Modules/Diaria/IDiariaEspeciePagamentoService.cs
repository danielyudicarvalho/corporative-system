namespace Domain.Logic.Interfaces.Service.Modules.Diaria
{
    using System.Collections.Generic;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.EspeciePagamento;
    using Architecture;
    public interface IDiariaEspeciePagamentoService : IBaseService<DiariaEspeciePagamento>
    {
        DiariaEspeciePagamento Inserir(DiariaEspeciePagamento especiePagamento, List<int> ufs, UsuarioLogado usuarioLogado);

        DiariaEspeciePagamento Ativar (int id, UsuarioLogado usuarioLogado);

        DiariaEspeciePagamento Cancelar(int id, UsuarioLogado usuarioLogado);
    }
}
