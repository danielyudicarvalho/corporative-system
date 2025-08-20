namespace Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using System.Collections.Generic;

    public interface ISumarioAnexoService : IBaseService<SumarioAnexo>
    {
        SumarioAnexo Inserir(Entities.Cadastro.Arquivo.Anexo anexo, UsuarioLogado usuarioLogado);
        SumarioAnexo Inserir(List<Entities.Cadastro.Arquivo.Anexo> anexos, UsuarioLogado usuarioLogado);
        void Editar(SumarioAnexo sumarioAnexo, UsuarioLogado usuarioLogado);
        SumarioAnexo Cancelar(int anexoID, UsuarioLogado usuarioLogado);
    }
}