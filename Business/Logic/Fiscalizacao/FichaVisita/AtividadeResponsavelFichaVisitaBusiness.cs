namespace Business.Logic.Fiscalizacao.FichaVisita
{
    using Application.ViewModel.Fiscalizacao.FichaVisita;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Repository.Logic.Modules.Art;
    using Repository.Logic.Modules.Fiscalizacao.FichaVisita;
    using Repository.Logic.Modules.IArt;
    using Repository.Logic.Modules.IFiscalizacao.FichaVisita;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public class AtividadeResponsavelFichaVisitaBusiness : BaseBusiness<AtividadeResponsavelFichaVisita>
    {
        private readonly IAtividadeResponsavelFichaVisitaRepository repository;
        private readonly IArtRepository _artRepository;

        private IrregularidadeAtividadeResponsavelFichaVisitaBusiness _irregularidadeAtividadeResponsavelFichaVisitaBusiness;
        private IrregularidadeAtividadeResponsavelFichaVisitaBusiness irregularidadeAtividadeResponsavelFichaVisitaBusiness => _irregularidadeAtividadeResponsavelFichaVisitaBusiness ?? (_irregularidadeAtividadeResponsavelFichaVisitaBusiness = new IrregularidadeAtividadeResponsavelFichaVisitaBusiness());

        private FichaVisitaBusiness _fichaVisitaBusiness;
        private FichaVisitaBusiness fichaVisitaBusiness => _fichaVisitaBusiness ?? (_fichaVisitaBusiness = new FichaVisitaBusiness());

        private ResponsavelFichaVisitaBusiness _responsavelFichaVisitaBusiness;
        private ResponsavelFichaVisitaBusiness responsavelFichaVisitaBusiness => _responsavelFichaVisitaBusiness ?? (_responsavelFichaVisitaBusiness = new ResponsavelFichaVisitaBusiness());

        private IrregularidadeFiscalizadaBusiness _irregularidadeFiscalizadaBusiness;
        private IrregularidadeFiscalizadaBusiness irregularidadeFiscalizadaBusiness => _irregularidadeFiscalizadaBusiness ?? (_irregularidadeFiscalizadaBusiness = new IrregularidadeFiscalizadaBusiness());

        private ArtRrtAtividadeResponsavelFichaVisitaBusiness _artAtividadeResponsavelFichaVisitaBusiness;
        private ArtRrtAtividadeResponsavelFichaVisitaBusiness artAtividadeResponsavelFichaVisitaBusiness => _artAtividadeResponsavelFichaVisitaBusiness ?? (_artAtividadeResponsavelFichaVisitaBusiness = new ArtRrtAtividadeResponsavelFichaVisitaBusiness());

        public AtividadeResponsavelFichaVisitaBusiness()
        {
            repository = new AtividadeResponsavelFichaVisitaRepository();
            _artRepository = new ArtRepository();
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Obrigatório informar a atividade!");
                return false;
            }

            if (Entidade.ResponsavelFichaVisitaID == 0)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o responsável!");
                return false;
            }

            var responsavelFicha = responsavelFichaVisitaBusiness.Obter(Entidade.ResponsavelFichaVisitaID);
            if (responsavelFicha == null)
            {
                AdicionarQuebraDeRegra("Responsável não encontrado!");
                return false;
            }

            if (!fichaVisitaBusiness.PodeEditar(responsavelFicha.FichaVisitaID))
            {
                AdicionarQuebrasDeRegra(fichaVisitaBusiness.ObterMensagens());
                return false;
            }

            if (Entidade.AtividadeFiscalizadaID.HasValue)
            {
                var atividadeResponsavel = responsavelFicha.Atividades.FirstOrDefault(x => x.AtividadeResponsavelFichaVisitaID != Entidade.AtividadeResponsavelFichaVisitaID && x.AtividadeFiscalizadaID == Entidade.AtividadeFiscalizadaID && x.FaseExecucaoFiscalizacaoID == Entidade.FaseExecucaoFiscalizacaoID);
                if (atividadeResponsavel != null)
                {
                    string responsavel = string.IsNullOrEmpty(responsavelFicha.CpfCnpj) ? string.Empty : responsavelFicha.CpfCnpj.FormatarIeCpfCnpj() + " - ";
                    responsavel += responsavelFicha.Nome;
                    var msg = $"Atividade e Fase informada já consta na lista de atividades do responsável informado! (responsável:{responsavel}) (atividade:{atividadeResponsavel.AtividadeFiscalizada.Descricao} - fase: {atividadeResponsavel.FaseExecucaoFiscalizacao?.Descricao})";
                    AdicionarQuebraDeRegra(msg);
                    return false;
                }
            }
            else if (responsavelFicha.Atividades.Any(x => x.AtividadeResponsavelFichaVisitaID != Entidade.AtividadeResponsavelFichaVisitaID && !x.AtividadeFiscalizadaID.HasValue))
            {
                AdicionarQuebraDeRegra("Já existe uma atividade adicionada em branco!");
                return false;
            }

            if (!Entidade.ModalidadeValorID.HasValue)
            {
                AdicionarQuebraDeRegra("Obrigatório informar a modalidade!");
                return false;
            }

            if (!Entidade.Area.HasValue && Entidade.UnidadeMedidaAreaID.HasValue)
            {
                AdicionarQuebraDeRegra("Obrigatório informar a área quando a unidade de medida for informada!");
                return false;
            }

            if (Entidade.Area.HasValue && !Entidade.UnidadeMedidaAreaID.HasValue)
            {
                AdicionarQuebraDeRegra("Obrigatório informar a unidade de medida quando a área for informada!");
                return false;
            }

            return EhValido;
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        public AtividadeResponsavelFichaVisita Obter(int id)
        {
            return repository.Obter(x => x.AtividadeResponsavelFichaVisitaID == id);
        }

        public void Salvar()
        {
            if (!EstadoValido()) return;

            if (Entidade.AtividadeResponsavelFichaVisitaID == 0)
                Inserir();
            else
                Editar();
        }

        public void Excluir(int fichaVisitaID, int atividadeResponsavelFichaVisitaID)
        {
            using (var transacao = new TransactionScope())
            {
                if (!fichaVisitaBusiness.PodeEditar(fichaVisitaID))
                {
                    AdicionarQuebrasDeRegra(fichaVisitaBusiness.ObterMensagens());
                    return;
                }

                var atividade = Obter(atividadeResponsavelFichaVisitaID);
                if (atividade == null)
                {
                    AdicionarQuebraDeRegra("Atividade não encontrada!");
                    return;
                }

                if (atividade.ResponsavelFichaVisita.FichaVisitaID != fichaVisitaID)
                {
                    AdicionarQuebraDeRegra("Atividade não pertence a ficha de visita informada!");
                    return;
                }

                // Exclui ARTs vinculadas
                var arts = atividade.ArtsRrtsAtividadeResponsavelFichaVisita.Select(x => x.ArtRrtAtividadeResponsavelFichaVisitaID).ToList();
                foreach (var item in arts)
                {
                    artAtividadeResponsavelFichaVisitaBusiness.Excluir(atividade.ResponsavelFichaVisita.FichaVisitaID, item);
                    if (artAtividadeResponsavelFichaVisitaBusiness.EhValido) continue;

                    AdicionarQuebrasDeRegra(artAtividadeResponsavelFichaVisitaBusiness.ObterMensagens());
                    break;
                }

                // remove as irregularidades
                foreach (var irregularidade in new List<IrregularidadeAtividadeResponsavelFichaVisita>(atividade.IrregularidadesFiscalizadas))
                {
                    irregularidadeAtividadeResponsavelFichaVisitaBusiness.Remover(irregularidade.IrregularidadeAtividadeID);
                    if (irregularidadeAtividadeResponsavelFichaVisitaBusiness.EhValido) continue;

                    AdicionarQuebrasDeRegra(irregularidadeAtividadeResponsavelFichaVisitaBusiness.ObterMensagens());
                    break;
                }

                if (EhValido && repository.Remover(atividade))
                {
                    AdicionarMensagemDeSucesso("Atividade removida com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    AdicionarQuebraDeRegra("Não foi possível remover a atividade!");
                    transacao.Dispose();
                }
            }
        }

        public void InserirIrregularidade(IrregularidadeFiscalizadaViewModel viewModel)
        {
            Entidade = Obter(viewModel.AtividadeResponsavelFichaVisitaID);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Atividade não encontrada!");
                return;
            }

            if (!fichaVisitaBusiness.PodeEditar(Entidade.ResponsavelFichaVisita.FichaVisitaID))
            {
                AdicionarQuebrasDeRegra(fichaVisitaBusiness.ObterMensagens());
                return;
            }

            if (Entidade.IrregularidadesFiscalizadas.Any(i => i.IrregularidadeFiscalizadaID == viewModel.IrregularidadeFiscalizadaID))
            {
                AdicionarQuebraDeRegra("Está irregularidade já foi adicionada!");
                return;
            }

            if ((EIrregularidadeFiscalizada)viewModel.IrregularidadeFiscalizadaID == EIrregularidadeFiscalizada.ANUIDADES_EM_ATRASO)
            {
                var pessoa = Entidade.ResponsavelFichaVisita.Pessoa;
                if (pessoa is ProfissionalSistema profissionalSistema)
                {
                    profissionalSistema.EstaEmDiaComAnuidade();
                    if (profissionalSistema.EhValido)
                    {
                        AdicionarQuebraDeRegra($"A irregularidade {EIrregularidadeFiscalizada.ANUIDADES_EM_ATRASO.Descricao()} não pode ser adicionada, por que o Profissional está com a anuidade em dia!");
                        return;
                    }
                }
                else if (pessoa is EmpresaSistema empresa)
                {
                    empresa.EstaEmDiaComAnuidade();
                    if (empresa.EhValido)
                    {
                        AdicionarQuebraDeRegra($"A irregularidade {EIrregularidadeFiscalizada.ANUIDADES_EM_ATRASO.Descricao()} não pode ser adicionada, por que a Empresa está com a anuidade em dia!");
                        return;
                    }
                }
            }


            var irregularidadeFiscalizada = irregularidadeFiscalizadaBusiness.Obter(viewModel.IrregularidadeFiscalizadaID);
            if (irregularidadeFiscalizada.MensagemPadraoID.HasValue)
                viewModel.ObservacaoAutoInfracao = irregularidadeFiscalizadaBusiness.ObterTextoPadraoPorAtividadeResponsavelFichaVisita(viewModel.AtividadeResponsavelFichaVisitaID, viewModel.IrregularidadeFiscalizadaID);

            Entidade.IrregularidadesFiscalizadas.Add(new IrregularidadeAtividadeResponsavelFichaVisita
            {
                DeveGerarComunicado = true,
                IrregularidadeFiscalizada = irregularidadeFiscalizada,
                ObservacaoAutoInfracao = viewModel.ObservacaoAutoInfracao
            });

            if (repository.Atualizar(Entidade))
                AdicionarMensagemDeSucesso("Irregularidade adicionada com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível adicionar a irregularidade!");
        }

        public void ExcluirIrregularidade(int atividadeResponsavelFichaVisitaID, IEnumerable<int> irregularidades)
        {
            using (var transacao = new TransactionScope())
            {
                Entidade = Obter(atividadeResponsavelFichaVisitaID);
                if (Entidade == null)
                {
                    AdicionarQuebraDeRegra("Atividade não encontrada!");
                    return;
                }

                if (!fichaVisitaBusiness.PodeEditar(Entidade.ResponsavelFichaVisita.FichaVisitaID))
                {
                    AdicionarQuebrasDeRegra(fichaVisitaBusiness.ObterMensagens());
                    return;
                }

                if (irregularidades == null || !irregularidades.Any())
                {
                    AdicionarQuebraDeRegra("Informe ao menos uma irregularidade!");
                    return;
                }

                foreach (var irregularidade in new List<IrregularidadeAtividadeResponsavelFichaVisita>(Entidade.IrregularidadesFiscalizadas.Where(x => irregularidades.Contains(x.IrregularidadeFiscalizadaID))))
                {
                    irregularidadeAtividadeResponsavelFichaVisitaBusiness.Remover(irregularidade.IrregularidadeAtividadeID);
                    if (irregularidadeAtividadeResponsavelFichaVisitaBusiness.EhValido) continue;

                    AdicionarQuebrasDeRegra(irregularidadeAtividadeResponsavelFichaVisitaBusiness.ObterMensagens());
                    break;
                }

                if (EhValido && repository.Atualizar(Entidade))
                {
                    AdicionarMensagemDeSucesso("Irregularidade(s) removida(s) com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    AdicionarQuebraDeRegra("Não foi possível remover a(s) irregularidade(s)!");
                    transacao.Dispose();
                }
            }
        }

        public void InserirArtRrt(int atividadeResponsavelFichaVisitaID, IEnumerable<string> artsRrts)
        {
            Entidade = Obter(atividadeResponsavelFichaVisitaID);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Atividade não encontrada!");
                return;
            }

            if (!fichaVisitaBusiness.PodeEditar(Entidade.ResponsavelFichaVisita.FichaVisitaID))
            {
                AdicionarQuebrasDeRegra(fichaVisitaBusiness.ObterMensagens());
                return;
            }

            if (!artsRrts.Any())
            {
                AdicionarQuebraDeRegra(Entidade.ResponsavelFichaVisita.EhArquiteto ? "Informe ao menos uma rrt!" : "Informe ao menos uma art!");
                return;
            }

            if (artsRrts.All(a => Entidade.ArtsRrtsAtividadeResponsavelFichaVisita.Any(ar => ar.NumeroArtRrt == a)))
            {
                AdicionarQuebraDeRegra(Entidade.ResponsavelFichaVisita.EhArquiteto ? "Todas as RRTs informadas já foram adicionadas!" : "Todas as ARTs informadas já foram adicionadas!");
                return;
            }

            artsRrts.Where(a => Entidade.ArtsRrtsAtividadeResponsavelFichaVisita.All(ar => ar.NumeroArtRrt != a)).ToList().ForEach(numeroArt => Entidade.ArtsRrtsAtividadeResponsavelFichaVisita.Add(new ArtRrtAtividadeResponsavelFichaVisita { NumeroArtRrt = numeroArt, ArtID = _artRepository.ObterPorNumero(numeroArt)?.ArtID }));

            if (repository.Atualizar(Entidade))
                AdicionarMensagemDeSucesso(Entidade.ResponsavelFichaVisita.EhArquiteto ? "RRT adicionada com sucesso!" : "ART adicionada com sucesso!");
            else
                AdicionarQuebraDeRegra(Entidade.ResponsavelFichaVisita.EhArquiteto ? "Não foi possível adicionar a(s) RRT(s)!" : "Não foi possível adicionar a(s) ART(s)!");
        }

        public void ExcluirArtRrt(int atividadeResponsavelFichaVisitaID, IEnumerable<int> artsRrts)
        {
            Entidade = Obter(atividadeResponsavelFichaVisitaID);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Atividade não encontrada!");
                return;
            }

            if (!fichaVisitaBusiness.PodeEditar(Entidade.ResponsavelFichaVisita.FichaVisitaID))
            {
                AdicionarQuebrasDeRegra(fichaVisitaBusiness.ObterMensagens());
                return;
            }

            if (!artsRrts.Any())
            {
                AdicionarQuebraDeRegra(Entidade.ResponsavelFichaVisita.EhArquiteto ? "Informe ao menos uma RRT!" : "Informe ao menos uma ART!");
                return;
            }

            using (var transacao = new TransactionScope())
            {
                foreach (var artAtividadeResponsavelFichaVisitaID in artsRrts)
                {
                    var artAtividadeResponsavelFichaVisita = Entidade.ArtsRrtsAtividadeResponsavelFichaVisita.FirstOrDefault(i => i.ArtRrtAtividadeResponsavelFichaVisitaID == artAtividadeResponsavelFichaVisitaID);
                    if (artAtividadeResponsavelFichaVisita != null)
                    {
                        artAtividadeResponsavelFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
                        artAtividadeResponsavelFichaVisitaBusiness.Excluir(artAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisitaID, artAtividadeResponsavelFichaVisitaID);
                        if (artAtividadeResponsavelFichaVisitaBusiness.EhValido)
                        {
                            Entidade.ArtsRrtsAtividadeResponsavelFichaVisita.Remove(artAtividadeResponsavelFichaVisita);
                            continue;
                        }

                        AdicionarQuebrasDeRegra(artAtividadeResponsavelFichaVisitaBusiness.ObterMensagens());
                        break;
                    }
                }

                if (EhValido && repository.Atualizar(Entidade)) transacao.Complete();
            }

            if (EhValido)
                AdicionarMensagemDeSucesso(Entidade.ResponsavelFichaVisita.EhArquiteto ? "RRT(s) removida(s) com sucesso!" : "ART(s) removida(s) com sucesso!");
            else
                AdicionarQuebraDeRegra(Entidade.ResponsavelFichaVisita.EhArquiteto ? "RRT(s) removida(s) com sucesso!" : "Não foi possível remover a(s) ART(s)!");
        }

        public AtividadeResponsavelFichaVisita Montar(DateTime dataOperacao)
        {
            return new AtividadeResponsavelFichaVisita { DataCadastro = dataOperacao, UsuarioCadastroID = UsuarioLogado.UsuarioID };
        }

        private void Inserir()
        {
            Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            Entidade.DataCadastro = Now;

            if (repository.InserirAtividade(Entidade))
                AdicionarMensagemDeSucesso("Atividade adicionada com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível adicionar a atividade!");
        }
        private void Editar()
        {
            var atividade = Obter(Entidade.AtividadeResponsavelFichaVisitaID);

            atividade.AtividadeFiscalizadaID = Entidade.AtividadeFiscalizadaID;
            atividade.TipoExecucaoValorID = Entidade.TipoExecucaoValorID;
            atividade.FaseExecucaoFiscalizacaoID = Entidade.FaseExecucaoFiscalizacaoID;
            atividade.Area = Entidade.Area;
            atividade.UnidadeMedidaAreaID = Entidade.UnidadeMedidaAreaID;
            atividade.ModalidadeValorID = Entidade.ModalidadeValorID;

            if (atividade.TipoExecucaoValorID == ETipoExecucao.Obra)
                atividade.NumeroPavimentos = Entidade.NumeroPavimentos;
            else
                atividade.NumeroPavimentos = null;

            atividade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            atividade.DataAtualizacao = Now;

            if (repository.AtualizarAtividade(atividade, Entidade.AreasModalidade.ToList()))
                AdicionarMensagemDeSucesso("Atividade salva com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível atualizar a atividade!");
        }
    }
}