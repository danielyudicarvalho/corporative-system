namespace Business.Logic.Cadastro.EmpresaSistema
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System.Collections.Generic;
    using System.Linq;

    public partial class EmpresaSistemaBusiness
    {
        public void DesfazerAlteracoesDeferimento(Processo processo, int areaResponsavelProcessoID)
        {
            var empresa = Obter(processo.Solicitacao.PessoaID);
            var ultimoRelato = processo.AreasResponsaveisAtivas.First(ar => ar.AreaResponsavelProcessoID == areaResponsavelProcessoID).Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado);
            var ultimaPontuacao = empresa?.ObterPontuacao() ?? EmpresaSistema.PontuacaoEmpresaNormal;

            switch ((EServicoPessoaJuridica)processo.Solicitacao.ServicoID)
            {
                case EServicoPessoaJuridica.Alteração_Contratual:
                    DesfazerAlteracoesDeferimentoAlteracaoContratual(empresa, processo);
                    break;
                case EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços:
                    DesfazerAlteracoesDeferimentoVistoParaExecucaoDeObrasOuServicos(empresa, processo);
                    break;
                case EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica:
                    DesfazerAlteracoesDeferimentoCancelamentoDeRegistroDePessoaJuridica(empresa, processo, areaResponsavelProcessoID);
                    break;
                case EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico:
                    DesfazerAlteracoesDeferimentoExclusaoDeResponsavelTecnico(empresa, processo, areaResponsavelProcessoID, ultimoRelato);
                    break;
                case EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico:
                    DesfazerAlteracoesDeferimentoInclusaoDeResponsavelTecnico(empresa, processo, ultimoRelato);
                    break;
                case EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial:
                    DesfazerAlteracoesDeferimentoRenovacaoDeRegistroEmpresaEspecial(empresa, processo, ultimaPontuacao);
                    break;
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio:
                    DesfazerAlteracoesDeferimentoRegistro(empresa, processo);
                    break;
                case EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica:
                    DesfazerAlteracoesDeferimentoReabilitaçãoDeRegistroDePessoaJurídica(empresa, processo);
                    break;
            }
        }

        private void DesfazerAlteracoesDeferimentoRegistro(EmpresaSistema empresa, Processo processo)
        {
            var quadrosTecnicos = new List<QuadroTecnico>();
            foreach (var quadroTecnico in empresa.ProfissionaisQuadroTecnicoValidos.Where(pqt => pqt.ProcessoID == processo.ProcessoID))
            {
                quadroTecnico.InativarAtivandoART(UsuarioLogado.UsuarioID);
                if (quadroTecnico.EhValido)
                {
                    quadrosTecnicos.Add(quadroTecnico);
                    continue;
                }

                EhValido = false;
                AdicionarMensagens(quadroTecnico.ObterMensagens());
            }

            if (EhValido)
            {
                empresa.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);
                EhValido = Repository.Atualizar(empresa);

                if (!empresa.ProfissionaisQuadroTecnicoValidos.Any())
                {
                    empresa.SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.INATIVA;
                    empresa.MotivoSituacaoValorID = EMotivoSituacaoEmpresaSistema.INDEFERIMENTO;
                    empresa.ConfigurarMovimento(processo.ProcessoID, quadrosTecnicos, UsuarioLogado.UsuarioID);
                    EhValido = Repository.Atualizar(empresa);
                }
            }

            if (EhValido)
                AdicionarMensagem($"{((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()} da empresa {empresa.Nome} desfeito com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarMensagem($"Erro ao desfazer o {((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()} da empresa {empresa.Nome}!", ETipoMensagem.ERRO);
            }
        }
        private void DesfazerAlteracoesDeferimentoInclusaoDeResponsavelTecnico(EmpresaSistema empresa, Processo processo, HistoricoRelato ultimoRelato)
        {
            if (empresa.EmpresaSistemaMovimentos.Any(x => x.ProcessoID == processo.ProcessoID))
            {
                var movimento = ObterUltimoMovimento(empresa, processo.ProcessoID);
                if (movimento != null)
                    empresa.Restricao = movimento.Restricao;

                empresa.ConfigurarMovimento(processo.ProcessoID, null, UsuarioLogado.UsuarioID);
            }

            foreach (var quadroTecnico in empresa.ProfissionaisQuadroTecnicoValidos.Where(pqt => pqt.ProcessoID == processo.ProcessoID && ultimoRelato.Relato.RelatoPessoaJuridica.ItensDeferidos.Any(p => p.ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID == pqt.ProfissionalPessoaID)))
            {
                quadroTecnico.InativarAtivandoART(UsuarioLogado.UsuarioID);
                if (quadroTecnico.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(quadroTecnico.ObterMensagens());
                return;
            }

            if (EhValido)
                EhValido = Repository.Atualizar(empresa);

            if (EhValido)
                AdicionarMensagem($"{((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()} da empresa {empresa.Nome} desfeita com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarMensagem($"Erro ao desfazer a {((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()} da empresa {empresa.Nome}!", ETipoMensagem.ERRO);
            }
        }
        private void DesfazerAlteracoesDeferimentoExclusaoDeResponsavelTecnico(EmpresaSistema empresa, Processo processo, int areaResponsavelProcessoID, HistoricoRelato ultimoRelato)
        {
            var empresaSistemaMovimento = empresa.EmpresaSistemaMovimentos.LastOrDefault(x => x.ProcessoID == processo.ProcessoID);
            if (empresaSistemaMovimento != null)
            {
                ARTBusiness.UsuarioLogado = UsuarioLogado;
                ARTBusiness.DesfazerAlteracoesDeferimento(processo, areaResponsavelProcessoID);
                EhValido = ARTBusiness.EhValido;
                AdicionarMensagens(ARTBusiness.ObterMensagens());

                if (EhValido)
                {
                    var movimento = ObterUltimoMovimento(empresa, processo.ProcessoID);
                    if (movimento != null)
                        empresa.Restricao = movimento.Restricao;

                    empresa.ConfigurarMovimento(processo.ProcessoID, null, UsuarioLogado.UsuarioID);
                    EhValido = Repository.Atualizar(empresa);

                    if (EhValido)
                    {
                        var novaEmpresaSistemaMovimento = empresa.EmpresaSistemaMovimentos.Last();
                        foreach (var quadroTecnicoDeferir in empresa.ProfissionaisQuadroTecnico.Where(pqt => empresaSistemaMovimento.QuadrosTecnicos.Any(quadroTecnico => quadroTecnico.QuadroTecnicoID == pqt.QuadroTecnicoID) && ultimoRelato.Relato.RelatoPessoaJuridica.ItensDeferidos.Any(p => p.ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID == pqt.ProfissionalPessoaID)).ToList())
                        {
                            var quadroTecnico = new QuadroTecnico(quadroTecnicoDeferir.ProfissionalSistema, quadroTecnicoDeferir.DataInicio, quadroTecnicoDeferir.NumeroART, quadroTecnicoDeferir.ArtID, quadroTecnicoDeferir.ResponsavelTecnicoProcessoPessoaJuridica,
                                novaEmpresaSistemaMovimento, UsuarioLogado.UsuarioID);
                            empresa.AdicionarQuadroTecnico(quadroTecnico);
                            if (empresa.EhValido) continue;

                            EhValido = false;
                            AdicionarMensagens(empresa.ObterMensagens());
                            break;
                        }

                        if (EhValido)
                            EhValido = Repository.Atualizar(empresa);
                    }

                }
            }

            if (EhValido)
                AdicionarMensagem($"{((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()} da empresa {empresa.Nome} desfeita com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarMensagem($"Erro ao desfazer a {((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()} da empresa {empresa.Nome}!", ETipoMensagem.ERRO);
            }
        }
        private void DesfazerAlteracoesDeferimentoCancelamentoDeRegistroDePessoaJuridica(EmpresaSistema empresa, Processo processo, int areaResponsavelProcessoID)
        {
            var empresaSistemaMovimento = empresa.EmpresaSistemaMovimentos.LastOrDefault(x => x.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.INATIVA && x.MotivoSituacaoValorID == EMotivoSituacaoEmpresaSistema.CANCELAMENTO_DE_REGISTRO);
            if (empresaSistemaMovimento != null)
            {
                ARTBusiness.UsuarioLogado = UsuarioLogado;
                ARTBusiness.DesfazerAlteracoesDeferimento(processo, areaResponsavelProcessoID);
                EhValido = ARTBusiness.EhValido;
                AdicionarMensagens(ARTBusiness.ObterMensagens());

                if (EhValido)
                {
                    empresa.SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.ATIVA;
                    empresa.MotivoSituacaoValorID = null;

                    var movimento = ObterUltimoMovimento(empresa, processo.ProcessoID);
                    if (movimento != null)
                        empresa.Restricao = movimento.Restricao;

                    empresa.ConfigurarMovimento(processo.ProcessoID, null, UsuarioLogado.UsuarioID);
                    empresa.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);
                    EhValido = Repository.Atualizar(empresa);

                    if (EhValido)
                    {
                        var novaEmpresaSistemaMovimento = empresa.EmpresaSistemaMovimentos.Last();
                        foreach (var quadroTecnicoID in empresa.ProfissionaisQuadroTecnico.Where(pqt => empresaSistemaMovimento.QuadrosTecnicos.Any(quadroTecnico => quadroTecnico.QuadroTecnicoID == pqt.QuadroTecnicoID)).Select(x => x.QuadroTecnicoID).ToList())
                        {
                            var quadroTecnicoAnterior = empresa.ProfissionaisQuadroTecnico.First(x => x.QuadroTecnicoID == quadroTecnicoID);
                            var quadroTecnico = new QuadroTecnico(quadroTecnicoAnterior.ProfissionalSistema, quadroTecnicoAnterior.DataInicio, quadroTecnicoAnterior.NumeroART, quadroTecnicoAnterior.ArtID,
                                quadroTecnicoAnterior.ResponsavelTecnicoProcessoPessoaJuridica, novaEmpresaSistemaMovimento, UsuarioLogado.UsuarioID);
                            empresa.AdicionarQuadroTecnico(quadroTecnico);
                            if (empresa.EhValido) continue;

                            EhValido = false;
                            AdicionarMensagens(empresa.ObterMensagens());
                            break;
                        }

                        if (EhValido)
                            EhValido = Repository.Atualizar(empresa);
                    }
                }
            }

            if (EhValido)
                AdicionarMensagem($"{((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()} da empresa {empresa.Nome} desfeito com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarMensagem($"Erro ao desfazer o {((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()} da empresa {empresa.Nome}!", ETipoMensagem.ERRO);
            }
        }
        private void DesfazerAlteracoesDeferimentoVistoParaExecucaoDeObrasOuServicos(EmpresaSistema empresa, Processo processo)
        {
            empresa.SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.INATIVA;
            empresa.MotivoSituacaoValorID = EMotivoSituacaoEmpresaSistema.INDEFERIMENTO;
            if (empresa.Certidoes.Any(c => c.ProcessoID == processo.ProcessoID))
            {
                empresa.Certidoes.First(c => c.ProcessoID == processo.ProcessoID).SituacaoValorID = ESituacaoCertidaoPessoaJuridica.CANCELADA;
                empresa.Certidoes.First(c => c.ProcessoID == processo.ProcessoID).UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
                empresa.Certidoes.First(c => c.ProcessoID == processo.ProcessoID).DataAtualizacao = DataInicioOperacao;
            }
            empresa.ConfigurarMovimento(processo.ProcessoID, null, UsuarioLogado.UsuarioID);
            empresa.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);
            EhValido = Repository.Atualizar(empresa);

            foreach (var quadroTecnico in empresa.ProfissionaisQuadroTecnicoValidos.Where(x => x.ProcessoID == processo.ProcessoID))
            {
                quadroTecnico.InativarAtivandoART(UsuarioLogado.UsuarioID);
                if (quadroTecnico.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(quadroTecnico.ObterMensagens());
                return;
            }

            if (EhValido)
                EhValido = Repository.Atualizar(empresa);

            if (EhValido)
                AdicionarMensagem($"{((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()} da empresa {empresa.Nome} desfeito com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarMensagem($"Erro ao desfazer o {((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()} da empresa {empresa.Nome}!", ETipoMensagem.ERRO);
            }
        }
        private void DesfazerAlteracoesDeferimentoAlteracaoContratual(EmpresaSistema empresa, Processo processo)
        {
            if (empresa.EmpresaSistemaMovimentos.Any(x => x.ProcessoID == processo.ProcessoID))
            {
                var movimento = ObterUltimoMovimento(empresa, processo.ProcessoID);
                if (movimento != null)
                {
                    empresa.Restricao = movimento.Restricao;
                    empresa.Pontuacao = movimento.Pontuacao;
                }

                empresa.ConfigurarMovimento(processo.ProcessoID, null, UsuarioLogado.UsuarioID);
            }

            empresa.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);
            EhValido = Repository.Atualizar(empresa);
            if (EhValido)
                AdicionarMensagem($"A {((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()} foi desfeita com sucesso para a empresa {empresa.Nome}!", ETipoMensagem.SUCESSO);
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarMensagem($"Não foi possível desfazer a {((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()} da empresa {empresa.Nome}!", ETipoMensagem.ERRO);
            }
        }
        private void DesfazerAlteracoesDeferimentoRenovacaoDeRegistroEmpresaEspecial(EmpresaSistema empresa, Processo processo, int ultimaPontuacao)
        {
            if (empresa.EmpresaSistemaMovimentos.Any(x => x.ProcessoID == processo.ProcessoID))
            {
                var movimento = ObterUltimoMovimento(empresa, processo.ProcessoID);
                if (movimento != null)
                {
                    empresa.Pontuacao = movimento.Pontuacao;
                    empresa.Restricao = movimento.Restricao;
                    empresa.DataValidadeVisto = movimento.DataValidadeVisto;
                }

                //Atualiza a Pontuação dos Responsáveis
                if (ultimaPontuacao != empresa.Pontuacao)
                {
                    foreach (var item in empresa.ProfissionaisQuadroTecnicoValidos)
                    {
                        if (item.EhSocioEireliOuComponenteConsorcio()) continue;

                        item.ProfissionalSistema.Pontuacao -= ultimaPontuacao;
                        item.ProfissionalSistema.Pontuacao += empresa.ObterPontuacao();
                    }
                }

                empresa.ConfigurarMovimento(processo.ProcessoID, null, UsuarioLogado.UsuarioID);
            }

            foreach (var quadroTecnico in empresa.ProfissionaisQuadroTecnicoValidos.Where(x => x.ProcessoID == processo.ProcessoID))
            {
                quadroTecnico.InativarAtivandoART(UsuarioLogado.UsuarioID);
                if (quadroTecnico.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(quadroTecnico.ObterMensagens());
                return;
            }

            empresa.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);
            EhValido = Repository.Atualizar(empresa);
            if (EhValido)
                AdicionarMensagem($"{((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()} da empresa {empresa.Nome} desfeito com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarMensagem($"Erro ao desfazer o {((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()} da empresa {empresa.Nome}!", ETipoMensagem.ERRO);
            }
        }
        private void DesfazerAlteracoesDeferimentoReabilitaçãoDeRegistroDePessoaJurídica(EmpresaSistema empresa, Processo processo)
        {
            foreach (var quadroTecnico in empresa.ProfissionaisQuadroTecnicoValidos)
            {
                quadroTecnico.InativarAtivandoART(UsuarioLogado.UsuarioID);
                if (quadroTecnico.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(quadroTecnico.ObterMensagens());
                return;
            }

            empresa.SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.INATIVA;
            empresa.MotivoSituacaoValorID = empresa.EmpresaSistemaMovimentos.OrderBy(em => em.DataCadastro).Last(em => em.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.INATIVA)?.MotivoSituacaoValorID;
            empresa.ConfigurarMovimento(processo.ProcessoID, null, UsuarioLogado.UsuarioID);
            empresa.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);

            if (EhValido)
                EhValido = Repository.Atualizar(empresa);

            if (EhValido)
                AdicionarMensagem($"A {((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()} da empresa {empresa.Nome} foi desfeita com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarMensagem($"Não foi possível desfazer a {((EServicoPessoaJuridica)processo.Solicitacao.ServicoID).Descricao()} da empresa {empresa.Nome}!", ETipoMensagem.ERRO);
            }
        }
    }
}