namespace Business.Logic.Art
{
    using Application.Interfaces.Modules.Financeiro;
    using Atendimento;
    using Atendimento.Certidao.PF;
    using Cadastro.EmpresaSistema;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using Galera;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class ArtBusiness : ArtBaseBusiness
    {
        private readonly CertidaoPessoaFisicaBusiness _certidaoPessoaFisicaBusiness;
        private readonly SolicitacaoBusiness _solicitacaoBusiness;
        private readonly EmpresaSistemaBusiness _empresaSistemaBusiness;
        private readonly ArtGaleraBusiness _artGaleraBusiness;

        public ArtBusiness()
        {
            _certidaoPessoaFisicaBusiness = new CertidaoPessoaFisicaBusiness();
            _solicitacaoBusiness = new SolicitacaoBusiness();
            _empresaSistemaBusiness = new EmpresaSistemaBusiness();
            _artGaleraBusiness = new ArtGaleraBusiness();
        }

        public void FazerAlteracoesDeferimento(ITituloFinanceiroArtApplication tituloFinanceiroArtApp, Processo processo, int areaResponsavelProcessoID)
        {
            ProcessoPessoaFisica processoPessoaFisica;
            switch ((EServicoPF)processo.Solicitacao.ServicoID)
            {
                case EServicoPF.Cancelamento_de_ART:
                case EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago:
                case EServicoPF.Baixa_de_ART:
                case EServicoPF.Baixa_de_ART_com_Registro_de_Atestado:
                case EServicoPF.Exclusão_de_Responsabilidade_Técnica:
                    processoPessoaFisica = (ProcessoPessoaFisica)processo;
                    AtualizarSituacaoArt(processoPessoaFisica, areaResponsavelProcessoID);
                    break;
                case EServicoPF.Registro_de_ART_a_Posteriori:
                    processoPessoaFisica = (ProcessoPessoaFisica)processo;
                    foreach (var artProcesso in processoPessoaFisica.ArtsValidas)
                    {
                        var art = repository.ObterPorID(artProcesso.ArtID ?? 0);

                        tituloFinanceiroArtApp.GerarTituloArtAposteriore(art, UsuarioLogado);
                        if (!tituloFinanceiroArtApp.Entidade.EhValido)
                        {
                            EhValido = false;
                            AdicionarMensagens(tituloFinanceiroArtApp.Entidade.ObterMensagens());
                            return;
                        }

                        var tituloID = art.TituloFinanceiro.TituloID;
                        art.TituloFinanceiro = null;
                        art.TituloFinanceiroID = tituloID;
                        EhValido = repository.Atualizar(art);
                        if (!EhValido) break;
                    }

                    if (processo.Solicitacao.ComBaixaArt.HasValue && processo.Solicitacao.ComBaixaArt.Value && processo.Solicitacao.ComRegistroAtestado.HasValue && processo.Solicitacao.ComRegistroAtestado.Value)
                    {
                        _solicitacaoBusiness.UsuarioLogado = UsuarioLogado;
                        _solicitacaoBusiness.GerarTituloSolicitacao(processo, (int)EServicoPF.Registro_de_Atestado);
                        EhValido = _solicitacaoBusiness.EhValido;
                        AdicionarMensagens(_solicitacaoBusiness.ObterMensagens());
                    }
                    break;
            }

            EmpresaSistema empresaSistema;
            switch ((EServicoPessoaJuridica)processo.Solicitacao.ServicoID)
            {
                case EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico:
                    empresaSistema = _empresaSistemaBusiness.Obter(processo.Solicitacao.PessoaID);
                    var ultimoRelato = processo.AreasResponsaveisAtivas.First(ar => ar.AreaResponsavelProcessoID == areaResponsavelProcessoID).Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado);
                    var profissionaisDeferido = ultimoRelato.Relato.RelatoPessoaJuridica.ItensDeferidos.Select(x => x.ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID);

                    foreach (var quadroTecnico in empresaSistema.ProfissionaisQuadroTecnicoValidos.Where(pqt => profissionaisDeferido.Contains(pqt.ProfissionalPessoaID) && pqt.ArtID.HasValue))
                    {
                        var art = repository.ObterArtValida(quadroTecnico.ArtID ?? 0);
                        if (art == null)
                        {
                            AdicionarQuebraDeRegra($"Não foi possível encontrar a art nº {quadroTecnico.NumeroART}!");
                            continue;
                        }

                        if (art.SituacaoValorID == ESituacaoART.BAIXADA)
                        {
                            AdicionarMensagem($"A ART Nº {art.Numero} já foi baixada!", ETipoMensagem.INFORMATIVO);
                            continue;
                        }

                        if (art.SituacaoValorID != ESituacaoART.ATIVA)
                        {
                            AdicionarQuebraDeRegra($"A ART Nº {art.Numero} não pode ser baixada pois ja esta {art.SituacaoValorID.Descricao()}!");
                            continue;
                        }

                        art.Baixar(UsuarioLogado.UsuarioID);
                        var valido = repository.Atualizar(art);
                        if (valido)
                            AdicionarMensagem($"Baixa de ART Nº {art.Numero} foi realizada com sucesso!", ETipoMensagem.SUCESSO);
                        else
                            AdicionarMensagem($"Não foi possível realizar a Baixa de ART Nº {art.Numero}!", ETipoMensagem.ERRO);

                        EhValido = EhValido ? valido : EhValido;
                    }
                    break;
                case EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica:
                    empresaSistema = _empresaSistemaBusiness.Obter(processo.Solicitacao.PessoaID);
                    foreach (var quadroTecnico in empresaSistema.ProfissionaisQuadroTecnicoValidos.Where(pqt => pqt.ArtID.HasValue))
                    {
                        var art = repository.ObterArtValida(quadroTecnico.ArtID ?? 0);
                        if (art == null)
                        {
                            AdicionarQuebraDeRegra($"Não foi possível encontrar a art nº {quadroTecnico.NumeroART}!");
                            continue;
                        }

                        if (art.SituacaoValorID == ESituacaoART.BAIXADA)
                        {
                            AdicionarMensagem($"A ART Nº {art.Numero} já foi baixada!", ETipoMensagem.INFORMATIVO);
                            continue;
                        }

                        if (art.SituacaoValorID != ESituacaoART.ATIVA)
                        {
                            AdicionarQuebraDeRegra($"A ART Nº {art.Numero} não pode ser baixada pois ja esta {art.SituacaoValorID.Descricao()}!");
                            continue;
                        }

                        art.Baixar(UsuarioLogado.UsuarioID);
                        var valido = repository.Atualizar(art);
                        if (valido)
                            AdicionarMensagem($"Baixa de ART Nº {art.Numero} foi realizada com sucesso!", ETipoMensagem.SUCESSO);
                        else
                            AdicionarMensagem($"Não foi possível realizar a Baixa de ART Nº {art.Numero}!", ETipoMensagem.ERRO);

                        EhValido = EhValido ? valido : EhValido;
                    }
                    break;
                case EServicoPessoaJuridica.Regularização:
                    var processoPessoaJuridica = (ProcessoPessoaJuridica)processo;
                    empresaSistema = _empresaSistemaBusiness.Obter(processo.Solicitacao.PessoaID);
                    foreach (var quadroTecnico in empresaSistema.ProfissionaisQuadroTecnicoValidos.Where(pqt => processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Where(x => x.ProfissionalParaExclusao).Select(x => x.ProfissionalSistemaID).Contains(pqt.ProfissionalPessoaID) && pqt.ArtID.HasValue))
                    {
                        var art = repository.ObterArtValida(quadroTecnico.ArtID ?? 0);
                        if (art == null)
                        {
                            AdicionarQuebraDeRegra($"Não foi possível encontrar a art nº {quadroTecnico.NumeroART}!");
                            continue;
                        }

                        if (art.SituacaoValorID == ESituacaoART.BAIXADA)
                        {
                            AdicionarMensagem($"A ART Nº {art.Numero} já foi baixada!", ETipoMensagem.INFORMATIVO);
                            continue;
                        }

                        if (art.SituacaoValorID != ESituacaoART.ATIVA)
                        {
                            AdicionarQuebraDeRegra($"A ART Nº {art.Numero} não pode ser baixada pois ja esta {art.SituacaoValorID.Descricao()}!");
                            continue;
                        }

                        art.Baixar(UsuarioLogado.UsuarioID);

                        var valido = repository.Atualizar(art);
                        if (valido)
                            AdicionarMensagem($"Baixa de ART Nº {art.Numero} foi realizada com sucesso!", ETipoMensagem.SUCESSO);
                        else
                            AdicionarMensagem($"Não foi possível realizar a Baixa de ART Nº {art.Numero}!", ETipoMensagem.ERRO);

                        EhValido = EhValido ? valido : EhValido;
                    }
                    break;
            }
        }

        public void DesfazerAlteracoesDeferimento(Processo processo, int areaResponsavelProcessoID)
        {
            var processoPessoaFisica =  processo as  ProcessoPessoaFisica;
            var now = Now;
            var areaResponsavelProcesso = processo.AreasResponsaveisAtivas.First(ar => ar.AreaResponsavelProcessoID == areaResponsavelProcessoID);
            switch ((EServicoPF)processo.Solicitacao.ServicoID)
            {
                case EServicoPF.Cancelamento_de_ART:
                case EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago:
                case EServicoPF.Baixa_de_ART:
                case EServicoPF.Baixa_de_ART_com_Registro_de_Atestado:
                    var desfezBaixaOuCancelamento = false;
                    var desfazerRegistroAtestado = false;
                    foreach (var item in areaResponsavelProcesso.Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado).Relato.RelatoPessoaFisica.Itens)
                    {
                        Entidade = repository.ObterPorNumero(item.NumeroArt);
                        if (Entidade == null) continue;

                        Entidade = repository.ObterArtValida(Entidade.ArtID);
                        if (Entidade == null)
                        {
                            AdicionarQuebraDeRegra($"Não foi possível encontrar a art nº {item.NumeroArt}!");
                            continue;
                        }

                        Entidade.DataAtualizacao = now;
                        bool valido;
                        if (Entidade.SituacaoValorID == ESituacaoART.NULA)
                        {
                            Entidade.Ativar(UsuarioLogado.UsuarioID);
                            valido = repository.Atualizar(Entidade);
                            if (valido)
                                AdicionarMensagem($"A nulidade da ART N° {Entidade.Numero} foi desfeita com sucesso!", ETipoMensagem.SUCESSO);
                            else
                                AdicionarMensagem($"Erro ao desfazer nulidade da ART N° {Entidade.Numero}!", ETipoMensagem.ERRO);
                        }
                        else
                        {
                            Entidade.Ativar(UsuarioLogado.UsuarioID);
                            if (new[]
                            {
                                EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago,
                                EServicoPF.Cancelamento_de_ART
                            }.Contains((EServicoPF)processo.Solicitacao.ServicoID))
                            {
                                Entidade.DataCancelamento = null;
                                Entidade.UsuarioCancelamentoID = null;
                                Entidade.MotivoCancelamentoValorID = null;
                            }
                            else
                                Entidade.DataBaixa = null;

                            valido = repository.Atualizar(Entidade);
                            if (valido)
                                AdicionarMensagem($"{((EServicoPF)processo.Solicitacao.ServicoID).Descricao()} N° {Entidade.Numero} desfeit{(new[] { EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago, EServicoPF.Cancelamento_de_ART }.Contains((EServicoPF)processo.Solicitacao.ServicoID) ? "o" : "a")} com sucesso!", ETipoMensagem.SUCESSO);
                            else
                                AdicionarMensagem($"Erro ao desfazer {(new[] { EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago, EServicoPF.Cancelamento_de_ART }.Contains((EServicoPF)processo.Solicitacao.ServicoID) ? "o" : "a")} {((EServicoPF)processo.Solicitacao.ServicoID).Descricao()} N° {Entidade.Numero}!", ETipoMensagem.ERRO);

                            desfezBaixaOuCancelamento = true;
                            desfazerRegistroAtestado = !desfazerRegistroAtestado ? _certidaoPessoaFisicaBusiness.ExisteRegistroAtestadoComART(Entidade.ArtID) : desfazerRegistroAtestado;
                        }
                        EhValido = EhValido ? valido : EhValido;
                    }

                    if (EhValido && desfezBaixaOuCancelamento && new[] { EServicoPF.Baixa_de_ART, EServicoPF.Baixa_de_ART_com_Registro_de_Atestado }.Contains((EServicoPF)processo.Solicitacao.ServicoID) && desfazerRegistroAtestado)
                    {
                        _certidaoPessoaFisicaBusiness.UsuarioLogado = UsuarioLogado;
                        _certidaoPessoaFisicaBusiness.DesfazerAlteracoesDeferimento(processo);
                        EhValido = _certidaoPessoaFisicaBusiness.EhValido;
                        AdicionarMensagens(_certidaoPessoaFisicaBusiness.ObterMensagens());
                    }
                    break;
                case EServicoPF.Registro_de_ART_a_Posteriori:
                    foreach (var artID in processoPessoaFisica.ArtsValidas.Select(x => x.ArtID))
                    {
                        var art = repository.Obter(x => x.ArtID == artID);
                        if (art == null)
                        {
                            AdicionarQuebraDeRegra("ART não encontrada.");
                            break;
                        }

                        art.AtualizarSituacao(ESituacaoART.INDEFERIDO, UsuarioLogado.UsuarioID);
                        art.UsuarioAprovouDeferiuSubID = UsuarioLogado.UsuarioID;
                        if (repository.Atualizar(art)) continue;

                        AdicionarQuebraDeRegra("Não foi possivel atualizar a ART.");
                        break;
                    }
                    break;
            }
            switch ((EServicoPessoaJuridica)processo.Solicitacao.ServicoID)
            {
                case EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica:
                case EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico:
                    var empresa = _empresaSistemaBusiness.Obter(processo.Solicitacao.PessoaID);
                    var ultimoRelato = processo.AreasResponsaveisAtivas.First(ar => ar.AreaResponsavelProcessoID == areaResponsavelProcessoID).Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado);
                    IEnumerable<int> profissionais;
                    if ((EServicoPessoaJuridica)processo.Solicitacao.ServicoID == EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica)
                    {
                        var empresaSistemaMovimentoId = empresa.EmpresaSistemaMovimentos.Last(x => x.ProcessoID.HasValue && x.ProcessoID == processo.ProcessoID || !x.ProcessoID.HasValue)?.EmpresaSistemaMovimentoID;
                        profissionais = empresa.ProfissionaisQuadroTecnico.Where(qt => qt.SituacaoValorID == ESituacao.INATIVO && qt.EmpresaSistemaMovimentoID == empresaSistemaMovimentoId).Select(qt => qt.ProfissionalPessoaID);
                    }
                    else
                        profissionais = ultimoRelato.Relato.RelatoPessoaJuridica.ItensDeferidos.Select(x => x.ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID);

                    foreach (var item in empresa.ProfissionaisQuadroTecnico.Where(pqt => pqt.SituacaoValorID == ESituacao.INATIVO && profissionais.Contains(pqt.ProfissionalPessoaID)
                        && pqt.ArtID.HasValue))
                    {
                        var art = repository.ObterArtValida(item.ArtID ?? 0);
                        if (art == null)
                        {
                            AdicionarQuebraDeRegra($"Não foi possível encontrar a art nº {item.NumeroART}!");
                            continue;
                        }

                        if (art.SituacaoValorID != ESituacaoART.BAIXADA)
                        {
                            AdicionarQuebraDeRegra($"A ART Nº {art.Numero} não pode ser baixada pois ja esta {art.SituacaoValorID.Descricao()}!");
                            continue;
                        }

                        art.Ativar(UsuarioLogado.UsuarioID);
                        art.DataBaixa = null;
                        var valido = repository.Atualizar(art);
                        if (valido)
                            AdicionarMensagem($"Baixa de ART Nº {art.Numero} desfeita com sucesso!", ETipoMensagem.SUCESSO);
                        else
                            AdicionarMensagem($"Não foi possível desfazer a Baixa de ART Nº {art.Numero}!", ETipoMensagem.ERRO);

                        EhValido = EhValido ? valido : EhValido;
                    }
                    break;
            }
        }

        public bool ExistemArtsAtivasPorContratante(string cpfCnpj, List<string> cpfProfissionaisExcecao = null)
        {
            return repository.Existe(x => (cpfProfissionaisExcecao == null || cpfProfissionaisExcecao.All(y => y != x.Profissional.CpfCnpj)) && (x.CpfCnpjContratante == cpfCnpj || x.EmpresaContratadaID.HasValue && x.EmpresaContratada.CpfCnpj == cpfCnpj) && x.SituacaoValorID == ESituacaoART.ATIVA);
        }

        public List<ArtProcessoPessoaFisica> ValidarAdicionarArtProcesso(ProcessoPessoaFisica processo, List<string> arts)
        {
            return ValidarAdicionarArtProcessoSolicitacaoAtendimento(processo.ProcessoID, processo.Solicitacao.Pessoa, (EServicoPF)processo.Solicitacao.ServicoID, arts, processo.ArtsValidas.ToList()).Select(x => new ArtProcessoPessoaFisica
            {
                ArtID = x.ArtID,
                NumeroArt = x.NumeroArt,
                TipoArt = x.TipoArt,
                Contratante = x.Contratante,
                SituacaoValorID = ESituacaoArtProcessoPessoaFisica.ATIVA,
                DataCadastro = Now,
                UsuarioCadastroID = UsuarioLogado.UsuarioID
            }).ToList();
        }

        public List<SolicitacaoItemArt> ValidarAdicionarArtSolicitacao(Solicitacao solicitacao, List<string> arts)
        {
            return ValidarAdicionarArtProcessoSolicitacaoAtendimento(solicitacao.SolicitacaoID, solicitacao.Pessoa, (EServicoPF)solicitacao.ServicoID, arts, null, solicitacao.Arts.ToList()).Select(x => new SolicitacaoItemArt
            {
                ArtID = x.ArtID,
                NumeroArt = x.NumeroArt,
                TipoArt = x.TipoArt,
                Contratante = x.Contratante
            }).ToList();
        }

        private void AtualizarSituacaoArt(Processo processo, int areaResponsavelProcessoID)
        {
            int[] servicosParaBaixa = { (int)EServicoPF.Baixa_de_ART, (int)EServicoPF.Baixa_de_ART_com_Registro_de_Atestado };
            var ehExclusaoDeResponsabilidadeTecnica = processo.Solicitacao.ServicoID == (int)EServicoPF.Exclusão_de_Responsabilidade_Técnica;

            foreach (var item in processo.AreasResponsaveisAtivas.First(ar => ar.AreaResponsavelProcessoID == areaResponsavelProcessoID).Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado).Relato.RelatoPessoaFisica.Itens)
            {
                Entidade = repository.ObterPorNumero(item.NumeroArt);
                if (Entidade != null)
                {
                    if (ehExclusaoDeResponsabilidadeTecnica && !Entidade.EstaComASituacao(ESituacaoART.ATIVA))
                    {
                        EhValido = false;
                        AdicionarMensagens(Entidade.ObterMensagens());
                        return;
                    }

                    if (Entidade.SituacaoValorID != ESituacaoART.ATIVA)
                    {
                        if ((ehExclusaoDeResponsabilidadeTecnica || servicosParaBaixa.Contains(processo.Solicitacao.ServicoID)) && Entidade.SituacaoValorID == ESituacaoART.BAIXADA || new[]
                        {
                            EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago,
                            EServicoPF.Cancelamento_de_ART
                        }.Contains((EServicoPF)processo.Solicitacao.ServicoID) && Entidade.SituacaoValorID == ESituacaoART.CANCELADA)
                            AdicionarMensagem($"A ART Nº {item.NumeroArt} ja foi {(new[] { EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago, EServicoPF.Cancelamento_de_ART }.Contains((EServicoPF)processo.Solicitacao.ServicoID) ? "cancelada" : "baixada")}!", ETipoMensagem.INFORMATIVO);
                        else
                            AdicionarQuebraDeRegra($"A ART Nº {item.NumeroArt} não pode ser {(new[] { EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago, EServicoPF.Cancelamento_de_ART }.Contains((EServicoPF)processo.Solicitacao.ServicoID) ? "cancelada" : "baixada")} pois ja esta {Entidade.SituacaoValorID.Descricao()}");

                        continue;
                    }

                    Entidade.AtribuirDataAtualizacaoUsuarioAtualizacao(UsuarioLogado.UsuarioID);
                    bool valido;

                    if (!ehExclusaoDeResponsabilidadeTecnica && servicosParaBaixa.Contains(processo.Solicitacao.ServicoID) && item.SituacaoValorID == ESituacaoRelatoPessoaFisicaItem.INDEFERIR)
                    {
                        if(item.MotivoIndeferimentoValorID == EMotivoIndeferimentoItemRelato.CORREÇÃO_DA_ART) continue;

                        Entidade.AtualizarSituacao(ESituacaoART.NULA, UsuarioLogado.UsuarioID);
                        valido = repository.Atualizar(Entidade);
                        if (valido)
                            AdicionarMensagem($"A ART Nº {item.NumeroArt} foi ANULADA com sucesso!", ETipoMensagem.SUCESSO);
                        else
                            AdicionarMensagem($"Não foi possível anular a ART Nº {item.NumeroArt}!", ETipoMensagem.ERRO);
                    }
                    else
                    {
                        if (servicosParaBaixa.Contains(processo.Solicitacao.ServicoID) || ehExclusaoDeResponsabilidadeTecnica)
                        {
                            if (item.SituacaoValorID != ESituacaoRelatoPessoaFisicaItem.DEFERIR) continue;

                            Entidade.Baixar(UsuarioLogado.UsuarioID);

                            //Quem realiza a baixa é a business de profissional do sistema
                            if (!ehExclusaoDeResponsabilidadeTecnica)
                            {
                                foreach (var quadroTecnico in Entidade.QuadrosTecnicos.Where(qt => qt.SituacaoValorID == ESituacao.ATIVO))
                                {
                                    quadroTecnico.Inativar(UsuarioLogado.UsuarioID);
                                }
                            }
                        }
                        else if (new[]
                        {
                            EServicoPF.Cancelamento_de_ART,
                            EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago
                        }.Contains((EServicoPF)processo.Solicitacao.ServicoID))
                            Entidade.Cancelar(UsuarioLogado.UsuarioID, item.MotivoCancelamentoValorID ?? 0);

                        valido = repository.Atualizar(Entidade);
                        var descricaoServico = ehExclusaoDeResponsabilidadeTecnica ? EServicoPF.Baixa_de_ART.Descricao() : ((EServicoPF)processo.Solicitacao.ServicoID).Descricao();

                        if (valido)
                            AdicionarMensagem($"{descricaoServico} Nº {item.NumeroArt} foi realizad{(new[] { EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago, EServicoPF.Cancelamento_de_ART }.Contains((EServicoPF)processo.Solicitacao.ServicoID) ? "o" : "a")} com sucesso!", ETipoMensagem.SUCESSO);
                        else
                            AdicionarMensagem($"Não foi possível realizar {(new[] { EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago, EServicoPF.Cancelamento_de_ART }.Contains((EServicoPF)processo.Solicitacao.ServicoID) ? "o" : "a")} {descricaoServico} Nº {item.NumeroArt}!", ETipoMensagem.ERRO);
                    }
                    EhValido = EhValido ? valido : EhValido;
                }
            }

            if (EhValido && ((EServicoPF)processo.Solicitacao.ServicoID == EServicoPF.Baixa_de_ART_com_Registro_de_Atestado || (EServicoPF)processo.Solicitacao.ServicoID == EServicoPF.Baixa_de_ART && (processo.Solicitacao.ComRegistroAtestado ?? false)))
            {
                _certidaoPessoaFisicaBusiness.UsuarioLogado = UsuarioLogado;
                _certidaoPessoaFisicaBusiness.FazerAlteracoesDeferimento(processo);
                EhValido = _certidaoPessoaFisicaBusiness.EhValido;
                AdicionarMensagens(_certidaoPessoaFisicaBusiness.ObterMensagens());
            }
        }
        private bool ExisteArtSubstituidaLegado(string numeroArt, string cpf)
        {
            return repository.Existe(x => x.NumeroArtSubstituida == numeroArt && x.Profissional.CpfCnpj == cpf && x.SituacaoValorID != ESituacaoART.INDEFERIDO && !x.Excluido);
        }
        private void VerificaSeARTLegadoFoiSubstituidaNoECrea(string numero, string cpf)
        {
            if (!ExisteArtSubstituidaLegado(numero, cpf)) return;

            AdicionarQuebraDeRegra($"Existe uma substituição para a ART N° {numero} no sistema e-Crea!");
        }

        public SolicitacaoItemArt ObterArtBaixadaParaSolicitacao(string numero, Pessoa solicitante)
        {
            var art = repository.ObterPorNumero(numero);
            if (art != null)
            {
                art.EstaComASituacao(ESituacaoART.BAIXADA);

                if (art.CpfProfissional != solicitante.CpfCnpj && art.CnpjEmpresaContratada != solicitante.CpfCnpj)
                   art.AdicionarQuebraDeRegra($"A ART N° {numero} não pertence a {solicitante.Nome}!");

                if(art.EhValido)    
                    return new SolicitacaoItemArt(art);

                AdicionarQuebrasDeRegra(art.ObterMensagens());
                return null;

            }

            var artLegado = solicitante.CpfCnpj.ValidarCPF() ? _artGaleraBusiness.ObterArtBaixadaPorNumero(numero, solicitante.CpfCnpj) : _artGaleraBusiness.ObterPorNumeroCnpjContratada(numero, solicitante.CpfCnpj);

            if (artLegado != null)
            {
                artLegado.VerificaSeEstaComSituacao(ESituacaoART.BAIXADA);

                if (artLegado.Profissional.CPF != solicitante.CpfCnpj && artLegado.EmpresaContratada?.CNPJ != solicitante.CpfCnpj)
                    artLegado.AdicionarQuebraDeRegra($"A ART N° {numero} não pertence a {solicitante.Nome}!");

                if(artLegado.EhValido)
                    return new SolicitacaoItemArt(artLegado);

                AdicionarQuebrasDeRegra(artLegado.ObterMensagens());
                return null;
            }

            AdicionarQuebraDeRegra($"A ART N° {numero} não foi encontrada!");

            return null;
        }

        private List<SolicitacaoItemArt> ValidarAdicionarArtProcessoSolicitacaoAtendimento(int solicitacaoID, Pessoa solicitante, EServicoPF servicoID, List<string> arts, List<ArtProcessoPessoaFisica> artsProcessoPessoaFisica = null, List<SolicitacaoItemArt> solicitacaoItemArts = null)
        {
            if (servicoID == EServicoPF.Registro_de_ART_a_Posteriori && arts.Count > 1)
            {
                AdicionarQuebraDeRegra($"Não é permitido informar mais de uma ART para o serviço de {EServicoPF.Registro_de_ART_a_Posteriori.Descricao().ToLower()}!");
                return new List<SolicitacaoItemArt>();
            }

            var novaLista = solicitacaoItemArts ?? artsProcessoPessoaFisica.Select(x => new SolicitacaoItemArt
            {
                NumeroArt = x.NumeroArt,
                TipoArt = x.TipoArt,
                Contratante = x.Contratante,
                ArtID = x.ArtID,
                Art = x.Art
            }).ToList();

            var listaRetorno = new List<SolicitacaoItemArt>();
            foreach (var item in arts)
            {
                if (novaLista.Any(a => a.NumeroArt == item))
                {
                    AdicionarMensagem($"A ART N° {item} já foi adicionada!", ETipoMensagem.AVISO);
                    continue;
                }

                var art = repository.ObterPorNumero(item);
                if (art != null)
                {
                    art.VerificaSePodeSerUtilizadaEmOutroProcessoOuSolicitacao(solicitacaoID);
                    if (!art.EhValido) AdicionarQuebrasDeRegra(art.ObterMensagens());

                    switch (servicoID)
                    {
                        case EServicoPF.Baixa_de_ART:
                        case EServicoPF.Baixa_de_ART_com_Registro_de_Atestado:
                            if (art.SituacaoValorID != ESituacaoART.ATIVA)
                            {
                                AdicionarQuebraDeRegra($"A ART N° {item} não pode ser adicionada, pois não esta ativa!");
                                continue;
                            }

                            if (novaLista.Any() && !novaLista.Any(a => a.TipoArt.Equals(art.TipoArtValorID.Descricao())))
                                AdicionarQuebraDeRegra("Só é permitido adicionar ART's que sejam do mesmo tipo!");
                            break;
                        case EServicoPF.Cancelamento_de_ART:
                        case EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago:
                            if (art.SituacaoValorID != ESituacaoART.ATIVA)
                                AdicionarQuebraDeRegra($"A ART N° {item} não pode ser adicionada, pois não esta ativa!");
                            break;
                        case EServicoPF.Registro_de_Atestado:
                            if (art.SituacaoValorID != ESituacaoART.BAIXADA)
                                AdicionarQuebraDeRegra($"A ART N° {item} não pode ser adicionada, pois não esta baixada!");
                            break;
                        case EServicoPF.Registro_de_ART_a_Posteriori:
                            if (!art.EhAposteriori)
                                AdicionarQuebraDeRegra($"A ART N° {item} não pode ser adicionada, pois não é aposteriori!");

                            if (art.SituacaoValorID != ESituacaoART.CONCLUÍDA)
                                AdicionarQuebraDeRegra($"A ART N° {item} não pode ser adicionada, pois não esta concluída!");
                            break;
                    }

                    if (art.Profissional.CpfCnpj != solicitante.CpfCnpj)
                        AdicionarQuebraDeRegra($"A ART N° {item} não pertence ao profissional {solicitante.Nome}!");

                    if (EhValido) listaRetorno.Add(new SolicitacaoItemArt(art));

                    continue;
                }

                var artGalera = servicoID == EServicoPF.Registro_de_Atestado ? _artGaleraBusiness.ObterArtBaixadaPorNumero(item, solicitante.CpfCnpj) : _artGaleraBusiness.ObterArtValidaPorNumero(item, solicitante.CpfCnpj);
                if (artGalera != null)
                {
                    VerificaSeARTLegadoFoiSubstituidaNoECrea(artGalera.NumeroArt, solicitante.CpfCnpj);

                    switch (servicoID)
                    {
                        case EServicoPF.Baixa_de_ART:
                        case EServicoPF.Baixa_de_ART_com_Registro_de_Atestado:
                            if (artGalera.SituacaoValorID != ESituacaoART.ATIVA)
                            {
                                AdicionarQuebraDeRegra($"A ART N° {item} não pode ser adicionada, pois não esta ativa!");
                                continue;
                            }

                            if (novaLista.Any() && !novaLista.Any(a => a.TipoArt.Equals(artGalera.TipoArtValorID.Descricao())))
                                AdicionarQuebraDeRegra("Só é permitido adicionar ART's que sejam do mesmo tipo!");
                            break;
                        case EServicoPF.Cancelamento_de_ART:
                        case EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago:
                            if (artGalera.SituacaoValorID != ESituacaoART.ATIVA)
                                AdicionarQuebraDeRegra($"A ART N° {item} não pode ser adicionada, pois não esta válida!");
                            break;
                        case EServicoPF.Registro_de_Atestado:
                            if (artGalera.SituacaoValorID != ESituacaoART.BAIXADA)
                                AdicionarQuebraDeRegra($"A ART N° {item} não pode ser adicionada, pois não esta baixada!");
                            break;
                    }

                    if (artGalera.Profissional.CPF != solicitante.CpfCnpj)
                        AdicionarQuebraDeRegra($"A ART N° {item} não pertence ao profissional {solicitante.Nome}!");

                    if (EhValido) listaRetorno.Add(new SolicitacaoItemArt(artGalera));

                    continue;
                }

                AdicionarMensagem($"A ART N° {item} não foi encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }

            return listaRetorno;
        }
    }
}