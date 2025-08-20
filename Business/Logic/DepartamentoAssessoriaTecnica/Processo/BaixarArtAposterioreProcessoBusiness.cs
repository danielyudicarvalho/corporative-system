namespace Business.Logic.DepartamentoAssessoriaTecnica.Processo
{
    using Atendimento.Certidao.PF;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento;
    using System.Linq;
    using System.Transactions;

    public partial class ProcessoBusiness
    {
        public void BaixarArtsAposteriore()
        {
            var processos = _processoPessoaFisicaRepository.ObterProcessosDeRegistroDeArtAposterioreQueTenhamExecutadoRotinaQuePossuamArtsAtivas().ToList();
            if (!processos.Any())
            {
                AdicionarMensagem($"Não foi encontrado nenhum processo de {EServicoPF.Registro_de_ART_a_Posteriori.Descricao()} com ART's pendentes de baixa!", ETipoMensagem.AVISO);
                return;
            }

            while (processos.Any())
            {
                var processoPessoaFisica = processos.First();
                processos.Remove(processoPessoaFisica);
                var artsAtivas = processoPessoaFisica.ArtsValidas.Where(a => a.Art?.SituacaoValorID == ESituacaoART.ATIVA);
                var baixouTodasArts = true;
                foreach (var artProcessoPessoaFisica in artsAtivas)
                {
                    artProcessoPessoaFisica.Art.Baixar(UsuarioLogado.UsuarioID);
                    if (artProcessoPessoaFisica.Art.EhValido)
                    {
                        AdicionarMensagem($"ART Nº {artProcessoPessoaFisica.NumeroArt} do processo {processoPessoaFisica.Solicitacao.Protocolo.ProtocoloFormatado}, foi baixada com sucesso!", ETipoMensagem.SUCESSO);
                        continue;
                    }

                    baixouTodasArts = false;
                    AdicionarMensagens(artProcessoPessoaFisica.Art.ObterMensagens());
                }

                if (!baixouTodasArts)
                {
                    LimparMensagem(ETipoMensagem.SUCESSO);
                    AdicionarQuebraDeRegra($"Não foi possível baixar as ART's do processo {processoPessoaFisica.Solicitacao.Protocolo.ProtocoloFormatado}!");
                    continue;
                }

                using (var transacao = new TransactionScope())
                {
                    processoPessoaFisica.EhValido = _processoPessoaFisicaRepository.Atualizar(processoPessoaFisica);
                    if (!processoPessoaFisica.EhValido)
                    {
                        LimparMensagem(ETipoMensagem.SUCESSO);
                        AdicionarQuebraDeRegra($"Não foi possível baixar as ART's do processo {processoPessoaFisica.Solicitacao.Protocolo.ProtocoloFormatado}!");
                        continue;
                    }

                    if (processoPessoaFisica.Solicitacao.ComRegistroAtestado == true)
                    {
                        GerarRegistroDeAtestado(processoPessoaFisica);
                        if (!processoPessoaFisica.EhValido)
                        {
                            LimparMensagem(ETipoMensagem.SUCESSO);
                            AdicionarQuebraDeRegra($"Não foi possível gerar o {EServicoPF.Registro_de_Atestado.Descricao()} do processo {processoPessoaFisica.Solicitacao.Protocolo.ProtocoloFormatado}!");
                            continue;
                        }

                        AdicionarMensagem($"O {EServicoPF.Registro_de_Atestado.Descricao()} do processo {processoPessoaFisica.Solicitacao.Protocolo.ProtocoloFormatado}, foi gerado com sucesso!", ETipoMensagem.SUCESSO);
                    }

                    transacao.Complete();
                }
            }
        }

        private void GerarRegistroDeAtestado(ProcessoPessoaFisica processoPessoaFisica)
        {
            var certidao = new CertidaoPessoaFisicaBusiness { UsuarioLogado = UsuarioLogado };
            certidao.FazerAlteracoesDeferimento(processoPessoaFisica);
            if (certidao.EhValido) return;

            processoPessoaFisica.EhValido = false;
            AdicionarMensagens(certidao.ObterMensagens());
        }
    }
}