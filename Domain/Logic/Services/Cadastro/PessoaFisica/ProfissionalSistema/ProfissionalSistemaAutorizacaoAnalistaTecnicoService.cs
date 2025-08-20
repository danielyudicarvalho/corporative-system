namespace Domain.Logic.Services.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    public partial class ProfissionalSistemaService
    {
        public ProfissionalSistema InserirAutorizacaoAnalistaTecnico(int profissionalID, ETipoAutorizacaoAnalistaTecnico autorizacao, UsuarioLogado usuarioLogado)
        {
            var profissional = ObterPorIDValidando(profissionalID);

            if (!profissional.EhValido) return profissional;

            profissional.AdicionarAutorizacao(autorizacao, usuarioLogado.UsuarioID);

            if (!profissional.EhValido) return profissional;

            if (_repository.Atualizar(profissional))
                profissional.AdicionarMensagemDeSucesso($"Autorização {autorizacao.Descricao()} foi concedida com sucesso!");
            else
                profissional.AdicionarQuebraDeRegra($"Não foi possível conceder a autorização {autorizacao.Descricao()}!");

            return profissional;
        }

        public ProfissionalSistema FinalizarAutorizacaoAnalistaTecnico(int profissionalID, int profissionalSistemaAnalistaTecnicoID, UsuarioLogado usuarioLogado)
        {
            var profissional = ObterPorIDValidando(profissionalID);

            if (!profissional.EhValido) return profissional;

            profissional.FinalizarAutorizacao(profissionalSistemaAnalistaTecnicoID, usuarioLogado.UsuarioID);

            if (!profissional.EhValido) return profissional;

            if (_repository.Atualizar(profissional))
                profissional.AdicionarMensagemDeSucesso("Autorização foi finalizada com sucesso!");
            else
                profissional.AdicionarQuebraDeRegra($"Não foi possível finalizar a autorização!");

            return profissional;
        }
    }
}
