namespace Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Atendimento;
    using ConstantTypes.Cadastro;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    public interface IProfissionalSistemaService : IBaseService<ProfissionalSistema>
    {
        string ObterCpf(int profissionalSistemaID);
        ProfissionalSistema ObterPorID(int profissionalSistemaID);
        ProfissionalSistema InativarProfissionalPelaManutencao(int profissionalSistemaID, EMotivoSituacaoProfissionalSistema motivoSituacao, UsuarioLogado usuarioLogado);
        ProfissionalSistema InformarRNP(int profissionalSistemaID, string rnp, UsuarioLogado usuarioLogado);
        ProfissionalSistema ObterProfissionalValidoParaEmissaoDeReceitaPorNumeroDeRegistro(EUF ufRegistro, string numeroRegistro);
        ProfissionalSistema ObterProfissionalValidoParaEmissaoDeReceitaPorCpf(string cpf);
        ProfissionalSistema ObterProfissionalValidoParaEmissaoDeReceitaPorID(int profissionalID);
        ProfissionalSistema ObterProfissionalValidoParaEmissaoDeCertidao(string cpf);
        ProfissionalSistema ObterProfissionalValidoParaEmissaoDeCertidao(int profissionalSistemaID, ETipoCertidaoPF tipoCertidaoPF);
        ProfissionalSistema AdicionarAnotacaoCurso(ProfissionalSistemaAnotacaoCurso anotacaoCursoTela, UsuarioLogado usuarioLogado);
        ProfissionalSistema ObterProfissionalValidoParaCadastroConselheiro(string cpf);
        ProfissionalSistema CancelarAnotacaoCurso(int profissionalSistemaID, int profissionalSistemaAnotacaoCursoID, UsuarioLogado usuarioLogado);
        ProfissionalSistema AtualizarVistoTransmitidoAoConfea(int profissionalSistemaID, UsuarioLogado usuarioLogado);
        ProfissionalSistema AdicionarLogTransmissaoVistoAoConfea(int profissionalSistemaID, string mensagem, UsuarioLogado usuarioLogado);
        ProfissionalSistema InserirAutorizacaoAnalistaTecnico(int profissionalID, ETipoAutorizacaoAnalistaTecnico autorizacao, UsuarioLogado usuarioLogado);
        ProfissionalSistema FinalizarAutorizacaoAnalistaTecnico(int profissionalID, int profissionalSistemaAnalistaTecnicoID, UsuarioLogado usuarioLogado);
    }
}