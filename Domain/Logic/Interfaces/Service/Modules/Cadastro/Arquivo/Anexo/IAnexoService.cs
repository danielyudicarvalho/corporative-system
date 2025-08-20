namespace Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using System;
    using System.Collections.Generic;

    public interface IAnexoService : IBaseService<Anexo>
    {
        void Inserir(Anexo anexo, string nomeBanco, UsuarioLogado usuarioLogado);
        Anexo Inserir(List<Anexo> anexos, string nomeBanco, string nomeTabela, int chavePrimariaTabela, UsuarioLogado usuarioLogado);
        Anexo Inserir(List<Anexo> anexos, string nomeBanco, UsuarioLogado usuarioLogado);
        void Editar(Anexo anexo, UsuarioLogado usuarioLogado);
        Anexo Cancelar(Guid arquivoID, UsuarioLogado usuarioLogado);
        Anexo Cancelar(int chavePrimaria, string nomeClass, UsuarioLogado usuarioLogado);
        List<Anexo> ObterAtivosPorChaveENomeTabela(int chavePrimaria, string nomeClass);
        List<Anexo> ObterAtivosSemArquivoPorChaveENomeTabela(int chavePrimaria, string nomeClass);
        Anexo ObterAtivoPorChaveENomeTabela(int chavePrimaria, string nomeClass);
        Anexo ObterPorArquivoID(Guid arquivoID);
        string ObterAnexoPdfBase64PorArquivoID(Guid arquivoID);
    }
}