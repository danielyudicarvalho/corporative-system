namespace Business.Logic.DepartamentoAssessoriaTecnica.Processo
{
    using Administracao;
    using Atendimento.MontagemProcesso;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using Repository.Logic.Modules.Atendimento;
    using Repository.Logic.Modules.IAtendimento;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public class ProcessoInserirTramitarAreaBusiness : BaseProcessoAtendimentoBusiness
    {
        private IProcessoRepository _repository;
        private IProcessoRepository repository => _repository ?? (_repository = new ProcessoRepository());

        public ProcessoInserirTramitarArea ProcessoInserirTramitarArea;

        public Processo Obter(int id)
        {
            return repository.Obter(p => p.ProcessoID == id);
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public bool PodeInserirArea(int processoID)
        {
            Entidade = Obter(processoID);
            if (Entidade == null)
            {
                AdicionarMensagem("Processo não encontrado!", ETipoMensagem.ERRO);
                return EhValido = false;
            }

            if (Entidade.SituacaoValorID == ESituacaoProcessoAtendimento.FINALIZADO)
            {
                AdicionarMensagem("Este processo está finalizado!", ETipoMensagem.ERRO);
                return EhValido = false;
            }

            if (Entidade.AreasResponsaveisAtivas.Any(ar => ar.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_Ad_Referendum_Realizada &&
                                                                                 h.AprovacaoAdReferendumID.HasValue &&
                                                                                 h.AprovacaoAdReferendum.SituacaoValorID == ESituacaoAprovacaoAdReferendum.DEFERIR)))
            {
                AdicionarMensagem("Não é possível adicionar uma Área, pois já existe um Ad Referendum deferido para esse processo!", ETipoMensagem.ERRO);
                return EhValido = false;
            }


            if (Entidade.AreasResponsaveisAtivas.Any(ar => ar.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_da_Câmara_Realizada && h.RespostaRelatoCamara.FoiDeferidoOuIndeferido())))
            {
                AdicionarMensagem("Não é possível adicionar uma Área, pois já teve um relato aprovado pela câmara!", ETipoMensagem.ERRO);
                return EhValido = false;
            }

            if (Entidade.AreasResponsaveisAtivas.Any(ar => ar.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_do_Plenário_Realizada)))
            {
                AdicionarMensagem("Não é possível adicionar uma Área, pois já teve um relato aprovado pelo Plenário!", ETipoMensagem.ERRO);
                return EhValido = false;
            }

            if (Entidade.VotacoesProcesso.Any(vp => vp.ExecutouRotina.HasValue && vp.ExecutouRotina.Value))
            {
                AdicionarMensagem("Não é possível tramitar para outra Área, pois já executou a rotina de deferimento!", ETipoMensagem.ERRO);
                return EhValido = false;
            }

            return EhValido;
        }

        public void InserirAreaRelato()
        {
            using (var transacao = new TransactionScope())
            {
                if (!EstadoValidoInserirArea()) return;

                var ar = new AreaResponsavelProcesso
                {
                    ProcessoID = ProcessoInserirTramitarArea.ProcessoID,
                    AreaID = ProcessoInserirTramitarArea.AreaID,
                    SituacaoValorID = ESituacaoAreaResponsavelProcessoAtendimento.AGUARDANDO_PARECER_DA_INSTÂNCIA,
                    TituloProfissionalID = ProcessoInserirTramitarArea.TituloProfissionalID,
                    UsuarioCadastroID = UsuarioLogado.UsuarioID,
                    DataCadastro = Now,
                    Historico = new List<HistoricoRelato>()
                };

                Entidade.AreasResponsaveis.Add(ar);
                var hAguardandoDistribuicao = new HistoricoRelato
                {
                    AreaResponsavelProcesso = ar,
                    DataCadastro = Now,
                    UsuarioCadastroID = UsuarioLogado.UsuarioID,
                    SituacaoValorID = ESituacaoHistoricoRelato.Aguardando_Distribuição
                };
                ar.Historico.Add(hAguardandoDistribuicao);
                CriarVotoProcesso(Entidade);
                EhValido = repository.Atualizar(Entidade);

                if (!EhValido)
                {
                    AdicionarMensagem("Não foi possível cadastrar a Área!", ETipoMensagem.ERRO);
                    EhValido = false;
                    transacao.Dispose();
                    return;
                }

                if (ProcessoInserirTramitarArea.PessoaAreaID.HasValue && ProcessoInserirTramitarArea.PessoaAreaID.Value != 0)
                {
                    var hDistribuido = new HistoricoRelato
                    {
                        AreaResponsavelProcesso = ar,
                        DataCadastro = Now,
                        UsuarioCadastroID = UsuarioLogado.UsuarioID,
                        SituacaoValorID = ESituacaoHistoricoRelato.Distribuído,
                        HistoricoRelatoAnterior = hAguardandoDistribuicao
                    };
                    hAguardandoDistribuicao.HistoricoRelatoProximo = hDistribuido;
                    ar.Historico.Add(hDistribuido);

                    EhValido = repository.Atualizar(Entidade);

                    if (!EhValido)
                    {
                        AdicionarMensagem("Não foi possível cadastrar a Área!", ETipoMensagem.ERRO);
                        EhValido = false;
                        transacao.Dispose();
                        return;
                    }

                    var hAguardandoRelato = new HistoricoRelato
                    {
                        AreaResponsavelProcesso = ar,
                        DataCadastro = Now,
                        UsuarioCadastroID = UsuarioLogado.UsuarioID,
                        SituacaoValorID = ESituacaoHistoricoRelato.Aguardando_Relato,
                        Relato = new Relato { PessoaAreaID = ProcessoInserirTramitarArea.PessoaAreaID },
                        HistoricoRelatoAnterior = hDistribuido
                    };
                    hDistribuido.HistoricoRelatoProximo = hAguardandoRelato;
                    ar.Historico.Add(hAguardandoRelato);

                    EhValido = repository.Atualizar(Entidade);

                    if (!EhValido)
                    {
                        AdicionarMensagem("Não foi possível cadastrar a Área!", ETipoMensagem.ERRO);
                        EhValido = false;
                        transacao.Dispose();
                        return;
                    }
                }

                transacao.Complete();
                AdicionarMensagem("Área cadastrada com sucesso!", ETipoMensagem.SUCESSO);
            }
        }

        public bool PodeTramitarArea(int processoID, int areaResponsavelProcessoID)
        {
            Entidade = Obter(processoID);
            if (Entidade == null)
            {
                AdicionarMensagem("Processo não encontrado!", ETipoMensagem.ERRO);
                return EhValido = false;
            }

            if (Entidade.SituacaoValorID == ESituacaoProcessoAtendimento.FINALIZADO)
            {
                AdicionarMensagem("Este processo está finalizado!", ETipoMensagem.ERRO);
                return EhValido = false;
            }

            var areaResponsavel = Entidade.AreasResponsaveis.FirstOrDefault(ar => ar.AreaResponsavelProcessoID == areaResponsavelProcessoID);
            if (areaResponsavel == null)
            {
                AdicionarMensagem("Área Responsável não encontrada!", ETipoMensagem.ERRO);
                return EhValido = false;
            }

            if (areaResponsavel.SituacaoValorID == ESituacaoAreaResponsavelProcessoAtendimento.TRAMITADO)
            {
                AdicionarMensagem("Área Responsável já tramitada!", ETipoMensagem.ERRO);
                return EhValido = false;
            }

            if (areaResponsavel.SituacaoValorID != ESituacaoAreaResponsavelProcessoAtendimento.AGUARDANDO_PARECER_DA_INSTÂNCIA)
            {
                AdicionarMensagem("Não é possível tramitar esse relato, pois já foi finalizado por essa Câmara!", ETipoMensagem.ERRO);
                return EhValido = false;
            }

            if (Entidade.VotacoesProcesso.Any(vp => vp.ExecutouRotina.HasValue && vp.ExecutouRotina.Value && vp.AreaResponsavelProcessoID == areaResponsavelProcessoID))
            {
                AdicionarMensagem("Não é possível tramitar para outra Área, pois já executou a rotina de deferimento!", ETipoMensagem.ERRO);
                return EhValido = false;
            }

            return EhValido;
        }

        public void TramitarAreaRelato()
        {
            using (var transacao = new TransactionScope())
            {
                if (!EstadoValidoTramitarArea()) return;

                var areaAntiga = Entidade.AreasResponsaveisAtivas.First(x => x.AreaResponsavelProcessoID == ProcessoInserirTramitarArea.AreaResponsavelProcessoIDOrigem);
                areaAntiga.SituacaoValorID = ESituacaoAreaResponsavelProcessoAtendimento.TRAMITADO;
                areaAntiga.DataAtualizacao = Now;
                areaAntiga.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;

                var ar = new AreaResponsavelProcesso
                {
                    AreaResponsavelProcessoPaiID = areaAntiga.AreaResponsavelProcessoID,
                    ProcessoID = ProcessoInserirTramitarArea.ProcessoID,
                    AreaID = ProcessoInserirTramitarArea.AreaID,
                    SituacaoValorID = ESituacaoAreaResponsavelProcessoAtendimento.AGUARDANDO_PARECER_DA_INSTÂNCIA,
                    TituloProfissionalID = areaAntiga.TituloProfissionalID,
                    UsuarioCadastroID = UsuarioLogado.UsuarioID,
                    DataCadastro = Now,
                    Historico = new List<HistoricoRelato> {
                        new HistoricoRelato
                        {
                            DataCadastro = Now,
                            UsuarioCadastroID = UsuarioLogado.UsuarioID,
                            SituacaoValorID = ESituacaoHistoricoRelato.Aguardando_Distribuição
                        }
                    }
                };

                Entidade.AreasResponsaveis.Add(ar);
                CriarVotoProcesso(Entidade);
                EhValido = repository.Atualizar(Entidade);

                if (!EhValido)
                {
                    AdicionarMensagem("Não foi possível tramitar a Área!", ETipoMensagem.ERRO);
                    EhValido = false;
                    transacao.Dispose();
                    return;
                }

                if (ProcessoInserirTramitarArea.PessoaAreaID.HasValue &&
                    ProcessoInserirTramitarArea.PessoaAreaID.Value != 0)
                {
                    var hDistribuido = new HistoricoRelato
                    {
                        DataCadastro = Now,
                        UsuarioCadastroID = UsuarioLogado.UsuarioID,
                        SituacaoValorID = ESituacaoHistoricoRelato.Distribuído,
                        HistoricoRelatoAnterior = ar.Historico.First()
                    };
                    ar.Historico.First().HistoricoRelatoProximo = hDistribuido;
                    ar.Historico.Add(hDistribuido);

                    EhValido = repository.Atualizar(Entidade);

                    if (!EhValido)
                    {
                        AdicionarMensagem("Não foi possível tramitar a Área!", ETipoMensagem.ERRO);
                        EhValido = false;
                        transacao.Dispose();
                        return;
                    }

                    var hAguardandoRelato = new HistoricoRelato
                    {
                        DataCadastro = Now,
                        UsuarioCadastroID = UsuarioLogado.UsuarioID,
                        SituacaoValorID = ESituacaoHistoricoRelato.Aguardando_Relato,
                        Relato = new Relato { PessoaAreaID = ProcessoInserirTramitarArea.PessoaAreaID },
                        HistoricoRelatoAnterior = hDistribuido
                    };
                    hDistribuido.HistoricoRelatoProximo = hAguardandoRelato;
                    ar.Historico.Add(hAguardandoRelato);

                    EhValido = repository.Atualizar(Entidade);

                    if (!EhValido)
                    {
                        AdicionarMensagem("Não foi possível tramitar a Área!", ETipoMensagem.ERRO);
                        EhValido = false;
                        transacao.Dispose();
                        return;
                    }
                }

                transacao.Complete();
                AdicionarMensagem("Área tramitada com sucesso!", ETipoMensagem.SUCESSO);
            }
        }

        private bool EstadoValidoInserirArea()
        {
            if (ProcessoInserirTramitarArea == null)
            {
                AdicionarMensagem("Informe o ProcessoInserirTramitarArea!", ETipoMensagem.ERRO);
                return EhValido = false;
            }

            if (ProcessoInserirTramitarArea.ProcessoID == 0)
            {
                AdicionarMensagem("Informe o Processo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (ProcessoInserirTramitarArea.AreaID == 0)
            {
                AdicionarMensagem("Informe a Área!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            ValidarInstanciaAtiva(ProcessoInserirTramitarArea.AreaID);
            if (!EhValido) return EhValido;

            EhValido = PodeInserirArea(ProcessoInserirTramitarArea.ProcessoID);
            if (!EhValido) return EhValido;

            if (Entidade.AreasResponsaveisAtivas.Any(ar => ar.TituloProfissionalID.HasValue))
            {
                if (!ProcessoInserirTramitarArea.TituloProfissionalID.HasValue || ProcessoInserirTramitarArea.TituloProfissionalID.Value == 0)
                {
                    AdicionarMensagem("Informe o Título!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return EhValido = false;
                }
            }

            if (Entidade.AreasResponsaveisAtivas.Any(ar => ar.AreaID == ProcessoInserirTramitarArea.AreaID && (!ProcessoInserirTramitarArea.TituloProfissionalID.HasValue || ProcessoInserirTramitarArea.TituloProfissionalID.Value == ar.TituloProfissionalID)))
            {
                if (Entidade.AreasResponsaveisAtivas.Any(ar => ar.TituloProfissionalID.HasValue))
                {
                    AdicionarMensagem("Já existe essa área (com esse título) para esse processo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return EhValido = false;
                }

                AdicionarMensagem("Já existe essa área para esse processo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            // verifica se já foi distribuido
            if (Entidade.AreasResponsaveisAtivas.Any(ar => ar.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Distribuído)))
            {
                //se já foi, deve já indicar pra quem vai
                if (!ProcessoInserirTramitarArea.PessoaAreaID.HasValue || ProcessoInserirTramitarArea.PessoaAreaID.Value == 0)
                {
                    AdicionarMensagem("Informe para quem irá ser distribuido esse relato!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return EhValido = false;
                }
            }

            if (Entidade is ProcessoPessoaJuridica)
            {
                var montagemProcessoBusiness = new MontagemProcessoBusiness();
                if (!montagemProcessoBusiness.ValidaSeAreaPodeSerAdicionada(Entidade, new List<int> { ProcessoInserirTramitarArea.AreaID }))
                {
                    EhValido = false;
                    AdicionarMensagem("A câmara não pode ser adicionada, pois o processo não contém nenhum reponsável que a mesma possa relatar!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return EhValido;
                }
            }

            return EhValido;
        }
        private bool EstadoValidoTramitarArea()
        {
            if (ProcessoInserirTramitarArea == null)
            {
                AdicionarMensagem("Informe o ProcessoInserirTramitarArea!", ETipoMensagem.ERRO);
                return EhValido = false;
            }

            if (ProcessoInserirTramitarArea.ProcessoID == 0)
            {
                AdicionarMensagem("Informe o Processo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (ProcessoInserirTramitarArea.AreaID == 0)
            {
                AdicionarMensagem("Informe a Área!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            ValidarInstanciaAtiva(ProcessoInserirTramitarArea.AreaID);
            if (!EhValido) return EhValido;

            if (!ProcessoInserirTramitarArea.AreaResponsavelProcessoIDOrigem.HasValue || ProcessoInserirTramitarArea.AreaResponsavelProcessoIDOrigem == 0)
            {
                AdicionarMensagem("Informe qual Área será tramitada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            EhValido = PodeTramitarArea(ProcessoInserirTramitarArea.ProcessoID, ProcessoInserirTramitarArea.AreaResponsavelProcessoIDOrigem.Value);
            if (!EhValido) return EhValido;

            if (Entidade.AreasResponsaveisAtivas.Any(ar => ar.AreaID == ProcessoInserirTramitarArea.AreaID && (!ProcessoInserirTramitarArea.TituloProfissionalID.HasValue || ProcessoInserirTramitarArea.TituloProfissionalID.Value == ar.TituloProfissionalID)))
            {
                AdicionarMensagem("Já existe essa área informada ativa para esse relato!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            // verifica se já foi distribuido
            if (Entidade.SituacaoValorID == ESituacaoProcessoAtendimento.DISTRIBUÍDO && (!ProcessoInserirTramitarArea.PessoaAreaID.HasValue || ProcessoInserirTramitarArea.PessoaAreaID.Value == 0))
            {
                AdicionarMensagem("Informe para quem irá ser distribuido esse relato!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (Entidade is ProcessoPessoaJuridica)
            {
                var montagemProcessoBusiness = new MontagemProcessoBusiness();
                if (!montagemProcessoBusiness.ValidaSeAreaPodeSerAdicionada(Entidade, new List<int> { ProcessoInserirTramitarArea.AreaID }))
                {
                    EhValido = false;
                    AdicionarMensagem("A câmara não pode ser adicionada, pois o processo não contém nenhum reponsável que a mesma possa relatar!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return EhValido;
                }
            }

            return EhValido;
        }
        private void ValidarInstanciaAtiva(int areaID)
        {
            var areaBusiness = new AreaBusiness();
            areaBusiness.ValidarInstanciaAtiva(areaID);
            if (areaBusiness.EhValido) return;

            EhValido = false;
            AdicionarMensagens(areaBusiness.ObterMensagens());
        }
    }
}