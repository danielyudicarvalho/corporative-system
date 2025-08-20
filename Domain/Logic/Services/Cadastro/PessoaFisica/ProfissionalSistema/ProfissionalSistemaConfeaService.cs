namespace Domain.Logic.Services.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;

    public partial class ProfissionalSistemaService
    {
        public ProfissionalSistema InformarRNP(int profissionalSistemaID, string rnp, UsuarioLogado usuarioLogado)
        {
            var profissional = ObterPorIDValidando(profissionalSistemaID);
            if (!profissional.EhValido) return profissional;

            profissional.InformarRNP(rnp, usuarioLogado.UsuarioID);
            if (!profissional.EhValido) return profissional;

            if (_repository.Atualizar(profissional))
                profissional.AdicionarMensagemDeSucesso($"RNP: {profissional.RegistroNacionalProfissional} cadastrado com sucesso  para o profissional {profissional.Nome}!");
            else
                profissional.AdicionarQuebraDeRegra($"Não foi possível cadastrar o RNP: {rnp} para o profissional {profissional.Nome}!");

            return profissional;
        }

        public ProfissionalSistema AtualizarVistoTransmitidoAoConfea(int profissionalSistemaID, UsuarioLogado usuarioLogado)
        {
            var profissional = ObterPorIDValidando(profissionalSistemaID);
            if (!profissional.EhValido) return profissional;

            profissional.AtualizarVistoTransmitidoAoConfea(usuarioLogado.UsuarioID);
            if (!profissional.EhValido) return profissional;

            if (_repository.Atualizar(profissional))
                profissional.AdicionarMensagemDeSucesso($"Transmissão do visto do profissional {profissional.Nome} realizada com sucesso!");
            else
                profissional.AdicionarQuebraDeRegra($"Não foi possível realizar a transmissão do visto do profissional {profissional.Nome}!");

            return profissional;
        }

        public ProfissionalSistema AdicionarLogTransmissaoVistoAoConfea(int profissionalSistemaID, string mensagem, UsuarioLogado usuarioLogado)
        {
            var profissional = ObterPorIDValidando(profissionalSistemaID);
            if (!profissional.EhValido) return profissional;

            profissional.AdicionarLogTransmissaoVistoAoConfea(mensagem, usuarioLogado.UsuarioID);
            if (!profissional.EhValido) return profissional;

            if (_repository.Atualizar(profissional))
                profissional.AdicionarMensagemDeSucesso($"Log de transmissão do visto do profissional {profissional.Nome} adicionado com sucesso!");
            else
                profissional.AdicionarQuebraDeRegra($"Não foi possível adicionar o log da transmissão do visto do profissional {profissional.Nome}!");

            return profissional;
        }
    }
}