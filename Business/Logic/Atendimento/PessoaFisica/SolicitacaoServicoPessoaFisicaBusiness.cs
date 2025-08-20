namespace Business.Logic.Atendimento.PessoaFisica
{
    using Domain.Logic.ConstantTypes.Financeiro;
    using Administracao;
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.ViewModel.Atendimento.Solicitacao.PF;
    using Architecture;
    using Art;
    using Autenticacao;
    using Cadastro;
    using Cadastro.ProfissionalSistema;
    using Commons.Util;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Relatorios.Atendimento;
    using Financeiro;
    using Galera;
    using Galera.Financeiro;
    using IAtendimento;
    using Repository.Logic.Modules.Art;
    using Repository.Logic.Modules.Atendimento;
    using Repository.Logic.Modules.IArt;
    using Repository.Logic.Modules.IAtendimento;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;
    using Application.Interfaces.Modules.Autenticacao;

    public partial class SolicitacaoServicoPessoaFisicaBusiness : BaseBusiness<Solicitacao>, IRequerimentoProfissionalRelatorioBusiness, IEtiquetaSolicitacaoRelatorioBusiness, ISolicitacaoInterrupcaoRegistroProfissionalBusiness
    {
        private readonly ISolicitacaoRepository _repository;
        private readonly IArtRepository _artRepository;
        private readonly ISolicitacaoItemArtRepository _solicitacaoItemArtRepository;
        private readonly AnexoBusiness _anexoBusiness;
        private readonly SolicitacaoBusiness _solicitacaoBusiness;
        private readonly UsuarioBusiness _usuarioBusiness;
        private readonly ArtBusiness _artBusiness;
        private readonly ArtGaleraBusiness _artGaleraBusiness;
        private readonly ProfissionalSistemaBusiness _profissionalSistemaBusiness;
        private string UrlEtiquetaRelatorio => "Atendimento/Etiqueta";
        private string UrlSolicitacaoInterrupcaoRelatorio => "Atendimento/PF/InterrupcaoProfissional";
        private string UrlSolicitacaoRequerimentoExcepcionalidade => "Atendimento/PF/RequerimentoExcepcionalidade";
        private string MensagemNaoPodeSolicitarRegistroArtPosteriori => @"Profissional não possui ARTs para efetuar solicitação de Registro de ART a Posteriori!Caso realmente tenha uma ART para registro a posteriori, verifique se já existe uma solicitação aberta PENDENTE para essa ART!";

        public SolicitacaoRelatorio EntidadeRelatorio { get; set; }
        public string NumeroRnp { get; set; }
        public string UrlRelatorio => "Atendimento/PF/RequerimentoProfissional";

        public SolicitacaoServicoPessoaFisicaBusiness()
        {
            _repository = new SolicitacaoRepository();
            _artRepository = new ArtRepository();
            _solicitacaoItemArtRepository = new SolicitacaoItemArtRepository();
            _anexoBusiness = new AnexoBusiness();
            _solicitacaoBusiness = new SolicitacaoBusiness();
            _usuarioBusiness = new UsuarioBusiness();
            _artBusiness = new ArtBusiness();
            _artGaleraBusiness = new ArtGaleraBusiness();
            _profissionalSistemaBusiness = new ProfissionalSistemaBusiness();
        }

        public void Inserir()
        {
            if (!EstadoValido()) return;

            if (_solicitacaoBusiness.ExisteSolicitacaoPendente(Entidade.PessoaID, Entidade.ServicoID))
            {
                AdicionarQuebraDeRegra("Existe uma solicitação pendente/não finalizada para este serviço!");
                return;
            }

            EstadoValidoInserirOuFinalizar(Entidade);
            if (!EhValido) return;

            if (Entidade.ServicoID == (int)EServicoPF.Regularização)
                Entidade.Registros = _profissionalSistemaBusiness.Obter(Entidade.PessoaID).Titulos.Where(x => x.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO).Select(tp => new SolicitacaoItemRegistro(tp, UsuarioLogado.UsuarioID)).ToList();

            Entidade.SituacaoValorID = ESituacaoSolicitacao.PENDENTE;
            Entidade.DataCadastro = Now;
            Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            Entidade.Situacoes.Add(ConfigurarSituacao(Entidade.SituacaoValorID, UsuarioLogado.UsuarioID));
            EhValido = _repository.Inserir(Entidade);

            if (EhValido)
                AdicionarMensagemDeSucesso("Serviço salvo com sucesso.");
            else
                AdicionarQuebraDeRegra("Não foi possivel gerar a solicitação!");
        }

        public void SalvarSelecao(IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApp)
        {
            if (Entidade.Registros.All(x => x.TituloProfissionalID == 0))
            {
                AdicionarQuebraDeRegra("Informe o título.");
                return;
            }

            var now = Now;
            var obj = Entidade;
            var usuarioID = UsuarioLogado.UsuarioID;
            UsuarioLogado = new UsuarioLogado();

            ObterSolicitacaoPendente(Entidade.SolicitacaoID);
            if (!EhValido) return;

            var profissional = (ProfissionalSistema)Entidade.Pessoa;
            var servicoPF = (EServicoPF)Entidade.ServicoID;
            switch (servicoPF)
            {
                case EServicoPF.Prorrogação_da_Validade_de_Registro_Provisório:
                case EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo:
                    ValidarConversaoProrrogacao(profissional);
                    break;
                case EServicoPF.Inclusão_de_Novo_Título:
                    profissional.EstaEmDiaComAnuidade();
                    EhValido = profissional.EhValido;
                    AdicionarMensagens(profissional.ObterMensagens());
                    break;
            }
            if (!EhValido) return;

            using (var transacao = new TransactionScope())
            {
                var titulosExcluir = Entidade.RegistrosAtivos.Where(r => r.TituloProfissionalID != 0 && obj.Registros.All(t => t.TituloProfissionalID != r.TituloProfissionalID)).Select(x => x.SolicitacaoItemRegistroID).ToList();
                foreach (var registro in titulosExcluir)
                {
                    var solicitacaoItemRegistro = Entidade.Registros.First(x => x.SolicitacaoItemRegistroID == registro);
                    var itensExcluir = Entidade.Itens.Where(x => x.SolicitacaoItemRegistroID == solicitacaoItemRegistro.SolicitacaoItemRegistroID).Select(x => x.SolicitacaoItemID).ToList();

                    foreach (var item in itensExcluir)
                    {
                        Entidade.Itens.First(x => x.SolicitacaoItemID == item).SituacaoValorID = ESituacao.CANCELADO;
                        Entidade.Itens.First(x => x.SolicitacaoItemID == item).DataAtualizacao = now;
                        Entidade.Itens.First(x => x.SolicitacaoItemID == item).UsuarioAtualizacaoID = usuarioID;
                    }

                    solicitacaoItemRegistro.SituacaoValorID = ESituacao.CANCELADO;
                    solicitacaoItemRegistro.UsuarioAtualizacaoID = usuarioID;
                    solicitacaoItemRegistro.DataAtualizacao = now;
                }

                foreach (var item in obj.Registros.Where(x => x.TituloProfissionalID != 0))
                {
                    if (Entidade.RegistrosAtivos.Any(t => t.TituloProfissionalID == item.TituloProfissionalID))
                    {
                        Entidade.RegistrosAtivos.First(t => t.TituloProfissionalID == item.TituloProfissionalID).ComPermissaoGeorreferenciamento = item.ComPermissaoGeorreferenciamento;
                        Entidade.RegistrosAtivos.First(t => t.TituloProfissionalID == item.TituloProfissionalID).UsuarioAtualizacaoID = usuarioID;
                        Entidade.RegistrosAtivos.First(t => t.TituloProfissionalID == item.TituloProfissionalID).DataAtualizacao = now;
                    }
                    else
                    {
                        var itemRegistro = profissional.Titulos.First(x => x.TituloProfissionalID == item.TituloProfissionalID && x.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO);
                        Entidade.Registros.Add(new SolicitacaoItemRegistro
                        {
                            ComPermissaoGeorreferenciamento = item.ComPermissaoGeorreferenciamento,
                            DataCadastro = now,
                            DataColacaoConclusao = itemRegistro.DataColacaoConclusaoCurso,
                            DescricaoCurso = itemRegistro.InstituicaoCurso != null ? itemRegistro.InstituicaoCurso.Curso.Nome : string.Empty,
                            TituloProfissionalID = itemRegistro.TituloProfissionalID,
                            Atribuicao = itemRegistro.Atribuicao,
                            Restricao = itemRegistro.Restricao,
                            DescricaoInstituicao = itemRegistro.InstituicaoCurso != null ? itemRegistro.InstituicaoCurso.InstituicaoCampus.Nome : string.Empty,
                            UsuarioCadastroID = usuarioID,
                            SituacaoValorID = ESituacao.ATIVO
                        });
                    }
                }

                EhValido = _repository.Atualizar(Entidade);
                if (EhValido)
                {
                    transacao.Complete();
                    AdicionarMensagemDeSucesso("Seleção do(s) título(s) realizada com sucesso.");
                }
                else
                    AdicionarQuebraDeRegra("Não foi possível efetuar a seleção do(s) título(s).");
            }
        }

        public void AdicionarRegistro(SolicitacaoItemRegistro itemRegistro)
        {
            Obter(itemRegistro.SolicitacaoID);
            if (!itemRegistro.EstadoValido())
            {
                AdicionarQuebrasDeRegra(itemRegistro.ObterMensagens());
                return;
            }

            if (itemRegistro.InstituicaoCampusID.HasValue)
                itemRegistro.DescricaoInstituicao = null;
            else
                itemRegistro.InstituicaoCampusID = null;

            if (itemRegistro.CursoID.HasValue)
                itemRegistro.DescricaoCurso = null;
            else
                itemRegistro.CursoID = null;

            if (!new[] { (int)EServicoPF.Registro, (int)EServicoPF.Registro_Definitivo__________Diplomados_no_exterior }.Contains(Entidade.ServicoID)
                        && Entidade.Pessoa is ProfissionalSistema profissionalSistema)
            {
                if (profissionalSistema.TitulosValidos.Any(t => t.TituloProfissionalID == itemRegistro.TituloProfissionalID))
                {
                    var profissionalTitulo = profissionalSistema.TitulosValidos.Last(x => x.TituloProfissionalID == itemRegistro.TituloProfissionalID);
                    AdicionarQuebraDeRegra($"O Profissional {profissionalSistema.Nome} já possui o título {profissionalTitulo.DescricaoTitulo} ativo no sistema!");
                    return;
                }

                profissionalSistema.VerificaSePodeIncluirTituloDeEngenheiroDeSegurancaDoTrabalho(new List<SolicitacaoItemRegistro> { itemRegistro });
                if (!profissionalSistema.EhValido)
                {
                    AdicionarQuebrasDeRegra(profissionalSistema.ObterMensagens());
                    return;
                }
            }

            //Modificado para verifica somente o título, tarefa 40481
            if (Entidade.RegistrosAtivos.Any(r => r.TituloProfissionalID == itemRegistro.TituloProfissionalID))
            {
                var pessoaFisica = (PessoaFisica)Entidade.Pessoa;
                var tituloProfissional = new TituloProfissionalBusiness().Obter(itemRegistro.TituloProfissionalID);
                AdicionarQuebraDeRegra($"O título {tituloProfissional.ObterDescricaoTitulo(pessoaFisica.TipoSexoID)} já foi adicionado!");
                return;
            }

            itemRegistro.SolicitacaoID = 0;
            itemRegistro.Solicitacao = null;
            itemRegistro.SituacaoValorID = ESituacao.ATIVO;
            itemRegistro.DataCadastro = Now;
            itemRegistro.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            Entidade.Registros.Add(itemRegistro);
            EhValido = _repository.Atualizar(Entidade);

            if (EhValido)
            {
                AdicionarMensagemDeSucesso("Título salvo com sucesso!");
                foreach (var item in Entidade.Registros.Where(x => x.TituloProfissional == null || x.Curso == null || x.InstituicaoCampus == null))
                {
                    var registro = item;
                    registro.TituloProfissional = registro.TituloProfissional ?? new TituloProfissionalBusiness().Obter(item.TituloProfissionalID);
                    registro.Curso = registro.Curso ?? (item.CursoID.HasValue ? new CursoBusiness().Obter(item.CursoID.Value) : null);
                    registro.InstituicaoCampus = registro.InstituicaoCampus ?? (item.InstituicaoCampusID.HasValue ? new InstituicaoCampusBusiness().Obter(item.InstituicaoCampusID.Value) : null);
                }
            }
            else
                AdicionarQuebraDeRegra("Não foi possível salvar o título!");
        }

        public void CancelarItemRegistro(int solicitacaoItemRegistroID)
        {
            Entidade = _repository.Obter(_ => _.Registros.Any(x => x.SolicitacaoItemRegistroID == solicitacaoItemRegistroID));
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Título não identificado");
                return;
            }

            foreach (var itemAnterior in Entidade.Registros.Where(x => x.SolicitacaoItemRegistroID == solicitacaoItemRegistroID))
            {
                itemAnterior.SituacaoValorID = ESituacao.CANCELADO;
                itemAnterior.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
                itemAnterior.DataAtualizacao = Now;
            }

            if (_repository.Atualizar(Entidade))
                AdicionarMensagemDeSucesso("Título removido com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível remover o título!");
        }

        public void ValidaRegistro()
        {
            Obter(Entidade.SolicitacaoID);
            if (!EhValido) return;

            if (!Entidade.RegistrosAtivos.Any()) AdicionarQuebraDeRegra("Informe ao menos um título pra efetuar o registro");

            ValidaRegistroTituloProfissionalEspecializacao((EServicoPF)Entidade.ServicoID);
        }

        public void AdicionarItem(SolicitacaoItem item, string nomeBanco)
        {
            _anexoBusiness.UsuarioLogado = UsuarioLogado;
            if (item.TipoAnexoValorID == 0 || item.Anexo?.Arquivo == null)
            {
                AdicionarQuebraDeRegra("Anexo não identificado");
                return;
            }

            item.Anexo.VerificaSeOAnexoNaoEhMaiorQueTamanhoMaximoPadrao();

            if (!item.Anexo.EhValido) {
                AdicionarQuebrasDeRegra(item.Anexo.ObterMensagens());
                return;
            }

            Obter(item.SolicitacaoID);
            if (!EhValido) return;

            if (Entidade.Servico.AnexosAtivos.Any(x => x.TipoAnexoValorID == item.TipoAnexoValorID && !x.EhMultiplo))
            {
                if (item.SolicitacaoItemRegistroID.HasValue)
                {
                    foreach (var itemAnterior in Entidade.Itens.Where(x => x.TipoAnexoValorID == item.TipoAnexoValorID && x.SituacaoValorID == ESituacao.ATIVO && x.SolicitacaoItemRegistroID == item.SolicitacaoItemRegistroID))
                    {
                        CancelarSolicitacaoItemEAnexo(itemAnterior);
                    }
                }
                else if (item.SolicitacaoPFExclusaoResponsabilidadeID.HasValue)
                {
                    foreach (var itemAnterior in Entidade.Itens.Where(x => x.TipoAnexoValorID == item.TipoAnexoValorID && x.SituacaoValorID == ESituacao.ATIVO && x.SolicitacaoPFExclusaoResponsabilidadeID == item.SolicitacaoPFExclusaoResponsabilidadeID))
                    {
                        CancelarSolicitacaoItemEAnexo(itemAnterior);
                    }
                }
            }

            item.SituacaoValorID = ESituacao.ATIVO;
            item.DataCadastro = Now;
            item.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            Entidade.Itens.Add(item);

            using (var transacao = new TransactionScope())
            {
                EhValido = _repository.Atualizar(Entidade);
                if (EhValido)
                {
                    _anexoBusiness.UsuarioLogado = UsuarioLogado;
                    item.Anexo.NomeTabela = typeof(SolicitacaoItem).FullName;
                    item.Anexo.ChavePrimariaTabela = item.SolicitacaoItemID;
                    _anexoBusiness.Entidade = item.Anexo;
                    _anexoBusiness.Inserir(nomeBanco);
                    if (!_anexoBusiness.EhValido)
                    {
                        AdicionarMensagens(_anexoBusiness.ObterMensagens());
                        EhValido = false;
                    }
                }

                if (EhValido)
                {
                    AdicionarMensagemDeSucesso("Arquivo salvo com sucesso!");
                    transacao.Complete();
                }
                else
                    AdicionarQuebraDeRegra("Não foi possível salvar o arquivo!");
            }
        }

        public void CancelarItem(SolicitacaoItem item)
        {
            _anexoBusiness.UsuarioLogado = UsuarioLogado;
            if (item.TipoAnexoValorID == 0)
            {
                AdicionarQuebraDeRegra("Anexo não identificado");
                return;
            }

            ObterPorSolicitacaoItemID(item.SolicitacaoItemID);
            if (!EhValido) return;

            if (!Entidade.Itens.Any(x => x.TipoAnexoValorID == item.TipoAnexoValorID && x.SituacaoValorID == ESituacao.ATIVO && x.SolicitacaoItemID == item.SolicitacaoItemID)) return;

            foreach (var itemAnterior in Entidade.Itens.Where(x => x.TipoAnexoValorID == item.TipoAnexoValorID && x.SolicitacaoItemID == item.SolicitacaoItemID))
            {
                itemAnterior.SituacaoValorID = ESituacao.CANCELADO;
                itemAnterior.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
                itemAnterior.DataAtualizacao = Now;
                _anexoBusiness.Cancelar(itemAnterior.SolicitacaoItemID, typeof(SolicitacaoItem).FullName);
            }

            EhValido = _repository.Atualizar(Entidade);
            if (EhValido)
                AdicionarMensagemDeSucesso("Arquivo removido com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível remover o arquivo!");
        }


        public void ValidarAnexos()
        {
            Obter(Entidade.SolicitacaoID);
            if (!EhValido || !Entidade.Servico.AnexosAtivos.Any()) return;

            if (!new[] { EServicoPF.Visto_Profissional_, EServicoPF.Regularização, EServicoPF.Registro_Definitivo__________Diplomados_no_exterior }.Contains((EServicoPF)Entidade.Servico.ServicoID))
            {
                if (Entidade.RegistrosAtivos.Any())
                {
                    foreach (var registro in Entidade.RegistrosAtivos.Where(u => u.ItensAnexo.All(x => x.SituacaoValorID != ESituacao.ATIVO)))
                        AdicionarQuebraDeRegra($"Reenvie o anexo para o título {registro.TituloProfissional.ObterDescricaoTitulo((Entidade.Pessoa as PessoaFisica)?.TipoSexoID)}!");
                }

                if (Entidade.ResponsabilidadesTecnicasExclusaoAtivas.Any())
                {
                    foreach (var solicitacaoPFExclusaoResponsabilidade in Entidade.ResponsabilidadesTecnicasExclusaoAtivas.Where(u => u.Anexos.All(x => x.SituacaoValorID != ESituacao.ATIVO)))
                        AdicionarQuebraDeRegra($"Reenvie o anexo para a ART {solicitacaoPFExclusaoResponsabilidade.NumeroArt} da empresa {solicitacaoPFExclusaoResponsabilidade.EmpresaSistema.Nome}!");
                }
            }

            var tipoSexo = ((PessoaFisica)Entidade.Pessoa).TipoSexoID;
            var anexos = Entidade.Servico.AnexosAtivos.Where(x => x.TipoSexoValorID == null || x.TipoSexoValorID == tipoSexo);
            foreach (var item in anexos)
            {
                if (item.Opcional)
                {
                    switch ((EServicoPF)Entidade.ServicoID)
                    {
                        case EServicoPF.Registro_de_ART_a_Posteriori:
                        case EServicoPF.Baixa_de_ART_com_Registro_de_Atestado:
                        case EServicoPF.Baixa_de_ART:

                            if (item.TipoAnexoValorID == ETipoAnexoServico.Registro_de_Atestado &&
                                (Entidade.ComRegistroAtestado ?? false) && // usuario quer com registro de atestado, entao ele deve subir arquivo
                                !Entidade.Itens.Any(x => x.TipoAnexoValorID == item.TipoAnexoValorID && x.SituacaoValorID == ESituacao.ATIVO))
                                AdicionarQuebraDeRegra($"Anexe: {item.TipoAnexoValorID.ToString().FormatarNomeEnum()}!");
                            break;
                    }
                }
                else // OBRIGATÓRIO
                {
                    if (!Entidade.Itens.Any(x => x.TipoAnexoValorID == item.TipoAnexoValorID && x.SituacaoValorID == ESituacao.ATIVO))
                        AdicionarQuebraDeRegra($"Anexe: {item.TipoAnexoValorID.ToString().FormatarNomeEnum()}!");
                }
            }

            // valida se teve alguma solicitacao item que nao subiu anexo
            if (!Entidade.ItensConferencia.Any()) return;

            foreach (var item in Entidade.ItensConferencia)
            {
                var anexo = _anexoBusiness.Obter(item.SolicitacaoItemID, typeof(SolicitacaoItem).FullName);
                if (anexo == null)
                    AdicionarQuebraDeRegra($"Anexe/remova o item em branco do anexo tipo: {item.TipoAnexoValorID.ToString().FormatarNomeEnum()}!");
            }
        }

        private void ValidarDeclaracaoAutenticidadeDocumentos(IUsuarioApplication usuarioApp, string senha)
        {
            Entidade.SolicitacaoPodeSerFinalizadaPorFuncionario(UsuarioLogado);

            if (!Entidade.EhValido)
                AdicionarQuebrasDeRegra(Entidade.ObterMensagens());

            
            var usuario = usuarioApp.Autenticar(UsuarioLogado.CPF, senha);
            if (!usuario.EhValido)
                AdicionarQuebrasDeRegra(usuario.ObterMensagens());
        }

        public void Finalizar(IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApp, IUsuarioApplication usuarioApp, string senha)
        {
            var solicitacao = Entidade;

            ValidarAnexos();
            if (!EhValido) return;

            ValidarDeclaracaoAutenticidadeDocumentos(usuarioApp, senha);
            if (!EhValido) return;


            Entidade.ConfiguarCamposParaFinalizarSolicitacao(solicitacao);

            if (Entidade.ProtocoloID.HasValue)
            {
                AdicionarQuebraDeRegra("Solicitação já finalizada!");
                return;
            }

            ValidarFinalizar(Entidade);

            if (!EhValido) return;

            using (var transacao = new TransactionScope())
            {
                var protocoloBusiness = new ProtocoloBusiness();
                protocoloBusiness.GerarProtocolo(ETipoProtocolo.Pessoa_Física);
                if (!protocoloBusiness.EhValido)
                {
                    AdicionarQuebrasDeRegra(protocoloBusiness.ObterMensagens());
                    return;
                }

                Entidade.ProtocoloID = protocoloBusiness.Entidade.ProtocoloID;
                var tituloPessoaFisicaBusiness = new TituloPessoaFisicaBusiness { UsuarioLogado = UsuarioLogado };

                if (Entidade.ServicoID == (int)EServicoPF.Interrupção_de_Registro)
                {
                    geraAnuidadeProfissionalApp.GerarAnuidadeInterrupcao(Entidade.PessoaID, Today.Year, (EMes)Today.Month, UsuarioLogado);
                    AdicionarMensagens(geraAnuidadeProfissionalApp.Entidade.ObterMensagens());
                    EhValido = geraAnuidadeProfissionalApp.Entidade.EhValido;

                    if (EhValido && geraAnuidadeProfissionalApp.Entidade.Saldo > 0)
                    {
                        EhValido = _solicitacaoBusiness.InserirTitulo(Entidade, geraAnuidadeProfissionalApp.Entidade.TituloID);
                        if (!EhValido) AdicionarQuebraDeRegra("Não foi possível associar a anuidade a solicitação!");
                    }

                    if (!EhValido)
                    {
                        LimparMensagem(ETipoMensagem.SUCESSO);
                        return;
                    }
                }
                else
                {
                    tituloPessoaFisicaBusiness.MontarTitulos(Entidade, false, string.Empty);
                    if (!tituloPessoaFisicaBusiness.EhValido)
                    {
                        AdicionarQuebrasDeRegra(tituloPessoaFisicaBusiness.ObterMensagens());
                        return;
                    }

                    foreach (var titulo in tituloPessoaFisicaBusiness.TitulosGerados)
                        Entidade.Titulos.Add(titulo);
                }

                Entidade.AtribuirSituacaoDeAcordoComTitulosFinanceirosParaFinalizar(UsuarioLogado.UsuarioID);
                if (!Entidade.EhValido)
                {
                    AdicionarQuebrasDeRegra(Entidade.ObterMensagens());
                    return;
                }

                AtivarPessoa(Entidade.PessoaID);

                // cria perfil leigo a um usuario novo ou vincula a um usuario já existente
                _usuarioBusiness.UsuarioLogado = UsuarioLogado;
                _usuarioBusiness.InserirUsuarioPelaSolicitacao(Entidade.PessoaID);
                if (!_usuarioBusiness.EhValido)
                {
                    AdicionarQuebrasDeRegra(_usuarioBusiness.ObterMensagens());
                    return;
                }

                if (EhValido && _repository.Atualizar(Entidade))
                {
                    transacao.Complete();
                    AdicionarMensagemDeSucesso("Solicitação gerada com sucesso!");
                    if (new[]
                    {
                        EServicoPF.Desconto_por_Tempo_de_Registro_no_Sistema_Confea__Crea______35_anos_Masculino_e_30_anos_Feminino______,
                        EServicoPF.Desconto_Portador_de_Doença_Grave_
                    }.Contains((EServicoPF)Entidade.ServicoID))
                        AdicionarMensagem("Sua solicitação de desconto gerou um processo para ser analisado pela câmara!", ETipoMensagem.INFORMATIVO);
                }
                else
                    AdicionarQuebraDeRegra("Não foi possível gerar a solicitação!");

            }
        }

        public void GerarBoletoFinanceiro(int id, IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApp)
        {
            Obter(id);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Solicitação não encontrado.");
                return;
            }

            if (!Entidade.PodeEmitirBoleto)
            {
                AdicionarQuebraDeRegra("Solicitação não existe boleto não gerado.");
                return;
            }

            if (Entidade.ServicoID == (int)EServicoPF.Interrupção_de_Registro)
            {
                var dataSolicitacao = Entidade.Situacoes.First(x => new[] { ESituacaoSolicitacao.AGUARDANDO_DOCUMENTAÇÃO, ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO, ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO }.Contains(x.SituacaoValorID)).DataCadastro;

                using (var transacao = new TransactionScope())
                {
                    if (Today.Year != dataSolicitacao.Year)
                    {
                        geraAnuidadeProfissionalApp.GerarDividaAnuidadeProporcional(Entidade.PessoaID, ETipoAnuidade.Proporcional_de_Interrupção, dataSolicitacao.Year, (EMes)dataSolicitacao.Month, UsuarioLogado);
                        if (!geraAnuidadeProfissionalApp.Entidade.EhValido)
                        {
                            AdicionarQuebrasDeRegra(geraAnuidadeProfissionalApp.Entidade.ObterMensagens());
                            return;
                        }

                        var totalDuodecimos = geraAnuidadeProfissionalApp.Entidade.AnuidadesProfissionalAtivas.Last().QuantidadeDuodecimo ?? 0;
                        AdicionarMensagem($"Foi gerada uma dívida de {ETipoAnuidade.Proporcional_de_Interrupção.Descricao()} para o exercício de {dataSolicitacao.Year} de {totalDuodecimos} duodécimo{(totalDuodecimos > 1 ? "s" : string.Empty)}, a mesma deve ser renegociada!", ETipoMensagem.INFORMATIVO);
                    }
                    else
                    {
                        geraAnuidadeProfissionalApp.GerarAnuidadeInterrupcao(Entidade.PessoaID, dataSolicitacao.Year, (EMes)dataSolicitacao.Month, UsuarioLogado);
                        AdicionarMensagens(geraAnuidadeProfissionalApp.Entidade.ObterMensagens());
                    }

                    EhValido = geraAnuidadeProfissionalApp.Entidade.EhValido;
                    if (EhValido && geraAnuidadeProfissionalApp.Entidade.Saldo > 0)
                    {
                        EhValido = _solicitacaoBusiness.InserirTitulo(Entidade, geraAnuidadeProfissionalApp.Entidade.TituloID);
                        if (!EhValido) AdicionarQuebraDeRegra("Não foi possível associar a anuidade a solicitação!");
                    }

                    if (!EhValido)
                        LimparMensagem(ETipoMensagem.SUCESSO);
                    else
                        transacao.Complete();
                }
            }
            else
            {
                var tituloPessoaFisicaBusiness = new TituloPessoaFisicaBusiness { UsuarioLogado = UsuarioLogado };
                tituloPessoaFisicaBusiness.MontarTitulos(Entidade, false, string.Empty);
                if (!tituloPessoaFisicaBusiness.EhValido)
                {
                    AdicionarQuebrasDeRegra(tituloPessoaFisicaBusiness.ObterMensagens());
                    return;
                }

                Entidade.Titulos = tituloPessoaFisicaBusiness.TitulosGerados;
                if (!tituloPessoaFisicaBusiness.TitulosGerados.Any())
                {
                    AdicionarMensagem("Não existe boleto pendente de geração!", ETipoMensagem.AVISO);
                    return;
                }

                Entidade.InformarUsuarioEDataAtualizacao(UsuarioLogado.UsuarioID);
               
                EhValido = _repository.Atualizar(Entidade);

            }
            if (EhValido)
                AdicionarMensagemDeSucesso("Boleto da Solicitação gerado com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possivel Gerar o Boleto da  solicitação!");
        }

        public void Cancelar(int id)
        {
            Obter(id);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Solicitação não encontrado.");
                return;
            }

            if (Entidade.SituacaoValorID != ESituacaoSolicitacao.PENDENTE)
            {
                AdicionarQuebraDeRegra("Solicitação não está pendente.");
                return;
            }

            Entidade.Cancelar(UsuarioLogado.UsuarioID);

            if (!Entidade.EhValido)
            {
                AdicionarQuebrasDeRegra(Entidade.ObterMensagens());
                return;
            }          
            

            if (_repository.Atualizar(Entidade))
                AdicionarMensagemDeSucesso("Solicitação cancelado com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possivel cancelar a solicitação!");
        }

        public IQueryable<Servico> ObterServicosPessoaFisica(int solicitanteID, UsuarioLogado usuarioLogado)
        {
            var profissionalSistema = _profissionalSistemaBusiness.Obter(solicitanteID);
            var ehProfissional = profissionalSistema != null && !profissionalSistema.EstaInativoPeloMotivo(EMotivoSituacaoProfissionalSistema.INDEFERIMENTO) && !profissionalSistema.EstaInativoPeloMotivo(EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO);
            var servicos = new ServicoBusiness().ObterServicosPessoaFisica(ehProfissional);
            if (!ehProfissional) return servicos;

            if (profissionalSistema.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO)
            {
                // ativo nao pode pedir reabilitacao
                servicos = servicos.Where(x => x.ServicoID != (int)EServicoPF.Reabilitação_do_Registro_Definitivo_____validade_________);
                if (!usuarioLogado.EhFuncionarioDoCrea) servicos = servicos.Where(x => !new[] { (int)EServicoPF.Regularização, (int)EServicoPF.Regularização_de_Título__________Cadastrado_em_outro_Crea }.Contains(x.ServicoID));

                //quem ja tem desconto nao pode pedir de novo
                if (profissionalSistema.DataInicioDesconto != null)
                {
                    var servicosDesconto = new[]
                    {
                        EServicoPF.Desconto_Portador_de_Doença_Grave_,
                        EServicoPF.Desconto_por_Tempo_de_Registro_no_Sistema_Confea__Crea______35_anos_Masculino_e_30_anos_Feminino______
                    };
                    servicos = servicos.Where(x => !servicosDesconto.Contains((EServicoPF)x.ServicoID));
                }

                if (!profissionalSistema.EhProvisorio || profissionalSistema.TitulosValidos.Any()) return servicos;

                var servicosProvisorio = new List<EServicoPF>
                {
                    EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo,
                    EServicoPF.Prorrogação_da_Validade_de_Registro_Provisório,
                    EServicoPF.Comunicação_de_Falecimento
                };

                if (usuarioLogado.EhFuncionarioDoCrea)
                {
                    servicosProvisorio.Add(EServicoPF.Regularização);
                    servicosProvisorio.Add(EServicoPF.Regularização_de_Título__________Cadastrado_em_outro_Crea);
                }

                servicos = servicos.Where(x => servicosProvisorio.Contains((EServicoPF)x.ServicoID));
            }
            else
            {
                // inativo só pode reabilitar
                servicos = servicos.Where(x => x.ServicoID == (int)EServicoPF.Reabilitação_do_Registro_Definitivo_____validade_________);
            }

            return servicos;
        }

        public IQueryable<Servico> ObterTodosServicosPessoaFisica()
        {
            return new ServicoBusiness().ObterTodosServicosPessoaFisica();
        }

        public IQueryable<Municipio> ObterMunicipios()
        {
            return new MunicipioBusiness().ObterPorAreaPai((int)EArea.DEPARTAMENTO_DE_ATENDIMENTO_E_REGISTRO);
        }

        public PessoaFisica ObterSolicitante(string cpf)
        {
            var registroBusiness = new RegistroPessoaFisicaBusiness();
            registroBusiness.Entidade = registroBusiness.Obter(cpf);

            if (registroBusiness.Entidade == null)
            {
                AdicionarQuebraDeRegra("Solicitante não encontrado.");
                return null;
            }

            if (registroBusiness.ValidarPessoa() && registroBusiness.ValidarPessoaFisica())
                return registroBusiness.Entidade as PessoaFisica;

            AdicionarQuebraDeRegra("Cadastro incompleto, antes de seguir com a solicitação atualize as seguintes informações:");
            AdicionarMensagens(registroBusiness.ObterMensagens());

            return registroBusiness.Entidade as PessoaFisica; 
        }

        public Anexo ObterAnexo(int id)
        {
            return _anexoBusiness.Obter(id, new SolicitacaoItem().ToString());
        }

        public PessoaFisica ObterSolicitante(int pessoaID)
        {
            return (PessoaFisica)new PessoaFisicaBusiness().Obter(pessoaID);
        }

        public ProfissionalSistema ObterProfissional(int pessoaID)
        {
            return _profissionalSistemaBusiness.Obter(pessoaID);
        }

        public void Obter(int solicitacaoID)
        {
            Entidade = _repository.Obter(x => x.SolicitacaoID == solicitacaoID);

            if (Entidade == null) AdicionarQuebraDeRegra("Solicitação não encontrada");
        }

        public void ObterSolicitacaoPendente(int id)
        {
            Entidade = _repository.Obter(s => s.SolicitacaoID == id);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Solicitação não encontrada!");
                return;
            }

            if (UsuarioLogado.GrupoAcessoID == (int)EGrupoAcesso.EXTERNO && Entidade.UsuarioCadastroID != UsuarioLogado.UsuarioID)
                AdicionarQuebraDeRegra($"Solicitação não pertence ao usuario {UsuarioLogado.Nome}!");
            else if (!new[] { ESituacaoSolicitacao.PENDENTE, ESituacaoSolicitacao.DOCUMENTO_NÃO_CONFERE }.Contains(Entidade.SituacaoValorID))
                AdicionarQuebraDeRegra($"A Solicitação não poder ser alterada pois a sua situação não se encontra mais {ESituacaoSolicitacao.PENDENTE.Descricao()} ou {ESituacaoSolicitacao.DOCUMENTO_NÃO_CONFERE.Descricao()}!");
        }

        public EmissorDeRelatorio EmitirRelatorioRequerimentoExcepcionalidade()
        {
            var relatorio = new EmissorDeRelatorio();
            relatorio.AdicionarParametro("SolicitacaoID", EntidadeRelatorio.ID.ToString());
            relatorio.Formato = EntidadeRelatorio.Formato;
            relatorio.Arquivo = UrlSolicitacaoRequerimentoExcepcionalidade;
            return relatorio;
        }

        public void RequerimentoExcepcionalidade()
        {
            if (!EstadoValidoRequerimentoDeExcepcionalidade(Entidade)) return;

            var justificativa = Entidade.JustificativaExcepcionalidade;
            var pessoaJuridicaID = Entidade.PessoaJuridicaExcepcionalidadeID ?? 0;
            Obter(Entidade.SolicitacaoID);

            Entidade.JustificativaExcepcionalidade = justificativa;
            Entidade.PessoaJuridicaExcepcionalidadeID = pessoaJuridicaID;
            EhValido = _repository.Atualizar(Entidade);

            if (EhValido)
                AdicionarMensagemDeSucesso("Operação realizada com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível realizar a operação!");
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            if (Entidade.PessoaID <= 0)
                AdicionarQuebraDeRegra("Informe o solicitante!");

            if (Entidade.ServicoID <= 0)
                AdicionarQuebraDeRegra("Informe o serviço!");

            return EhValido;
        }

        public bool ExisteRelatorio()
        {
            return _repository.Existe(x => x.SolicitacaoID == EntidadeRelatorio.ID);
        }

        public EmissorDeRelatorio EmitirRelatorio()
        {
            var relatorio = new EmissorDeRelatorio();
            relatorio.AdicionarParametro("id", EntidadeRelatorio.ID.ToString());
            relatorio.Formato = EntidadeRelatorio.Formato;
            relatorio.Arquivo = UrlRelatorio;
            return relatorio;
        }

        public EmissorDeRelatorio EmitirRelatorioEtiqueta()
        {
            var relatorio = new EmissorDeRelatorio();
            relatorio.AdicionarParametro("id", EntidadeRelatorio.ID.ToString());
            relatorio.Formato = EntidadeRelatorio.Formato;
            relatorio.Arquivo = UrlEtiquetaRelatorio;
            return relatorio;
        }

        public EmissorDeRelatorio EmitirRelatorioSolicitacaoInterrupcao()
        {
            var relatorio = new EmissorDeRelatorio();
            relatorio.AdicionarParametro("id", EntidadeRelatorio.ID.ToString());
            relatorio.Formato = EntidadeRelatorio.Formato;
            relatorio.Arquivo = UrlSolicitacaoInterrupcaoRelatorio;
            return relatorio;
        }

        public ExclusaoResponsabilidadeTecnicaPFViewModel ExclusaoResponsabilidadeTecnica(ExclusaoResponsabilidadeTecnicaPFViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            UsuarioLogado = usuarioLogado;
            viewModel = viewModel ?? new ExclusaoResponsabilidadeTecnicaPFViewModel();
            viewModel.EstadoValido();
            if (!viewModel.EhValido) return viewModel;

            Obter(viewModel.SolicitacaoID);
            if (Entidade == null)
            {
                viewModel.AdicionarQuebraDeRegra("Não foi possível localizar a solicitação!");
                return viewModel;
            }

            viewModel = CancelarExclusaoResponsabilidadeTecnica(viewModel, usuarioLogado.UsuarioID);
            viewModel = AdicionarExclusaoResponsabilidadeTecnica(viewModel, usuarioLogado.UsuarioID);
            if (!viewModel.EhValido) return viewModel;

            Entidade.InformarUsuarioEDataAtualizacao(usuarioLogado.UsuarioID);
            
            viewModel.EhValido = _repository.Atualizar(Entidade);

            if (viewModel.EhValido)
                viewModel.AdicionarMensagemDeSucesso("Operação realizada com sucesso!");
            else
                viewModel.AdicionarQuebraDeRegra("Não foi possível realizar a operação!");

            return viewModel;
        }

        private ExclusaoResponsabilidadeTecnicaPFViewModel CancelarExclusaoResponsabilidadeTecnica(ExclusaoResponsabilidadeTecnicaPFViewModel viewModel, int usuarioID)
        {
            foreach (var responsabilidadeTecnicaExclusao in Entidade.ResponsabilidadesTecnicasExclusao.Where(e => e.SituacaoValorID == ESituacaoSolicitacaoPFExclusaoResponsabilidade.ATIVO))
            {
                if (viewModel.ResponsabilidadeTecnicasExclusao.Any(e => e.EmpresaPessoaID == responsabilidadeTecnicaExclusao.EmpresaSistemaID && e.TituloProfissionalID == responsabilidadeTecnicaExclusao.TituloProfissionalID)) continue;

                responsabilidadeTecnicaExclusao.Cancelar(usuarioID);
                foreach (var solicitacaoItem in responsabilidadeTecnicaExclusao.Anexos) CancelarSolicitacaoItemEAnexo(solicitacaoItem);
            }

            return viewModel;
        }
        private ExclusaoResponsabilidadeTecnicaPFViewModel AdicionarExclusaoResponsabilidadeTecnica(ExclusaoResponsabilidadeTecnicaPFViewModel viewModel, int usuarioID)
        {
            var profissionalSistema = (ProfissionalSistema)Entidade.Pessoa;
            foreach (var responsabilidadeTecnicaExclusao in viewModel.ResponsabilidadeTecnicasExclusao.Where(x => x.EmpresaPessoaID.HasValue))
            {
                var empresaSistemaID = responsabilidadeTecnicaExclusao.EmpresaPessoaID ?? 0;
                var tituloProfissionalID = responsabilidadeTecnicaExclusao.TituloProfissionalID ?? 0;

                if (Entidade.ResponsabilidadesTecnicasExclusao.Any(e => e.EmpresaSistemaID == empresaSistemaID && e.TituloProfissionalID == tituloProfissionalID && e.SituacaoValorID == ESituacaoSolicitacaoPFExclusaoResponsabilidade.ATIVO)) continue;

                var art = _artRepository.ObterPorNumero(responsabilidadeTecnicaExclusao.NumeroART);
                if (art != null)
                    profissionalSistema.VerificaSePodeExcluirResponsabilidadeTecnica(empresaSistemaID, art);
                else
                {
                    var artGalera = _artGaleraBusiness.ObterPorNumero(responsabilidadeTecnicaExclusao.NumeroART, profissionalSistema.CpfCnpj);
                    profissionalSistema.VerificaSePodeExcluirResponsabilidadeTecnica(empresaSistemaID, artGalera);
                }

                if (!profissionalSistema.EhValido) break;                

                Entidade.AdicionarExclusaoDeResponsabilidadeTecnica(new SolicitacaoPFExclusaoResponsabilidade(empresaSistemaID, tituloProfissionalID, responsabilidadeTecnicaExclusao.NumeroART, art?.ArtID, usuarioID));
                if (!Entidade.EhValido) 
                {
                    profissionalSistema.AdicionarQuebrasDeRegra(Entidade.ObterMensagens());
                    break;
                }
            }

            if (profissionalSistema.EhValido) return viewModel;

            viewModel.EhValido = false;
            viewModel.AdicionarMensagens(profissionalSistema.ObterMensagens());
            return viewModel;
        }
        private void ObterPorSolicitacaoItemID(int solicitacaoItemId)
        {
            Entidade = _repository.Obter(_ => _.Itens.Any(x => x.SolicitacaoItemID == solicitacaoItemId));
            if (Entidade != null) return;

            AdicionarQuebraDeRegra("Solicitação não encontrada!");
        }
        private void AtivarPessoa(int pessoaID)
        {
            var pessoaBusiness = new PessoaFisicaBusiness
            {
                UsuarioLogado = UsuarioLogado,
                Entidade = new PessoaFisica { PessoaID = pessoaID }
            };

            pessoaBusiness.Ativar();
        }
        private SolicitacaoSituacao ConfigurarSituacao(ESituacaoSolicitacao situacao, int usuarioID)
        {
            return new SolicitacaoSituacao { DataCadastro = Now, SituacaoValorID = situacao, UsuarioID = usuarioID };
        }
        private void ValidarAnuidadeSistemaLegado(ProfissionalSistema profissionalSistema)
        {
            var anuidadeProfissionalSistemaLegado = new AnuidadeProfissionalGaleraBusiness();
            var anuidades = anuidadeProfissionalSistemaLegado.ObterAnuidades(profissionalSistema.Cpf);
            if (!anuidades.Any())
            {
                AdicionarQuebraDeRegra($"O profissional {profissionalSistema.Nome} não possui anuidade no sistema legado e no e-CREA!");
                return;
            }

            var anuidadesValidas = anuidades.Where(x => x.ExercicioAnuidade > Today.AddYears(-6).Year).ToList();
            if (!anuidadesValidas.Any()) return;

            if (anuidadesValidas.All(a => a.ValorPago.HasValue)) return;

            AdicionarQuebraDeRegra($"O profissional {profissionalSistema.Nome} possui anuidade do sistema legado em aberto!");
        }
        private void ValidaPendenciaGalera(Solicitacao solicitacao)
        {
            var cpf = solicitacao.Pessoa == null ? ObterSolicitante(solicitacao.PessoaID).CpfCnpj : solicitacao.Pessoa.CpfCnpj;
            if (_artGaleraBusiness.ExisteArtEmAberto(cpf)) AdicionarQuebraDeRegra("Profissional possui ART não baixada no sistema legado!");

            //var galeraAutoInfracaoBusiness = new AutoInfracaoProcessoGaleraBusiness();
            //if (galeraAutoInfracaoBusiness.ExisteAINaoRegularizado(cpf))
            //    AdicionarQuebraDeRegra("Profissional possui auto de infração em aberto no sistema legado!");

            //if (galeraAutoInfracaoBusiness.ExisteProcessoNaoRegularizado(cpf))
            //    AdicionarQuebraDeRegra("Profissional possui processo em aberto no sistema legado!");

            if (EhValido) return;

            AdicionarQuebraDeRegra("Regularize seus débitos para prosseguir com a solicitação!");
        }
        private void ValidarFinalizar(Solicitacao solicitacao)
        {
            solicitacao.EstadoValidoFinalizar();
            if (!solicitacao.EhValido) AdicionarQuebrasDeRegra(solicitacao.ObterMensagens());

            EstadoValidoInserirOuFinalizar(Entidade);
            if (!EhValido) return;

            if (solicitacao.ResponsabilidadesTecnicasExclusaoAtivas.Any())
            {
                foreach (var solicitacaoPFExclusaoResponsabilidade in solicitacao.ResponsabilidadesTecnicasExclusaoAtivas)
                {
                    if (solicitacaoPFExclusaoResponsabilidade.EstadoValido()) continue;

                    AdicionarQuebrasDeRegra(solicitacaoPFExclusaoResponsabilidade.ObterMensagens());
                }

                Entidade.VerificaSePossuiMaisDeUmItemDeExclusaoDeResponsabilidadeTecnica();
                if(!Entidade.EhValido)
                    AdicionarQuebrasDeRegra(Entidade.ObterMensagens());
            }

            foreach (var art in solicitacao.Arts)
            {
                if (art.Art == null) continue;

                art.Art.VerificaSePodeSerUtilizadaEmOutroProcessoOuSolicitacao(solicitacao.SolicitacaoID);
                if (!art.Art.EhValido) AdicionarQuebrasDeRegra(art.Art.ObterMensagens());
            }

            if ((EServicoPF)solicitacao.ServicoID == EServicoPF.Registro && !solicitacao.RegistrosAtivos.Any())
                AdicionarQuebraDeRegra("Informe ao menos um título!");

            if (!EhValido || !solicitacao.RegistrosAtivos.Any()) return;

            ValidaRegistroTituloProfissionalEspecializacao((EServicoPF)solicitacao.ServicoID);
            if (!EhValido) return;

            foreach (var registro in solicitacao.RegistrosAtivos)
            {
                if (registro.VerificaSeOTituloProfissionalEstaAtivo()) continue;

                AdicionarQuebrasDeRegra(registro.ObterMensagens());
            }
        }
        private bool EstadoValidoRequerimentoDeExcepcionalidade(Solicitacao solicitacao)
        {
            if (solicitacao == null || solicitacao.SolicitacaoID == 0)
                AdicionarQuebraDeRegra("Informe a solicitação!");
            else
            {
                if (string.IsNullOrWhiteSpace(solicitacao.JustificativaExcepcionalidade))
                    AdicionarQuebraDeRegra("Informe a Justificativa!");

                if (!solicitacao.PessoaJuridicaExcepcionalidadeID.HasValue)
                    AdicionarQuebraDeRegra("Informe a Empresa!");
            }

            return EhValido;
        }
        private void ValidarConversaoProrrogacao(ProfissionalSistema profissionalSistema)
        {
            if (!profissionalSistema.ProfissionalPossuiTituloProvisorio())
            {
                AdicionarQuebraDeRegra("Profissional não possui título provisório.");
                return;
            }

            if (profissionalSistema.EhVisto) 
            {
                AdicionarQuebraDeRegra($"Não é permitido solicitar Conversão/Prorrogação para visto, realiza a solicitação no CREA-{profissionalSistema.UFRegistroID.Descricao()}!");
                return;
            }

            var data = profissionalSistema.ObterDataFinalMaisAntigaTituloProvisorio();
            if (data == null)
            {
                AdicionarQuebraDeRegra("Não foi possível encontrar a data final do título a ser convertido no CREA!");
                return;
            }

            var anoVencimento = data.Value.Year;

            if (!profissionalSistema.EhProvisorio || anoVencimento >= Today.Year || anoVencimento == Today.AddYears(-1).Year && Today.Month <= (int)EMes.MARÇO)
            {
                profissionalSistema.EstaEmDiaComAnuidade();
                if (profissionalSistema.EhValido) return;

                AdicionarQuebrasDeRegra(profissionalSistema.ObterMensagens());
                return;
            }

            //Caso a anuidade estiver vencida a mais de  5 anos não cobra.
            if (anoVencimento + 5 < Today.Year) return;

            if (new AnuidadeProfissionalGaleraBusiness().ExisteAnuidade(anoVencimento, profissionalSistema.CpfCnpj)) return;

            if (!profissionalSistema.PossuiAnuidadeDoExercicioGeradaAtiva(anoVencimento)
                && !profissionalSistema.RecuperacoesCreditoAnuidadeAtivas.Any(x => x.AnuidadesAtivas.Any(a => a.ObterAno() == anoVencimento))
                && !profissionalSistema.DividasAtivaValidas.Any(x => x.AnuidadesAtivas.Any(a => a.Exercicio == anoVencimento)))
            {
                AdicionarQuebraDeRegra("Profissional não possui a anuidade do título a ser convertido no CREA!");
                return;
            }

            if (profissionalSistema.PossuiAnuidadeDoExercicioGeradaAtiva(anoVencimento) && !profissionalSistema.AnuidadesEstaoEmDia(anoVencimento))
            {
                AdicionarQuebraDeRegra($"Profissional está em débito com a anuidade do exercício {data.Value.Year} ou anteriores do título a ser convertido no CREA!");
                return;
            }

            if (profissionalSistema.RecuperacoesCreditoAnuidadeAtivas.Any(x => x.AnuidadesAtivas.Any(a => a.ObterAno() == anoVencimento))
                && profissionalSistema.RecuperacoesCreditoAnuidadeAtivas.Any(x => x.ExisteParcelamentoEmAtraso || x.NaoQuitouNenhumaParcela))
            {
                AdicionarQuebraDeRegra($"Profissional está em débito com a Recuperação de crédito da anuidade do exercício {data.Value.Year} do título a ser convertido no CREA!");
                return;
            }

            profissionalSistema.VerificaSePossuiDividaAtivaDeAnuidadeComPagamentoAtrasado();
            if (profissionalSistema.EhValido) return;

            AdicionarQuebrasDeRegra(profissionalSistema.ObterMensagens());
        }
        private void ValidaReabilitacaoDeRegistro(ProfissionalSistema profissionalSistema)
        {
            if (profissionalSistema == null) return;

            ValidarInterrupcaoOuReabilitacaoDeRegistroProfissionalSistema(profissionalSistema, EServicoPF.Reabilitação_do_Registro_Definitivo_____validade_________);
            if (!EhValido) return;

            if (!profissionalSistema.TitulosValidos.Any())
            {
                AdicionarQuebraDeRegra($"{(profissionalSistema.TipoSexoID == ETipoSexo.MASCULINO ? "O" : "A")} profissional não pode solicitar o serviço {((EServicoPF)Entidade.ServicoID).Descricao()}, pois não contém nenhum título válido, por favor entre em contato com o CREA-MS!");
                return;
            }

            if (!profissionalSistema.AnuidadesProfissionalValidas.Any() && profissionalSistema.EhRegistroSistemaLegado())
            {
                ValidarAnuidadeSistemaLegado(profissionalSistema);
                return;
            }

            profissionalSistema.ValidarAnuidadeParaReabilitacaoDeRegistro();
            
            if (profissionalSistema.EhValido) return;

            AdicionarQuebrasDeRegra(profissionalSistema.ObterMensagens());
        }
        private void ValidarInterrupcaoProfissionalSistema(Solicitacao solicitacao, ProfissionalSistema profissionalSistema)
        {
            ValidarInterrupcaoOuReabilitacaoDeRegistroProfissionalSistema(profissionalSistema, EServicoPF.Interrupção_de_Registro);
            if (!EhValido) return;

            if (profissionalSistema.EhProvisorio && !profissionalSistema.TitulosValidos.Any())
            {
                AdicionarQuebraDeRegra("Profissional não pode solicitar interrupção, pois o título é provisório vencido!");
                return;
            }

            ValidaPendenciaGalera(solicitacao);

            if (profissionalSistema.ArtsComSituacao(ESituacaoART.ATIVA).Any())
                AdicionarQuebraDeRegra("Profissional não pode solicitar interrupção, pois possui ART's ativas no sistema.");

            if (!EhValido) return;

            if (profissionalSistema.EstaInativoPeloMotivo(EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO)) return;

            if (profissionalSistema.AnuidadeDoExercicioEstaPaga(Today.Year)) return;

            var anuidade = profissionalSistema.AnuidadesProfissionalValidas.FirstOrDefault(x => x.Ano == Today.Year)?.Titulo;
            if (anuidade != null && anuidade.TotalParcelas > 1 && anuidade.ValorPagoSemDesconto > 0 && anuidade.Saldo > 0)
                AdicionarMensagem($"Existe parcelamento para a anuidade vigente e as seguintes parcelas já foram pagas: '{string.Join(",", anuidade.Movimentos.Select(m => m.Guia.NumeroParcela).Distinct().OrderBy(x => x))}'. Caso você prossiga com está solicitação o restante do parcelamento será cancelado e o valor do duodécimo será calculado e se o valor calculado for maior que o valor já pago será gerado um novo boleto com o valor devido referente ao duodécimo restante a pagar!", ETipoMensagem.AVISO);
        }
        private void ValidarInterrupcaoOuReabilitacaoDeRegistroProfissionalSistema(ProfissionalSistema profissionalSistema, EServicoPF servicoPF)
        {
            if (string.IsNullOrEmpty(profissionalSistema.NumeroVisto)) return;

            AdicionarQuebraDeRegra($"Profissional com visto não pode solicitar {servicoPF.Descricao()}.");
        }
        private void CancelarSolicitacaoItemEAnexo(SolicitacaoItem solicitacaoItem)
        {
            solicitacaoItem.SituacaoValorID = ESituacao.CANCELADO;
            solicitacaoItem.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            solicitacaoItem.DataAtualizacao = Now;
            _anexoBusiness.Cancelar(solicitacaoItem.SolicitacaoItemID, typeof(SolicitacaoItem).FullName);
        }
        private void EstadoValidoInserirOuFinalizar(Solicitacao solicitacao)
        {
            var profissionalSistema = _profissionalSistemaBusiness.Obter(solicitacao.PessoaID);
            var servicoPF = (EServicoPF)solicitacao.ServicoID;
            switch (servicoPF)
            {
                case EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo:
                case EServicoPF.Prorrogação_da_Validade_de_Registro_Provisório:
                    ValidarConversaoProrrogacao(profissionalSistema);
                    break;
                case EServicoPF.Registro:
                case EServicoPF.Registro_Definitivo__________Diplomados_no_exterior:
                    
                    if (string.IsNullOrEmpty(NumeroRnp))
                        break;

                    if(profissionalSistema == null)
                        AdicionarQuebraDeRegra($"Profissional já possui RNP Nº: {NumeroRnp}, o serviço deve ser visto!");
                    else
                        AdicionarQuebraDeRegra($"Profissional já possui RNP Nº: {NumeroRnp}, entre em contato com o Departamento de Atendimento e Registro  0800 368 1000 – Opção 1.!");

                    break;
                case EServicoPF.Visto_Profissional_:
                    if (string.IsNullOrWhiteSpace(NumeroRnp))
                    {
                        AdicionarQuebraDeRegra("Número do RNP não foi encontrado.");
                        return;
                    }

                    if (profissionalSistema != null && NumeroRnp.Substring(0, 2).StrToInt32() == (int)EConselhoRegional.CREA___MS)
                        AdicionarQuebraDeRegra("Profissional cadastrado no SIC de MS!");
                    break;
                case EServicoPF.Interrupção_de_Registro:
                    ValidarInterrupcaoProfissionalSistema(solicitacao, profissionalSistema);
                    break;
                case EServicoPF.Regularização:
                    if (profissionalSistema.SituacaoProfissionalValorID != ESituacaoProfissionalSistema.ATIVO)
                        AdicionarQuebraDeRegra("A regularização é permitida apenas para Profissionais Ativos no eCrea.");

                    if (profissionalSistema.UFRegistroID == EUF.MS && profissionalSistema.NumeroRegistro.StrToInt32() > ProfissionalSistema.NumeroRegistroMaximoMigradoDoSistemaLegado)
                        AdicionarQuebraDeRegra("A regularização é permitida apenas para Profissionais que foram migrados.");
                    break;
                case EServicoPF.Registro_de_ART_a_Posteriori:
                    if (!profissionalSistema.ExisteArtAposterioriParaEfetuarSolicitacao())
                        AdicionarQuebraDeRegra(MensagemNaoPodeSolicitarRegistroArtPosteriori);
                    break;
                case EServicoPF.Desconto_Portador_de_Doença_Grave_:
                case EServicoPF.Desconto_por_Tempo_de_Registro_no_Sistema_Confea__Crea______35_anos_Masculino_e_30_anos_Feminino______:
                    if (profissionalSistema.DataInicioDesconto.HasValue)
                        AdicionarQuebraDeRegra($"O profissional não pode solicitar o serviço {((EServicoPF)solicitacao.ServicoID).Descricao()}, pois já possui desconto do tipo {profissionalSistema.TipoDataDeDescontoValorID.Descricao()}!");
                    break;
                case EServicoPF.Reabilitação_do_Registro_Definitivo_____validade_________:
                    ValidaReabilitacaoDeRegistro(profissionalSistema);
                    break;
                case EServicoPF.Exclusão_de_Responsabilidade_Técnica:
                    profissionalSistema.VerificaSePossuiResponsabilidadeParaSolicitarExclusao();
                    if (!profissionalSistema.EhValido) AdicionarQuebrasDeRegra(profissionalSistema.ObterMensagens());
                    break;
                case EServicoPF.Inclusão_de_Novo_Título:
                case EServicoPF.Regularização_de_Título__________Cadastrado_em_outro_Crea:
                    profissionalSistema.VerificaSePodeIncluirTituloDeEngenheiroDeSegurancaDoTrabalho(solicitacao.RegistrosAtivos.ToList());
                    if (!profissionalSistema.EhValido) AdicionarQuebrasDeRegra(profissionalSistema.ObterMensagens());
                    break;
            }
        }
        private void ValidaRegistroTituloProfissionalEspecializacao(EServicoPF servicoPF)
        {
            if (servicoPF == 0) return;

            var tituloProfissionalBusiness = new TituloProfissionalBusiness();
            tituloProfissionalBusiness.VerificaSeTituloDeEspecializacaoPodeSerUtilizadoNaSolicitacaoMontagemOuProcesso(servicoPF, Entidade.RegistrosAtivos.Select(reg => reg.TituloProfissional).ToList(), Entidade.Pessoa as ProfissionalSistema);
            if (tituloProfissionalBusiness.EhValido) return;

            AdicionarQuebrasDeRegra(tituloProfissionalBusiness.ObterMensagens());
        }
    }
}