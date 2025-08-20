namespace Domain.Logic.Services.Receiturario.Credenciamento
{
    using Commons.Util;
    using ConstantTypes.Cadastro;
    using Entities.Autenticacao;
    using Entities.Receituario.Credenciamento;

    public partial class ReceitaAgroCredenciamentoService
    {
        public ReceitaAgroCredenciamento DesvincularProfissional(int receitaAgroCredenciamentoID, int receitaAgroCredenciamentoProfissionalID, UsuarioLogado usuarioLogado)
        {
            var receitaAgroCredenciamento = ObterPorID(receitaAgroCredenciamentoID);
            if (!receitaAgroCredenciamento.EhValido) return receitaAgroCredenciamento;

            receitaAgroCredenciamento.VerificaSePodeDesvincularProfissional(receitaAgroCredenciamentoProfissionalID, usuarioLogado);
            if (!receitaAgroCredenciamento.EhValido) return receitaAgroCredenciamento;

            var receitaAgroCredenciamentoProfissional = receitaAgroCredenciamento.ObterProfissionalPorID(receitaAgroCredenciamentoProfissionalID);
            receitaAgroCredenciamentoProfissional.Desvincular(usuarioLogado.UsuarioID);
            receitaAgroCredenciamento.EhValido = _repository.Atualizar(receitaAgroCredenciamento);

            if (receitaAgroCredenciamento.EhValido) EnviarEmailDesvincularVincularProfissional(receitaAgroCredenciamentoProfissional, ETipoMensagemPadrao.Desvincular_Profissional_Transmitir_RA);

            receitaAgroCredenciamento.AdicionarMensagem(receitaAgroCredenciamento.EhValido ? $"Profissional {receitaAgroCredenciamentoProfissional.ProfissionalSistema.Nome} desvinculado com sucesso!" : $"Não foi possível desvincular o profissional {receitaAgroCredenciamentoProfissional.ProfissionalSistema.Nome}!", receitaAgroCredenciamento.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return receitaAgroCredenciamento;
        }

        public ReceitaAgroCredenciamento VincularProfissional(ReceitaAgroCredenciamentoProfissional receitaAgroCredenciamentoProfissional, UsuarioLogado usuarioLogado)
        {
            var receitaAgroCredenciamento = ObterPorID(receitaAgroCredenciamentoProfissional.ReceitaAgroCredenciamentoID);
            if (!receitaAgroCredenciamento.EhValido) return receitaAgroCredenciamento;

            receitaAgroCredenciamentoProfissional.ProfissionalSistema = _profissionalSistemaRepository.ObterPorID(receitaAgroCredenciamentoProfissional.ProfissionalSistemaID);
            receitaAgroCredenciamento.VerificaSePodeVincularProfissional(receitaAgroCredenciamentoProfissional, usuarioLogado);
            if (!receitaAgroCredenciamento.EhValido) return receitaAgroCredenciamento;

            receitaAgroCredenciamento.VincularProfissional(receitaAgroCredenciamentoProfissional, usuarioLogado.UsuarioID);
            if (!receitaAgroCredenciamento.EhValido) return receitaAgroCredenciamento;

            receitaAgroCredenciamento.EhValido = _repository.Atualizar(receitaAgroCredenciamento);

            if (receitaAgroCredenciamento.EhValido) EnviarEmailDesvincularVincularProfissional(receitaAgroCredenciamentoProfissional, ETipoMensagemPadrao.Vincular_Profissional_Transmitir_RA);
            receitaAgroCredenciamento.AdicionarMensagem(receitaAgroCredenciamento.EhValido ? $"Profissional {receitaAgroCredenciamentoProfissional.ProfissionalSistema.Nome} vinculado com sucesso!" : $"Não foi possível vincular o profissional {receitaAgroCredenciamentoProfissional.ProfissionalSistema.Nome}!", receitaAgroCredenciamento.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return receitaAgroCredenciamento;
        }

        private void EnviarEmailDesvincularVincularProfissional( ReceitaAgroCredenciamentoProfissional receitaAgroCredenciamentoProfissional, ETipoMensagemPadrao tipoMensagemPadrao)
        {
            var argumentos = new[]
            {
                receitaAgroCredenciamentoProfissional.ProfissionalSistema.Nome,
                receitaAgroCredenciamentoProfissional.ReceitaAgroCredenciamento.UsuarioWbs.Pessoa.Nome
            };
            _enviarEmail.EnviarEmailNotificador(receitaAgroCredenciamentoProfissional.ProfissionalSistema.Email, tipoMensagemPadrao, argumentos);
            receitaAgroCredenciamentoProfissional.ReceitaAgroCredenciamento.AdicionarMensagens(_enviarEmail.ObterMensagens());
        }
    }
}