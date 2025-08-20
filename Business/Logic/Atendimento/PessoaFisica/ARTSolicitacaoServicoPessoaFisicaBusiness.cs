namespace Business.Logic.Atendimento.PessoaFisica
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Galera;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;

    public partial class SolicitacaoServicoPessoaFisicaBusiness
    {
        public void BaixarART()
        {
            var comRegistroAtestado = Entidade.ComRegistroAtestado ?? false;
            if (Entidade == null || Entidade.SolicitacaoID == 0)
            {
                AdicionarQuebraDeRegra("Informe a Solicitação!");
                return;
            }

            Obter(Entidade.SolicitacaoID);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter a solicitação!");
                return;
            }

            if (!Entidade.Arts.Any())
            {
                AdicionarQuebraDeRegra("Informe ao menos uma ART!");
                return;
            }

            Entidade.ValidarQuantidadeDeArtsParaBaixa();
            if (!Entidade.EhValido)
            {
                AdicionarQuebrasDeRegra(Entidade.ObterMensagens());
                return;
            }


            Entidade.ComRegistroAtestado = comRegistroAtestado;
            if (comRegistroAtestado)
            {
                ValidaBaixaARTComRegistro(Entidade);
                if (!EhValido) return;
            }

            EhValido = _repository.Atualizar(Entidade);
            if (EhValido)
                AdicionarMensagem("Operação realizada com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível salvar as alterações!", ETipoMensagem.ERRO);
        }

        public void RegistroAtestadoART()
        {
            if (Entidade == null || Entidade.SolicitacaoID == 0)
            {
                AdicionarQuebraDeRegra("Informe a Solicitação!");
                return;
            }

            Obter(Entidade.SolicitacaoID);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter a solicitação!");
                return;
            }

            if (!Entidade.Arts.Any())
            {
                AdicionarQuebraDeRegra("Informe ao menos uma ART!");
                return;
            }

            ValidaBaixaARTComRegistro(Entidade);
            if (!EhValido) return;

            EhValido = _repository.Atualizar(Entidade);
            if (EhValido)
                AdicionarMensagem("Operação realizada com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível salvar as alterações!", ETipoMensagem.ERRO);
        }

        public void AdicionarART(string solicitacaoIDStr, string numeroArts, EServicoPF servico)
        {
            if (string.IsNullOrWhiteSpace(solicitacaoIDStr) || !int.TryParse(solicitacaoIDStr, out var solicitacaoID) || solicitacaoID == 0)
            {
                AdicionarQuebraDeRegra("Informe a Solicitação!");
                return;
            }

            Obter(solicitacaoID);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter a solicitação!");
                return;
            }

            if (string.IsNullOrWhiteSpace(numeroArts))
            {
                AdicionarQuebraDeRegra("Informe ao menos uma ART!");
                return;
            }

            Entidade.ValidarQuantidadeDeArtsParaBaixa();
            if (!Entidade.EhValido)
            {
                AdicionarQuebrasDeRegra(Entidade.ObterMensagens());
                return;
            }

            _artBusiness.UsuarioLogado = UsuarioLogado;
            var arts = _artBusiness.ValidarAdicionarArtSolicitacao(Entidade, numeroArts.Split(',').ToList());

            if (!_artBusiness.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(_artBusiness.ObterMensagens());
                return;
            }

            if (!arts.Any()) return;

            if (Entidade.ServicoID == (int)EServicoPF.Registro_de_ART_a_Posteriori && Entidade.Arts.Any())
            {
                using (var transacao = new TransactionScope())
                {
                    var solicitacaoItemArtBusiness = new SolicitacaoItemArtBusiness();
                    foreach (var art in new List<SolicitacaoItemArt>(Entidade.Arts)) solicitacaoItemArtBusiness.Remover(art.SolicitacaoItemArtID);

                    Entidade.Arts.Clear();
                    Entidade.Arts.Add(arts.First());
                    EhValido = _repository.Atualizar(Entidade);

                    if (EhValido) transacao.Complete();
                }
            }
            else
            {
                Entidade.ValidarQuantidadeDeArtsParaBaixa(arts.Count);

                if (Entidade.EhValido)
                    foreach (var art in arts)
                        Entidade.AdicionarArt(art);

                if (!Entidade.EhValido)
                {
                    AdicionarQuebrasDeRegra(Entidade.ObterMensagens());
                    return;
                }

                EhValido = _repository.Atualizar(Entidade);
            }

            if (EhValido)
                AdicionarMensagem("Art(s) adicionada(s) com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                EhValido = false;
                AdicionarMensagem("Não foi possível adicionar a(s) Art(s)", ETipoMensagem.ERRO);
            }
        }

        public void CancelamentoART()
        {
            if (Entidade == null || Entidade.SolicitacaoID == 0)
            {
                AdicionarQuebraDeRegra("Informe a Solicitação!");
                return;
            }

            var solicitacao = Entidade;
            Obter(Entidade.SolicitacaoID);

            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter a solicitação!");
                return;
            }

            if (!solicitacao.MotivoCancelamentoArtValorID.HasValue)
            {
                AdicionarQuebraDeRegra("Informe o motivo do cancelamento da ART!");
                return;
            }

            if (!solicitacao.Arts.Any())
            {
                AdicionarQuebraDeRegra("Informe ao menos uma ART!");
                return;
            }

            if (solicitacao.Arts.Count > 1)
            {
                AdicionarQuebraDeRegra("Informe apenas uma ART!");
                return;
            }

            var artSolicitacao = solicitacao.Arts.First();
            var art = _artRepository.Obter(x => x.Numero == artSolicitacao.NumeroArt);
            if (art != null)
            {
                art.VerificaSePodeSerUtilizadaEmOutroProcessoOuSolicitacao(solicitacao.SolicitacaoID);
                if (!art.EhValido) AdicionarQuebrasDeRegra(art.ObterMensagens());

                if (art.Certidoes.Any())
                    AdicionarQuebraDeRegra("A ART N° {0} não pode ser cancelada, pois já foi emitido Registro de Atestado com a mesma!");
                else
                    artSolicitacao = new SolicitacaoItemArt(art) { SolicitacaoID = Entidade.SolicitacaoID };
            }
            else
                artSolicitacao = new SolicitacaoItemArt(_artGaleraBusiness.ObterPorNumero(artSolicitacao.NumeroArt, Entidade.Pessoa.CpfCnpj)) { SolicitacaoID = Entidade.SolicitacaoID };

            solicitacao.Arts.Clear();
            solicitacao.Arts.Add(artSolicitacao);

            if (EhValido)
            {
                if (Entidade.Arts.Any())
                {
                    var solicitacaoItemArtBusiness = new SolicitacaoItemArtBusiness();
                    foreach (var a in new List<SolicitacaoItemArt>(Entidade.Arts)) solicitacaoItemArtBusiness.Remover(a.SolicitacaoItemArtID);
                }

                foreach (var a in solicitacao.Arts) Entidade.Arts.Add(a);

                Entidade.MotivoCancelamentoArtValorID = solicitacao.MotivoCancelamentoArtValorID;
                EhValido = _repository.Atualizar(Entidade);
            }

            if (EhValido)
                AdicionarMensagem("Operação realizada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                EhValido = false;
                AdicionarMensagem("Não foi possível realizar a operação!", ETipoMensagem.ERRO);
            }
        }

        public void ExcluirART(int solicitacaoID, string numero)
        {
            if (solicitacaoID == 0)
            {
                AdicionarQuebraDeRegra("Informe a Solicitação!");
                return;
            }

            Obter(solicitacaoID);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter a solicitação!");
                return;
            }

            if (string.IsNullOrWhiteSpace(numero) || Entidade.Arts.All(x => x.NumeroArt != numero))
            {
                AdicionarQuebraDeRegra("Informe a ART!");
                return;
            }

            using (var transacao = new TransactionScope())
            {
                var sia = Entidade.Arts.First(x => x.NumeroArt == numero);
                Entidade.Arts.Remove(sia);
                EhValido = _solicitacaoItemArtRepository.Remover(sia);
                if (EhValido)
                    EhValido = _repository.Atualizar(Entidade);

                if (EhValido)
                {
                    AdicionarMensagem("ART removida com sucesso!", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                    AdicionarMensagem("Não foi possível remover a ART!", ETipoMensagem.ERRO);
            }
        }

        public void ValidarSePodeRegistrarArtAposteriori(int solicitacaoID)
        {
            Obter(solicitacaoID);
            if (!EhValido) return;

            if (Entidade.SituacaoValorID != ESituacaoSolicitacao.PENDENTE)
            {
                AdicionarQuebraDeRegra("Solicitação não pode ser editada, pois não está com situação PENDENTE!");
                return;
            }

            if (Entidade.Pessoa is ProfissionalSistema profissionalSistema && profissionalSistema.ExisteArtAposterioriParaEfetuarSolicitacao()) return;

            AdicionarQuebraDeRegra(MensagemNaoPodeSolicitarRegistroArtPosteriori);
        }

        public void RegistrarArtAposteriori(Solicitacao solicitacao)
        {
            ValidarRegistroArtAposteriori(solicitacao);
            if (!EhValido) return;

            SolicitacaoItemArt solicitacaoItemArt;
            if (Entidade.Arts.Any())
                solicitacaoItemArt = Entidade.Arts.First();
            else
            {
                solicitacaoItemArt = new SolicitacaoItemArt();
                Entidade.Arts.Add(solicitacaoItemArt);
                solicitacaoItemArt.SolicitacaoID = solicitacao.SolicitacaoID;
            }
            solicitacaoItemArt.ArtID = solicitacao.Arts.First().ArtID;

            var art = _artRepository.ObterPorID(solicitacaoItemArt.ArtID ?? 0);

            art.VerificaSePodeSerUtilizadaEmOutroProcessoOuSolicitacao(solicitacao.SolicitacaoID);
            if (!art.EhValido) AdicionarQuebrasDeRegra(art.ObterMensagens());

            if (!art.PodeSolicitarRegistroAposteriori())
            {
                AdicionarMensagens(art.ObterMensagens());
                EhValido = false;
                return;
            }

            solicitacaoItemArt.NumeroArt = art.Numero;
            solicitacaoItemArt.TipoArt = art.TipoArtValorID.Descricao();

            switch (art.TipoArtValorID)
            {
                case ETipoArt.CARGO__FUNÇÃO:
                case ETipoArt.OBRA_SERVIÇO:
                    solicitacaoItemArt.Contratante = art.Contratantes.FirstOrDefault()?.NomeContratante;
                    break;
                case ETipoArt.MULTIPLA_MENSAL:
                    art.Contratantes.ToList().ForEach(x => solicitacaoItemArt.Contratante += x.NomeContratante + "; ");
                    break;
            }

            Entidade.ComRegistroAtestado = solicitacao.ComRegistroAtestado;
            Entidade.ComBaixaArt = solicitacao.ComBaixaArt;

            EhValido = _repository.Atualizar(Entidade);
            if (EhValido)
                AdicionarMensagem("Salvo com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível salvar as informações para ART a Posteriori!", ETipoMensagem.ERRO);
        }

        private void ValidarRegistroArtAposteriori(Solicitacao solicitacao)
        {
            if (solicitacao.SolicitacaoID == 0)
            {
                AdicionarMensagem("Informe a Solicitação!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            ValidarSePodeRegistrarArtAposteriori(solicitacao.SolicitacaoID);
            if (!EhValido) return;

            if (!solicitacao.ComBaixaArt.HasValue)
            {
                AdicionarQuebraDeRegra("Informe se ART a Posteriori é com Baixa ou não!");
                return;
            }

            if (!solicitacao.ComRegistroAtestado.HasValue)
            {
                AdicionarQuebraDeRegra("Informe se ART a Posteriori é com Registro de Atestado ou não!");
                return;
            }

            if (solicitacao.Arts.Any(x => !x.ArtID.HasValue)) AdicionarQuebraDeRegra("Informe a ART!");
        }
        private void ValidaBaixaARTComRegistro(Solicitacao solicitacao)
        {
            var art = solicitacao.Arts.First();
            var artGaleraBusiness = new ArtGaleraBusiness();
            string cpfCnpj;

            if (art.ArtID.HasValue)
            {
                // multipla nao precisa ser todos do mesmo contratante         
                var artECrea = _artRepository.ObterPorID(art.ArtID.Value);
                artECrea.VerificaSePodeSerUtilizadaEmOutroProcessoOuSolicitacao(solicitacao.SolicitacaoID);
                if (!artECrea.EhValido) AdicionarQuebrasDeRegra(artECrea.ObterMensagens());

                if (artECrea.TipoArtValorID == ETipoArt.MULTIPLA_MENSAL) return;

                cpfCnpj = artECrea.Contratantes.First().CpfCnpjContratante;
            }
            else
            {
                var artGalera = artGaleraBusiness.ObterPorNumero(art.NumeroArt, solicitacao.Pessoa.CpfCnpj);

                // multipla nao precisa ser todos do mesmo contratante  
                if (artGalera.TipoArtValorID == ETipoArt.MULTIPLA_MENSAL) return;

                cpfCnpj = artGalera.CpfCnpjContratante.RemoveMascara();
            }

            foreach (var item in solicitacao.Arts)
            {
                if (item.ArtID.HasValue)
                {
                    var artECrea = _artRepository.ObterPorID(item.ArtID.Value);
                    artECrea.VerificaSePodeSerUtilizadaEmOutroProcessoOuSolicitacao(solicitacao.SolicitacaoID);
                    if (!artECrea.EhValido)
                    {
                        AdicionarQuebrasDeRegra(artECrea.ObterMensagens());
                        continue;
                    }

                    if (cpfCnpj == artECrea.Contratantes.First().CpfCnpjContratante) continue;

                    AdicionarQuebraDeRegra("Para o registro de atestado, as ARTs devem ser do mesmo contratante!");
                    break;
                }

                if (cpfCnpj == artGaleraBusiness.ObterPorNumero(item.NumeroArt, solicitacao.Pessoa.CpfCnpj).CpfCnpjContratante.RemoveMascara()) continue;

                AdicionarQuebraDeRegra("Para o registro de atestado, as ARTs devem ser do mesmo contratante!");
                AdicionarMensagem($"A ART {item.NumeroArt} não pertence ao contratante {cpfCnpj.FormatarIeCpfCnpj()}!", ETipoMensagem.INFORMATIVO);
                break;
            }
        }
    }
}