namespace Domain.Logic.Services.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;

    public partial class ProfissionalSistemaService
    {
        public ProfissionalSistema AdicionarAnotacaoCurso(ProfissionalSistemaAnotacaoCurso anotacaoCursoTela, UsuarioLogado usuarioLogado)
        {
            var profissionalSistema = ObterPorIDValidando(anotacaoCursoTela.ProfissionalSistemaID);
            if (!profissionalSistema.EhValido) return profissionalSistema;

            profissionalSistema.AdicionarAnotacaoCurso(anotacaoCursoTela, usuarioLogado.UsuarioID);
            if (!profissionalSistema.EhValido) return profissionalSistema;

            profissionalSistema.EhValido = _repository.Atualizar(profissionalSistema);
            profissionalSistema.AdicionarMensagem(profissionalSistema.EhValido ? "Anotação de curso adicionada com sucesso!" : "Não foi possível adicionar a anotação de curso!", profissionalSistema.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return profissionalSistema;
        }

        public ProfissionalSistema CancelarAnotacaoCurso(int profissionalSistemaID, int profissionalSistemaAnotacaoCursoID, UsuarioLogado usuarioLogado)
        {
            var profissionalSistema = ObterPorIDValidando(profissionalSistemaID);
            if (!profissionalSistema.EhValido) return profissionalSistema;

            profissionalSistema.CancelarAnotacaoCurso(profissionalSistemaAnotacaoCursoID, usuarioLogado.UsuarioID);
            if (!profissionalSistema.EhValido) return profissionalSistema;

            profissionalSistema.EhValido = _repository.Atualizar(profissionalSistema);
            profissionalSistema.AdicionarMensagem(profissionalSistema.EhValido ? "Anotação de curso cancelada com sucesso!" : "Não foi possível cancelar a anotação de curso!", profissionalSistema.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return profissionalSistema;
        }
    }
}