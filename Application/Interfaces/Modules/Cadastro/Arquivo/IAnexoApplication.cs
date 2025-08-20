using System;
using System.Collections.Generic;
using Application.Interfaces.Architecture;
using Application.ViewModel.Cadastro.Arquivo.Anexo.Sumario;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Cadastro.Arquivo;

namespace Application.Interfaces.Modules.Cadastro.Arquivo
{
    public interface IAnexoApplication : IBaseApplication<Anexo>
    {
        List<Anexo> ObterAtivosPorChaveENomeTabela(int chavePrimaria, string nomeClass);
        List<Anexo> ObterAtivosSemArquivoPorChaveENomeTabela(int chavePrimaria, string nomeClass);
        Anexo ObterAtivoPorChaveENomeTabela(int chavePrimaria, string nomeClass);
        Anexo ObterPorArquivoID(Guid arquivoID);
        string ObterAnexoPdfBase64PorArquivoID(Guid arquivoID);
        void Inserir(Anexo anexo, string nomeBanco, UsuarioLogado usuarioLogado);
        void Editar(Anexo anexo, UsuarioLogado usuarioLogado);
        void Cancelar(Guid arquivoID, UsuarioLogado usuarioLogado);
        SumarioAnexoViewModel ObterSumarioPorArquivoID(Guid arquivoID);
        List<SumarioAnexoViewModel> ObterSumarioPorChaveENomeTabela(int chavePrimaria, string nomeClass);
    }
}