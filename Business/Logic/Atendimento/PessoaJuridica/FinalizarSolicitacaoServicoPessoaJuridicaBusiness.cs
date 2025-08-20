namespace Business.Logic.Atendimento.PessoaJuridica
{
    using Application.Interfaces.Modules.Anuidade.Empresa;
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Cadastro;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Financeiro;
    using Financeiro;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public partial class SolicitacaoServicoPessoaJuridicaBusiness
    {
        public void Finalizar(IValidaAnuidadeEmpresaApplication validaAnuidadeEmpresaApp, IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApp,
                                IGeraAnuidadeEmpresaApplication geraAnuidadeEmpresaApp, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp,
                                IUsuarioApplication usuarioApp, string senha)
        {

            var solicitacao = Obter(Entidade.SolicitacaoID);

            ValidarDeclaracaoAutenticidadeDocumentos(usuarioApp, senha, solicitacao);
            if (!EhValido) return;

            EstadoValidoFinalizarSolicitacao(solicitacao, Entidade, validaAnuidadeEmpresaApp, validaAnuidadeProfissionalApp, faixaPontuacaoEmpresaEspecialApp);
            if (!EhValido) return;

            using (var transacao = new TransactionScope())
            {
                solicitacao = GerarProtocoloFinalizarSolicitacao(solicitacao);
                if (!EhValido) return;

                solicitacao = GerarTituloFinanceiroFinalizarSolicitacao(solicitacao, geraAnuidadeEmpresaApp);
                if (!EhValido) return;

                solicitacao.AtribuirSituacaoDeAcordoComTitulosFinanceirosParaFinalizar(UsuarioLogado.UsuarioID);
                if (EhValido) EhValido = repository.Atualizar(solicitacao);

                if (EhValido) transacao.Complete();
            }

            AdicionarMensagem(EhValido ? "Solicitação realizada com sucesso!" : "Não foi possível gerar a solicitação!", EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
        }

        private void ValidarDeclaracaoAutenticidadeDocumentos(IUsuarioApplication usuarioApp, string senha, Solicitacao solicitacao)
        {
            solicitacao.SolicitacaoPodeSerFinalizadaPorFuncionario(UsuarioLogado);

            if (!solicitacao.EhValido)
                AdicionarQuebrasDeRegra(solicitacao.ObterMensagens());


            var usuario = usuarioApp.Autenticar(UsuarioLogado.CPF, senha);
            if (!usuario.EhValido)
                AdicionarQuebrasDeRegra(usuario.ObterMensagens());
        }

        private void EstadoValidoFinalizarSolicitacao(Solicitacao solicitacao, Solicitacao solicitacaoTela, IValidaAnuidadeEmpresaApplication validaAnuidadeEmpresaApp, IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApp, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {
            if (solicitacao == null)
            {
                EhValido = false;
                AdicionarQuebraDeRegra("Informe a Solicitação!");
                return;
            }

            ValidaAnuidadePorServico(solicitacao.ServicoID, solicitacao.PessoaID, validaAnuidadeEmpresaApp);
            if (!EhValido) return;

            ValidarAnexos(solicitacao);
            if (!EhValido) return;

            EstadoValidoFinalizarSolicitacaoValidarAnexosProfissional(solicitacao);
            if (!EhValido) return;

            EstadoValidoFinalizarSolicitacaoPorTipoServico(solicitacao, validaAnuidadeProfissionalApp, faixaPontuacaoEmpresaEspecialApp);
            if (!EhValido) return;

            solicitacao.ConfiguarCamposParaFinalizarSolicitacao(solicitacaoTela);

            solicitacao.EstadoValidoFinalizar();
            if (solicitacao.EhValido) return;

            EhValido = false;
            AdicionarMensagens(solicitacao.ObterMensagens());
        }
        private void EstadoValidoFinalizarSolicitacaoValidarAnexosProfissional(Solicitacao solicitacao)
        {
            if (!solicitacao.DeveValidarAnexosResponsaveisTecnicos()) return;

            foreach (var item in solicitacao.SolicitacaoPessoaJuridica.ResponsaveisTecnicos)
            {
                ValidarAnexosProfissional(item.SolicitacaoPessoaJuridicaItemID);
            }
        }
        private void EstadoValidoFinalizarSolicitacaoPorTipoServico(Solicitacao solicitacao, IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApp, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {
            var servico = (EServicoPessoaJuridica)solicitacao.ServicoID;

            EstadoValidoInserirSolicitacaoPorServico(solicitacao.Pessoa as PessoaJuridica, servico);
            if (!EhValido) return;

            switch (servico)
            {
                case EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica:
                    ValidarCancelamentoEmpresaSistema(solicitacao.Pessoa as EmpresaSistema);
                    break;
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial:
                case EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial:
                    EstadoValidoFinalizarRegistroPessoaJuridicaRegimeEmpresaEspecialOuRenovacaoRegistroEmpresaEspecial(solicitacao, validaAnuidadeProfissionalApp);
                    if (!EhValido) return;

                    foreach (var item in solicitacao.SolicitacaoPessoaJuridica.ResponsaveisTecnicos)
                    {
                        EstadoValidoResponsavelTecnicoAnuidadeExcepcionalidade(item, validaAnuidadeProfissionalApp, item.VincularSolicitacaoExcepcionalidade, faixaPontuacaoEmpresaEspecialApp);
                    }
                    break;
                case EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica:
                case EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços:
                case EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico:
                //case EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico: Tarefa nº 49628
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio:
                    //TFS 3115
                    //if (solicitacao.SolicitacaoPessoaJuridica.Solicitacao.Pessoa.PossuiRestricaoAtiva(ETipoRestricao.Impede_comprovar_o_pagamento_de_salário_minimo_profissional))
                    //    solicitacao.SolicitacaoPessoaJuridica.EstadoValidoSemValidarProlaboreOuRemuneracaoComSalarioMinimo();
                    //else
                    //    solicitacao.SolicitacaoPessoaJuridica.EstadoValido(new SalarioMinimoBusiness().ObterSalarioMinimo());

                    solicitacao.SolicitacaoPessoaJuridica.EstadoValido(new SalarioMinimoBusiness().ObterSalarioMinimo());
                    if (!solicitacao.SolicitacaoPessoaJuridica.EhValido)
                    {
                        EhValido = false;
                        AdicionarMensagens(solicitacao.SolicitacaoPessoaJuridica.ObterMensagens());
                        return;
                    }

                    foreach (var item in solicitacao.SolicitacaoPessoaJuridica.ResponsaveisTecnicos)
                    {
                        EstadoValidoResponsavelTecnicoAnuidadeExcepcionalidade(item, validaAnuidadeProfissionalApp, item.VincularSolicitacaoExcepcionalidade, faixaPontuacaoEmpresaEspecialApp);
                    }
                    if (!EhValido) return;

                    solicitacao.SolicitacaoPessoaJuridica.NumeroEmpregados = null;
                    break;
            }
        }
        private Solicitacao GerarProtocoloFinalizarSolicitacao(Solicitacao solicitacao)
        {
            var protocoloBusiness = new ProtocoloBusiness();
            protocoloBusiness.GerarProtocolo(ETipoProtocolo.Pessoa_Jurídica);
            if (protocoloBusiness.EhValido)
            {
                solicitacao.ProtocoloID = protocoloBusiness.Entidade.ProtocoloID;
                return solicitacao;
            }

            EhValido = false;
            AdicionarMensagens(protocoloBusiness.ObterMensagens());
            return solicitacao;
        }
        private Solicitacao GerarTituloFinanceiroFinalizarSolicitacao(Solicitacao solicitacao, IGeraAnuidadeEmpresaApplication geraAnuidadeEmpresaApp)
        {
            var tituloPessoaJuridicaBusiness = new TituloPessoaJuridicaBusiness { UsuarioLogado = UsuarioLogado };
            switch ((EServicoPessoaJuridica)solicitacao.ServicoID)
            {
                case EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial:
                case EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial:
                case EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico:
                case EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico:
                case EServicoPessoaJuridica.Alteração_Contratual:
                    var lista = new List<CriterioCobrancaFaixaReferencia> { new CriterioCobrancaFaixaReferencia { PrimaryKeyID = solicitacao.PessoaID, TipoCriterioCobrancaID = ETipoCriterioCobranca.Anuidade_PJ } };
                    tituloPessoaJuridicaBusiness.MontarTitulos(solicitacao, false, string.Empty, lista);
                    break;
                case EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica:
                    if (!((EmpresaSistema)solicitacao.Pessoa).TipoEmpresaJuridicaPermiteGerarAnuidade()) return solicitacao;

                    geraAnuidadeEmpresaApp.GerarAnuidadeCancelamento(solicitacao.PessoaID, Today.Year, (EMes)Today.Month, UsuarioLogado);
                    tituloPessoaJuridicaBusiness.EhValido = geraAnuidadeEmpresaApp.Entidade.EhValido;

                    AdicionarMensagens(geraAnuidadeEmpresaApp.Entidade.ObterMensagens());
                    if (tituloPessoaJuridicaBusiness.EhValido && geraAnuidadeEmpresaApp.Entidade.Saldo > 0)
                    {
                        tituloPessoaJuridicaBusiness.EhValido = repository.InserirTitulo(solicitacao, geraAnuidadeEmpresaApp.Entidade.TituloID);
                        if (!tituloPessoaJuridicaBusiness.EhValido)
                        {
                            LimparMensagem(ETipoMensagem.SUCESSO);
                            AdicionarQuebraDeRegra("Não foi possível gerar a anuidade!");
                            return solicitacao;
                        }
                    }
                    break;
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio:
                case EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino:
                case EServicoPessoaJuridica.Registro_de_Entidade_de_Classe:
                case EServicoPessoaJuridica.Visto_para_Licitação:
                case EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços:
                case EServicoPessoaJuridica.Regularização:
                    tituloPessoaJuridicaBusiness.MontarTitulos(solicitacao, false, string.Empty);
                    break;
                case EServicoPessoaJuridica.Certidão_de_Acervo_Operacional___CAO:
                    lista = new List<CriterioCobrancaFaixaReferencia> { new CriterioCobrancaFaixaReferencia { PrimaryKeyID = solicitacao.SolicitacaoID, TipoCriterioCobrancaID = ETipoCriterioCobranca.Emissão_de_CAO} };
                    tituloPessoaJuridicaBusiness.MontarTitulos(solicitacao, false, string.Empty, lista);
                    break;

            }

            if (tituloPessoaJuridicaBusiness.EhValido)
            {
                solicitacao.Titulos = solicitacao.Titulos.Union(tituloPessoaJuridicaBusiness.TitulosGerados).ToList();
                return solicitacao;
            }

            EhValido = false;
            AdicionarMensagens(tituloPessoaJuridicaBusiness.ObterMensagens());
            return solicitacao;
        }
    }
}