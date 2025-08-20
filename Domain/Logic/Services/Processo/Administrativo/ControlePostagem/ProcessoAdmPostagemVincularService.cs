namespace Domain.Logic.Services.Processo.Administrativo.ControlePostagem
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo;
    using Entities.Processo.Administrativo.Postagem;
    using System;

    public partial class ProcessoAdmPostagemService
    {
        public ProcessoAdmPostagem VincularControlePostagem(int processoAdmInteressadoID, DateTime dataLimite, UsuarioLogado usuarioLogado)
        {
            return VincularNoControlePostagem(processoAdmInteressadoID, dataLimite, usuarioLogado);
        }

        public ProcessoAdmPostagem VincularControlePostagem(int processoAdmInteressadoID, UsuarioLogado usuarioLogado)
        {
            return VincularNoControlePostagem(processoAdmInteressadoID, null, usuarioLogado);
        }

        private ProcessoAdmPostagem VincularNoControlePostagem(int processoAdmInteressadoID, DateTime? dataLimite, UsuarioLogado usuarioLogado)
        {
            var processoAdmInteressado = _processoAdmInteressadoRepository.ObterPorID(processoAdmInteressadoID);
            var processoAdmPostagem = EstadoValidoInteressadoProcessoAdm(processoAdmInteressado);
            if (!processoAdmPostagem.EhValido) return processoAdmPostagem;

            if(dataLimite == null)
                dataLimite = processoAdmInteressado.ProcessoAdministrativo.DataGeracaoProtocolo ?? processoAdmInteressado.ProcessoAdministrativo.DataCadastro;

            return ConfigurarInserirPostagem(processoAdmInteressado, dataLimite.Value, usuarioLogado.UsuarioID);
        }

        private ProcessoAdmPostagem EstadoValidoInteressadoProcessoAdm(ProcessoAdmInteressado processoAdmInteressado)
        {
            var processoAdmPostagem = new ProcessoAdmPostagem();
            if (processoAdmInteressado == null)
            {
                processoAdmPostagem.AdicionarQuebraDeRegra("Não foi possível localizar o interessado!");
                return processoAdmPostagem;
            }

            processoAdmInteressado.Pessoa = processoAdmInteressado.Pessoa ?? _pessoaRepository.ObterPorCpfCnpj(processoAdmInteressado.CpfCnpj);
            processoAdmInteressado.VerificaSeInteressadoEstaCadastradoNoEcrea();
            if (processoAdmInteressado.EhValido) return processoAdmPostagem;

            processoAdmPostagem.EhValido = false;
            processoAdmPostagem.AdicionarMensagens(processoAdmInteressado.ObterMensagens());
            return processoAdmPostagem;
        }
        private ProcessoAdmPostagem ConfigurarInserirPostagem(ProcessoAdmInteressado processoAdmInteressado, DateTime dataLimite, int usuarioID)
        {
            var processoAdmPostagem = new ProcessoAdmPostagem(processoAdmInteressado.ProcessoAdministrativo, processoAdmInteressado.Pessoa, dataLimite, usuarioID);
            processoAdmPostagem.EhValido = _repository.Inserir(processoAdmPostagem);
            processoAdmPostagem.AdicionarMensagem(processoAdmPostagem.EhValido ? $"Controle de postagem vinculado com sucesso para o interessado {processoAdmInteressado.Nome}!" : $"Não foi possível vincular o controle de postagem para o interessado {processoAdmInteressado.Nome}!", processoAdmPostagem.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return processoAdmPostagem;
        }
    }
}