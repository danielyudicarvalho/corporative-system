namespace Domain.Logic.Interfaces.Service.Modules.Autenticacao
{
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using System;
    using Architecture;
    using Entities.Autenticacao;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes.Autenticacao.GovBr;

    public interface IUsuarioService : IBaseService<Usuario>
    {
        Usuario AutenticarApp(string cpf, string senha);
        Usuario Autenticar(string cpf, string senha);
        Usuario NovoUsuarioLeigo(int pessoaID, EOrigemCadastro origemCadastro, UsuarioLogado usuarioLogado);
        Usuario NovoUsuarioPorPerfil(int pessoaID,EPerfil perfil, UsuarioLogado usuarioLogado);
        Usuario ObterParaVisualizar(UsuarioLogado usuarioLogado);
        Usuario InserirConfiguracaoNotificacao(List<UsuarioConfiguracaoNotificacao> configuracoes, UsuarioLogado usuarioLogado);
        Usuario AdicionarHistoricoLogin(UsuarioHistoricoLogin historicoLogin);
        Usuario SolicitarRedefinicaoSenha(string cpf, string ip);
        Usuario AlterarSenha(string senhaAtual, string novoaSenha, UsuarioLogado usuarioLogado);
        Usuario AlterarSenha(string senhaAtual, string novoaSenha, int usuarioID);
        Usuario AlterarSenhaExterno(Guid codigo, string novoaSenha);
        Usuario SalvarAvatar(Anexo anexo, string nomeBanco, UsuarioLogado usuarioLogado);
        Usuario ValidarAcesso(int grupoAcessoPerfilID, UsuarioLogado usuarioLogado);
    }
}