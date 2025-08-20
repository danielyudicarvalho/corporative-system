namespace Business.Logic.Cadastro.ProfissionalSistema
{
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.Interfaces.Modules.Financeiro;
    using Autenticacao;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Cadastro.PF;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class ProfissionalSistemaBusiness
    {
        public void FazerAlteracoesDeferimento(Processo processo, int areaResponsavelProcessoID, ITituloFinanceiroArtApplication tituloFinanceiroArtApp, IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApplication)
        {
            var areaResponsavelProcesso = processo.AreasResponsaveisAtivas.First(arp => arp.AreaResponsavelProcessoID == areaResponsavelProcessoID);
            var profissional = Obter(processo.Solicitacao.PessoaID);
            var titulos = ((ProcessoPessoaFisica)processo).TitulosAtivos.ToList();

            switch ((EServicoPF)processo.Solicitacao.ServicoID)
            {
                case EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo:
                    FazerAlteracoesConversaoDeRegistroProvisorioParaRegistroDefinitivo(processo, profissional, areaResponsavelProcesso, titulos, geraAnuidadeProfissionalApplication);
                    break;
                case EServicoPF.Desconto_Portador_de_Doença_Grave_:
                case EServicoPF.Desconto_por_Tempo_de_Registro_no_Sistema_Confea__Crea______35_anos_Masculino_e_30_anos_Feminino______:
                    FazerAlteracoesDescontoPortadorDoencaOuTempoRegistroNoSistemaConfea(processo, areaResponsavelProcesso, profissional);
                    break;
                //case EServicoPF.Anotação_de_Curso:
                case EServicoPF.Inclusão_de_Novo_Título:
                    FazerAlteracoesInclusaoDeNovoTitulo(processo, areaResponsavelProcesso, profissional, geraAnuidadeProfissionalApplication);
                    break;
                case EServicoPF.Interrupção_de_Registro:
                    FazerAlteracoesInterrupcaoDeRegistro(profissional, processo.ProcessoID);
                    break;
                case EServicoPF.Prorrogação_da_Validade_de_Registro_Provisório:
                    FazerAlteracoesProrrogacaoDaValidadeDeRegistroProvisorio(processo, profissional, areaResponsavelProcesso, titulos, geraAnuidadeProfissionalApplication);
                    break;
                case EServicoPF.Reabilitação_do_Registro_Definitivo_____validade_________:
                    FazerAlteracoesReabilitacaoDeRegistroDefinitivo(processo, profissional, geraAnuidadeProfissionalApplication);
                    break;
                case EServicoPF.Registro:
                case EServicoPF.Registro_Definitivo__________Diplomados_no_exterior:
                    FazerAlteracoesRegistroOuRegistroDefinitivoDiplomadosNoExterior(processo, areaResponsavelProcesso, profissional, geraAnuidadeProfissionalApplication);
                    break;
                case EServicoPF.Revisão_de_Atribuição:
                    FazerAlteracoesRevisaoDeAtribuicao(processo, areaResponsavelProcesso, profissional);
                    break;
                case EServicoPF.Exclusão_de_Responsabilidade_Técnica:
                    FazerAlteracoesExclusaoDeResponsabilidadeTecnica(tituloFinanceiroArtApp, processo, areaResponsavelProcesso, profissional);
                    break;
            }
        }

        private void FazerAlteracoesRevisaoDeAtribuicao(Processo processo, AreaResponsavelProcesso areaResponsavelProcesso, ProfissionalSistema profissional)
        {
            var ultimoHistorico = areaResponsavelProcesso.Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado && h.HistoricoRelatoProximoID.HasValue);
            if (profissional.TitulosValidos.All(t => t.TituloProfissionalID != areaResponsavelProcesso.TituloProfissionalID))
                AdicionarQuebraDeRegra("Título não encontrado!");
            else
            {
                var profissionalTitulo = profissional.TitulosValidos.First(t => t.TituloProfissionalID == areaResponsavelProcesso.TituloProfissionalID);
                if (areaResponsavelProcesso.AreaID != EArea.PLENÁRIO.ToInt32() && !processo.AreasResponsaveisAtivas.Any(ar => ar.TituloProfissionalID == profissionalTitulo.TituloProfissionalID && ar.Area.ModalidadesCursoValor.Any(mcv => mcv.ValorID == profissionalTitulo.TituloProfissional.ModalidadeCursoValorID)))
                    AdicionarQuebraDeRegra($"Não foi possível concluir a {((EServicoPF)processo.Solicitacao.ServicoID).Descricao()} d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} profissional {profissional.Nome}, pois é necessário a atribuição da câmara responsável pelo respectivo título!");
                else
                {
                    var tipoRegistro = ultimoHistorico.Relato.RelatoPessoaFisica.TipoRegistroPessoaFisicaValorID;
                    DateTime? dataFim = null;
                    if (tipoRegistro == ETipoRegistroPessoaFisica.Provisório)
                        dataFim = DataInicioOperacao.Date.AddYears(1);

                    var camarasPermitidas = new[]
                    {
                        EAreaInstancia.Câmara_Especializada_de_Agronomia,
                        EAreaInstancia.Câmara_Especializada_de_Engenharia_Civil_e_Agrimensura,
                        EAreaInstancia.Câmara_Especializada_de_Engenharia_Civil_Agrimensura_e_Segurança_do_Trabalho
                    };
                    var possuiGeorreferenciamento = profissionalTitulo.PossuiGeorreferenciamento;

                    if (camarasPermitidas.Contains((EAreaInstancia)areaResponsavelProcesso.AreaID))
                        possuiGeorreferenciamento = ultimoHistorico.Relato.RelatoPessoaFisica?.PossuiGeorreferenciamento ?? false;
                    else if (areaResponsavelProcesso.Processo.AreasResponsaveisAtivas.Any(ar => camarasPermitidas.Contains((EAreaInstancia)ar.AreaID) && ar.TituloProfissionalID == areaResponsavelProcesso.TituloProfissionalID))
                        possuiGeorreferenciamento = areaResponsavelProcesso.Processo.AreasResponsaveisAtivas.Last(ar => camarasPermitidas.Contains((EAreaInstancia)ar.AreaID) && ar.TituloProfissionalID == areaResponsavelProcesso.TituloProfissionalID).Historico.Last(hr => hr.SituacaoValorID == ESituacaoHistoricoRelato.Relatado).Relato.RelatoPessoaFisica?.PossuiGeorreferenciamento ?? false;

                    profissionalTitulo.AtribuirSituacao(ESituacaoProfissionalTitulo.INATIVO, UsuarioLogado.UsuarioID);
                    var novoProfissionalTitulo = new ProfissionalTitulo
                    {
                        PossuiGeorreferenciamento = possuiGeorreferenciamento,
                        DataCadastro = DataInicioOperacao,
                        DataFim = dataFim ?? profissionalTitulo.DataFim,
                        DataColacaoConclusaoCurso = profissionalTitulo.DataColacaoConclusaoCurso,
                        InstituicaoCursoID = profissionalTitulo.InstituicaoCursoID,
                        PessoaID = profissionalTitulo.PessoaID,
                        TituloPai = profissionalTitulo,
                        Restricao = profissionalTitulo.Restricao,
                        SituacaoValorID = ESituacaoProfissionalTitulo.ATIVO,
                        TituloProfissional = profissionalTitulo.TituloProfissional,
                        TituloProfissionalID = profissionalTitulo.TituloProfissionalID,
                        ExercicioCadastro = profissionalTitulo.ExercicioCadastro,
                        UsuarioCadastroID = UsuarioLogado.UsuarioID,
                        ProcessoID = processo.ProcessoID
                    };
                    ObterAtribuicao_Restricao(processo, profissional, novoProfissionalTitulo, areaResponsavelProcesso.AreaID);

                    if (!EhValido) return;

                    profissional.Titulos.Add(novoProfissionalTitulo);
                    EhValido = repository.Atualizar(profissional);

                    if (EhValido)
                        AdicionarMensagemDeSucesso($"{((EServicoPF)processo.Solicitacao.ServicoID).Descricao()} do Título {profissional.Titulos.First(t => t.TituloProfissionalID == areaResponsavelProcesso.TituloProfissionalID).DescricaoTitulo} d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome} realizada com sucesso!");
                    else
                    {
                        LimparMensagem(ETipoMensagem.SUCESSO);
                        AdicionarQuebraDeRegra($"Não foi possível realizar a {((EServicoPF)processo.Solicitacao.ServicoID).Descricao()} do Título {profissional.Titulos.First(t => t.TituloProfissionalID == areaResponsavelProcesso.TituloProfissionalID).DescricaoTitulo} d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome}!");
                    }
                }
            }
        }
        private void FazerAlteracoesRegistroOuRegistroDefinitivoDiplomadosNoExterior(Processo processo, AreaResponsavelProcesso areaResponsavelProcesso, ProfissionalSistema profissional, IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApp)
        {
            var ultimoHistorico = areaResponsavelProcesso.Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado && h.HistoricoRelatoProximoID.HasValue);
            var processoPessoaFisica = processoPessoaFisicaRepository.Obter(pf => pf.ProcessoID == processo.ProcessoID);
            var tipoRegistro = ultimoHistorico.Relato.RelatoPessoaFisica.TipoRegistroPessoaFisicaValorID ?? 0;
            var possuiGeorreferenciamento = false;

            if (new[] { EAreaInstancia.Câmara_Especializada_de_Agronomia, EAreaInstancia.Câmara_Especializada_de_Engenharia_Civil_e_Agrimensura, EAreaInstancia.Câmara_Especializada_de_Engenharia_Civil_Agrimensura_e_Segurança_do_Trabalho }.Contains((EAreaInstancia)areaResponsavelProcesso.AreaID))
                possuiGeorreferenciamento = ultimoHistorico.Relato.RelatoPessoaFisica.PossuiGeorreferenciamento;

            var titulo = processoPessoaFisica.TitulosAtivos.Any()
                ? new ProfissionalTitulo(processoPessoaFisica, areaResponsavelProcesso, tipoRegistro,
                    possuiGeorreferenciamento, DataInicioOperacao, UsuarioLogado.UsuarioID) : null;

            Entidade = new ProfissionalSistema(processo.Solicitacao.PessoaID, EUF.MS, new List<ProfissionalTitulo> { titulo });

            var pessoaFisica = (PessoaFisica)processo.Solicitacao.Pessoa;

            if (profissional == null)
                FazerAlteracoesRegistroOuRegistroDefinitivoDiplomadosNoExteriorNovoProfissional(processo, areaResponsavelProcesso, geraAnuidadeProfissionalApp, pessoaFisica);
            else
                FazerAlteracoesRegistroOuRegistroDefinitivoDiplomadosNoExteriorProfissionalExistente(processo, areaResponsavelProcesso, profissional, geraAnuidadeProfissionalApp);
        }
        private void FazerAlteracoesRegistroOuRegistroDefinitivoDiplomadosNoExteriorProfissionalExistente(Processo processo, AreaResponsavelProcesso areaResponsavelProcesso, ProfissionalSistema profissional, IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApp)
        {
            TituloProfissional tituloProfissional;
            if (profissional.EstaInativoPeloMotivo(EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO))
            {
                profissional.UFRegistroID = Entidade.UFRegistroID;
                profissional.NumeroRegistro = repository.ObterNovoNumeroRegistro().ToString();
                profissional.NumeroVisto = null;
                profissional.DataRegistro = null;
                profissional.RegistroNacionalProfissional = null;
                profissional.DataRegistro = DataInicioOperacao;
            }

            if (!profissional.EstaInativoPeloMotivo(EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO))
                AdicionarMensagem($"{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "O" : "A")} Solicitante {profissional.Nome} já foi registrad{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} como Profissional do Sistema!", ETipoMensagem.INFORMATIVO);

            var tituloAtivo = profissional.Titulos.LastOrDefault(t =>
                t.TituloProfissionalID == areaResponsavelProcesso.TituloProfissionalID &&
                t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO);
            tituloAtivo?.AtribuirSituacao(ESituacaoProfissionalTitulo.INATIVO, UsuarioLogado.UsuarioID);

            tituloProfissional = tituloProfissionalRepository.Obter(t => t.TituloProfissionalID == areaResponsavelProcesso.TituloProfissionalID);
            Entidade.Titulos.First().ProfissionalTituloPaiID = tituloAtivo?.TituloProfissionalID;
            Entidade.Titulos.First().TituloProfissional = tituloProfissional;
            Entidade.Titulos.First().Processo = processo;
            ObterAtribuicao_Restricao(processo, profissional, Entidade.Titulos.First(), areaResponsavelProcesso.AreaID);

            tituloProfissional.VerificaSeProfissionalPodeIncluirTituloDeEspecializacao(profissional.TipoSexoID, profissional.TitulosValidos);

            if (!tituloProfissional.EhValido)
            {
                AdicionarMensagens(tituloProfissional.ObterMensagens());
                EhValido = false;
            }
            else
                profissional.Titulos.Add(Entidade.Titulos.First());

            if (EhValido)
            {
                profissional.DataSolicitacaoRegistro = processo.Solicitacao.ObterDataConclusaoSolicitacaoAguardandoPagamento();
                profissional.TeveDescontoPrimeiroRegistro = profissional.DiferencaEntreDataSolicitacaoRegistroComDataColacaoMaisAntigaEhMenorOuIgual180Dias() &&
                                                            new AnuidadeProfissional().PodeConcederDesconto10Ou5PorCento(profissional,
                                                                profissional.DataSolicitacaoRegistro.Value, Today.Year,
                                                                configuracaoModuloRepository
                                                                    .ObterConfiguracaoAtivaPorTipo(ETipoConfiguracaoModulo
                                                                        .Exercício_Mínimo_Para_Desconto_Empresário_Individual)?.Inteiro);
                Entidade.Titulos.First().Processo = null;

                if (!profissional.AnuidadeDoExercicioEstaPaga(Today.Year) &&
                    (profissional.EstaInativoPeloMotivo(EMotivoSituacaoProfissionalSistema.INDEFERIMENTO) ||
                     profissional.EstaInativoPeloMotivo(EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO)))
                {

                    ConfigurarGrupoAcessoPerfilProfissional(profissional);

                    if (profissional.SituacaoProfissionalValorID != ESituacaoProfissionalSistema.PENDENTE)
                        profissional.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.PENDENTE;

                    if (profissional.MotivoSituacaoValorID != EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE)
                        profissional.MotivoSituacaoValorID = EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE;

                    if (repository.Atualizar(profissional))
                        GeraAnuidadeRegistro(processo, profissional, geraAnuidadeProfissionalApp);

                }

                profissional.AdicionarMovimento(EAcaoProfissionalSistema.Novo, UsuarioLogado.UsuarioID);
                profissional.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);

                if (EhValido && profissional.EhValido)
                    EhValido = repository.Atualizar(profissional);
                else
                    AdicionarQuebrasDeRegra(profissional.ObterMensagens());

            }

            if (EhValido)
                AdicionarMensagemDeSucesso($"{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "O" : "A")} Profissional {profissional.Nome} foi atualizad{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} com sucesso!");
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarQuebraDeRegra($"Não foi possível atualizar {(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome}!");
            }
        }
        private void FazerAlteracoesRegistroOuRegistroDefinitivoDiplomadosNoExteriorNovoProfissional(Processo processo, AreaResponsavelProcesso areaResponsavelProcesso, IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApp, PessoaFisica pessoaFisica)
        {
            ProfissionalSistema profissional;
            TituloProfissional tituloProfissional;
            tituloProfissional = tituloProfissionalRepository.Obter(t => t.TituloProfissionalID == areaResponsavelProcesso.TituloProfissionalID);
            tituloProfissional.VerificaSeProfissionalPodeIncluirTituloDeEspecializacao(pessoaFisica.TipoSexoID, Enumerable.Empty<ProfissionalTitulo>());
            if (!tituloProfissional.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(tituloProfissional.ObterMensagens());
            }
            else
            {
                Entidade.NumeroRegistro = repository.ObterNovoNumeroRegistro().ToString();
                EhValido = repository.InserirProfissional(Entidade);
            }

            profissional = Obter(Entidade.PessoaID);
            if (!EhValido || profissional == null)
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarQuebraDeRegra("Não foi possível incluir o Solicitante como Profissional do Sistema!");
                return;
            }
            Entidade.Titulos.First().TituloProfissional = tituloProfissional;
            ObterAtribuicao_Restricao(processo, profissional, Entidade.Titulos.First(), areaResponsavelProcesso.AreaID);

            if (EhValido)
            {
                profissional.Titulos = Entidade.Titulos;
                Entidade.Titulos.First().Processo = processo;

                profissional.DataSolicitacaoRegistro = processo.Solicitacao.ObterDataConclusaoSolicitacaoAguardandoPagamento();
                profissional.TeveDescontoPrimeiroRegistro =
                    profissional.DiferencaEntreDataSolicitacaoRegistroComDataColacaoMaisAntigaEhMenorOuIgual180Dias() &&
                    new AnuidadeProfissional().PodeConcederDesconto10Ou5PorCento(profissional,
                        profissional.DataSolicitacaoRegistro.Value, Today.Year,
                        configuracaoModuloRepository
                            .ObterConfiguracaoAtivaPorTipo(ETipoConfiguracaoModulo
                                .Exercício_Mínimo_Para_Desconto_Empresário_Individual)?.Inteiro);

                Entidade.Titulos.First().Processo = null;
                profissional.MotivoSituacaoValorID = EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE;
                profissional.AdicionarMovimento(EAcaoProfissionalSistema.Novo, UsuarioLogado.UsuarioID);
                profissional.GerarDataDescontoPorIdade(UsuarioLogado.UsuarioID);

                if (!profissional.Usuarios.Any())
                {
                    var usuarioBusiness = new UsuarioBusiness { UsuarioLogado = UsuarioLogado };
                    usuarioBusiness.InserirUsuarioAutomatico(profissional.CpfCnpj);
                    EhValido = usuarioBusiness.EhValido;
                    AdicionarMensagens(usuarioBusiness.ObterMensagens());
                }

                if (EhValido)
                {
                    ConfigurarGrupoAcessoPerfilProfissional(profissional);
                    EhValido = repository.Atualizar(profissional);
                }
            }

            if (EhValido)
                GeraAnuidadeRegistro(processo, profissional, geraAnuidadeProfissionalApp);

            if (EhValido)
                AdicionarMensagemDeSucesso($"{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "O" : "A")} Solicitante {profissional.Nome} foi cadastrad{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} como Profissional do Sistema com sucesso! A situação está como {profissional.SituacaoProfissionalValorID.Descricao()}! Será ATIVADO após o pagamento da anuidade!");
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarQuebraDeRegra("Não foi possível incluir o Solicitante como Profissional do Sistema!");
            }
        }
        private void FazerAlteracoesReabilitacaoDeRegistroDefinitivo(Processo processo, ProfissionalSistema profissional, IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApp)
        {
            var criterios = processo.Solicitacao.Servico.ServicosCriterioCobranca.Where(scc => scc.GerarNoDeferimento).Select(x => x.CriterioCobranca.TipoCriterioCobrancaID);
            if (profissional.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.INATIVO && !processo.Solicitacao.Titulos.Any(t => criterios.Contains((int)t.TipoCriterioCobrancaID) && t.SituacaoValorID == ESituacaoTitulo.ATIVO))
            {
                geraAnuidadeProfissionalApp.GerarAnuidadeReabilitacaoRegistro(profissional.PessoaID, Today.Year, (EMes)Today.Month, UsuarioLogado);
                EhValido = geraAnuidadeProfissionalApp.Entidade.EhValido;
                AdicionarMensagens(geraAnuidadeProfissionalApp.Entidade.ObterMensagens());
                if (EhValido && geraAnuidadeProfissionalApp.Entidade.Saldo > 0)
                    EhValido = solicitacaoBusiness.InserirTitulo(processo.Solicitacao, geraAnuidadeProfissionalApp.Entidade.TituloID);
                else if (EhValido)
                {
                    profissional.AtivarProfissional(UsuarioLogado.UsuarioID);
                    if (profissional.EhValido)
                        EhValido = repository.Atualizar(profissional);
                    else
                        AdicionarQuebrasDeRegra(profissional.ObterMensagens());
                }

                if (EhValido)
                    AdicionarMensagemDeSucesso($"O Registro d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome} será ATIVADO após o pagamento da anuidade!");
                else
                {
                    LimparMensagem(ETipoMensagem.SUCESSO);
                    AdicionarQuebraDeRegra($"Não foi possível reabilitar o registro d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome}");
                }
            }
        }
        private void FazerAlteracoesProrrogacaoDaValidadeDeRegistroProvisorio(Processo processo, ProfissionalSistema profissional, AreaResponsavelProcesso areaResponsavelProcesso, List<TituloProcessoPessoaFisica> titulos, IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApp)
        {
            var profissionalTitulo = profissional.Titulos.Last(t => t.TituloProfissionalID == areaResponsavelProcesso.TituloProfissionalID && t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO);
            if (profissionalTitulo == null)
                AdicionarQuebraDeRegra("Título não encontrado!");
            else
            {
                profissionalTitulo.AtribuirSituacao(ESituacaoProfissionalTitulo.INATIVO, UsuarioLogado.UsuarioID);
                var dataProrrogacao = Today;
                dataProrrogacao = dataProrrogacao.AddYears(1);

                var novoTitulo = new ProfissionalTitulo
                {
                    Atribuicao = profissionalTitulo.Atribuicao,
                    PossuiGeorreferenciamento = profissionalTitulo.PossuiGeorreferenciamento,
                    DataCadastro = DataInicioOperacao,
                    DataColacaoConclusaoCurso = titulos.FirstOrDefault()?.DataColacaoConclusao ?? profissionalTitulo.DataColacaoConclusaoCurso,
                    InstituicaoCursoID = titulos.FirstOrDefault()?.InstituicaoCursoID ?? profissionalTitulo.InstituicaoCursoID,
                    PessoaID = profissionalTitulo.PessoaID,
                    ProfissionalTituloPaiID = profissionalTitulo.ProfissionalTituloID,
                    Restricao = profissionalTitulo.Restricao,
                    SituacaoValorID = ESituacaoProfissionalTitulo.ATIVO,
                    TituloProfissional = profissionalTitulo.TituloProfissional,
                    TituloProfissionalID = profissionalTitulo.TituloProfissionalID,
                    ExercicioCadastro = profissionalTitulo.ExercicioCadastro,
                    UsuarioCadastroID = UsuarioLogado.UsuarioID,
                    DataFim = dataProrrogacao,
                    ProcessoID = processo.ProcessoID
                };

                profissional.Titulos.Add(novoTitulo);
                EhValido = repository.Atualizar(profissional);

                if (EhValido)
                {
                    geraAnuidadeProfissionalApp.GerarAnuidadeConversaoProrrogacao(profissional.PessoaID, profissionalTitulo, Today.Year, (EMes)Today.Month, UsuarioLogado);
                    EhValido = geraAnuidadeProfissionalApp.Entidade.EhValido;
                    AdicionarMensagens(geraAnuidadeProfissionalApp.Entidade.ObterMensagens());
                    if (EhValido && geraAnuidadeProfissionalApp.Entidade.Saldo > 0)
                        EhValido = solicitacaoBusiness.InserirTitulo(processo.Solicitacao, geraAnuidadeProfissionalApp.Entidade.TituloID);
                }

                if (EhValido)
                    AdicionarMensagemDeSucesso($"Registro Provisório d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome} prorrogado com sucesso!");
                else
                {
                    LimparMensagem(ETipoMensagem.SUCESSO);
                    AdicionarQuebraDeRegra($"Não foi possível prorrogar a Data do Título {profissional.Titulos.First(tp => tp.TituloProfissionalID == areaResponsavelProcesso.TituloProfissionalID).DescricaoTitulo} para o Profissional {profissional.Nome}!");
                }
            }
        }
        private void FazerAlteracoesInterrupcaoDeRegistro(ProfissionalSistema profissional, int processoID)
        {
            if (profissional.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO)
            {
                profissional.InterromperRegistro(EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO, processoID, UsuarioLogado.UsuarioID);

                if (profissional.EhValido)
                    EhValido = repository.Atualizar(profissional);
                else
                    AdicionarQuebrasDeRegra(profissional.ObterMensagens());
            }

            if (EhValido)
                AdicionarMensagemDeSucesso($"O Registro d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome} foi interrompido com sucesso!");
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarQuebraDeRegra($"Não foi possível interromper o registro d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome}");
            }
        }
        private void FazerAlteracoesInclusaoDeNovoTitulo(Processo processo, AreaResponsavelProcesso areaResponsavelProcesso, ProfissionalSistema profissionalSistema, IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApp)
        {
            var nivelProfissional = profissionalSistema.TipoFormacaoCriterio;
            var ultimoHistorico = areaResponsavelProcesso.Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado && h.HistoricoRelatoProximoID.HasValue);
            var tituloAtivo = profissionalSistema.Titulos.LastOrDefault(t => t.TituloProfissionalID == areaResponsavelProcesso.TituloProfissionalID && t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO);
            tituloAtivo?.AtribuirSituacao(ESituacaoProfissionalTitulo.INATIVO, UsuarioLogado.UsuarioID);
            var tipoRegistro = ultimoHistorico.Relato.RelatoPessoaFisica.TipoRegistroPessoaFisicaValorID;
            var possuiGeorreferenciamento = false;

            if (new[] { EAreaInstancia.Câmara_Especializada_de_Agronomia, EAreaInstancia.Câmara_Especializada_de_Engenharia_Civil_e_Agrimensura, EAreaInstancia.Câmara_Especializada_de_Engenharia_Civil_Agrimensura_e_Segurança_do_Trabalho }.Contains((EAreaInstancia)areaResponsavelProcesso.AreaID))
                possuiGeorreferenciamento = ultimoHistorico.Relato.RelatoPessoaFisica.PossuiGeorreferenciamento;

            var processoPessoaFisica = (ProcessoPessoaFisica)processo;
            DateTime? dataFim = null;

            // titulo provisório tem validade de um ano
            if (tipoRegistro == ETipoRegistroPessoaFisica.Provisório) dataFim = DataInicioOperacao.AddYears(1);

            var tituloProfissional = tituloProfissionalRepository.Obter(t => t.TituloProfissionalID == areaResponsavelProcesso.TituloProfissionalID);
            var titulo = new ProfissionalTitulo
            {
                DataFim = dataFim,
                TituloProfissionalID = areaResponsavelProcesso.TituloProfissionalID ?? 0,
                TituloProfissional = tituloProfissional,
                PossuiGeorreferenciamento = possuiGeorreferenciamento,
                DataColacaoConclusaoCurso = processoPessoaFisica.TitulosAtivos.FirstOrDefault(t => t.TituloProfissionalID == areaResponsavelProcesso.TituloProfissionalID)?.DataColacaoConclusao ?? MinValue,
                InstituicaoCursoID = processoPessoaFisica.TitulosAtivos.FirstOrDefault(t => t.TituloProfissionalID == areaResponsavelProcesso.TituloProfissionalID)?.InstituicaoCursoID ?? 0,
                ExercicioCadastro = DataInicioOperacao.Year,
                DataCadastro = DataInicioOperacao,
                SituacaoValorID = ESituacaoProfissionalTitulo.ATIVO,
                UsuarioCadastroID = UsuarioLogado.UsuarioID,
                ProfissionalTituloPaiID = tituloAtivo?.ProfissionalTituloID,
                ProcessoID = processo.ProcessoID
            };
            var gerarAnuidadeNivelSuperior = new[] { ENivelFormacao.GRADUAÇÃO, ENivelFormacao.TECNÓLOGO }.Contains(titulo.TituloProfissional.NivelFormacaoID) && nivelProfissional == ETipoFormacaoCriterio.TÉCNICO_DE_NÍVEL_MÉDIO;

            ObterAtribuicao_Restricao(processo, profissionalSistema, titulo, areaResponsavelProcesso.AreaID);
            if (!EhValido) return;

            tituloProfissional.VerificaSeProfissionalPodeIncluirTituloDeEspecializacao(profissionalSistema.TipoSexoID, profissionalSistema.TitulosValidos);
            if (tituloProfissional.EhValido)
            {
                profissionalSistema.Titulos.Add(titulo);
                EhValido = repository.Atualizar(profissionalSistema);
            }
            else
            {
                EhValido = false;
                AdicionarMensagens(tituloProfissional.ObterMensagens());
            }

            if (EhValido)
                AdicionarMensagemDeSucesso($"Título {titulo.DescricaoTitulo} cadastrado com sucesso para {(profissionalSistema.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissionalSistema.Nome}!");
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarQuebraDeRegra($"Não foi possível incluir o novo Título de {titulo.DescricaoTitulo} para {(profissionalSistema.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissionalSistema.Nome}!");
                return;
            }

            // gera apos a atualizacao do profissional para o metodo financeiro conseguir pegar o titulo superior
            if (!EhValido || !gerarAnuidadeNivelSuperior) return;

            geraAnuidadeProfissionalApp.GerarAnuidadeInclusaoDeTitulo(profissionalSistema.PessoaID, Today.Year, (EMes)Today.Month, UsuarioLogado);
            AdicionarMensagens(geraAnuidadeProfissionalApp.Entidade.ObterMensagens());
            EhValido = geraAnuidadeProfissionalApp.Entidade.EhValido;
            if (EhValido && geraAnuidadeProfissionalApp.Entidade.Saldo > 0)
                EhValido = solicitacaoBusiness.InserirTitulo(processo.Solicitacao, geraAnuidadeProfissionalApp.Entidade.TituloID);

            if (!EhValido)
                LimparMensagem(ETipoMensagem.SUCESSO);
        }
        private void FazerAlteracoesDescontoPortadorDoencaOuTempoRegistroNoSistemaConfea(Processo processo, AreaResponsavelProcesso areaResponsavelProcesso, ProfissionalSistema profissional)
        {
            var dataDesconto = areaResponsavelProcesso.Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado).Relato.RelatoPessoaFisica.DataInicioDesconto;
            if (!dataDesconto.HasValue || dataDesconto == new DateTime())
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarQuebraDeRegra("Não foi informada uma data início de desconto no relato! Favor, diligenciar o processo para que seja RELATADO NOVAMENTE, possibilitando a inclusão da Data Início de Desconto!");
                return;
            }

            profissional.DataInicioDesconto = dataDesconto;
            profissional.TipoDataDeDescontoValorID = EServicoPF.Desconto_Portador_de_Doença_Grave_ == (EServicoPF)processo.Solicitacao.ServicoID
                ? ETipoDataDeDescontoProfissional.PORTADOR_DE_DOENÇA_GRAVE : ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO;

            profissional.AdicionarMovimento(EAcaoProfissionalSistema.Tipo_de_Desconto, UsuarioLogado.UsuarioID);
            profissional.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);

            if (profissional.EhValido)
                EhValido = repository.Atualizar(profissional);
            else
                AdicionarQuebrasDeRegra(profissional.ObterMensagens());

            if (EhValido)
                AdicionarMensagemDeSucesso($"Data de Início de Desconto inserida com sucesso para {(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome}!");
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarQuebraDeRegra($"Não foi possível inserir a Data de Início de Desconto para {(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome}!");
            }
        }
        private void FazerAlteracoesConversaoDeRegistroProvisorioParaRegistroDefinitivo(Processo processo, ProfissionalSistema profissional, AreaResponsavelProcesso areaResponsavelProcesso, List<TituloProcessoPessoaFisica> titulos, IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApp)
        {
            var profissionalTitulo = profissional.Titulos.LastOrDefault(t => t.TituloProfissionalID == areaResponsavelProcesso.TituloProfissionalID && t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO);
            if (profissionalTitulo == null)
                AdicionarQuebraDeRegra($"O título {areaResponsavelProcesso.TituloProfissional.ObterDescricaoTitulo(profissional.TipoSexoID)} não foi encontrado nos títulos d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome}!");
            else
            {
                profissionalTitulo.AtribuirSituacao(ESituacaoProfissionalTitulo.INATIVO, UsuarioLogado.UsuarioID);

                var ultimoHistorico = areaResponsavelProcesso.Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado && h.HistoricoRelatoProximoID.HasValue);
                var possuiGeorreferenciamento = profissionalTitulo.PossuiGeorreferenciamento;
                if (new[]
                {
                    EAreaInstancia.Câmara_Especializada_de_Agronomia,
                    EAreaInstancia.Câmara_Especializada_de_Engenharia_Civil_e_Agrimensura,
                    EAreaInstancia.Câmara_Especializada_de_Engenharia_Civil_Agrimensura_e_Segurança_do_Trabalho
                }.Contains((EAreaInstancia)areaResponsavelProcesso.AreaID))
                    possuiGeorreferenciamento = ultimoHistorico.Relato.RelatoPessoaFisica.PossuiGeorreferenciamento;

                var novoTitulo = new ProfissionalTitulo
                {
                    Atribuicao = profissionalTitulo.Atribuicao,
                    PossuiGeorreferenciamento = possuiGeorreferenciamento,
                    DataCadastro = DataInicioOperacao,
                    DataColacaoConclusaoCurso = titulos.FirstOrDefault()?.DataColacaoConclusao ?? profissionalTitulo.DataColacaoConclusaoCurso,
                    InstituicaoCursoID = titulos.FirstOrDefault()?.InstituicaoCursoID ?? profissionalTitulo.InstituicaoCursoID,
                    PessoaID = profissionalTitulo.PessoaID,
                    ProfissionalTituloPaiID = profissionalTitulo.ProfissionalTituloID,
                    Restricao = profissionalTitulo.Restricao,
                    SituacaoValorID = ESituacaoProfissionalTitulo.ATIVO,
                    TituloProfissional = profissionalTitulo.TituloProfissional,
                    TituloProfissionalID = profissionalTitulo.TituloProfissionalID,
                    ExercicioCadastro = profissionalTitulo.ExercicioCadastro,
                    UsuarioCadastroID = UsuarioLogado.UsuarioID,
                    ProcessoID = processo.ProcessoID
                };

                ObterAtribuicao_Restricao(processo, profissional, novoTitulo, areaResponsavelProcesso.AreaID);
                if (!EhValido) return;

                profissional.Titulos.Add(novoTitulo);
                EhValido = repository.Atualizar(profissional);

                if (EhValido)
                {
                    if (EhValido)
                    {
                        geraAnuidadeProfissionalApp.GerarAnuidadeConversaoProrrogacao(profissional.PessoaID, profissionalTitulo, Today.Year, (EMes)Today.Month, UsuarioLogado);
                        EhValido = geraAnuidadeProfissionalApp.Entidade.EhValido;
                        AdicionarMensagens(geraAnuidadeProfissionalApp.Entidade.ObterMensagens());
                        if (EhValido && geraAnuidadeProfissionalApp.Entidade.Saldo > 0)
                            EhValido = solicitacaoBusiness.InserirTitulo(processo.Solicitacao, geraAnuidadeProfissionalApp.Entidade.TituloID);
                    }
                }
            }

            if (EhValido)
                AdicionarMensagemDeSucesso($"Conversão do Título {profissionalTitulo?.DescricaoTitulo} para definitivo d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome} realizada com sucesso!");
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarQuebraDeRegra($"Não foi possível alterar Título {profissionalTitulo?.DescricaoTitulo} d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome} para definitivo!");
            }
        }
        private void FazerAlteracoesExclusaoDeResponsabilidadeTecnica(ITituloFinanceiroArtApplication tituloFinanceiroArtApp, Processo processo, AreaResponsavelProcesso areaResponsavelProcesso, ProfissionalSistema profissional)
        {
            var pontuacao = profissional.Pontuacao;
            var ultimoRelato = areaResponsavelProcesso.Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado && h.HistoricoRelatoProximoID.HasValue);

            foreach (var item in ultimoRelato.Relato.RelatoPessoaFisica.Itens.Where(x => x.SituacaoValorID == ESituacaoRelatoPessoaFisicaItem.DEFERIR))
            {
                if (profissional.EmpresasValidas.All(pqt => pqt.EmpresaPessoaID != item.ProcessoPFExclusaoResponsabilidade.EmpresaSistemaID))
                {
                    var nomeEmpresa = profissional.EmpresasValidas.Where(pqt => pqt.EmpresaPessoaID == item.ProcessoPFExclusaoResponsabilidade.EmpresaSistemaID).Select(e => e.EmpresaSistema.RazaoSocial).FirstOrDefault();
                    AdicionarMensagem($"A empresa {nomeEmpresa} já foi excluído do quadro de Responsabilidade Técnica Técnicos do profissional {profissional.Nome}!", ETipoMensagem.INFORMATIVO);
                    continue;
                }

                var quadroTecnico = profissional.EmpresasValidas.First(pqt => pqt.EmpresaPessoaID == item.ProcessoPFExclusaoResponsabilidade.EmpresaSistemaID);
                quadroTecnico.Inativar(UsuarioLogado.UsuarioID);
            }

            if (profissional.Pontuacao != pontuacao)
                profissional.AdicionarMovimento(EAcaoProfissionalSistema.Pontuação, UsuarioLogado.UsuarioID);

            if (profissional.EhValido)
                EhValido = repository.Atualizar(profissional);
            else
                AdicionarQuebrasDeRegra(profissional.ObterMensagens());

            if (EhValido)
                AdicionarMensagemDeSucesso($"Exclusão de Responsabilidade Técnica realizada com sucesso para {(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome}!");
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarQuebraDeRegra($"Não foi possível inserir a exclusão de Responsabilidade Técnica para {(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome}!");
            }
        }
    }
}