namespace Application.Logic.Atendimento.Processo
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Interfaces.Repository.Modules.Atendimento.Processo;
    using global::AutoMapper;
    using Interfaces.Modules.Atendimento.Processo;
    using LinqKit;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using ViewModel.Atendimento.Solicitacao.PF.CarteiraProfissional;

    public class ConsultaCarteiraProfissionalSistemaApplication : BasePaginacaoPredicadoApplication<ConsultaCarteiraProfissionalSistemaViewModel, ProcessoPessoaFisica>, IConsultaCarteiraProfissionalSistemaApplication
    {
        private readonly IProcessoPessoaFisicaRepository _repository;

        public ConsultaCarteiraProfissionalSistemaApplication(IProcessoPessoaFisicaRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaCarteiraProfissionalSistemaViewModel ConsultarPaginacao(ConsultaCarteiraProfissionalSistemaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Carteiras = Mapper.Map<List<ResultadoConsultaCarteiraProfissionalSistemaViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.ProcessoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaCarteiraProfissionalSistemaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(e => e.VotacoesProcesso.Any(x => x.ExecutouRotina == true) || e.SituacaoValorID == ESituacaoProcessoAtendimento.FINALIZADO && e.AreasResponsaveis.Any(ar => ar.SituacaoValorID == ESituacaoAreaResponsavelProcessoAtendimento.DEFERIDO));
            Predicado = Predicado.And(p => (p.Solicitacao.Pessoa as ProfissionalSistema).MotivoSituacaoValorID != EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO);
            Predicado = Predicado.And(x => !x.Titulos.Any(t => t.SituacaoValorID == ESituacaoTituloProcessoPessoaFisica.ATIVO && t.TituloProfissional.SituacaoValorID != ESituacao.ATIVO));
            Predicado = !viewModel.ServicoID.HasValue ? Predicado.And(e => new[] { (int)EServicoPF.Registro, (int)EServicoPF.Registro_Definitivo__________Diplomados_no_exterior, (int)EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo, (int)EServicoPF.Expedição_2ª_Via_da_Carteira_, (int)EServicoPF.Expedição_2ª_Via_da_Carteira_____alteração_de_dados_________, (int)EServicoPF.Expedição_2ª_Via_da_Carteira_____extravio_________, (int)EServicoPF.Expedição_2ª_Via_da_Carteira_____validade_________, (int)EServicoPF.Inclusão_de_Novo_Título, (int)EServicoPF.Prorrogação_da_Validade_de_Registro_Provisório, (int)EServicoPF.Anotação_de_Curso, (int)EServicoPF.Recadastramento, (int)EServicoPF.Reabilitação_do_Registro_Definitivo_____validade_________ }.Contains(e.Solicitacao.ServicoID)) : Predicado.And(e => e.Solicitacao.ServicoID == (int)viewModel.ServicoID);

            viewModel.Cpf = viewModel.Cpf.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.Cpf))
                Predicado = Predicado.And(e => e.Solicitacao.Pessoa.CpfCnpj == viewModel.Cpf);

            if (!string.IsNullOrEmpty(viewModel.Nome))
                Predicado = Predicado.And(e => e.Solicitacao.Pessoa.Nome.Contains(viewModel.Nome));

            viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
                Predicado = Predicado.And(e => e.Solicitacao.Protocolo.NumeroProtocolo.Contains(viewModel.NumeroProtocolo));

            if (viewModel.InsperiaEnvioID.HasValue)
                Predicado = Predicado.And(e => e.CarteiraProfissionalSistema.MunicipioInspetoriaID == viewModel.InsperiaEnvioID);

            switch (viewModel.TipoDataCarteiraProfissionalSistemaValorID)
            {
                case ETipoDataCarteiraProfissionalSistema.Confecção:
                    if (viewModel.DataInicial.HasValue)
                        Predicado = Predicado.And(x => x.CarteiraProfissionalSistema.DataConfeccao >= viewModel.DataInicial);
                    if (viewModel.DataFinal.HasValue)
                        Predicado = Predicado.And(x => x.CarteiraProfissionalSistema.DataConfeccao <= viewModel.DataFinal);
                    break;
                case ETipoDataCarteiraProfissionalSistema.Entrega:
                    if (viewModel.DataInicial.HasValue)
                        Predicado = Predicado.And(x => x.CarteiraProfissionalSistema.DataEntrega >= viewModel.DataInicial);

                    if (viewModel.DataFinal.HasValue)
                        Predicado = Predicado.And(x => x.CarteiraProfissionalSistema.DataEntrega <= viewModel.DataFinal);
                    break;
                case ETipoDataCarteiraProfissionalSistema.Envio:
                    if (viewModel.DataInicial.HasValue)
                        Predicado = Predicado.And(x => x.CarteiraProfissionalSistema.DataEnvioInspetoria >= viewModel.DataInicial);

                    if (viewModel.DataFinal.HasValue)
                        Predicado = Predicado.And(x => x.CarteiraProfissionalSistema.DataEnvioInspetoria <= viewModel.DataFinal);
                    break;
                case ETipoDataCarteiraProfissionalSistema.Devolução:
                    if (viewModel.DataInicial.HasValue)
                        Predicado = Predicado.And(x => x.CarteiraProfissionalSistema.DataDevolucao >= viewModel.DataInicial);

                    if (viewModel.DataFinal.HasValue)
                        Predicado = Predicado.And(x => x.CarteiraProfissionalSistema.DataDevolucao <= viewModel.DataFinal);
                    break;
                case ETipoDataCarteiraProfissionalSistema.Solicitação:
                    if (viewModel.DataInicial.HasValue)
                        Predicado = Predicado.And(x => x.Solicitacao.Protocolo.DataCadastro >= viewModel.DataInicial);

                    if (viewModel.DataFinal.HasValue)
                        Predicado = Predicado.And(x => x.Solicitacao.Protocolo.DataCadastro <= viewModel.DataFinal);
                    break;
                case null:
                    break;
            }

            if (!string.IsNullOrWhiteSpace(viewModel.Situacao))
            {
                foreach (var item in viewModel.Situacao.Split(',').Select(y => (ETipoCarteiraProfissional)y.StrToInt32()))
                {
                    switch (item)
                    {
                        case ETipoCarteiraProfissional.Não_Confeccionada:
                            Predicado = Predicado.And(e => e.CarteiraProfissionalSistema == null);
                            break;
                        case ETipoCarteiraProfissional.Confecção:
                            Predicado = Predicado.And(e => e.CarteiraProfissionalSistema != null);
                            break;
                        case ETipoCarteiraProfissional.Entrega:
                            Predicado = Predicado.And(e => e.CarteiraProfissionalSistema.DataEntrega.HasValue);
                            break;
                        case ETipoCarteiraProfissional.EnvioInspetoria:
                            Predicado = Predicado.And(e => e.CarteiraProfissionalSistema.DataEnvioInspetoria.HasValue);
                            break;
                        case ETipoCarteiraProfissional.Devolução:
                            Predicado = Predicado.And(e => e.CarteiraProfissionalSistema.DataDevolucao.HasValue);
                            break;
                    }
                }
            }
        }
    }
}