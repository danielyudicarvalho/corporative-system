using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
using Application.ViewModel.DepartamentoAssessoriaTecnica.Processo;
using Business.Logic.Atendimento.PessoaJuridica;
using AutoMapper;
using Business.Logic.Cadastro.EmpresaSistema;
using Commons.Util;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Administracao;
using Domain.Logic.ConstantTypes.Atendimento;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.Entities.Atendimento;
using Domain.Logic.Entities.Cadastro;
using Domain.Logic.Entities.Cadastro.PF;
using Domain.Logic.Entities.Cadastro.PF.Profissional;
using Domain.Logic.Entities.Cadastro.PJ;
using Domain.Logic.Entities.Cadastro.PJ.Empresa;
using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using static System.DateTime;

namespace Business.Logic.DepartamentoAssessoriaTecnica.Processo
{
    public partial class ProcessoBusiness
    {
        public Relato ObterRelato(int relatoID)
        {
            return _relatoRepository.Obter(r => r.RelatoID == relatoID);
        }

        public void RemoverRestricaoRelato(int indice, ref List<RestricaoRelato> lista)
        {
            var r = lista[indice];
            if (r != null) lista.Remove(r);
        }

        public void SalvarRelato(IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {

            if (Entidade.ProcessoID == 0)
            {
                AdicionarQuebraDeRegra("Informe o processo!");
                return;
            }

            if (HistoricoRelato == null)
            {
                AdicionarQuebraDeRegra("Informe o relato!");
                return;
            }

            if (HistoricoRelato.AreaResponsavelProcessoID == 0)
            {
                AdicionarQuebraDeRegra("Informe a área responsável!");
                return;
            }

            Obter(Entidade.ProcessoID);
            var areaResponsavel = Entidade.AreasResponsaveisAtivas.First(ar => ar.AreaResponsavelProcessoID == HistoricoRelato.AreaResponsavelProcessoID);
            var ultimoHistorico = areaResponsavel.Historico.Last(h => !h.HistoricoRelatoProximoID.HasValue);

            if (ultimoHistorico.SituacaoValorID != ESituacaoHistoricoRelato.Relatando & ultimoHistorico.SituacaoValorID != ESituacaoHistoricoRelato.Aguardando_Relato)
            {
                AdicionarQuebraDeRegra("Não foi possível realizar o relato, pois o relato está aguardando relato ou sendo relatado!");
                return;
            }

            if (ultimoHistorico.Relato.PessoaArea.PessoaID != UsuarioLogado.PessoaID)
            {
                AdicionarQuebraDeRegra($"O relato não está atribuído para o usuário {UsuarioLogado.CPF.FormatarCPF()} - {UsuarioLogado.Nome}!");
                return;
            }

            if (areaResponsavel.SituacaoValorID == ESituacaoAreaResponsavelProcessoAtendimento.TRAMITADO)
            {
                AdicionarQuebraDeRegra("Esse relato foi tramitado para outra câmara!");
                return;
            }

            if (new[] { ESituacaoRelato.DEFERIDO, ESituacaoRelato.INDEFERIDO }.Contains(HistoricoRelato.Relato.SituacaoRelatoValorID ?? 0))
            {
                if (areaResponsavel.AreaID == EArea.PLENÁRIO.ToInt32() && !HistoricoRelato.Relato.ProfissionalSistemaConselheiroRelatorID.HasValue)
                {
                    AdicionarQuebraDeRegra("O relato deve ser atribuído a um Coordenador!");
                    return;
                }

                if (HistoricoRelato.Relato.AprovacaoAdReferendum != true)
                {
                    AdicionarQuebraDeRegra("O relato DEFERIDO/INDEFERIDO deve ter aprovação AdReferendum!");
                    return;
                }
            }

            // valida para finalizar relato
            if (HistoricoRelato.Relato.SituacaoRelatoValorID.HasValue)
            {
                if (!EstadoValidoRelato(faixaPontuacaoEmpresaEspecialApp)) return;
            }
            else // salva rascunho, por isso não valida
                HistoricoRelato.Relato.AprovacaoAdReferendum = null;

            using (var transacao = new TransactionScope())
            {
                var hRelato = new HistoricoRelato();

                if (ultimoHistorico.SituacaoValorID == ESituacaoHistoricoRelato.Relatando)
                {
                    hRelato = ultimoHistorico;
                    hRelato.DataAtualizacao = Now;
                    hRelato.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
                }
                else
                {
                    hRelato.AreaResponsavelProcessoID = ultimoHistorico.AreaResponsavelProcessoID;
                    hRelato.HistoricoRelatoAnteriorID = ultimoHistorico.HistoricoRelatoID;
                    hRelato.DataCadastro = Now;
                    hRelato.UsuarioCadastroID = UsuarioLogado.UsuarioID;
                    ultimoHistorico.HistoricoRelatoProximo = hRelato;
                }

                hRelato.Relato = hRelato.Relato ?? new Relato { PessoaAreaID = ultimoHistorico.Relato.PessoaAreaID, Restricoes = new List<RestricaoRelato>() };
                hRelato.Relato.AprovacaoAdReferendum = HistoricoRelato.Relato.AprovacaoAdReferendum;
                hRelato.Relato.DescricaoRelato = HistoricoRelato.Relato.DescricaoRelato;
                hRelato.Relato.Voto = HistoricoRelato.Relato.Voto;
                hRelato.Relato.SituacaoRelatoValorID = HistoricoRelato.Relato.SituacaoRelatoValorID;

                hRelato.ProfissionalSistemaConselheiroRelatorID = HistoricoRelato.ProfissionalSistemaConselheiroRelatorID;


                if (new[]
                {
                    EServicoPF.Desconto_Portador_de_Doença_Grave_,
                    EServicoPF.Desconto_por_Tempo_de_Registro_no_Sistema_Confea__Crea______35_anos_Masculino_e_30_anos_Feminino______,
                    EServicoPF.Baixa_de_ART,
                    EServicoPF.Baixa_de_ART_com_Registro_de_Atestado,
                    EServicoPF.Cancelamento_de_ART,
                    EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago,
                    EServicoPF.Registro_de_ART_a_Posteriori,
                    EServicoPF.Registro,
                    EServicoPF.Registro_Definitivo__________Diplomados_no_exterior,
                    EServicoPF.Anotação_de_Curso,
                    EServicoPF.Inclusão_de_Novo_Título,
                    EServicoPF.Revisão_de_Atribuição,
                    EServicoPF.Registro_de_Atestado,
                    EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo,
                    EServicoPF.Exclusão_de_Responsabilidade_Técnica
                }.Contains((EServicoPF)Entidade.Solicitacao.ServicoID))
                {
                    hRelato.Relato.RelatoPessoaFisica = hRelato.Relato.RelatoPessoaFisica ?? new RelatoPessoaFisica();
                    HistoricoRelato.Relato.RelatoPessoaFisica = HistoricoRelato.Relato.RelatoPessoaFisica ?? new RelatoPessoaFisica();
                    hRelato.Relato.RelatoPessoaFisica.DataInicioDesconto = HistoricoRelato.Relato.RelatoPessoaFisica.DataInicioDesconto;
                    hRelato.Relato.RelatoPessoaFisica.PossuiGeorreferenciamento = HistoricoRelato.Relato.RelatoPessoaFisica.PossuiGeorreferenciamento;
                    hRelato.Relato.RelatoPessoaFisica.TipoRegistroPessoaFisicaValorID = HistoricoRelato.Relato.RelatoPessoaFisica.TipoRegistroPessoaFisicaValorID;
                    hRelato.Relato.RelatoPessoaFisica.Atribuicao = HistoricoRelato.Relato.RelatoPessoaFisica.Atribuicao;

                    //Remove as art's que não podem ser mais relatadas
                    var ppf = Entidade as ProcessoPessoaFisica;
                    foreach (var item in ppf.Arts.Where(x => x.SituacaoValorID == ESituacaoArtProcessoPessoaFisica.ATIVA && x.ArtID.HasValue && new[] { ESituacaoART.SUBSTITUÍDA, ESituacaoART.CANCELADA, ESituacaoART.NULA }.Contains(x.Art.SituacaoValorID)))
                    {
                        if (hRelato.Relato.RelatoPessoaFisica.Itens.All(x => x.NumeroArt != item.NumeroArt)) continue;

                        var relatoPessoaFisicaItem = hRelato.Relato.RelatoPessoaFisica.Itens.Last(x => x.NumeroArt == item.NumeroArt);
                        hRelato.Relato.RelatoPessoaFisica.Itens.Remove(relatoPessoaFisicaItem);
                        var valido = _relatoPessoaFisicaItemRepository.Remover(relatoPessoaFisicaItem);
                        EhValido = EhValido ? valido : EhValido;
                    }
                    //Fim Remove as art's que não podem ser mais relatadas

                    foreach (var item in HistoricoRelato.Relato.RelatoPessoaFisica.Itens)
                    {
                        var relatoPessoaFisicaItem = hRelato.Relato.RelatoPessoaFisica.Itens.FirstOrDefault(ir => ir.NumeroArt == item.NumeroArt && ir.ProcessoPFExclusaoResponsabilidadeID == item.ProcessoPFExclusaoResponsabilidadeID);
                        if (relatoPessoaFisicaItem != null)
                        {
                            relatoPessoaFisicaItem.AtestadoPossuiRestricao = item.AtestadoPossuiRestricao;
                            relatoPessoaFisicaItem.AtestadoVinculadoAoProcesso = item.AtestadoVinculadoAoProcesso;
                            relatoPessoaFisicaItem.MotivoCancelamentoValorID = item.MotivoCancelamentoValorID;
                            relatoPessoaFisicaItem.MotivoIndeferimentoValorID = item.MotivoIndeferimentoValorID;
                            relatoPessoaFisicaItem.Restricao = item.Restricao;
                            relatoPessoaFisicaItem.SituacaoValorID = item.SituacaoValorID;
                        }
                        else
                            hRelato.Relato.RelatoPessoaFisica.Itens.Add(item);
                    }
                }
                else if (new[]
                {
                    EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                    EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                    EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio,
                    EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços,
                    EServicoPessoaJuridica.Visto_para_Licitação,
                    EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico,
                    EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico,
                    EServicoPessoaJuridica.Alteração_Contratual,
                    EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial,
                    EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica
                }.Contains((EServicoPessoaJuridica)Entidade.Solicitacao.ServicoID))
                {
                    hRelato.Relato.RelatoPessoaJuridica = hRelato.Relato.RelatoPessoaJuridica ?? new RelatoPessoaJuridica();
                    HistoricoRelato.Relato.RelatoPessoaJuridica = HistoricoRelato.Relato.RelatoPessoaJuridica ?? new RelatoPessoaJuridica();
                    hRelato.Relato.RelatoPessoaJuridica.DataValidade = HistoricoRelato.Relato.RelatoPessoaJuridica.DataValidade;
                    hRelato.Relato.RelatoPessoaJuridica.GrauRiscoValorID = HistoricoRelato.Relato.RelatoPessoaJuridica.GrauRiscoValorID;
                    hRelato.Relato.RelatoPessoaJuridica.Pontuacao = HistoricoRelato.Relato.RelatoPessoaJuridica.Pontuacao;

                    foreach (var item in HistoricoRelato.Relato.RelatoPessoaJuridica.Itens)
                    {
                        if (hRelato.Relato.RelatoPessoaJuridica.Itens.Any(ir => ir.ResponsavelTecnicoProcessoPessoaJuridicaID == item.ResponsavelTecnicoProcessoPessoaJuridicaID))
                            hRelato.Relato.RelatoPessoaJuridica.Itens.First(ir => ir.ResponsavelTecnicoProcessoPessoaJuridicaID == item.ResponsavelTecnicoProcessoPessoaJuridicaID).SituacaoValorID = item.SituacaoValorID;
                        else
                            hRelato.Relato.RelatoPessoaJuridica.Itens.Add(item);
                    }
                }

                // restrições de pj para colocar na empresa sistema // campo texto
                if (new[]
                {
                    EServicoPessoaJuridica.Alteração_Contratual,
                    EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico,
                    EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                    EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio,
                    EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico,
                    EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial,
                    EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica,
                    EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial,
                    EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial
                }.Contains((EServicoPessoaJuridica)Entidade.Solicitacao.ServicoID))
                {
                    hRelato.Relato.RelatoPessoaJuridica = hRelato.Relato.RelatoPessoaJuridica ?? new RelatoPessoaJuridica();
                    HistoricoRelato.Relato.RelatoPessoaJuridica = HistoricoRelato.Relato.RelatoPessoaJuridica ?? new RelatoPessoaJuridica();
                    hRelato.Relato.RelatoPessoaJuridica.RestricaoPJ = HistoricoRelato.Relato.RelatoPessoaJuridica.RestricaoPJ;
                }

                // restrições de pf para colocar na título do profissional do sistema // campo texto
                if (new[]
                {
                    EServicoPF.Registro,
                    EServicoPF.Inclusão_de_Novo_Título,
                    EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo,
                    EServicoPF.Revisão_de_Atribuição
                }.Contains((EServicoPF)Entidade.Solicitacao.ServicoID))
                {
                    hRelato.Relato.RelatoPessoaFisica = hRelato.Relato.RelatoPessoaFisica ?? new RelatoPessoaFisica();
                    HistoricoRelato.Relato.RelatoPessoaFisica = HistoricoRelato.Relato.RelatoPessoaFisica ?? new RelatoPessoaFisica();
                    hRelato.Relato.RelatoPessoaFisica.Restricao = HistoricoRelato.Relato.RelatoPessoaFisica.Restricao;
                }

                CriarVotoProcesso(ultimoHistorico.AreaResponsavelProcesso.Processo);

                hRelato.SituacaoValorID = HistoricoRelato.Relato.SituacaoRelatoValorID.HasValue ? ESituacaoHistoricoRelato.Relatado : ESituacaoHistoricoRelato.Relatando;

                // ultimoHistorico pode ser o proprio Relatando já existente ou
                // o aguardando relato que tem o novo historico do relato
                // a referencia para o preenchimento fica com o hRelato
                EhValido = _historicoRelatoBusiness.Atualizar(ultimoHistorico);
                if (!EhValido)
                {
                    AdicionarQuebraDeRegra("Não foi possível salvar o relato!");
                    transacao.Dispose();
                    return;
                }

                // se finalizou o relato, é criado o novo passo no historico do relato
                if (hRelato.SituacaoValorID == ESituacaoHistoricoRelato.Relatado)
                {
                    hRelato.HistoricoRelatoProximo = PrepararProximoHistoricoAposRelato(hRelato);

                    EhValido = _historicoRelatoBusiness.Atualizar(hRelato);
                    if (!EhValido)
                    {
                        AdicionarQuebraDeRegra("Não foi possível salvar o relato!");
                        transacao.Dispose();
                        return;
                    }
                }

                if (hRelato.HistoricoRelatoProximo?.DiligenciaRelatoID != null && hRelato.HistoricoRelatoProximo.DiligenciaRelato.AreaDiligenciaID.HasValue)
                    hRelato.HistoricoRelatoProximo.DiligenciaRelato.AreaDiligencia = _areaDiligenciaBusiness.Obter(hRelato.HistoricoRelatoProximo.DiligenciaRelato.AreaDiligenciaID.Value);

                transacao.Complete();
                AdicionarMensagemDeSucesso("Relato salvo com sucesso!");
            }
        }

        public HistoricoRelatoViewModel CarregarViewModelRelato(int areaResponsavelProcessoID, int? historicoRelatoID, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {
            var areaResponsavel = ObterAreaResponsavelProcesso(areaResponsavelProcessoID);
            var viewModel = historicoRelatoID.HasValue ? Mapper.Map<HistoricoRelatoViewModel>(areaResponsavel.Historico.First(h => h.HistoricoRelatoID == historicoRelatoID.Value)) : new HistoricoRelatoViewModel
            {
                HistoricoRelatoAnterior = Mapper.Map<HistoricoRelatoViewModel>(areaResponsavel.Historico.Last(h => h.HistoricoRelatoProximoID.HasValue))
            };

            //vm.AreaResponsavelProcesso = Mapper.Map<AreaResponsavelProcessoViewModel>(areaResponsavel);
            viewModel.Relato = viewModel.Relato ?? new RelatoViewModel();
            viewModel.Relato.Processo = Mapper.Map<ProcessoViewModel>(areaResponsavel.Processo);
            viewModel.Relato.ServicoID = areaResponsavel.Processo.Solicitacao.ServicoID;
            viewModel.Relato.ProcessoID = areaResponsavel.ProcessoID;
            viewModel.Relato.AreaResponsavelProcessoID = areaResponsavelProcessoID;
            viewModel.Relato.AreaID = areaResponsavel.AreaID;
            viewModel.ServicoID = areaResponsavel.Processo.Solicitacao.ServicoID;
            viewModel.ProcessoID = areaResponsavel.ProcessoID;

            if (areaResponsavel.Processo.Solicitacao.Pessoa is PessoaFisica)
            {
                viewModel.TipoPessoaRelato = ETipoPessoa.FÍSICA;

                var processoPessoaFisica = (ProcessoPessoaFisica)areaResponsavel.Processo;
                viewModel.Relato.RelatoPessoaFisica = viewModel.Relato.RelatoPessoaFisica ?? new RelatoPessoaFisicaViewModel();

                if (new[]
                {
                    EServicoPF.Desconto_por_Tempo_de_Registro_no_Sistema_Confea__Crea______35_anos_Masculino_e_30_anos_Feminino______,
                    EServicoPF.Baixa_de_ART,
                    EServicoPF.Baixa_de_ART_com_Registro_de_Atestado,
                    EServicoPF.Cancelamento_de_ART,
                    EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago,
                    EServicoPF.Registro_de_ART_a_Posteriori,
                    EServicoPF.Registro_de_Atestado
                }.Contains((EServicoPF)areaResponsavel.Processo.Solicitacao.ServicoID))
                {
                    var artsAtivas = processoPessoaFisica.Arts.Where(x => x.SituacaoValorID == ESituacaoArtProcessoPessoaFisica.ATIVA).ToList();

                    var artsInvalidasParaRelatar = artsAtivas.Where(x => x.ArtID.HasValue && new[] { ESituacaoART.SUBSTITUÍDA, ESituacaoART.CANCELADA, ESituacaoART.NULA }.Contains(x.Art.SituacaoValorID)).Select(x => x.NumeroArt);
                    var artsRelato = viewModel.Relato.RelatoPessoaFisica.Itens.Select(x => x.NumeroArt);

                    viewModel.Relato.RelatoPessoaFisica.Itens = viewModel.Relato.RelatoPessoaFisica.Itens.Where(x => !artsInvalidasParaRelatar.Contains(x.NumeroArt)).ToList();

                    foreach (var item in artsAtivas.Where(x => !artsRelato.Contains(x.NumeroArt) && !artsInvalidasParaRelatar.Contains(x.NumeroArt)))
                    {
                        if (viewModel.Relato.RelatoPessoaFisica.Itens.Any(x => x.NumeroArt == item.NumeroArt) && !artsAtivas.Any(x => x.NumeroArt == item.NumeroArt && x.Contratante != item.Contratante)) continue;

                        viewModel.Relato.RelatoPessoaFisica.Itens.Add(new RelatoPessoaFisicaItemViewModel { NumeroArt = item.NumeroArt, MotivoCancelamentoValorID = item?.SolicitacaoItemArt?.Solicitacao?.MotivoCancelamentoArtValorID });
                    }
                }

                if (EServicoPF.Exclusão_de_Responsabilidade_Técnica == (EServicoPF)areaResponsavel.Processo.Solicitacao.ServicoID)
                {
                    foreach (var item in processoPessoaFisica.ResponsabilidadesTecnicasExclusaoAtivas)
                    {
                        if (viewModel.Relato.RelatoPessoaFisica.Itens.Any(x => item.EmpresaSistemaID == x.EmpresaSistemaID && item.TituloProfissionalID == x.TituloProfissionalID && item.NumeroArt == x.NumeroArt)) continue;

                        viewModel.Relato.RelatoPessoaFisica.Itens.Add(new RelatoPessoaFisicaItemViewModel
                        {
                            NumeroArt = item.NumeroArt,
                            EmpresaSistemaID = item.EmpresaSistemaID,
                            NomeEmpresa = item.EmpresaSistema.RazaoSocial,
                            TituloProfissionalID = item.TituloProfissionalID,
                            DescricaoTitulo = item.TituloProfissional.ObterDescricaoTitulo(((ProfissionalSistema)processoPessoaFisica.Solicitacao.Pessoa).TipoSexoID),
                            ProcessoPFExclusaoResponsabilidadeID = item.ProcessoPFExclusaoResponsabilidadeID
                        });
                    }
                }

                if (areaResponsavel.Processo.Solicitacao.Pessoa is ProfissionalSistema profissionalSistema)
                {
                    if (string.IsNullOrWhiteSpace(viewModel.Relato.RelatoPessoaFisica.Restricao))
                    {
                        var restricao = profissionalSistema.TitulosValidos.Where(t => t.TituloProfissionalID == areaResponsavel.TituloProfissionalID).Select(t => t.Restricao).FirstOrDefault() ?? profissionalSistema.Titulos.Where(t => t.TituloProfissionalID == areaResponsavel.TituloProfissionalID).Select(t => t.Restricao).FirstOrDefault();
                        viewModel.Relato.RelatoPessoaFisica.Restricao = restricao;
                    }

                    if (string.IsNullOrWhiteSpace(viewModel.Relato.RelatoPessoaFisica.Atribuicao))
                    {
                        var atribuicao = profissionalSistema.TitulosValidos.Where(t => t.TituloProfissionalID == areaResponsavel.TituloProfissionalID).Select(t => t.Atribuicao).FirstOrDefault() ?? profissionalSistema.Titulos.Where(t => t.TituloProfissionalID == areaResponsavel.TituloProfissionalID).Select(t => t.Atribuicao).FirstOrDefault();
                        viewModel.Relato.RelatoPessoaFisica.Atribuicao = atribuicao;
                    }
                }

                if (!new[] { EServicoPF.Registro, EServicoPF.Registro_Definitivo__________Diplomados_no_exterior, EServicoPF.Anotação_de_Curso, EServicoPF.Inclusão_de_Novo_Título, EServicoPF.Revisão_de_Atribuição }.Contains((EServicoPF)areaResponsavel.Processo.Solicitacao.ServicoID)
                    || viewModel.Relato.RelatoPessoaFisica.TipoRegistroPessoaFisicaValorID.HasValue) return viewModel;

                var tituloProcessoPessoaFisica = processoPessoaFisica.TitulosAtivos.FirstOrDefault(t => t.TituloProfissionalID == areaResponsavel.TituloProfissionalID);
                if (tituloProcessoPessoaFisica != null) viewModel.Relato.RelatoPessoaFisica.TipoRegistroPessoaFisicaValorID = tituloProcessoPessoaFisica.TipoRegistroPessoaFisicaValorID;
            }
            else
            {
                viewModel.TipoPessoaRelato = ETipoPessoa.JURÍDICA;
                viewModel.TipoEmpresaValorID = ((PessoaJuridica)areaResponsavel.Processo.Solicitacao.Pessoa).TipoEmpresaValorID;

                var solicitacaoPessoaJuridica = new SolicitacaoPessoaJuridicaBusiness().Obter(areaResponsavel.ProcessoID);
                var processoPessoaJuridica = (ProcessoPessoaJuridica)areaResponsavel.Processo;
                viewModel.Relato.RelatoPessoaJuridica = viewModel.Relato.RelatoPessoaJuridica ?? new RelatoPessoaJuridicaViewModel();
                viewModel.Relato.RelatoPessoaJuridica.NumeroDeEmpregados = solicitacaoPessoaJuridica?.NumeroEmpregados ?? 0;
                viewModel.Relato.RelatoPessoaJuridica.CapitalSocial = (processoPessoaJuridica?.Solicitacao.Pessoa as PessoaJuridica)?.CapitalSocial ?? 0;

                var faixaPontuacaoNumeroEmpregadoEmpresaEspecial = faixaPontuacaoEmpresaEspecialApp.ObterAtivoPor(ETipoFaixaPontuacaoEmpresaEspecial.Número_de_Empregados, viewModel.Relato.RelatoPessoaJuridica.NumeroDeEmpregados);
                if (!faixaPontuacaoNumeroEmpregadoEmpresaEspecial.EhValido)
                    viewModel.AdicionarMensagens(faixaPontuacaoNumeroEmpregadoEmpresaEspecial.ObterMensagens());
                else
                    viewModel.Relato.RelatoPessoaJuridica.PontuacaoNumeroEmpregados = faixaPontuacaoNumeroEmpregadoEmpresaEspecial.Ponto;

                var faixaPontuacaoCapitalSocialEmpresaEspecial = faixaPontuacaoEmpresaEspecialApp.ObterAtivoPor(ETipoFaixaPontuacaoEmpresaEspecial.Capital_Social, viewModel.Relato.RelatoPessoaJuridica.CapitalSocial);
                if (!faixaPontuacaoCapitalSocialEmpresaEspecial.EhValido)
                    viewModel.AdicionarMensagens(faixaPontuacaoCapitalSocialEmpresaEspecial.ObterMensagens());
                else
                    viewModel.Relato.RelatoPessoaJuridica.PontuacaoCapitalSocial = faixaPontuacaoCapitalSocialEmpresaEspecial.Ponto;

                if (new[]
                {
                    EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                    EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                    EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio,
                    EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços,
                    EServicoPessoaJuridica.Visto_para_Licitação,
                    EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico,
                    EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico,
                    EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial,
                    EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica
                }.Contains((EServicoPessoaJuridica)areaResponsavel.Processo.Solicitacao.ServicoID))
                {
                    var responsaveisRelato = viewModel.Relato.RelatoPessoaJuridica.Itens.Select(x => x.ResponsavelTecnicoProcessoPessoaJuridicaID);
                    var rpjItens = processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Where(x => x.TituloProfissional != null
                        && x.TituloProfissional.ModalidadeCurso.AreasModalidadesCurso.Any(am => am.AreaID == areaResponsavel.AreaID)
                        && x.SituacaoValorID == ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO
                        && !responsaveisRelato.Contains(x.ResponsavelTecnicoProcessoPessoaJuridicaID)).Select(a =>
                        new RelatoPessoaJuridicaItemViewModel
                        {
                            ResponsavelTecnicoProcessoPessoaJuridicaID = a.ResponsavelTecnicoProcessoPessoaJuridicaID,
                            ResponsavelTecnicoProcessoPessoaJuridica   = a
                        });

                    if (!responsaveisRelato.Any())
                    {
                        rpjItens = processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica
                                    .Where(x => x.ResponsavelTecnico.TitulosAtivos.Any(t => t.TituloProfissional.ModalidadeCurso.AreasModalidadesCurso.Any(am => am.AreaID == areaResponsavel.AreaID)))
                                    .Select(a =>
                        new RelatoPessoaJuridicaItemViewModel
                        {
                            ResponsavelTecnicoProcessoPessoaJuridicaID = a.ResponsavelTecnicoProcessoPessoaJuridicaID,
                            ResponsavelTecnicoProcessoPessoaJuridica = a
                        });

                    }

                    viewModel.Relato.RelatoPessoaJuridica.Itens.AddRange(rpjItens);
                    var msg = string.Empty;

                    var responsavelSemTitulo = processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Where(x => !x.TituloProfissionalID.HasValue && x.SituacaoValorID == ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO).ToList();
                    if (responsavelSemTitulo.Any())
                    {
                        msg = "Atenção! Existe profissional sem título informado na montagem de processo! Por favor, diligencie para que o atendimento possa atualizar esta informação! Profissionais: ";
                        foreach (var item in responsavelSemTitulo)
                            msg += $"{item.ResponsavelTecnico.CpfCnpj.FormatarIeCpfCnpj()} - {item.ResponsavelTecnico.Nome}; ";

                        msg += "";
                    }

                    var responsaveisComTituloQueNaoPertencemCamaraRelato = processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Where(x =>
                        x.SituacaoValorID == ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO
                        && x.TituloProfissionalID.HasValue
                        && x.TituloProfissional.ModalidadeCurso.AreasModalidadesCurso.All(y => y.AreaID != areaResponsavel.AreaID)
                        && !x.TituloProfissional.ModalidadeCurso.AreasModalidadesCurso.Any(y => areaResponsavel.Processo.AreasResponsaveisAtivas.Any(z => y.AreaID == z.AreaID))).ToList();

                    if (responsaveisComTituloQueNaoPertencemCamaraRelato.Any())
                    {
                        msg = "Atenção!";
                        foreach (var responsavelTecnicoProcessoPessoaJuridica in responsaveisComTituloQueNaoPertencemCamaraRelato)
                            msg += $"<p>O título {responsavelTecnicoProcessoPessoaJuridica.TituloProfissional.ObterDescricaoTitulo(responsavelTecnicoProcessoPessoaJuridica.ResponsavelTecnico.TipoSexoID)} do profissional {responsavelTecnicoProcessoPessoaJuridica.ResponsavelTecnico.Nome}, não pertence a nenhuma das seguintes câmaras \'{string.Join(",", areaResponsavel.Processo.AreasResponsaveisAtivas.Select(a => a.Area.Descricao))}\'<p>";

                        msg += " O problema poderá ser solucionado tramitando o relato atual para a câmara correspondente ao título do profissional.";
                    }

                    if (!string.IsNullOrWhiteSpace(msg)) viewModel.AdicionarMensagem(msg, ETipoMensagem.INFORMATIVO);
                }

                if (string.IsNullOrWhiteSpace(viewModel.Relato.RelatoPessoaJuridica.RestricaoPJ) && areaResponsavel.Processo.Solicitacao.Pessoa is EmpresaSistema empresaSistema)
                    viewModel.Relato.RelatoPessoaJuridica.RestricaoPJ = empresaSistema.Restricao;
            }

            return viewModel;
        }

        private bool EstadoValidoRelato(IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp, bool ehDeferimentoAdReferendum = false, HistoricoRelato relatado = null)
        {
            relatado = relatado ?? HistoricoRelato;
            if (Entidade.AreasResponsaveis.First(ar => ar.AreaResponsavelProcessoID == relatado.AreaResponsavelProcessoID).SituacaoValorID == ESituacaoAreaResponsavelProcessoAtendimento.TRAMITADO)
            {
                AdicionarQuebraDeRegra("Esse relato foi tramitado para outra câmara!");
                return false;
            }

            if (new[] { ESituacaoRelato.DILIGÊNCIA_EXTERNA, ESituacaoRelato.DILIGÊNCIA_INTERNA }.Contains(relatado.Relato.SituacaoRelatoValorID.Value))
            {
                if (relatado.DiligenciaRelato == null)
                    AdicionarQuebraDeRegra("Informe a diligência!");
                else
                {
                    if (string.IsNullOrWhiteSpace(relatado.DiligenciaRelato.Motivo))
                        AdicionarQuebraDeRegra($"Informe o motivo da {relatado.Relato.SituacaoRelatoValorID.Descricao()}!");

                    if (relatado.Relato.SituacaoRelatoValorID.Value == ESituacaoRelato.DILIGÊNCIA_INTERNA && (!relatado.DiligenciaRelato.AreaDiligenciaID.HasValue || relatado.DiligenciaRelato.AreaDiligenciaID == 0))
                        AdicionarQuebraDeRegra($"Informe a área da {relatado.Relato.SituacaoRelatoValorID.Descricao()}!");
                }
            }

            if (new[] {ESituacaoRelato.DEFERIDO, ESituacaoRelato.INDEFERIDO}.Contains(relatado.Relato.SituacaoRelatoValorID ?? 0))
            {
                // validacao comum entre os dois tipos de relato
                if (string.IsNullOrWhiteSpace(relatado.Relato.DescricaoRelato))
                    AdicionarQuebraDeRegra("Informe o relato!");

                if (string.IsNullOrWhiteSpace(relatado.Relato.Voto))
                    AdicionarQuebraDeRegra("Informe o voto!");
            }

            //somente executar as validações quando for deferido
            if (ESituacaoRelato.DEFERIDO == relatado.Relato.SituacaoRelatoValorID || ehDeferimentoAdReferendum)
            {
                if (Entidade.Solicitacao.ServicoID != (int)EServicoPF.Registro_Definitivo__________Diplomados_no_exterior)
                {
                    if (!relatado.Relato.AprovacaoAdReferendum.HasValue)
                        AdicionarQuebraDeRegra("Informe a aprovação ad referendum!");
                }

                switch (Entidade.Solicitacao.ServicoID)
                {
                    case (int)EServicoPF.Registro:
                    case (int)EServicoPF.Inclusão_de_Novo_Título:
                    case (int)EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo:
                    case (int)EServicoPF.Revisão_de_Atribuição:
                    case (int)EServicoPessoaJuridica.Alteração_Contratual:
                    case (int)EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico:
                    case (int)EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica:
                    case (int)EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio:
                    case (int)EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico:
                    case (int)EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica:
                    case (int)EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial:
                    case (int)EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial:
                        break;
                    default:
                        if (!string.IsNullOrWhiteSpace(relatado.Relato.RelatoPessoaFisica?.Restricao.RemoveTagHtml()) || !string.IsNullOrWhiteSpace(relatado.Relato.RelatoPessoaJuridica?.RestricaoPJ.RemoveTagHtml()))
                            AdicionarQuebraDeRegra($"O tipo de serviço {Entidade.Solicitacao.Servico.Descricao} não permite adicionar restrições!");
                        break;
                }

                if (Entidade?.Solicitacao?.Servico == null)
                {
                    AdicionarQuebraDeRegra("Informe o processo!");
                }

                // inicio da validacao especifica por tipo de pessoa
                if (Entidade.Solicitacao.Servico.TipoPessoaValorID == ETipoPessoa.FÍSICA)
                {
                    // servicos que precisam de RelatoPessoaFisica
                    if (new[]
                    {
                        EServicoPF.Cancelamento_de_ART,
                        EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago,
                        EServicoPF.Baixa_de_ART,
                        EServicoPF.Baixa_de_ART_com_Registro_de_Atestado,
                        EServicoPF.Desconto_por_Tempo_de_Registro_no_Sistema_Confea__Crea______35_anos_Masculino_e_30_anos_Feminino______,
                        EServicoPF.Registro_de_Atestado,
                        EServicoPF.Registro,
                        EServicoPF.Registro_Definitivo__________Diplomados_no_exterior,
                        EServicoPF.Anotação_de_Curso,
                        EServicoPF.Inclusão_de_Novo_Título,
                        EServicoPF.Revisão_de_Atribuição,
                        EServicoPF.Desconto_Portador_de_Doença_Grave_,
                        EServicoPF.Exclusão_de_Responsabilidade_Técnica
                    }.Contains((EServicoPF)Entidade.Solicitacao.ServicoID))
                    {
                        if (relatado.Relato.RelatoPessoaFisica == null)
                        {
                            AdicionarQuebraDeRegra("Informe o relato da Pessoa Física!");
                            return false;
                        }
                    }

                    if (new[]
                    {
                        EServicoPF.Registro,
                        EServicoPF.Registro_Definitivo__________Diplomados_no_exterior,
                        EServicoPF.Anotação_de_Curso,
                        EServicoPF.Inclusão_de_Novo_Título,
                        EServicoPF.Revisão_de_Atribuição,
                        EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo
                    }.Contains((EServicoPF)Entidade.Solicitacao.ServicoID))
                    {
                        if (!relatado.Relato.RelatoPessoaFisica.TipoRegistroPessoaFisicaValorID.HasValue)
                            AdicionarQuebraDeRegra("Informe o tipo do título!");

                        if (string.IsNullOrWhiteSpace(relatado.Relato.RelatoPessoaFisica.Atribuicao))
                            AdicionarQuebraDeRegra("Informe o texto da atribuição!");
                    }

                    if (new[]
                    {
                        EServicoPF.Desconto_Portador_de_Doença_Grave_,
                        EServicoPF.Desconto_por_Tempo_de_Registro_no_Sistema_Confea__Crea______35_anos_Masculino_e_30_anos_Feminino______
                    }.Contains((EServicoPF)Entidade.Solicitacao.ServicoID))
                    {
                        if (relatado.Relato.SituacaoRelatoValorID == ESituacaoRelato.DEFERIDO)
                        {
                            if (!relatado.Relato.RelatoPessoaFisica.DataInicioDesconto.HasValue)
                                AdicionarQuebraDeRegra("A data de início do desconto é obrigatória em caso de deferimento do processo!");
                            else if (relatado.Relato.RelatoPessoaFisica.DataInicioDesconto < Today)
                                AdicionarQuebraDeRegra("A data de início do desconto não pode ser retroativa!");
                        }
                        else if (relatado.Relato.SituacaoRelatoValorID == ESituacaoRelato.INDEFERIDO)
                        {
                            if (relatado.Relato.RelatoPessoaFisica.DataInicioDesconto.HasValue)
                                AdicionarQuebraDeRegra("Somente informe data de início do desconto em caso de deferimento do processo!");
                        }
                    }

                    // servicos que precisam de ART's
                    if (new[]
                    {
                        EServicoPF.Cancelamento_de_ART,
                        EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago,
                        EServicoPF.Baixa_de_ART,
                        EServicoPF.Baixa_de_ART_com_Registro_de_Atestado,
                        EServicoPF.Registro_de_Atestado,
                        EServicoPF.Registro_de_ART_a_Posteriori
                    }.Contains((EServicoPF)Entidade.Solicitacao.ServicoID))
                    {
                        if (!relatado.Relato.RelatoPessoaFisica.Itens.Any())
                        {
                            AdicionarQuebraDeRegra("Informe a(s) ART's!");
                            return false;
                        }
                    }

                    // servicos que precisam de Responsabilidade Técnica
                    if (EServicoPF.Exclusão_de_Responsabilidade_Técnica == (EServicoPF)Entidade.Solicitacao.ServicoID)
                    {
                        if (!relatado.Relato.RelatoPessoaFisica.Itens.Any())
                        {
                            AdicionarQuebraDeRegra("Informe a(s) responsabilidade(s) técnica(s)!");
                            return false;
                        }
                    }

                    if (new[]
                    {
                        EServicoPF.Baixa_de_ART,
                        EServicoPF.Baixa_de_ART_com_Registro_de_Atestado,
                        EServicoPF.Cancelamento_de_ART,
                        EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago,
                        EServicoPF.Exclusão_de_Responsabilidade_Técnica
                    }.Contains((EServicoPF)Entidade.Solicitacao.ServicoID))
                    {
                        foreach (var itemRelato in relatado.Relato.RelatoPessoaFisica.Itens)
                        {
                            if (new[] { EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago, EServicoPF.Cancelamento_de_ART }.Contains((EServicoPF)Entidade.Solicitacao.ServicoID))
                            {
                                if (!itemRelato.MotivoCancelamentoValorID.HasValue)
                                    AdicionarQuebraDeRegra($"O motivo do cancelamento da ART Nº {itemRelato.NumeroArt} deve ser informado!");
                            }
                            else if (new[] { EServicoPF.Baixa_de_ART, EServicoPF.Baixa_de_ART_com_Registro_de_Atestado }.Contains((EServicoPF)Entidade.Solicitacao.ServicoID))
                            {
                                if (!itemRelato.SituacaoValorID.HasValue)
                                {
                                    AdicionarQuebraDeRegra($"A situação da ART Nº {itemRelato.NumeroArt} deve ser informada!");
                                    continue;
                                }

                                if (itemRelato.SituacaoValorID.Value == ESituacaoRelatoPessoaFisicaItem.DEFERIR)
                                {
                                    if ((itemRelato.AtestadoPossuiRestricao ?? false) && string.IsNullOrWhiteSpace(itemRelato.Restricao))
                                    {
                                        AdicionarQuebraDeRegra($"A restrição da ART Nº {itemRelato.NumeroArt} deve ser informada!");
                                        continue;
                                    }
                                }

                                if (itemRelato.SituacaoValorID.Value == ESituacaoRelatoPessoaFisicaItem.INDEFERIR && !itemRelato.MotivoIndeferimentoValorID.HasValue)
                                    AdicionarQuebraDeRegra($"O motivo do indeferimento da ART Nº {itemRelato.NumeroArt} deve ser informado!");
                            }
                            else if (EServicoPF.Exclusão_de_Responsabilidade_Técnica == (EServicoPF)Entidade.Solicitacao.ServicoID && !itemRelato.SituacaoValorID.HasValue)
                                AdicionarQuebraDeRegra($"A situação da Responsabilidade Técnica da ART Nº {itemRelato.NumeroArt} deve ser informada!");
                        }
                    }
                }
                else if (Entidade.Solicitacao.Servico.TipoPessoaValorID == ETipoPessoa.JURÍDICA)
                {
                    var pessoaJuridica = (PessoaJuridica)Entidade.Solicitacao.Pessoa;
                    var ehEspecial = pessoaJuridica.TipoEmpresaValorID == ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA || new[]
                    {
                        EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                        EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial
                    }.Contains((EServicoPessoaJuridica)Entidade.Solicitacao.ServicoID);

                    if (EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica != (EServicoPessoaJuridica)Entidade.Solicitacao.ServicoID)
                    {
                        // serviços que precisam de RelatoPessoaJuridica
                        if ((ehEspecial || new[]
                        {
                            EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços,
                            EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                            EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio,
                            EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico,
                            EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico,
                            EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica
                        }.Contains((EServicoPessoaJuridica)Entidade.Solicitacao.ServicoID)) && relatado.Relato.RelatoPessoaJuridica == null)
                            AdicionarQuebraDeRegra("Informe o relato da Pessoa Jurídica!");

                        if (!new[]
                        {
                            EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico,
                            EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico,
                            EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica

                        }.Contains((EServicoPessoaJuridica)Entidade.Solicitacao.ServicoID)
                        && ehEspecial || EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços == (EServicoPessoaJuridica)Entidade.Solicitacao.ServicoID)
                        {
                            if (!ehEspecial)
                            {
                                if (!relatado.Relato.RelatoPessoaJuridica.DataValidade.HasValue)
                                    AdicionarQuebraDeRegra("A data de validade deve ser informada!");
                                else if (relatado.Relato.RelatoPessoaJuridica.DataValidade < Today)
                                    AdicionarQuebraDeRegra("A data de validade não pode ser retroativa!");
                            }

                            if (EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços != (EServicoPessoaJuridica)Entidade.Solicitacao.ServicoID)
                            {
                                //somente validar quando a empresa for especial
                                if (ehEspecial || (EServicoPessoaJuridica)Entidade.Solicitacao.ServicoID != EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços)
                                {
                                    if (!relatado.Relato.RelatoPessoaJuridica.GrauRiscoValorID.HasValue)
                                        AdicionarQuebraDeRegra("Informe o grau de risco!");
                                    else
                                    {
                                        var pontuacaoEmpresaEspecial = faixaPontuacaoEmpresaEspecialApp.CalcularPontuacaoEmpresa(Entidade.Solicitacao.SolicitacaoPessoaJuridica.NumeroEmpregados ?? 0, pessoaJuridica.CapitalSocial ?? 0, relatado.Relato.RelatoPessoaJuridica.GrauRiscoValorID.Value);
                                        if (!pontuacaoEmpresaEspecial.EhValido)
                                            AdicionarQuebrasDeRegra(pontuacaoEmpresaEspecial.ObterMensagens());
                                        else
                                            relatado.Relato.RelatoPessoaJuridica.Pontuacao = pontuacaoEmpresaEspecial.Ponto;
                                    }
                                }
                            }
                        }

                        if (!EhValido) return false;

                        if (new[]
                        {
                            EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial,
                            EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                            EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                            EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços,
                            EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico,
                            EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico,
                            EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica,
                            EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio
                        }.Contains((EServicoPessoaJuridica)Entidade.Solicitacao.ServicoID))
                        {
                            if (!relatado.Relato.RelatoPessoaJuridica.Itens.Any())
                            {
                                AdicionarQuebraDeRegra("Não foi possível carregar os responsáveis técnicos!");
                                return false;
                            }

                            if (relatado.Relato.RelatoPessoaJuridica.Itens.All(s => s.SituacaoValorID != ESituacaoRelatoPessoaJuridicaItem.DEFERIR))
                            {
                                AdicionarQuebraDeRegra("Ao menos 1 responsável técnico deve ser deferido para a realização da aprovação ad referendum!");
                                return false;
                            }

                            var responsavelTecnicoProcessoPessoaJuridicaBusiness = new ResponsavelTecnicoProcessoPessoaJuridicaBusiness();
                            var votacao = Entidade.VotacoesProcessoValidas.FirstOrDefault(x => x.AreaResponsavelProcessoID == relatado.AreaResponsavelProcessoID);
                            var executouRotina = false;

                            if (votacao != null) executouRotina = votacao.ExecutouRotina ?? false;

                            foreach (var itemRelato in relatado.Relato.RelatoPessoaJuridica.Itens)
                            {
                                responsavelTecnicoProcessoPessoaJuridicaBusiness.Obter(itemRelato.ResponsavelTecnicoProcessoPessoaJuridicaID);
                                if (!itemRelato.SituacaoValorID.HasValue)
                                {
                                    AdicionarQuebraDeRegra($"A situação d{(responsavelTecnicoProcessoPessoaJuridicaBusiness.Entidade.ResponsavelTecnico.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Responsável Tecnic{(responsavelTecnicoProcessoPessoaJuridicaBusiness.Entidade.ResponsavelTecnico.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} {responsavelTecnicoProcessoPessoaJuridicaBusiness.Entidade.ResponsavelTecnico.Nome} deve ser informada!");
                                    continue;
                                }

                                if (executouRotina || EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico == (EServicoPessoaJuridica)Entidade.Solicitacao.ServicoID) continue;

                                var empresaSistemaEspecialBusiness = new EmpresaSistemaEspecialBusiness();
                                if (empresaSistemaEspecialBusiness.DeveValidarPorSomaDePontos((EServicoPessoaJuridica)Entidade.Solicitacao.ServicoID, responsavelTecnicoProcessoPessoaJuridicaBusiness.Entidade.ResponsavelTecnico, Entidade.Solicitacao.Pessoa as PessoaJuridica))
                                {
                                    VerificaSeDeveValidarPorSomaDePontos(faixaPontuacaoEmpresaEspecialApp, empresaSistemaEspecialBusiness, responsavelTecnicoProcessoPessoaJuridicaBusiness.Entidade, Entidade.Solicitacao.SolicitacaoPessoaJuridica, relatado.Relato.RelatoPessoaJuridica.GrauRiscoValorID);
                                    continue;
                                }

                                //VerificaSeDeveRequererExcepcionalidade(responsavelTecnicoProcessoPessoaJuridicaBusiness.Entidade, Entidade.Solicitacao.SolicitacaoPessoaJuridica);
                            }
                        }
                    }
                }
            }

            return EhValido;
        }
    }
}