namespace Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using System.Collections.Generic;
    using Domain.Logic.Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    public interface IProfissionalSistemaSituacaoConfeaService :IBaseService<ProfissionalSistema>
    {
        ProfissionalSistema Inserir(int profissionalPessoaID, List<ProfissionalSistemaSituacaoConfea> situacoesConfea, UsuarioLogado usuarioLogado);

        ProfissionalSistema InserirLogTransmissao(ProfissionalSistemaSituacaoConfeaLogTransmissao logTransmissao,UsuarioLogado usuarioLogado);
    }
}
