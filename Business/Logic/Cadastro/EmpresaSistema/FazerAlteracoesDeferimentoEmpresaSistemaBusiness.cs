namespace Business.Logic.Cadastro.EmpresaSistema
{
    using Application.Interfaces.Modules.Anuidade.Empresa;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Application.Interfaces.Modules.Financeiro;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class EmpresaSistemaBusiness
    {
        public void FazerAlteracoesDeferimento(Processo processo, int areaResponsavelProcessoID, ITituloFinanceiroArtApplication tituloFinanceiroArtApp, IGeraAnuidadeEmpresaApplication geraAnuidadeEmpresaApp, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {
            var empresa = Obter(processo.Solicitacao.PessoaID);

            //somente executado na montagem do processo se deferido
            if (EServicoPessoaJuridica.Visto_para_Licitação == (EServicoPessoaJuridica)processo.Solicitacao.ServicoID)
                FazerAlteracoesDeferimentoVistoParaLicitacao(processo, empresa);
            else
            {
                var ultimoRelato = processo.AreasResponsaveisAtivas.First(ar => ar.AreaResponsavelProcessoID == areaResponsavelProcessoID).Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado);
                switch ((EServicoPessoaJuridica)processo.Solicitacao.ServicoID)
                {
                    case EServicoPessoaJuridica.Alteração_Contratual:
                        FazerAlteracoesDeferimentoAlteracaoContratual(empresa, processo, ultimoRelato);
                        break;
                    case EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços:
                        FazerAlteracoesDeferimentoVistoParaExecucaoDeObrasOuServicos(empresa, processo, ultimoRelato);
                        break;
                    case EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica:
                        FazerAlteracoesDeferimentoCancelamentoDeRegistroDePessoaJuridica(empresa, processo);
                        break;
                    case EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico:
                        FazerAlteracoesDeferimentoExclusaoDeResponsavelTecnico(tituloFinanceiroArtApp, empresa, processo, areaResponsavelProcessoID, ultimoRelato);
                        break;
                    case EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico:
                        FazerAlteracoesDeferimentoInclusaoDeResponsavelTecnico(empresa, processo, ultimoRelato);
                        break;
                    case EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial:
                        FazerAlteracoesDeferimentoRenovacaoDeRegistroEmpresaEspecial(empresa, processo, ultimoRelato, geraAnuidadeEmpresaApp, faixaPontuacaoEmpresaEspecialApp);
                        break;
                    case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica:
                    case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial:
                    case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio:
                        FazerAlteracoesDeferimentoRegistro(empresa, processo, ultimoRelato, geraAnuidadeEmpresaApp, faixaPontuacaoEmpresaEspecialApp, EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial == (EServicoPessoaJuridica)processo.Solicitacao.ServicoID);
                        break;
                    case EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica:
                        FazerAlteracoesDeferimentoReabilitaçãoDeRegistroDePessoaJuridica(empresa, processo, ultimoRelato, geraAnuidadeEmpresaApp);
                        break;
                }
            }
        }

        private void FazerAlteracoesDeferimentoVistoParaLicitacao(Processo processo, EmpresaSistema empresa)
        {
            var processoPessoaJuridica = (ProcessoPessoaJuridica)processo;
            Entidade = new EmpresaSistema
            {
                PessoaID = processoPessoaJuridica.Solicitacao.PessoaID,
                UFRegistroOrigemID = processoPessoaJuridica.UFRegistroID,
                NumeroRegistroOrigem = processoPessoaJuridica.NumeroRegistro,
                NumeroVisto = Repository.ObterNovoNumeroVisto().ToString(),
                Pontuacao = EmpresaSistema.PontuacaoEmpresaNormal,
                SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.ATIVA,
                MotivoSituacaoValorID = null,
                Restricao = processoPessoaJuridica.Restricao,
                TipoEmpresaSistemaValorID = ETipoEmpresaSistema.VISTO_LICITAÇÃO,
                DataValidadeVisto = processoPessoaJuridica.DataValidadeVisto
            };

            if (empresa == null)
            {
                EhValido = Repository.InserirEmpresa(Entidade);
                if (EhValido)
                {
                    empresa = Obter(Entidade.PessoaID);
                    if (empresa == null) EhValido = false;
                }
            }
            else
            {
                empresa.SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.ATIVA;
                empresa.MotivoSituacaoValorID = null;
                empresa.TipoEmpresaSistemaValorID = ETipoEmpresaSistema.VISTO_LICITAÇÃO;
                empresa.Restricao = Entidade.Restricao;
                empresa.NumeroRegistro = Entidade.NumeroRegistro;
                empresa.UFRegistroOrigemID = Entidade.UFRegistroOrigemID;
                empresa.NumeroRegistroOrigem = Entidade.NumeroRegistroOrigem;
                empresa.DataValidadeVisto = Entidade.DataValidadeVisto;
            }

            if (EhValido)
            {
                var quadrosTecnicos = empresa.ProfissionaisQuadroTecnicoValidos.ToList();
                foreach (var quadroTecnico in empresa.ProfissionaisQuadroTecnicoValidos)
                {
                    quadroTecnico.Inativar(UsuarioLogado.UsuarioID);
                    if (quadroTecnico.EhValido) continue;

                    AdicionarQuebrasDeRegra(quadroTecnico.ObterMensagens());
                }

                if (EhValido)
                {
                    empresa.ConfigurarMovimento(processo.ProcessoID, quadrosTecnicos, UsuarioLogado.UsuarioID);
                    empresa.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);
                    EhValido = Repository.Atualizar(empresa);
                }
            }

            if (EhValido)
                AdicionarMensagemDeSucesso($"O <strong>{((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()}</strong> foi gerado com sucesso para a empresa <strong>{empresa.Nome}</strong>!");
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarQuebraDeRegra($"Não foi possível gerar <strong>{((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()}</strong> para a empresa <strong>{empresa.Nome}</strong>!");
            }
        }
        private void FazerAlteracoesDeferimentoAlteracaoContratual(EmpresaSistema empresa, Processo processo, HistoricoRelato ultimoRelato)
        {
            if (empresa.TipoEmpresaSistemaValorID == ETipoEmpresaSistema.REGISTRO_ESPECIAL)
            {
                if (processo.AreasResponsaveisAtivas.All(ar => ar.AreaID != (int)EAreaInstancia.Câmara_Especializada_de_Engenharia_Elétrica_e_Mecânica))
                {
                    LimparMensagem(ETipoMensagem.SUCESSO);
                    AdicionarQuebraDeRegra($"Para uma empresa do tipo <strong>{empresa.TipoEmpresaSistemaValorID.Descricao()}</strong>, é necessário a aprovação da câmara <strong>{EAreaInstancia.Câmara_Especializada_de_Engenharia_Elétrica_e_Mecânica.Descricao()}</strong>");
                    return;
                }

                var ultimoRelatoCEM = processo.AreasResponsaveisAtivas.First(ar => ar.AreaID == (int)EAreaInstancia.Câmara_Especializada_de_Engenharia_Elétrica_e_Mecânica).Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado);
                empresa.Restricao = ultimoRelatoCEM.Relato.RelatoPessoaJuridica?.RestricaoPJ.RemoveTagHtml();

                var pontuacao = ultimoRelatoCEM.Relato.RelatoPessoaJuridica?.Pontuacao;
                if (pontuacao.HasValue) empresa.Pontuacao = pontuacao;
            }
            else
                empresa.Restricao = ultimoRelato.Relato.RelatoPessoaJuridica?.RestricaoPJ.RemoveTagHtml();

            empresa.ConfigurarMovimento(processo.ProcessoID, null, UsuarioLogado.UsuarioID);
            empresa.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);
            EhValido = Repository.Atualizar(empresa);

            if (EhValido)
                AdicionarMensagemDeSucesso($"A <strong>{((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()}</strong> foi realizada com sucesso para a empresa <strong>{empresa.Nome}</strong>!");
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarQuebraDeRegra($"Não foi possível realizar a <strong>{((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()}</strong> da empresa <strong>{empresa.Nome}</strong><strong>!");
            }
        }
        private void FazerAlteracoesDeferimentoVistoParaExecucaoDeObrasOuServicos(EmpresaSistema empresa, Processo processo, HistoricoRelato ultimoRelato)
        {
            var processoPessoaJuridica = (ProcessoPessoaJuridica)processo;
            List<QuadroTecnico> quadrosTecnicos = null;
            Entidade = new EmpresaSistema
            {
                PessoaID = processo.Solicitacao.PessoaID,
                Pontuacao = ultimoRelato.Relato.RelatoPessoaJuridica?.Pontuacao ?? EmpresaSistema.PontuacaoEmpresaNormal,
                SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.ATIVA,
                NumeroRegistroOrigem = processoPessoaJuridica.NumeroRegistro,
                UFRegistroOrigemID = processoPessoaJuridica.UFRegistroID,
                TipoEmpresaSistemaValorID = ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO,
                DataEmissaoVisto = DataInicioOperacao,
                DataValidadeVisto = ultimoRelato.Relato.RelatoPessoaJuridica.DataValidade,
                ProfissionaisQuadroTecnico = ultimoRelato.Relato.RelatoPessoaJuridica.ItensDeferidos.Select(rt => new QuadroTecnico(
                    ProfissionalSistemaBusiness.Obter(rt.ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID), DataInicioOperacao, rt.ResponsavelTecnicoProcessoPessoaJuridica.NumeroArt, rt.ResponsavelTecnicoProcessoPessoaJuridica.ArtID,
                    rt.ResponsavelTecnicoProcessoPessoaJuridica, UsuarioLogado.UsuarioID)).ToList()
            };

            if (empresa != null)
            {
                //TFS 3115
                //var dt = empresa.EmpresaSistemaMovimentos.LastOrDefault(em => em.TipoEmpresaSistemaValorID == ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO && em.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.ATIVA)?.DataValidadeVisto ?? DataInicioOperacao;
                //dt = dt.AddDays(180);

                ////se a solicitação de visto voi indeferida
                //if (empresa.EmpresaSistemaMovimentos.All(em => em.TipoEmpresaSistemaValorID != ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO)
                //    || empresa.EmpresaSistemaMovimentos.LastOrDefault(x => x.TipoEmpresaSistemaValorID == ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO && x.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.INATIVA) != null
                //    || dt.Date < Today)
                if (empresa.EmpresaSistemaMovimentos.All(em => em.TipoEmpresaSistemaValorID != ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO)
                    || empresa.EmpresaSistemaMovimentos.LastOrDefault(x => x.TipoEmpresaSistemaValorID == ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO && x.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.INATIVA) != null)
                {
                    empresa.SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.ATIVA;
                    empresa.MotivoSituacaoValorID = null;
                    empresa.DataEmissaoVisto = DataInicioOperacao;
                    empresa.DataValidadeVisto = ultimoRelato.Relato.RelatoPessoaJuridica.DataValidade;
                    empresa.TipoEmpresaSistemaValorID = ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO;
                    quadrosTecnicos = empresa.ProfissionaisQuadroTecnicoValidos.Where(quadroTecnico => quadroTecnico.ProcessoID != processo.ProcessoID).ToList();

                    foreach (var quadroTecnico in empresa.ProfissionaisQuadroTecnicoValidos.Where(quadroTecnico => quadroTecnico.ProcessoID != processo.ProcessoID))
                    {
                        quadroTecnico.Inativar(UsuarioLogado.UsuarioID);
                        if (quadroTecnico.EhValido) continue;

                        AdicionarQuebrasDeRegra(quadroTecnico.ObterMensagens());
                    }
                }

                //TFS 3115
                //else
                //    AdicionarQuebraDeRegra($"A empresa <strong>{empresa.CpfCnpj.FormatarCNPJ()} - <strong>{empresa.Nome}</strong> não pode requerer está certidão, pois não se passaram os 180 dias após a validade do visto!");
            }
            else
            {
                Entidade.NumeroVisto = string.IsNullOrEmpty(Entidade.NumeroVisto) ? Repository.ObterNovoNumeroVisto().ToString() : Entidade.NumeroVisto;
                EhValido = Repository.InserirEmpresa(Entidade);
                if (EhValido) empresa = Obter(Entidade.PessoaID);
            }

            if (empresa == null)
                EhValido = false;
            else if (EhValido)
            {
                empresa.ConfigurarMovimento(processo.ProcessoID, quadrosTecnicos, UsuarioLogado.UsuarioID);
                empresa.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);
                EhValido = Repository.Atualizar(empresa);

                foreach (var quadroTecnico in Entidade.ProfissionaisQuadroTecnico)
                {
                    quadroTecnico.EmpresaSistemaMovimentoID = empresa.EmpresaSistemaMovimentos.Last().EmpresaSistemaMovimentoID;
                    empresa.AdicionarQuadroTecnico(quadroTecnico);
                    if (quadroTecnico.EhValido) continue;

                    AdicionarQuebrasDeRegra(quadroTecnico.ObterMensagens());
                }

                if (EhValido)
                {
                    empresa.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);
                    EhValido = Repository.Atualizar(empresa);
                }
            }

            if (EhValido)
                AdicionarMensagemDeSucesso($"O <strong>{((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()}</strong> foi gerado com sucesso para a empresa <strong>{empresa.Nome}</strong>!");
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarQuebraDeRegra($"Não foi possível gerar <strong>{((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()}</strong> para a empresa <strong>{empresa.Nome}</strong>!");
            }
        }
        private void FazerAlteracoesDeferimentoCancelamentoDeRegistroDePessoaJuridica(EmpresaSistema empresa, Processo processo)
        {
            MontarCancelamentoOuDesfazerCancelamentoDeRegistro(empresa, true, processo.ProcessoID);
            if (EhValido) EhValido = Repository.Atualizar(empresa);

            if (EhValido)
                AdicionarMensagemDeSucesso($"O <strong>{((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()}</strong> da empresa <strong>{empresa.Nome}</strong> foi realizado com sucesso!");
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarQuebraDeRegra($"Não foi possível realizar o <strong>{((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()}</strong> da empresa <strong>{empresa.Nome}</strong>!");
            }
        }
        private void FazerAlteracoesDeferimentoExclusaoDeResponsavelTecnico(ITituloFinanceiroArtApplication tituloFinanceiroArtApp, EmpresaSistema empresa, Processo processo, int areaResponsavelProcessoID, HistoricoRelato ultimoRelato)
        {
            ARTBusiness.UsuarioLogado = UsuarioLogado;
            ARTBusiness.FazerAlteracoesDeferimento(tituloFinanceiroArtApp, processo, areaResponsavelProcessoID);
            EhValido = ARTBusiness.EhValido;
            AdicionarMensagens(ARTBusiness.ObterMensagens());
            var quadrosTecnicos = new List<QuadroTecnico>();

            if (EhValido)
            {
                foreach (var item in ultimoRelato.Relato.RelatoPessoaJuridica.ItensDeferidos)
                {
                    var profissional = ProfissionalSistemaBusiness.Obter(item.ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID);
                    if (empresa.ProfissionaisQuadroTecnicoValidos.All(pqt => pqt.ProfissionalPessoaID != item.ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID))
                    {
                        AdicionarMensagem($"{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "O" : "A")} profissional {profissional.Nome} já foi excluído do quadro de Responsáveis Técnicos da empresa {empresa.Nome}!", ETipoMensagem.INFORMATIVO);
                        continue;
                    }

                    var quadroTecnico = empresa.ProfissionaisQuadroTecnicoValidos.First(pqt => pqt.ProfissionalPessoaID == item.ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID);
                    quadroTecnico.Inativar(UsuarioLogado.UsuarioID);
                    if (quadroTecnico.EhValido)
                    {
                        quadrosTecnicos.Add(quadroTecnico);
                        continue;
                    }

                    AdicionarQuebrasDeRegra(quadroTecnico.ObterMensagens());
                }

                if (EhValido)
                {
                    empresa.Restricao = ultimoRelato.Relato.RelatoPessoaJuridica.RestricaoPJ.RemoveTagHtml();
                    empresa.ConfigurarMovimento(processo.ProcessoID, quadrosTecnicos, UsuarioLogado.UsuarioID);
                    EhValido = Repository.Atualizar(empresa);
                }
            }

            if (EhValido)
                AdicionarMensagemDeSucesso($"<strong>{((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()}</strong> da empresa <strong>{empresa.Nome}</strong> realizada com sucesso!");
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarQuebraDeRegra($"Não foi possível realizar <strong>{((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()}</strong> da empresa <strong>{empresa.Nome}</strong>!");
            }
        }
        private void FazerAlteracoesDeferimentoInclusaoDeResponsavelTecnico(EmpresaSistema empresa, Processo processo, HistoricoRelato ultimoRelato)
        {
            foreach (var relatoPessoaJuridicaItem in ultimoRelato.Relato.RelatoPessoaJuridica.ItensDeferidos)
            {
                if (empresa.ProfissionaisQuadroTecnicoValidos.Any(pqt => pqt.ProfissionalPessoaID == relatoPessoaJuridicaItem.ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID && !pqt.DataFinal.HasValue && pqt.SituacaoValorID == ESituacao.ATIVO))
                {
                    var profissionalSistema = empresa.ProfissionaisQuadroTecnicoValidos.First(pqt => pqt.ProfissionalPessoaID == relatoPessoaJuridicaItem.ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID && !pqt.DataFinal.HasValue).ProfissionalSistema;
                    AdicionarMensagem($"{(profissionalSistema.TipoSexoID == ETipoSexo.MASCULINO ? "O" : "A")} profissional {profissionalSistema.Nome} já faz parte do quadro de Responsáveis Técnicos da empresa {empresa.Nome}!", ETipoMensagem.INFORMATIVO);
                    continue;
                }

                var quadroTecnico = new QuadroTecnico(ProfissionalSistemaBusiness.Obter(relatoPessoaJuridicaItem.ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID), DataInicioOperacao,
                    relatoPessoaJuridicaItem.ResponsavelTecnicoProcessoPessoaJuridica.NumeroArt, relatoPessoaJuridicaItem.ResponsavelTecnicoProcessoPessoaJuridica.ArtID,
                    relatoPessoaJuridicaItem.ResponsavelTecnicoProcessoPessoaJuridica, empresa.EmpresaSistemaMovimentos.LastOrDefault(), UsuarioLogado.UsuarioID);
                empresa.AdicionarQuadroTecnico(quadroTecnico);
                if (empresa.EhValido) continue;

                AdicionarQuebrasDeRegra(empresa.ObterMensagens());
                break;
            }

            if (EhValido)
            {
                empresa.Restricao = ultimoRelato.Relato.RelatoPessoaJuridica.RestricaoPJ.RemoveTagHtml();
                if (empresa.Restricao != empresa.EmpresaSistemaMovimentos.LastOrDefault()?.Restricao)
                    empresa.ConfigurarMovimento(processo.ProcessoID, null, UsuarioLogado.UsuarioID);

                EhValido = Repository.Atualizar(empresa);
            }

            if (EhValido)
                AdicionarMensagemDeSucesso($"<strong>{((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()}</strong> da empresa <strong>{empresa.Nome}</strong> realizada com sucesso!");
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarQuebraDeRegra($"Não foi possível realizar a <strong>{((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()}</strong> da empresa <strong>{empresa.Nome}</strong>!");
            }
        }
        private void FazerAlteracoesDeferimentoRenovacaoDeRegistroEmpresaEspecial(EmpresaSistema empresa, Processo processo, HistoricoRelato ultimoRelato, IGeraAnuidadeEmpresaApplication geraAnuidadeEmpresaApp, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {
            var quadrosTecnicos = empresa.ProfissionaisQuadroTecnicoValidos.ToList();
            var dataFinal = empresa.DataValidadeVisto.HasValue && empresa.DataValidadeVisto.Value > DataInicioOperacao ? DataInicioOperacao : empresa.DataValidadeVisto ?? DataInicioOperacao;

            foreach (var quadroTecnico in empresa.ProfissionaisQuadroTecnicoValidos)
            {
                quadroTecnico.Inativar(dataFinal, UsuarioLogado.UsuarioID);
                if (quadroTecnico.EhValido) continue;

                AdicionarQuebrasDeRegra(quadroTecnico.ObterMensagens());
            }

            if (EhValido)
            {
                empresa.Pontuacao = ultimoRelato.Relato.RelatoPessoaJuridica.Pontuacao;
                empresa.Restricao = ultimoRelato.Relato.RelatoPessoaJuridica.RestricaoPJ.RemoveTagHtml();
                //empresa.DataValidadeVisto = ObterDataVencimentoEmpresaEspecial();
                empresa.DataValidadeVisto = null;
                empresa.SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.ATIVA;
                empresa.MotivoSituacaoValorID = null;

                foreach (var relatoPessoaJuridicaItem in ultimoRelato.Relato.RelatoPessoaJuridica.ItensDeferidos)
                {
                    if (empresa.ProfissionaisQuadroTecnicoValidos.Any(pqt => pqt.ProfissionalPessoaID == relatoPessoaJuridicaItem.ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID && !pqt.DataFinal.HasValue && pqt.SituacaoValorID == ESituacao.ATIVO))
                    {
                        var profissionalSistema = empresa.ProfissionaisQuadroTecnicoValidos.First(pqt => pqt.ProfissionalPessoaID == relatoPessoaJuridicaItem.ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID && !pqt.DataFinal.HasValue).ProfissionalSistema;
                        AdicionarMensagem($"{(profissionalSistema.TipoSexoID == ETipoSexo.MASCULINO ? "O" : "A")} profissional {profissionalSistema.Nome} já faz parte do quadro de Responsáveis Técnicos da empresa {empresa.Nome}!", ETipoMensagem.INFORMATIVO);
                        continue;
                    }

                    var quadroTecnico = new QuadroTecnico(ProfissionalSistemaBusiness.Obter(relatoPessoaJuridicaItem.ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID), DataInicioOperacao,
                        relatoPessoaJuridicaItem.ResponsavelTecnicoProcessoPessoaJuridica.NumeroArt, relatoPessoaJuridicaItem.ResponsavelTecnicoProcessoPessoaJuridica.ArtID,
                        relatoPessoaJuridicaItem.ResponsavelTecnicoProcessoPessoaJuridica, empresa.EmpresaSistemaMovimentos.Last(), UsuarioLogado.UsuarioID);
                    empresa.AdicionarQuadroTecnico(quadroTecnico);
                    if (empresa.EhValido) continue;

                    AdicionarQuebrasDeRegra(empresa.ObterMensagens());
                    break;
                }

                if (EhValido)
                {
                    ConfigurarMovimentoEmpresaEspecial(empresa, processo, ultimoRelato, faixaPontuacaoEmpresaEspecialApp, UsuarioLogado.UsuarioID, quadrosTecnicos);
                    if (EhValido)
                    {
                        empresa.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);
                        EhValido = Repository.Atualizar(empresa);

                        //se o titulo gerado com o mesmo tipo critério cobrança já estiver na solicitação como ativo, então o sistema não grava o titulo
                        if (EhValido && !processo.Solicitacao.Titulos.Any(t => t.SituacaoValorID == ESituacaoTitulo.ATIVO && t.TipoCriterioCobrancaID == (int)ETipoCriterioCobranca.Anuidade_PJ________Solicitação_Registro))
                        {
                            if (empresa.AnuidadesEmpresaValidas.All(a => a.Ano != Today.Year))
                            {
                                geraAnuidadeEmpresaApp.GerarAnuidadeRegistro(empresa.PessoaID, Today.Year, (EMes)Today.Month, UsuarioLogado);
                                var titulo = geraAnuidadeEmpresaApp.Entidade;
                                EhValido = titulo.EhValido;
                                AdicionarMensagens(titulo.ObterMensagens());

                                if (EhValido && titulo.Saldo > 0)
                                    EhValido = SolicitacaoBusiness.InserirTitulo(processo.Solicitacao, titulo.TituloID);
                                else if (EhValido)
                                {
                                    AtribuirSituacao(empresa, processo.ProcessoID, ESituacaoEmpresaSistema.ATIVA);
                                    EhValido = Repository.Atualizar(empresa);
                                }
                            }
                            else
                            {
                                AtribuirSituacao(empresa, processo.ProcessoID, ESituacaoEmpresaSistema.ATIVA);
                                EhValido = Repository.Atualizar(empresa);
                            }
                        }
                    }
                }
            }

            if (EhValido)
                AdicionarMensagemDeSucesso($"<strong>{((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()}</strong> da empresa <strong>{empresa.Nome}</strong> realizada com sucesso!");
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarQuebraDeRegra($"Não foi possível realizar a <strong>{((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()}</strong> da empresa <strong>{empresa.Nome}</strong>!");
            }
        }
        private void FazerAlteracoesDeferimentoRegistro(EmpresaSistema empresa, Processo processo, HistoricoRelato ultimoRelato, IGeraAnuidadeEmpresaApplication geraAnuidadeEmpresaApplication, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp, bool ehRegistroEmpresaEspecial)
        {
            var processoPessoaJuridica = processo as ProcessoPessoaJuridica;
            Entidade = new EmpresaSistema
            {
                PessoaID = processo.Solicitacao.PessoaID,
                Pontuacao = ultimoRelato.Relato.RelatoPessoaJuridica?.Pontuacao ?? EmpresaSistema.PontuacaoEmpresaNormal,
                SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.ATIVA,
                MotivoSituacaoValorID = null,
                Restricao = ultimoRelato.Relato.RelatoPessoaJuridica?.RestricaoPJ?.RemoveTagHtml(),
                DataValidadeVisto = ehRegistroEmpresaEspecial ? ObterDataVencimentoEmpresaEspecial() : ultimoRelato.Relato?.RelatoPessoaJuridica?.DataValidade,
                NumeroRegistroOrigem = processoPessoaJuridica?.NumeroRegistro,
                UFRegistroOrigemID = processoPessoaJuridica?.UFRegistroID,
                TipoEmpresaSistemaValorID = ObterTipoEmpresaSistema(processo.Solicitacao.ServicoID),
                ProfissionaisQuadroTecnico = ultimoRelato.Relato.RelatoPessoaJuridica?.ItensDeferidos.Select(rt => new QuadroTecnico(
                    ProfissionalSistemaBusiness.Obter(rt.ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID), DataInicioOperacao, rt.ResponsavelTecnicoProcessoPessoaJuridica.NumeroArt, rt.ResponsavelTecnicoProcessoPessoaJuridica.ArtID,
                    rt.ResponsavelTecnicoProcessoPessoaJuridica, UsuarioLogado.UsuarioID)).ToList()
            };

            //Se possuir mais de uma área com relato ja deferido
            if (processo.AreasResponsaveisAtivas.Any(arp => arp.AreaResponsavelProcessoID != ultimoRelato.AreaResponsavelProcessoID)
                && processo.AreasResponsaveisAtivas.Where(arp => arp.AreaResponsavelProcessoID != ultimoRelato.AreaResponsavelProcessoID).All(arp => arp.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado))
                && processo.AreasResponsaveisAtivas.Where(arp => arp.AreaResponsavelProcessoID != ultimoRelato.AreaResponsavelProcessoID).All(arp => arp.Historico.Any(h =>
                    h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_Ad_Referendum_Realizada && h.AprovacaoAdReferendum.SituacaoValorID == ESituacaoAprovacaoAdReferendum.DEFERIR
                    || h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_da_Câmara_Realizada && h.RespostaRelatoCamara.SituacaoValorID == ESituacaoRelatoCamara.DEFERIDO
                    || h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_do_Plenário_Realizada && h.RespostaRelatoPlenario.SituacaoValorID == ESituacaoRelatoPlenario.DEFERIDO)))
            {
                foreach (var itensRelatos in processo.AreasResponsaveisAtivas.Where(arp => arp.AreaResponsavelProcessoID != ultimoRelato.AreaResponsavelProcessoID)
                    .Select(arp => arp.Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado).Relato.RelatoPessoaJuridica.ItensDeferidos))
                {
                    foreach (var relatoPessoaJuridicaItem in itensRelatos)
                    {
                        var quadroTecnico = new QuadroTecnico(ProfissionalSistemaBusiness.Obter(relatoPessoaJuridicaItem.ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID), DataInicioOperacao,
                            relatoPessoaJuridicaItem.ResponsavelTecnicoProcessoPessoaJuridica.NumeroArt, relatoPessoaJuridicaItem.ResponsavelTecnicoProcessoPessoaJuridica.ArtID, relatoPessoaJuridicaItem.ResponsavelTecnicoProcessoPessoaJuridica,
                            UsuarioLogado.UsuarioID);

                        if (empresa == null || empresa.ProfissionaisQuadroTecnicoValidos.All(qt => qt.ProfissionalPessoaID != quadroTecnico.ProfissionalPessoaID))
                            Entidade.ProfissionaisQuadroTecnico.Add(quadroTecnico);
                    }
                }
            }

            if (Entidade.DataValidadeVisto.HasValue && !PodeAtribuirDataDeValidadeEmpresaSistema(Entidade.TipoEmpresaSistemaValorID)) return;

            if (empresa == null)
            {
                if (new[] { ETipoEmpresaSistema.VISTO_LICITAÇÃO, ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO }.Contains(Entidade.TipoEmpresaSistemaValorID))
                    Entidade.NumeroVisto = string.IsNullOrEmpty(Entidade.NumeroVisto) ? Repository.ObterNovoNumeroVisto().ToString() : Entidade.NumeroVisto;
                else
                    Entidade.NumeroRegistro = Repository.ObterNovoNumeroRegistro().ToString();

                EhValido = Repository.InserirEmpresa(Entidade);
                if (EhValido)
                {
                    empresa = Obter(Entidade.PessoaID);
                    if (empresa == null) EhValido = false;
                }
            }
            else
            {
                if (Entidade.TipoEmpresaSistemaValorID != empresa.TipoEmpresaSistemaValorID)
                {
                    foreach (var quadroTecnico in empresa.ProfissionaisQuadroTecnicoValidos)
                    {
                        quadroTecnico.Inativar(UsuarioLogado.UsuarioID);
                        if (quadroTecnico.EhValido) continue;

                        AdicionarQuebrasDeRegra(quadroTecnico.ObterMensagens());
                    }
                }

                if (EhValido)
                {
                    if (new[] { ETipoEmpresaSistema.VISTO_LICITAÇÃO, ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO }.Contains(Entidade.TipoEmpresaSistemaValorID))
                        empresa.NumeroVisto = string.IsNullOrEmpty(empresa.NumeroVisto) ? Repository.ObterNovoNumeroVisto().ToString() : empresa.NumeroVisto;

                    if (processo.Solicitacao.ServicoID == (int)EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica && string.IsNullOrEmpty(empresa.NumeroRegistro))
                        empresa.NumeroRegistro = string.IsNullOrEmpty(empresa.NumeroRegistro) ? Repository.ObterNovoNumeroRegistro().ToString() : empresa.NumeroRegistro;

                    empresa.DataValidadeVisto = Entidade.DataValidadeVisto.HasValue && PodeAtribuirDataDeValidadeEmpresaSistema(Entidade.TipoEmpresaSistemaValorID) ? Entidade.DataValidadeVisto : null;
                    empresa.Pontuacao = Entidade.Pontuacao;
                    empresa.MotivoSituacaoValorID = Entidade.MotivoSituacaoValorID;
                    empresa.Restricao = Entidade.Restricao;
                    empresa.TipoEmpresaSistemaValorID = Entidade.TipoEmpresaSistemaValorID;
                    empresa.SituacaoEmpresaSistemaValorID = Entidade.SituacaoEmpresaSistemaValorID;
                }
            }

            if (EhValido)
            {
                if (ehRegistroEmpresaEspecial)
                    ConfigurarMovimentoEmpresaEspecial(empresa, processo, ultimoRelato, faixaPontuacaoEmpresaEspecialApp, UsuarioLogado.UsuarioID, null);
                else
                    empresa.ConfigurarMovimento(processo.ProcessoID, null, UsuarioLogado.UsuarioID);

                if (EhValido)
                {
                    empresa.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);
                    EhValido = Repository.Atualizar(empresa);

                    foreach (var quadroTecnico in Entidade.ProfissionaisQuadroTecnico)
                    {
                        quadroTecnico.EmpresaSistemaMovimentoID = empresa.EmpresaSistemaMovimentos.Last().EmpresaSistemaMovimentoID;
                        empresa.AdicionarQuadroTecnico(quadroTecnico);
                        if (empresa.EhValido) continue;

                        AdicionarQuebrasDeRegra(empresa.ObterMensagens());
                        break;
                    }

                    if (EhValido)
                    {
                        empresa.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);
                        EhValido = Repository.Atualizar(empresa);

                        if (EhValido && !empresa.TipoEmpresaJuridicaPermiteGerarAnuidade())
                        {
                            AtribuirSituacao(empresa, processo.ProcessoID, ESituacaoEmpresaSistema.ATIVA);
                            EhValido = Repository.Atualizar(empresa);
                        }
                        else if (EhValido
                            && !empresa.AnuidadeDoExercicioEstaPaga()
                            && !processo.Solicitacao.Titulos.Any(t => t.SituacaoValorID == ESituacaoTitulo.ATIVO && t.TipoCriterioCobrancaID == (int)ETipoCriterioCobranca.Anuidade_PJ________Solicitação_Registro))
                        {
                            geraAnuidadeEmpresaApplication.GerarAnuidadeRegistro(empresa.PessoaID, Today.Year, (EMes)Today.Month, UsuarioLogado);
                            EhValido = geraAnuidadeEmpresaApplication.Entidade.EhValido;
                            AdicionarMensagens(geraAnuidadeEmpresaApplication.Entidade.ObterMensagens());

                            if (EhValido && geraAnuidadeEmpresaApplication.Entidade.Saldo > 0)
                            {
                                EhValido = SolicitacaoBusiness.InserirTitulo(processo.Solicitacao, geraAnuidadeEmpresaApplication.Entidade.TituloID);
                                if (!EhValido)
                                {
                                    LimparMensagem(ETipoMensagem.SUCESSO);
                                    AdicionarQuebraDeRegra("Não foi possível gerar a anuidade!");
                                }
                            }
                            else if (EhValido)
                            {
                                AtribuirSituacao(empresa, processo.ProcessoID, ESituacaoEmpresaSistema.ATIVA);
                                EhValido = Repository.Atualizar(empresa);
                            }
                        }
                    }
                }
            }

            if (EhValido)
            {
                if (!ObterMensagens().Any(m => m.Texto.Contains("já foi registrada como Empresa do Sistema")))
                    AdicionarMensagemDeSucesso($"O <strong>{((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()}</strong> da empresa <strong>{empresa.Nome}</strong> foi realizado com sucesso!");
            }
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarQuebraDeRegra($"Não foi possível realizar o <strong>{((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()}</strong> da empresa <strong>{empresa?.Nome ?? processo.Solicitacao.Pessoa.Nome}</strong>!");
            }
        }
        private void FazerAlteracoesDeferimentoReabilitaçãoDeRegistroDePessoaJuridica(EmpresaSistema empresa, Processo processo, HistoricoRelato ultimoRelato, IGeraAnuidadeEmpresaApplication geraAnuidadeEmpresaApplication)
        {
            var tipoEmpresaSistemaValorID = ObterTipoEmpresaSistema(empresa.TipoEmpresaValorID);
            var pontuacao = tipoEmpresaSistemaValorID == ETipoEmpresaSistema.REGISTRO_ESPECIAL ? ultimoRelato.Relato.RelatoPessoaJuridica?.Pontuacao ?? EmpresaSistema.PontuacaoEmpresaNormal : EmpresaSistema.PontuacaoEmpresaNormal;
            var dataValidadeVisto = tipoEmpresaSistemaValorID == ETipoEmpresaSistema.REGISTRO_ESPECIAL ? ObterDataVencimentoEmpresaEspecial() : (DateTime?)null;

            Entidade = new EmpresaSistema
            {
                Pontuacao = pontuacao,
                Restricao = ultimoRelato.Relato?.RelatoPessoaJuridica?.RestricaoPJ?.RemoveTagHtml(),
                DataValidadeVisto = dataValidadeVisto,
                ProfissionaisQuadroTecnico = ultimoRelato.Relato?.RelatoPessoaJuridica?.ItensDeferidos.Select(relatoPessoaJuridicaItem => new QuadroTecnico(ProfissionalSistemaBusiness.Obter(relatoPessoaJuridicaItem.ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID), DataInicioOperacao, relatoPessoaJuridicaItem.ResponsavelTecnicoProcessoPessoaJuridica.NumeroArt, relatoPessoaJuridicaItem.ResponsavelTecnicoProcessoPessoaJuridica.ArtID, relatoPessoaJuridicaItem.ResponsavelTecnicoProcessoPessoaJuridica, UsuarioLogado.UsuarioID)).ToList(),
                TipoEmpresaSistemaValorID = tipoEmpresaSistemaValorID
            };

            if (Entidade.DataValidadeVisto.HasValue && !PodeAtribuirDataDeValidadeEmpresaSistema(Entidade.TipoEmpresaSistemaValorID)) return;

            empresa.SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.ATIVA;
            empresa.MotivoSituacaoValorID = null;
            empresa.DataValidadeVisto = Entidade.DataValidadeVisto.HasValue && PodeAtribuirDataDeValidadeEmpresaSistema(Entidade.TipoEmpresaSistemaValorID) ? Entidade.DataValidadeVisto : null;
            empresa.Pontuacao = Entidade.Pontuacao;
            empresa.Restricao = Entidade.Restricao;
            empresa.TipoEmpresaSistemaValorID = Entidade.TipoEmpresaSistemaValorID;
            empresa.NumeroRegistro = empresa.NumeroRegistro ?? Repository.ObterNovoNumeroRegistro().ToString();

            if (new[] { ETipoEmpresaSistema.VISTO_LICITAÇÃO, ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO }.Contains(Entidade.TipoEmpresaSistemaValorID))
                empresa.NumeroVisto = empresa.NumeroVisto ?? Repository.ObterNovoNumeroVisto().ToString();

            if (EhValido)
            {
                empresa.ConfigurarMovimento(processo.ProcessoID, null, UsuarioLogado.UsuarioID);
                empresa.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);
                EhValido = Repository.Atualizar(empresa);

                foreach (var item in Entidade.ProfissionaisQuadroTecnico)
                {
                    item.EmpresaSistemaMovimentoID = empresa.EmpresaSistemaMovimentos.Last().EmpresaSistemaMovimentoID;
                    empresa.AdicionarQuadroTecnico(item);
                    if (empresa.EhValido) continue;

                    AdicionarQuebrasDeRegra(empresa.ObterMensagens());
                    break;
                }

                if (EhValido)
                {
                    empresa.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);
                    EhValido = Repository.Atualizar(empresa);

                    if (EhValido && !empresa.TipoEmpresaJuridicaPermiteGerarAnuidade())
                    {
                        AtribuirSituacao(empresa, processo.ProcessoID, ESituacaoEmpresaSistema.ATIVA);
                        EhValido = Repository.Atualizar(empresa);
                    }
                    //se o titulo gerado com o mesmo tipo critério cobrança já estiver na solicitação como ativo, então o sistema não grava o titulo
                    else if (EhValido && !processo.Solicitacao.Titulos.Any(t => t.SituacaoValorID == ESituacaoTitulo.ATIVO && t.TipoCriterioCobrancaID == (int)ETipoCriterioCobranca.Anuidade_PJ________Solicitação_Registro))
                    {
                        geraAnuidadeEmpresaApplication.GerarAnuidadeReabilitacaoRegistro(empresa.PessoaID, Today.Year, (EMes)Today.Month, UsuarioLogado);
                        EhValido = geraAnuidadeEmpresaApplication.Entidade.EhValido;
                        AdicionarMensagens(geraAnuidadeEmpresaApplication.Entidade.ObterMensagens());

                        if (EhValido && geraAnuidadeEmpresaApplication.Entidade.Saldo > 0)
                        {
                            EhValido = SolicitacaoBusiness.InserirTitulo(processo.Solicitacao, geraAnuidadeEmpresaApplication.Entidade.TituloID);
                            if (!EhValido)
                            {
                                LimparMensagem(ETipoMensagem.SUCESSO);
                                AdicionarQuebraDeRegra("Não foi possível gerar a anuidade!");
                            }
                        }
                        else if (EhValido)
                        {
                            AtribuirSituacao(empresa, processo.ProcessoID, ESituacaoEmpresaSistema.ATIVA);
                            EhValido = Repository.Atualizar(empresa);
                        }
                    }
                }
            }

            if (EhValido)
                AdicionarMensagemDeSucesso($"O registro da empresa <strong>{empresa.Nome}</strong> {(empresa.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.ATIVA ? "foi ativado" : "será ATIVADO após o pagamento da anuidade")}!");
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarQuebraDeRegra($"Não foi possível realizar a <strong>{((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()}</strong> da empresa <strong>{empresa.Nome}</strong>!");
            }
        }
    }
}