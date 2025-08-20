namespace Domain.Logic.Services.Postagem
{
    using Commons.Util;
    using ConstantTypes.Cadastro;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.Cadastro.Postagem;
    using Entities.Postagem;
    using System.Linq;
    using System.Transactions;

    public partial class ControlePostagemService
    {
        public ControlePostagem ReceberARSemAnexo(ReceberAR receberAR, UsuarioLogado usuarioLogado)
        {
            return ReceberAR(receberAR, false, string.Empty, usuarioLogado);
        }

        public ControlePostagem ReceberAR(ReceberAR receberAR, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            return ReceberAR(receberAR, true, nomeDoBancoArquivoAtivo, usuarioLogado);
        }

        public ControlePostagem InformarDevolucaoARRecebido(ReceberAR devolucaoRecebimentoAR, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var controlePostagem = ObterPorID(devolucaoRecebimentoAR.ControlePostagemID);
            if (!controlePostagem.EhValido) return controlePostagem;

            var motivoDevolucao = _motivoDevolucaoArRepository.ObterPorID((int)EMotivoDevolucaoAR.Devolvido_após_recebimento_do_AR);
            controlePostagem.InformarDevolucaoARRecebido(devolucaoRecebimentoAR, motivoDevolucao, usuarioLogado.UsuarioID);
            if (!controlePostagem.EhValido) return controlePostagem;

            using (var ts = new TransactionScope())
            {
                controlePostagem = SalvarAnexosReceberAR(controlePostagem, devolucaoRecebimentoAR.Anexo, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!controlePostagem.EhValido) return controlePostagem;

                controlePostagem.EhValido = _repository.Atualizar(controlePostagem);
                if (controlePostagem.EhValido) ts.Complete();
            }

            controlePostagem.AdicionarMensagem(controlePostagem.EhValido ? "Devolução do AR recebido realizada com sucesso!" : "Não foi possível informar a devolução do AR recebido!", controlePostagem.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return controlePostagem;
        }

        private ControlePostagem SalvarAnexosReceberAR(ControlePostagem controlePostagem, Anexo anexo, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            anexo.PreencherCamposNomeChavePrimariaTabela(typeof(ControlePostagem).FullName, controlePostagem.ControlePostagemID);
            _anexoService.Inserir(anexo, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (anexo.EhValido) return controlePostagem;

            controlePostagem.EhValido = false;
            controlePostagem.AdicionarMensagens(anexo.ObterMensagens());
            return controlePostagem;
        }
        private ControlePostagem VerificaSeInformouAnexoQuandoForExigido(ReceberAR receberAR, ControlePostagem controlePostagem)
        {
            if (receberAR.RecebeuAR && receberAR.InformouAnexo()) return controlePostagem;

            if (receberAR.InformouAnexo() && receberAR.MotivosDevolucao.Any() && receberAR.MotivoNaoPermiteAnexo())
                controlePostagem.AdicionarQuebraDeRegra($"Não é permitido informar anexo do AR quando o motivo da devolução for ({ EMotivoDevolucaoAR.AR_não_devolvido_pelos_correios.Descricao()})!");

            if (!receberAR.InformouAnexo() && receberAR.RecebeuAR || !receberAR.InformouAnexo() && receberAR.MotivosDevolucao.Any() && receberAR.MotivoExigeAnexo())
                controlePostagem.AdicionarQuebraDeRegra("Informe o anexo do AR recebido dos correios!");

            return controlePostagem;
        }
        private ControlePostagem ReceberAR(ReceberAR receberAR, bool validarAnexo, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var controlePostagem = ObterPorID(receberAR.ControlePostagemID);
            if (!controlePostagem.EhValido) return controlePostagem;

            if (validarAnexo)
            {
                controlePostagem = VerificaSeInformouAnexoQuandoForExigido(receberAR, controlePostagem);
                if (!controlePostagem.EhValido) return controlePostagem;
            }

            if (receberAR.InformouAnexo())
            {
                controlePostagem = ReceberARComAnexo(controlePostagem, receberAR, nomeDoBancoArquivoAtivo, usuarioLogado);
                return controlePostagem;
            }

            controlePostagem = ReceberAROuSuaDevolucao(controlePostagem, receberAR, usuarioLogado.UsuarioID);
            return controlePostagem;
        }
        private ControlePostagem ReceberARComAnexo(ControlePostagem controlePostagem, ReceberAR receberAR, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            using (var transacao = new TransactionScope())
            {
                if (receberAR.RecebeuAR && receberAR.InformouAnexo())
                {
                    controlePostagem = SalvarAnexosReceberAR(controlePostagem, receberAR.Anexo, nomeDoBancoArquivoAtivo, usuarioLogado);
                    if (!controlePostagem.EhValido) return controlePostagem;
                }

                controlePostagem = ReceberAROuSuaDevolucao(controlePostagem, receberAR, usuarioLogado.UsuarioID);
                if (!controlePostagem.EhValido) return controlePostagem;

                transacao.Complete();
            }

            return controlePostagem;
        }
        private ControlePostagem ReceberAROuSuaDevolucao(ControlePostagem controlePostagem, ReceberAR receberAR, int usuarioID)
        {
            if (!receberAR.RecebeuAR)
            {
                controlePostagem = ConfigurarEValidarMotivosDevolucao(receberAR, controlePostagem);
                if (!controlePostagem.EhValido) return controlePostagem;
            }

            controlePostagem.ReceberAROuSuaDevolucao(receberAR, usuarioID);
            if (!controlePostagem.EhValido) return controlePostagem;

            controlePostagem.EhValido = _repository.Atualizar(controlePostagem);
            controlePostagem.AdicionarMensagem(controlePostagem.EhValido ? "AR recebido com sucesso!" : "Erro ao receber o AR!", controlePostagem.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return controlePostagem;
        }
        private ControlePostagem ConfigurarEValidarMotivosDevolucao(ReceberAR receberAR, ControlePostagem controlePostagem)
        {
            foreach (var motivoID in receberAR.MotivosDevolucao)
            {
                var motivo = _motivoDevolucaoArRepository.ObterPorID(motivoID);

                controlePostagem.AdicionarMotivoDevolucao(motivo);
                if (!controlePostagem.EhValido) break;
            }

            return controlePostagem;
        }
    }
}