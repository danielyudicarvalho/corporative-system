namespace Business.Logic.DepartamentoAssessoriaTecnica.Processo
{
    using Application.ViewModel.Atendimento.Solicitacao.PF;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using Repository.Logic.Modules.Art;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public partial class ProcessoBusiness
    {
        public IQueryable<ProcessoPessoaFisica> ObterProcessosBaixaArtLegado()
        {
            return _processoPessoaFisicaRepository.ObterSomente(x =>
                (x.Solicitacao.ServicoID == (int)EServicoPF.Baixa_de_ART ||
                 x.Solicitacao.ServicoID == (int)EServicoPF.Baixa_de_ART_com_Registro_de_Atestado ||
                 x.Solicitacao.ServicoID == (int)EServicoPF.Registro_de_Atestado && x.Solicitacao.ComBaixaArt == true)
                 && x.VotacoesProcesso.Any(v => v.ExecutouRotina == true && v.NumeroArt != null && !v.ArtID.HasValue && v.ExecutouBaixaLegado == false));
        }

        public void AtualizarProcessosBaixaArtLegado(List<ProcessoPessoaFisica> processos)
        {
            _processoPessoaFisicaRepository.AtualizarTodos(processos);
        }

        public void AdicionarArt(int processoID, string numeroArts)
        {
            if (processoID <= 0)
            {
                AdicionarQuebraDeRegra("Informe o Processo!");
                return;
            }

            Obter(processoID);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter o Processo!");
                return;
            }

            if (string.IsNullOrWhiteSpace(numeroArts))
            {
                AdicionarQuebraDeRegra("Informe ao menos uma ART!");
                return;
            }

            var processoPessoaFisica = (ProcessoPessoaFisica)Entidade;
            _artBusiness.UsuarioLogado = UsuarioLogado;
            var arts = _artBusiness.ValidarAdicionarArtProcesso(processoPessoaFisica, numeroArts.Split(',').ToList());

            if (!_artBusiness.EhValido)
            {
                AdicionarQuebrasDeRegra(_artBusiness.ObterMensagens());
                return;
            }

            if (!arts.Any()) return;

            if (processoPessoaFisica.Solicitacao.ServicoID == (int)EServicoPF.Registro_de_ART_a_Posteriori)
            {
                SubstituirArt(processoPessoaFisica.ArtsValidas.Last().NumeroArt, processoPessoaFisica, _artRepository.ObterPorNumero(arts.First().NumeroArt));
                return;
            }

            processoPessoaFisica.Arts = processoPessoaFisica.Arts.Union(arts).ToList();
            CriarVotoProcesso(processoPessoaFisica);

            EhValido = _repository.Atualizar(Entidade);
            if (EhValido)
                AdicionarMensagem("Art(s) adicionada(s) com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                EhValido = false;
                AdicionarMensagem("Não foi possível adicionar a(s) Art(s)", ETipoMensagem.ERRO);
            }
        }

        public void ExcluirArt(int processoID, string numero)
        {
            if (processoID == 0)
            {
                AdicionarQuebraDeRegra("Informe o processo!");
                return;
            }

            Obter(processoID);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter o processo!");
                return;
            }

            if (Entidade.SituacaoValorID == ESituacaoProcessoAtendimento.CANCELADO || Entidade.SituacaoValorID == ESituacaoProcessoAtendimento.FINALIZADO)
            {
                AdicionarQuebraDeRegra($"Não é possível excluir a art pois o processo está {Entidade.SituacaoValorID.Descricao()}!");
                return;
            }

            var processoPessoaFisica = (ProcessoPessoaFisica)Entidade;
            if (string.IsNullOrWhiteSpace(numero) || !processoPessoaFisica.Arts.Any(x => x.SituacaoValorID == ESituacaoArtProcessoPessoaFisica.ATIVA && x.NumeroArt == numero))
            {
                AdicionarQuebraDeRegra("Informe a ART!");
                return;
            }

            using (var transacao = new TransactionScope())
            {
                var artProcessoPessoaFisica = processoPessoaFisica.Arts.Last(x => x.SituacaoValorID == ESituacaoArtProcessoPessoaFisica.ATIVA && x.NumeroArt == numero);

                foreach (var item in processoPessoaFisica.AreasResponsaveisAtivas.Where(ar => ar.Historico.Any(h => h.Relato != null)))
                {
                    var ultimoRelato = item.Historico.LastOrDefault(x => x.Relato != null);
                    if (ultimoRelato?.Relato.RelatoPessoaFisica != null
                        && ultimoRelato.Relato.RelatoPessoaFisica.Itens.Any(i => i.NumeroArt == numero)
                        && ultimoRelato.SituacaoValorID == ESituacaoHistoricoRelato.Relatado
                        && ultimoRelato.Relato.SituacaoRelatoValorID.HasValue
                        && new[] { ESituacaoRelato.DEFERIDO, ESituacaoRelato.INDEFERIDO }.Contains((ESituacaoRelato)ultimoRelato.Relato.SituacaoRelatoValorID))
                    {
                        AdicionarQuebraDeRegra($"A art não pode ser excluída, porque faz parte de um relato que já foi {ultimoRelato.Relato.SituacaoRelatoValorID.Descricao()}!");
                        break;
                    }

                    if (!item.VotacoesArea.Any(vp => vp.ExecutouRotina == true && vp.NumeroArt == artProcessoPessoaFisica.NumeroArt)) continue;

                    AdicionarQuebraDeRegra("A art não pode ser excluída, porque faz parte de um relato que já foi deferido!");
                    break;
                }

                foreach (var item in processoPessoaFisica.AreasResponsaveisAtivas.Where(ar => ar.Historico.Any(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Relatando && x.Relato.RelatoPessoaFisica.Itens.Any(i => i.NumeroArt == numero))))
                {
                    var ultimoRelato = item.Historico.LastOrDefault(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Relatando && x.Relato.RelatoPessoaFisica.Itens.Any(i => i.NumeroArt == numero));
                    if (ultimoRelato != null)
                    {
                        var relatoPessoaFisicaItem = ultimoRelato.Relato.RelatoPessoaFisica.Itens.First(i => i.NumeroArt == numero);
                        EhValido = _relatoPessoaFisicaItemRepository.Remover(relatoPessoaFisicaItem);
                        if (EhValido)
                        {
                            ultimoRelato.Relato.RelatoPessoaFisica.Itens.Remove(relatoPessoaFisicaItem);

                            foreach (var votacaoProcessoID in processoPessoaFisica.VotacoesProcessoValidas.Where(x => x.NumeroArt == numero).Select(x => x.VotacaoProcessoID).ToList())
                            {
                                var votacaoProcesso = processoPessoaFisica.VotacoesProcessoValidas.First(vp => vp.VotacaoProcessoID == votacaoProcessoID);
                                EhValido = _votacaoProcessoRepository.Remover(votacaoProcesso);
                                if (EhValido) processoPessoaFisica.VotacoesProcesso.Remove(votacaoProcesso);

                                if (!EhValido) break;
                            }
                        }
                    }

                    if (!EhValido) break;
                }

                if (EhValido)
                {
                    artProcessoPessoaFisica.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
                    artProcessoPessoaFisica.DataAtualizacao = Now;
                    artProcessoPessoaFisica.SituacaoValorID = ESituacaoArtProcessoPessoaFisica.CANCELADA;
                    EhValido = _repository.Atualizar(Entidade);
                }

                if (EhValido)
                {
                    AdicionarMensagem("ART removida com sucesso!", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                    AdicionarMensagem("Não foi possível remover a ART!", ETipoMensagem.ERRO);
            }
        }

        public void SubstituirArtAposteriori(int processoID, string numeroSubstituicao, string numeroNovaArt)
        {
            EstadoValidoSubstituirArt(processoID, numeroSubstituicao);
            if (!EhValido) return;

            if (string.IsNullOrWhiteSpace(numeroNovaArt))
            {
                AdicionarQuebraDeRegra("Informe a nova ART!");
                return;
            }

            var processoPessoaFisica = Entidade as ProcessoPessoaFisica;
            var art = _artRepository.ObterPorNumero(numeroNovaArt);
            if (art == null)
            {
                AdicionarQuebraDeRegra($"Não foi possível obter a ART N° {numeroNovaArt}!");
                return;
            }

            if (!art.EhAposteriori)
            {
                AdicionarQuebraDeRegra($"A ART N° {numeroNovaArt} não é do tipo aposteriori!");
                return;
            }

            if (ESituacaoART.CONCLUÍDA != art.SituacaoValorID)
            {
                AdicionarQuebraDeRegra("A nova ART não está concluída!");
                return;
            }

            SubstituirArt(numeroSubstituicao, processoPessoaFisica, art);
        }

        public void SubstituirArt(int processoID, string numero)
        {
            EstadoValidoSubstituirArt(processoID, numero);
            if (!EhValido) return;

            var processoPessoaFisica = Entidade as ProcessoPessoaFisica;
            var artRepository = new ArtRepository();

            var art = artRepository.ObterArtPelaSubstituida(numero, Entidade.Solicitacao.PessoaID);
            if (art == null)
            {
                AdicionarQuebraDeRegra($"Não é possível substituir a ART pois a nova ART de nº {numero} não foi encontrada!");
                return;
            }

            if (art.SituacaoValorID == ESituacaoART.SUBSTITUÍDA)
            {
                art = artRepository.ObterUltimaArtSubstituta(art.ArtID);
                if (art == null || art.SituacaoValorID != ESituacaoART.ATIVA)
                {
                    AdicionarQuebraDeRegra("A ART substituta não está ativa!");
                    return;
                }
            }

            SubstituirArt(numero, processoPessoaFisica, art);
        }

        public ExclusaoResponsabilidadeTecnicaPFViewModel SubstituirArtExclusaoResponsabilidadeTecnica(ExclusaoResponsabilidadeTecnicaPFViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            UsuarioLogado = usuarioLogado;
            viewModel = EstadoValidoSubstituirArtExclusaoResponsabilidadeTecnica(viewModel);
            if (!viewModel.EhValido) return viewModel;

            var processoPessoaFisica = ObterProcessoPessoaFisica(viewModel.SolicitacaoID);
            var processoPFExclusaoResponsabilidade = processoPessoaFisica.ResponsabilidadesTecnicasExclusaoAtivas.First(t => t.ProcessoPFExclusaoResponsabilidadeID == viewModel.ProcessoPFExclusaoResponsabilidadeID);

            using (var transacao = new TransactionScope())
            {
                foreach (var item in processoPessoaFisica.AreasResponsaveisAtivas.Where(ar => ar.Historico.Any(h => h.Relato != null)))
                {
                    var ultimoRelato = item.Historico.LastOrDefault(x => x.Relato != null);
                    if (ultimoRelato?.Relato.RelatoPessoaFisica != null &&
                        ultimoRelato.Relato.RelatoPessoaFisica.Itens.Any(i => i.ProcessoPFExclusaoResponsabilidadeID == processoPFExclusaoResponsabilidade.ProcessoPFExclusaoResponsabilidadeID)
                        && ultimoRelato.SituacaoValorID == ESituacaoHistoricoRelato.Relatado
                        && ultimoRelato.Relato.SituacaoRelatoValorID.HasValue
                        && new[]
                        {
                            ESituacaoRelato.DEFERIDO,
                            ESituacaoRelato.INDEFERIDO
                        }.Contains((ESituacaoRelato)ultimoRelato.Relato.SituacaoRelatoValorID))
                    {
                        viewModel.AdicionarQuebraDeRegra($"A ART da Responsabilidade Técnica não pode ser substituída, porque faz parte de um relato que já foi {ultimoRelato.Relato.SituacaoRelatoValorID.Descricao()}!");
                        return viewModel;
                    }

                    if (item.VotacoesArea.Any(vp => vp.ExecutouRotina == true
                        && vp.EmpresaSistemaID == processoPFExclusaoResponsabilidade.EmpresaSistemaID
                        && vp.TituloProfissionalID == processoPFExclusaoResponsabilidade.TituloProfissionalID
                        && vp.NumeroArt == processoPFExclusaoResponsabilidade.NumeroArt))
                    {
                        viewModel.AdicionarQuebraDeRegra("A ART da Responsabilidade Técnica não pode ser substituída, porque faz parte de um relato que já foi deferido!");
                        return viewModel;
                    }
                }

                if (viewModel.EhValido)
                {
                    foreach (var item in processoPessoaFisica.AreasResponsaveisAtivas.Where(ar => ar.Historico.Any(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Relatando && x.Relato.RelatoPessoaFisica.Itens.Any(i => i.ProcessoPFExclusaoResponsabilidadeID == processoPFExclusaoResponsabilidade.ProcessoPFExclusaoResponsabilidadeID))))
                    {
                        var ultimoRelato = item.Historico.LastOrDefault(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Relatando && x.Relato.RelatoPessoaFisica.Itens.Any(i => i.ProcessoPFExclusaoResponsabilidadeID == processoPFExclusaoResponsabilidade.ProcessoPFExclusaoResponsabilidadeID));
                        if (ultimoRelato != null)
                        {
                            viewModel.EhValido = _relatoPessoaFisicaItemRepository.Remover(ultimoRelato.Relato.RelatoPessoaFisica.Itens.First(i => i.ProcessoPFExclusaoResponsabilidadeID == processoPFExclusaoResponsabilidade.ProcessoPFExclusaoResponsabilidadeID));
                            if (viewModel.EhValido)
                                ultimoRelato.Relato.RelatoPessoaFisica.Itens.Remove(ultimoRelato.Relato.RelatoPessoaFisica.Itens.First(i => i.ProcessoPFExclusaoResponsabilidadeID == processoPFExclusaoResponsabilidade.ProcessoPFExclusaoResponsabilidadeID));
                        }

                        if (viewModel.EhValido) continue;

                        viewModel.AdicionarQuebraDeRegra("Não foi possível remover o item do relato!");
                        return viewModel;
                    }
                    processoPFExclusaoResponsabilidade.Substituir(usuarioLogado.UsuarioID);

                    var art = _artRepository.ObterPorNumero(viewModel.NumeroART);
                    var processoPFExclusaoResponsabilidadeSubstituicao = new ProcessoPFExclusaoResponsabilidade
                    {
                        ProcessoPFExclusaoResponsabilidadeAnteriorID = processoPFExclusaoResponsabilidade.ProcessoPFExclusaoResponsabilidadeID,
                        SolicitacaoPFExclusaoResponsabilidadeID = processoPFExclusaoResponsabilidade.SolicitacaoPFExclusaoResponsabilidadeID,
                        EmpresaSistemaID = processoPFExclusaoResponsabilidade.EmpresaSistemaID,
                        TituloProfissionalID = processoPFExclusaoResponsabilidade.TituloProfissionalID,
                        NumeroArt = viewModel.NumeroART,
                        ArtID = art?.ArtID,
                        SituacaoValorID = ESituacaoProcessoPFExclusaoResponsabilidade.ATIVO,
                        UsuarioCadastroID = usuarioLogado.UsuarioID,
                        DataCadastro = Now
                    };
                    processoPessoaFisica.ResponsabilidadesTecnicasExclusao.Add(processoPFExclusaoResponsabilidadeSubstituicao);

                    foreach (var area in processoPessoaFisica.AreasResponsaveisAtivas)
                    {
                        if (processoPessoaFisica.VotacoesProcessoValidas.Any(vp => vp.AreaResponsavelProcessoID == area.AreaResponsavelProcessoID && vp.EmpresaSistemaID == processoPFExclusaoResponsabilidade.EmpresaSistemaID && vp.TituloProfissionalID == processoPFExclusaoResponsabilidade.TituloProfissionalID))
                        {
                            var votacaoProcesso = processoPessoaFisica.VotacoesProcessoValidas.Last(vp => vp.AreaResponsavelProcessoID == area.AreaResponsavelProcessoID && vp.EmpresaSistemaID == processoPFExclusaoResponsabilidade.EmpresaSistemaID && vp.TituloProfissionalID == processoPFExclusaoResponsabilidade.TituloProfissionalID);
                            votacaoProcesso.NumeroArt = processoPFExclusaoResponsabilidadeSubstituicao.NumeroArt;
                        }
                        else
                            CriarVotoProcesso(processoPessoaFisica);
                    }

                    viewModel.EhValido = _repository.Atualizar(processoPessoaFisica);
                    if (viewModel.EhValido)
                    {
                        foreach (var item in processoPessoaFisica.ResponsabilidadesTecnicasExclusaoAtivas.Where(x => x.Art == null || x.TituloProfissional == null || x.EmpresaSistema == null))
                        {
                            if (item.Art == null && item.ArtID.HasValue)
                                item.Art = _artRepository.ObterPorID(item.ArtID.Value);

                            if (item.TituloProfissional == null && item.TituloProfissionalID != 0)
                                item.TituloProfissional = _tituloProfissionalBusiness.Obter(item.TituloProfissionalID);

                            if (item.EmpresaSistema == null && item.EmpresaSistemaID != 0)
                                item.EmpresaSistema = _empresaSistemaBusiness.Obter(item.EmpresaSistemaID);
                        }
                    }
                }

                if (viewModel.EhValido)
                {
                    viewModel.AdicionarMensagem("ART da Responsabilidade Técnica substituída com sucesso!", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                    viewModel.AdicionarMensagem("Não foi possível substituir a ART da Responsabilidade Técnica!", ETipoMensagem.ERRO);
            }

            return viewModel;
        }

        private ExclusaoResponsabilidadeTecnicaPFViewModel EstadoValidoSubstituirArtExclusaoResponsabilidadeTecnica(ExclusaoResponsabilidadeTecnicaPFViewModel viewModel)
        {
            viewModel = viewModel ?? new ExclusaoResponsabilidadeTecnicaPFViewModel();
            viewModel.EstadoValidoSubstituirArt();
            if (!viewModel.EhValido) return viewModel;

            var processoPessoaFisica = ObterProcessoPessoaFisica(viewModel.SolicitacaoID);
            if (processoPessoaFisica == null)
            {
                viewModel.AdicionarQuebraDeRegra("Não foi possível obter o processo!");
                return viewModel;
            }

            if (processoPessoaFisica.SituacaoValorID == ESituacaoProcessoAtendimento.CANCELADO || processoPessoaFisica.SituacaoValorID == ESituacaoProcessoAtendimento.FINALIZADO)
            {
                viewModel.AdicionarQuebraDeRegra($"Não é possível substituir a ART da Responsabilidade Técnica, pois o processo está {processoPessoaFisica.SituacaoValorID.Descricao()}!");
                return viewModel;
            }

            if (processoPessoaFisica.ResponsabilidadesTecnicasExclusaoAtivas.Any(x => x.NumeroArt == viewModel.NumeroART))
            {
                viewModel.AdicionarQuebraDeRegra($"A ART {viewModel.NumeroART} já foi adicionada!");
                return viewModel;
            }

            var processoPFExclusaoResponsabilidade = processoPessoaFisica.ResponsabilidadesTecnicasExclusaoAtivas.FirstOrDefault(t => t.ProcessoPFExclusaoResponsabilidadeID == viewModel.ProcessoPFExclusaoResponsabilidadeID);
            if (processoPFExclusaoResponsabilidade == null)
            {
                viewModel.AdicionarQuebraDeRegra("Responsabilidade Técnica não localizada!");
                return viewModel;
            }

            if (processoPFExclusaoResponsabilidade.SituacaoValorID == ESituacaoProcessoPFExclusaoResponsabilidade.SUBSTITUÍDA)
            {
                viewModel.AdicionarQuebraDeRegra($"Não é possível substituir a ART da Responsabilidade Técnica, pois a Responsabilidade Técnica está {processoPFExclusaoResponsabilidade.SituacaoValorID.Descricao()}!");
                return viewModel;
            }

            var profissionalSistema = (ProfissionalSistema)processoPessoaFisica.Solicitacao.Pessoa;
            var art = _artRepository.ObterPorNumero(viewModel.NumeroART);
            if (art != null)
                profissionalSistema.VerificaSePodeExcluirResponsabilidadeTecnica(processoPFExclusaoResponsabilidade.EmpresaSistemaID, art);
            else
            {
                var artGalera = _artGaleraBusiness.ObterPorNumero(viewModel.NumeroART, profissionalSistema.CpfCnpj);
                profissionalSistema.VerificaSePodeExcluirResponsabilidadeTecnica(processoPFExclusaoResponsabilidade.EmpresaSistemaID, artGalera);
            }

            if (profissionalSistema.EhValido) return viewModel;

            viewModel.EhValido = false;
            viewModel.AdicionarMensagens(profissionalSistema.ObterMensagens());
            return viewModel;
        }
        private void EstadoValidoSubstituirArt(int processoID, string numero)
        {
            if (processoID == 0)
            {
                AdicionarQuebraDeRegra("Informe o processo!");
                return;
            }

            if (string.IsNullOrWhiteSpace(numero))
            {
                AdicionarQuebraDeRegra("Informe a ART de substituição!");
                return;
            }

            Obter(processoID);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter o processo!");
                return;
            }

            if (Entidade.SituacaoValorID != ESituacaoProcessoAtendimento.CANCELADO && Entidade.SituacaoValorID != ESituacaoProcessoAtendimento.FINALIZADO) return;

            AdicionarQuebraDeRegra($"Não é possível substituir a ART pois o processo está {Entidade.SituacaoValorID.Descricao()}!");
        }
        private void SubstituirArt(string numero, ProcessoPessoaFisica processoPessoaFisica, Art art)
        {
            if (processoPessoaFisica.ArtsValidas.Any(a => a.NumeroArt == art.Numero))
            {
                AdicionarQuebraDeRegra($"A ART nº {art.Numero} em substituição à ART nº {numero} já foi adicionada!");
                return;
            }

            _artBusiness.UsuarioLogado = UsuarioLogado;
            _artBusiness.ValidarAdicionarArtProcesso(processoPessoaFisica, new List<string> { art.Numero });
            if (!_artBusiness.EhValido)
            {
                AdicionarQuebrasDeRegra(_artBusiness.ObterMensagens());
                return;
            }

            using (var transacao = new TransactionScope())
            {
                var artProcessoPessoaFisica = processoPessoaFisica.Arts.Last(x => x.SituacaoValorID == ESituacaoArtProcessoPessoaFisica.ATIVA && x.NumeroArt == numero);
                var novaArtProcessoPessoaFisica = new ArtProcessoPessoaFisica
                {
                    ArtID = art.ArtID,
                    NumeroArt = art.Numero,
                    TipoArt = art.TipoArtValorID.Descricao(),
                    Contratante = art.Contratantes.Count > 1 ? string.Join(", ", art.Contratantes.AsEnumerable().Select(c => new { Contratante = $"{c.CpfCnpjContratante.FormatarIeCpfCnpj()} - {c.NomeContratante}" })) : $"{art.Contratantes.First().CpfCnpjContratante.FormatarIeCpfCnpj()} - {art.Contratantes.First().NomeContratante}",
                    ArtProcessoPessoaFisicaAnteriorID = artProcessoPessoaFisica.ArtProcessoPessoaFisicaID,
                    SolicitacaoItemArtID = artProcessoPessoaFisica.SolicitacaoItemArtID,
                    SituacaoValorID = ESituacaoArtProcessoPessoaFisica.ATIVA,
                    DataCadastro = Now,
                    UsuarioCadastroID = UsuarioLogado.UsuarioID
                };

                foreach (var item in processoPessoaFisica.AreasResponsaveisAtivas.Where(ar => ar.Historico.Any(h => h.Relato != null)))
                {
                    var ultimoRelato = item.Historico.LastOrDefault(x => x.Relato != null);
                    if (ultimoRelato?.Relato.RelatoPessoaFisica != null
                        && ultimoRelato.Relato.RelatoPessoaFisica.Itens.Any(i => i.NumeroArt == numero)
                        && ultimoRelato.SituacaoValorID == ESituacaoHistoricoRelato.Relatado
                        && ultimoRelato.Relato.SituacaoRelatoValorID.HasValue
                        && new[] { ESituacaoRelato.DEFERIDO, ESituacaoRelato.INDEFERIDO }.Contains((ESituacaoRelato)ultimoRelato.Relato.SituacaoRelatoValorID))
                    {
                        AdicionarQuebraDeRegra($"A ART não pode ser substituída, porque faz parte de um relato que já foi {ultimoRelato.Relato.SituacaoRelatoValorID.Descricao()}!");
                        break;
                    }

                    if (!item.VotacoesArea.Any(vp => vp.ExecutouRotina == true && vp.NumeroArt == artProcessoPessoaFisica.NumeroArt)) continue;

                    AdicionarQuebraDeRegra("A ART não pode ser substituída, porque faz parte de um relato que já foi deferido!");
                    break;
                }

                foreach (var item in processoPessoaFisica.AreasResponsaveisAtivas.Where(ar => ar.Historico.Any(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Relatando && x.Relato.RelatoPessoaFisica.Itens.Any(i => i.NumeroArt == numero))))
                {
                    var ultimoRelato = item.Historico.LastOrDefault(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Relatando && x.Relato.RelatoPessoaFisica.Itens.Any(i => i.NumeroArt == numero));
                    if (ultimoRelato != null)
                    {
                        var relatoPessoaFisicaItem = ultimoRelato.Relato.RelatoPessoaFisica.Itens.First(i => i.NumeroArt == numero);
                        EhValido = _relatoPessoaFisicaItemRepository.Remover(relatoPessoaFisicaItem);
                        if (EhValido)
                        {
                            ultimoRelato.Relato.RelatoPessoaFisica.Itens.Remove(relatoPessoaFisicaItem);

                            foreach (var votacaoProcessoID in processoPessoaFisica.VotacoesProcessoValidas.Where(x => x.NumeroArt == numero).Select(x => x.VotacaoProcessoID).ToList())
                            {
                                var votacaoProcesso = processoPessoaFisica.VotacoesProcessoValidas.First(vp => vp.VotacaoProcessoID == votacaoProcessoID);
                                EhValido = _votacaoProcessoRepository.Remover(votacaoProcesso);
                                if (EhValido) processoPessoaFisica.VotacoesProcesso.Remove(votacaoProcesso);

                                if (!EhValido) break;
                            }
                        }
                    }

                    if (!EhValido)
                        break;
                }

                if (EhValido)
                {
                    artProcessoPessoaFisica.Substituir(UsuarioLogado.UsuarioID);
                    processoPessoaFisica.Arts.Add(novaArtProcessoPessoaFisica);
                    CriarVotoProcesso(Entidade);

                    EhValido = _repository.Atualizar(Entidade);
                }

                if (EhValido)
                {
                    AdicionarMensagem("ART substituída com sucesso!", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                    novaArtProcessoPessoaFisica.Art = art;
                }
                else
                    AdicionarMensagem("Não foi possível substituir a ART!", ETipoMensagem.ERRO);
            }
        }
    }
}