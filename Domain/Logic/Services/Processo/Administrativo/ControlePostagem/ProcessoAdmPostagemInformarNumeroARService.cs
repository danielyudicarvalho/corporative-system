namespace Domain.Logic.Services.Processo.Administrativo.ControlePostagem
{
    using Commons.Util;
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.Postagem;
    using Entities.Processo.Administrativo.Postagem;
    using System;
    using static System.DateTime;
    public partial class ProcessoAdmPostagemService
    {
        public ProcessoAdmPostagem InformarNumeroAR(ControlePostagem controlePostagem, UsuarioLogado usuarioLogado)
        {
            return InformarNumeroAR(Now, controlePostagem,EBoleano.NÃO, usuarioLogado);
        }

        public ProcessoAdmPostagem InformarNumeroAR(ControlePostagem controlePostagem, DateTime dataCadastroAR, UsuarioLogado usuarioLogado)
        {
            return InformarNumeroAR(dataCadastroAR, controlePostagem,EBoleano.SIM, usuarioLogado);
        }

        public ProcessoAdmPostagem ObterParaInformarNumeroAR(int processoAdmPostagemID, UsuarioLogado usuarioLogado)
        {
            var postagem = ObterPostagem(processoAdmPostagemID);
            if (!postagem.EhValido) return postagem;

            postagem.VerificaSePodeInformarNumeroDoAR(usuarioLogado);
            return postagem;
        }

        public ProcessoAdmPostagem CancelarNumeroAR(int processoAdmPostagemID, UsuarioLogado usuarioLogado)
        {
            var processoAdmPostagem = ObterPostagem(processoAdmPostagemID);
            if (!processoAdmPostagem.EhValido) return processoAdmPostagem;

            var numeroAR = processoAdmPostagem.UltimoControlePostagem?.NumeroARComMascara;
            processoAdmPostagem.CancelarNumeroAR(usuarioLogado);

            if (!processoAdmPostagem.EhValido) return processoAdmPostagem;

            processoAdmPostagem.EhValido = _repository.Atualizar(processoAdmPostagem);
            processoAdmPostagem.AdicionarMensagem(processoAdmPostagem.EhValido ? $"{numeroAR} cancelado com sucesso!" : $"Não foi possível cancelar o {numeroAR}!", processoAdmPostagem.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return processoAdmPostagem;
        }

        private ProcessoAdmPostagem VerificaSeNumeroARJaFoiUtilizado(ProcessoAdmPostagem processoAdmPostagem, string numeroAR)
        {
            if (!_controlePostagemRepository.NumeroARJaFoiUtilizado(numeroAR)) return processoAdmPostagem;

            processoAdmPostagem.AdicionarQuebraDeRegra($"O Número do AR {numeroAR} já foi utilizado!");
            return processoAdmPostagem;
        }

        private ProcessoAdmPostagem VerificaSeNumeroARJaFoiUtilizado(ProcessoAdmPostagem processoAdmPostagem)
        {
            var controleUtilizado =
                _controlePostagemRepository.ObterUltimoPorNumero(processoAdmPostagem.UltimoControlePostagem.Numero);

            if (controleUtilizado == null) return processoAdmPostagem;

            processoAdmPostagem.UltimoControlePostagem.VerificaSePodeUtilizarOMesmoNumeroDeAR(controleUtilizado);
            
            if(!processoAdmPostagem.UltimoControlePostagem.EhValido)
                processoAdmPostagem.AdicionarQuebrasDeRegra(processoAdmPostagem.UltimoControlePostagem.ObterMensagens());

            return processoAdmPostagem;
        }

        private ProcessoAdmPostagem InformarNumeroAR(DateTime dataCadastroAR, ControlePostagem controlePostagem,EBoleano ehFisico, UsuarioLogado usuarioLogado)
        {
            var postagem = ObterPostagem(controlePostagem?.ProcessoAdmPostagemID ?? 0);
            if (!postagem.EhValido) return postagem;

            if (ehFisico == EBoleano.NÃO)
            {
                postagem = VerificaSeNumeroARJaFoiUtilizado(postagem, controlePostagem.NumeroAR);
                if (!postagem.EhValido) return postagem;
            }

            postagem.InformarNumeroAR(controlePostagem, dataCadastroAR, usuarioLogado);
            if (!postagem.EhValido) return postagem;

            if (_repository.Atualizar(postagem))
                postagem.AdicionarMensagemDeSucesso($"Número do AR: {controlePostagem.NumeroAR} informado com sucesso!");
            else
                postagem.AdicionarQuebraDeRegra("Não foi possível informar o Número do AR!");

            return postagem;
        }
    }
}