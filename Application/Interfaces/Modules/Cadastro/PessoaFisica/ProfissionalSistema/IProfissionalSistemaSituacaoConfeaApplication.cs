namespace Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System.Collections.Generic;
    using ViewModel.Cadastro.ProfissionalSistema.Confea;

    public interface IProfissionalSistemaSituacaoConfeaApplication : IBaseApplication<ProfissionalSistema>
    {
        List<ProfissionalTransmissaoConfeaViewModel> ObterParaTransmissaoPorSituacaoEMotivo(ESituacaoProfissionalSistema situacao, EMotivoSituacaoProfissionalSistema? motivoSituacaoProfissional);
        void Inserir(int profissionalPessoaID, List<ProfissionalSistemaSituacaoConfeaViewModel> situacoesConfea, UsuarioLogado usuarioLogado);
        void InserirLogTransmissao(SituacaoConfeaLogTransmissaoViewModel logTransmissao, UsuarioLogado usuarioLogado);
        ProfissionalTransmissaoConfeaViewModel ObterPorID(int profissionalSistemaID);
    }
}