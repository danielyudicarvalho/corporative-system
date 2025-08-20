using Domain.Logic.ConstantTypes.Financeiro;

namespace Business.Logic.Atendimento.PessoaJuridica
{
    using Administracao;
    using Application.Interfaces.Modules.Anuidade.Empresa;
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Art;
    using Cadastro;
    using Cadastro.EmpresaSistema;
    using Cadastro.ProfissionalSistema;
    using Commons.Util;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Galera;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Financeiro;
    using Galera;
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

    public partial class SolicitacaoServicoPessoaJuridicaBusiness : SolicitacaoBusiness, IEtiquetaSolicitacaoRelatorioBusiness
    {
        private SolicitacaoPessoaJuridicaItemBusiness _solicitacaoPessoaJuridicaItemBusiness;
        private SolicitacaoPessoaJuridicaItemBusiness solicitacaoPessoaJuridicaItemBusiness => _solicitacaoPessoaJuridicaItemBusiness ?? (_solicitacaoPessoaJuridicaItemBusiness = new SolicitacaoPessoaJuridicaItemBusiness());

        private TituloProfissionalBusiness _tituloProfissionalBusiness;
        private TituloProfissionalBusiness tituloProfissionalBusiness => _tituloProfissionalBusiness ?? (_tituloProfissionalBusiness = new TituloProfissionalBusiness());

        private PessoaJuridicaBusiness _pessoaJuridicaBusiness;
        private PessoaJuridicaBusiness pessoaJuridicaBusiness => _pessoaJuridicaBusiness ?? (_pessoaJuridicaBusiness = new PessoaJuridicaBusiness());

        private ArtBusiness _artBusiness;
        private ArtBusiness artBusiness => _artBusiness ?? (_artBusiness = new ArtBusiness());

        private ArtGaleraBusiness _artGaleraBusiness;
        private ArtGaleraBusiness artGaleraBusiness => _artGaleraBusiness ?? (_artGaleraBusiness = new ArtGaleraBusiness());

        private EmpresaSistemaBusiness _empresaSistemaBusiness;
        private EmpresaSistemaBusiness empresaSistemaBusiness => _empresaSistemaBusiness ?? (_empresaSistemaBusiness = new EmpresaSistemaBusiness());

        private ProfissionalSistemaBusiness _profissionalSistemaBusiness;
        private ProfissionalSistemaBusiness profissionalSistemaBusiness => _profissionalSistemaBusiness ?? (_profissionalSistemaBusiness = new ProfissionalSistemaBusiness());

        private ServicoBusiness _servicoBusiness;
        private ServicoBusiness servicoBusiness => _servicoBusiness ?? (_servicoBusiness = new ServicoBusiness());

        public SolicitacaoPessoaJuridica SolicitacaoPessoaJuridica { get; set; }
        public SolicitacaoPessoaJuridicaItem SolicitacaoProfissionalSistema { get; set; }
        public string UrlEtiquetaRelatorio => "Atendimento/Etiqueta";

        private readonly IArtRepository _artRepository;
        private readonly ISolicitacaoItemArtRepository _solicitacaoItemArtRepository;

        public SolicitacaoServicoPessoaJuridicaBusiness()
        {
            _artRepository = new ArtRepository();
            _solicitacaoItemArtRepository = new SolicitacaoItemArtRepository();            
        }

        public PessoaJuridica ObterSolicitante(string cnpj)
        {
            pessoaJuridicaBusiness.Entidade = pessoaJuridicaBusiness.ObterPorCNPJ(cnpj);
            if (pessoaJuridicaBusiness.Entidade == null)
            {
                AdicionarQuebraDeRegra("Solicitante não encontrado!");
                return null;
            }
            if (pessoaJuridicaBusiness.Entidade.Nome == "CREA" || pessoaJuridicaBusiness.Entidade.CpfCnpj == "15417520000171")
            {
                AdicionarQuebraDeRegra("Solicitante não pode ser o CREA-MS!");
                return null;
            }
            pessoaJuridicaBusiness.validarPasso1 = true;
            pessoaJuridicaBusiness.validarPasso2 = true;
            pessoaJuridicaBusiness.ValidarPessoaJuridica();
            if (!pessoaJuridicaBusiness.EhValido)
            {
                AdicionarQuebraDeRegra("Cadastro incompleto, antes de seguir com a solicitação atualize as seguintes informações:");
                AdicionarMensagens(pessoaJuridicaBusiness.ObterMensagens());
                return null;
            }

            return pessoaJuridicaBusiness.Entidade;
        }

        public new Solicitacao Obter(int id)
        {
            return repository.Obter(s => s.SolicitacaoID == id);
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

        public void EstadoValidoResponsavelTecnicoProcesso(SolicitacaoPessoaJuridicaItem solicitacaoPessoaJuridicaItem, EServicoPessoaJuridica servicoPessoaJuridica, IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApp, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp, bool ehSubstituicaoOuAlteracaoDoResponsavel = false, string numeroArt = null)
        {
            EstadoValidoResponsavelTecnico(solicitacaoPessoaJuridicaItem, servicoPessoaJuridica, validaAnuidadeProfissionalApp, true, ehSubstituicaoOuAlteracaoDoResponsavel, numeroArt, false, faixaPontuacaoEmpresaEspecialApp);
        }

        public IQueryable<Municipio> ObterMunicipios()
        {
            return new MunicipioBusiness().ObterPorAreaPai((int)EArea.DEPARTAMENTO_DE_ATENDIMENTO_E_REGISTRO);
        }

        public void ValidaAnuidadePorServico(int servicoID, int pessoaID, IValidaAnuidadeEmpresaApplication validaAnuidadeEmpresaApp)
        {
            var empresa = empresaSistemaBusiness.Obter(pessoaID);
            switch ((EServicoPessoaJuridica)servicoID)
            {
                case EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica:
                case EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio:
                    if (empresa != null)
                    {
                        if (empresa.QuantidadeDeExerciciosEmAbertoComParcelaVencidaNaoPaga() > 0 && !empresa.PossuiDividaAtivaParaExercicioEmAberto())
                        {
                            AdicionarQuebraDeRegra($"A empresa {empresa.RazaoSocial} possui anuidade(s) em aberto!");
                            return;
                        }

                        empresa.VerificaSePossuiDividaAtivaDeAnuidadeComPagamentoAtrasado();
                        if (empresa.EhValido) return;

                        EhValido = false;
                        AdicionarMensagens(empresa.ObterMensagens());
                    }
                    break;
                case EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica:
                    ValidarCancelamentoEmpresaSistema(empresa);
                    break;
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial:
                case EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino:
                case EServicoPessoaJuridica.Registro_de_Entidade_de_Classe:
                case EServicoPessoaJuridica.Visto_para_Licitação:
                case EServicoPessoaJuridica.Regularização:
                case EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial:
                case EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico:
                case EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico:
                case EServicoPessoaJuridica.Alteração_Contratual:
                case EServicoPessoaJuridica.Certidão_de_Acervo_Operacional___CAO:
                    //Não valida                    
                    break;
                default:
                    AdicionarQuebraDeRegra("Serviço não configurado na validação de Anuidade!");
                    break;
            }
        }

        public void RegistroEmpresaEspecial()
        {
            if (SolicitacaoPessoaJuridica == null)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o número de empregados e grau de risco!");
                return;
            }

            if (SolicitacaoPessoaJuridica.SolicitacaoID == 0)
                AdicionarQuebraDeRegra("Obrigatório informar a solicitação!");

            if (!SolicitacaoPessoaJuridica.NumeroEmpregados.HasValue || SolicitacaoPessoaJuridica.NumeroEmpregados.Value == 0)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o número de empregados!");
                return;
            }

            if (!EhValido)
                return;

            var solicitacao = Obter(SolicitacaoPessoaJuridica.SolicitacaoID);
            solicitacao.SolicitacaoPessoaJuridica.NumeroEmpregados = SolicitacaoPessoaJuridica.NumeroEmpregados;
            EhValido = repository.Atualizar(solicitacao);
            AdicionarMensagem(EhValido ? "Operação realizada com sucesso!" : "Não foi possivel gerar a solicitação!", EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
        }

        public void SalvarResponsavelTecnico(IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApp, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp, bool? vincularExcepcionalidade = null)
        {
            if (Entidade.SolicitacaoID == 0)
            {
                AdicionarQuebraDeRegra("Informe a solicitação!");
                return;
            }

            Entidade = Obter(Entidade.SolicitacaoID);
            SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridica = Entidade.SolicitacaoPessoaJuridica;
            PreencherCampoArtResponsavelTecnico((EServicoPessoaJuridica)Entidade.ServicoID);
            EstadoValidoResponsavelTecnicoParaInclusao(SolicitacaoProfissionalSistema, (EServicoPessoaJuridica)Entidade.ServicoID, validaAnuidadeProfissionalApp, vincularExcepcionalidade ?? true, faixaPontuacaoEmpresaEspecialApp);
            if (!EhValido) return;



            var now = Now;
            if (SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridicaItemID != 0)
            {
                Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.First(r => r.SolicitacaoPessoaJuridicaItemID == SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridicaItemID).ProfissionalSistemaID = SolicitacaoProfissionalSistema.ProfissionalSistemaID;
                Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.First(r => r.SolicitacaoPessoaJuridicaItemID == SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridicaItemID).TituloProfissionalID = SolicitacaoProfissionalSistema.TituloProfissionalID;
                Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.First(r => r.SolicitacaoPessoaJuridicaItemID == SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridicaItemID).CargaHorariaTrabalhoDiaria = SolicitacaoProfissionalSistema.CargaHorariaTrabalhoDiaria;
                Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.First(r => r.SolicitacaoPessoaJuridicaItemID == SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridicaItemID).FormaContratacaoValorID = SolicitacaoProfissionalSistema.FormaContratacaoValorID;
                Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.First(r => r.SolicitacaoPessoaJuridicaItemID == SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridicaItemID).ProlaboreRemuneracao = SolicitacaoProfissionalSistema.ProlaboreRemuneracao;
                Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.First(r => r.SolicitacaoPessoaJuridicaItemID == SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridicaItemID).CargoDesempenhoValorID = SolicitacaoProfissionalSistema.CargoDesempenhoValorID;
                Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.First(r => r.SolicitacaoPessoaJuridicaItemID == SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridicaItemID).VinculoEmpregaticioValorID = SolicitacaoProfissionalSistema.VinculoEmpregaticioValorID;
                Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.First(r => r.SolicitacaoPessoaJuridicaItemID == SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridicaItemID).NumeroArt = SolicitacaoProfissionalSistema.NumeroArt;
                Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.First(r => r.SolicitacaoPessoaJuridicaItemID == SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridicaItemID).ArtID = SolicitacaoProfissionalSistema.ArtID;
                Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.First(r => r.SolicitacaoPessoaJuridicaItemID == SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridicaItemID).ConstaComoResponsavelNaCertidao = SolicitacaoProfissionalSistema.ConstaComoResponsavelNaCertidao;
                Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.First(r => r.SolicitacaoPessoaJuridicaItemID == SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridicaItemID).RequerExcepcionalidade = SolicitacaoProfissionalSistema.RequerExcepcionalidade;
                Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.First(r => r.SolicitacaoPessoaJuridicaItemID == SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridicaItemID).SolicitacaoExcepcionalidadeID = SolicitacaoProfissionalSistema.SolicitacaoExcepcionalidadeID;
            }
            else
            {
                SolicitacaoProfissionalSistema.Art = null;
                Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.Add(SolicitacaoProfissionalSistema);
            }
            
            Entidade.InformarUsuarioEDataAtualizacao(UsuarioLogado.UsuarioID);
            EhValido = repository.Atualizar(Entidade);
            AdicionarMensagem(EhValido ? "Operação realizada com sucesso!" : "Não foi possivel gerar a solicitação!", EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);

            foreach (var responsavelTecnico in Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.Where(x => x.ResponsavelTecnico == null || x.TituloProfissional == null || (x.SolicitacaoExcepcionalidade == null && x.SolicitacaoExcepcionalidadeID.HasValue)))
            {
                responsavelTecnico.ResponsavelTecnico = responsavelTecnico.ResponsavelTecnico ?? profissionalSistemaBusiness.Obter(responsavelTecnico.ProfissionalSistemaID);
                if (responsavelTecnico.TituloProfissionalID.HasValue)
                    responsavelTecnico.TituloProfissional = responsavelTecnico.TituloProfissional ?? tituloProfissionalBusiness.Obter(responsavelTecnico.TituloProfissionalID.Value);
                if (responsavelTecnico.SolicitacaoExcepcionalidadeID.HasValue)
                    responsavelTecnico.SolicitacaoExcepcionalidade = responsavelTecnico.SolicitacaoExcepcionalidade ?? Obter(responsavelTecnico.SolicitacaoExcepcionalidadeID.Value);
            }
        }

        public bool EstadoValidoExclusaoResponsavelTecnico(int pessoaJuridicaID, int[] responsavelIDExcluir, IEnumerable<QuadroTecnico> responsaveisTecnicos, bool processo = false)
        {
            if (!responsavelIDExcluir.Any())
                AdicionarQuebraDeRegra("Informe ao menos um Responsável Técnico!");
            else
            {
                pessoaJuridicaBusiness.Obter(pessoaJuridicaID);
                var msgArts = string.Empty;
                foreach (var responsavelID in responsavelIDExcluir.Where(x => Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.All(r => r.ProfissionalSistemaID != x)))
                {
                    var qt = responsaveisTecnicos.First(x => x.ProfissionalPessoaID == responsavelID && x.SituacaoValorID == ESituacao.ATIVO);
                    if (!processo)
                    {
                        int? tituloProfissionalID = null;
                        if (qt.ResponsavelTecnicoProcessoPessoaJuridicaID.HasValue)
                            tituloProfissionalID = qt.ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissionalID;
                        else if (qt.ProfissionalSistema.TitulosValidos.Count() == 1)
                            tituloProfissionalID = qt.ProfissionalSistema.TitulosValidos.First().TituloProfissionalID;

                        Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.Add(new SolicitacaoPessoaJuridicaItem { ProfissionalSistemaID = responsavelID, TituloProfissionalID = tituloProfissionalID, NumeroArt = qt.NumeroART, ArtID = qt.ArtID });
                    }

                    var arts = artGaleraBusiness.ObterTodosCargoFuncaoNaoBaixadas(qt.EmpresaSistema.CpfCnpj, qt.ProfissionalSistema.CpfCnpj).Aggregate(string.Empty, (current, art) => current + (string.IsNullOrWhiteSpace(current) ? art.NumeroArt : $" / {art.NumeroArt}"));

                    if (!string.IsNullOrWhiteSpace(arts))
                    {
                        arts = $"<p>Profissional: {qt.ProfissionalSistema.Nome} / ART's : {arts}</p>";
                        msgArts += arts;
                    }
                }

                if (!string.IsNullOrWhiteSpace(msgArts))
                    AdicionarMensagem($"Para os Profissionais abaixo a(s) art(s) deverão ser baixadas pelo sistema legado!<br>{msgArts}", ETipoMensagem.AVISO);
            }

            return EhValido;
        }

        public void SolicitacaoExclusaoResponsavelTecnico(int[] responsavelIDExcluir)
        {
            if (Entidade.SolicitacaoID == 0)
            {
                AdicionarQuebraDeRegra("Informe a solicitação!");
                return;
            }
            Entidade = Obter(Entidade.SolicitacaoID);
            pessoaJuridicaBusiness.UsuarioLogado = UsuarioLogado;
            var responsaveisTecnicos = pessoaJuridicaBusiness.ObterResponsaveisTecnicos(Entidade.PessoaID).ToList();

            if (!EstadoValidoExclusaoResponsavelTecnico(UsuarioLogado.PessoaJuridicaID.Value, responsavelIDExcluir, responsaveisTecnicos)) return;

            using (var transacao = new TransactionScope())
            {
                foreach (var solicitacaoPessoaJuridicaItemID in Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.Where(solicitacaoPessoaJuridicaItem => !responsavelIDExcluir.Contains(solicitacaoPessoaJuridicaItem.ProfissionalSistemaID) && solicitacaoPessoaJuridicaItem.ProfissionalParaExclusao).Select(spji => spji.SolicitacaoPessoaJuridicaItemID).ToList())
                {
                    var solicitacaoPessoaJuridicaItem = Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.First(x => x.SolicitacaoPessoaJuridicaItemID == solicitacaoPessoaJuridicaItemID);
                    Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.Remove(solicitacaoPessoaJuridicaItem);
                    foreach (var solicitacaoItemID in solicitacaoPessoaJuridicaItem.Anexos.Select(x => x.SolicitacaoItemID).ToList())
                    {
                        anexoBusiness.Entidade = anexoBusiness.Obter(solicitacaoItemID, typeof(SolicitacaoItem).FullName);
                        if (anexoBusiness.Entidade != null)
                            anexoBusiness.Cancelar();

                        solicitacaoItemRepository.Remover(solicitacaoPessoaJuridicaItem.Anexos.First(x => x.SolicitacaoItemID == solicitacaoItemID));
                    }
                    solicitacaoPessoaJuridicaItemBusiness.Excluir(solicitacaoPessoaJuridicaItemID);
                }

                if (repository.Atualizar(Entidade))
                {
                    if (responsaveisTecnicos.Select(rt => rt.ProfissionalPessoaID).All(r => responsavelIDExcluir.Any(id => id == r)))
                        AdicionarMensagem("Todos os responsáveis técnicos foram inclusos na solicitação, a partir da aprovação da solicitação a empresa tem o prazo de 10 dia para apresentar um novo responsável técnico!", ETipoMensagem.AVISO);

                    transacao.Complete();
                    AdicionarMensagem("Operação realizada com sucesso!", ETipoMensagem.SUCESSO);
                }
                else
                {
                    AdicionarMensagem("Não foi possivel gerar a solicitação!", ETipoMensagem.ERRO);
                    EhValido = false;
                }
            }

            foreach (var responsavelTecnico in Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.Where(x => x.ResponsavelTecnico == null || x.TituloProfissional == null))
            {
                responsavelTecnico.ResponsavelTecnico = responsavelTecnico.ResponsavelTecnico ?? profissionalSistemaBusiness.Obter(responsavelTecnico.ProfissionalSistemaID);
                if (responsavelTecnico.TituloProfissionalID.HasValue)
                    responsavelTecnico.TituloProfissional = responsavelTecnico.TituloProfissional ?? tituloProfissionalBusiness.Obter(responsavelTecnico.TituloProfissionalID.Value);
            }
        }

        public void Cancelar(int id)
        {
            Entidade = Obter(id);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Solicitação não encontrada!");
                return;
            }

            if (Entidade.SituacaoValorID != ESituacaoSolicitacao.PENDENTE)
            {
                AdicionarQuebraDeRegra("Solicitação não está pendente!");
                return;
            }

            Entidade.Cancelar(UsuarioLogado.UsuarioID);

            if (!Entidade.EhValido) 
            {
                AdicionarQuebrasDeRegra(Entidade.ObterMensagens());
                return;
            }
            
            EhValido = repository.Atualizar(Entidade);
            AdicionarMensagem(EhValido ? "Solicitação cancelada com sucesso!" : "Não foi possivel cancelar a solicitação!", EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
        }

        public void GerarBoletoFinanceiro(int id, IGeraAnuidadeEmpresaApplication geraAnuidadeEmpresaApp)
        {
            Entidade = Obter(id);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Solicitação não encontrado!");
                return;
            }

            if (!Entidade.PodeEmitirBoleto)
            {
                AdicionarQuebraDeRegra("Solicitação não existe boleto não gerado!");
                return;
            }

            var tituloPessoaJuridicaBusiness = new TituloPessoaJuridicaBusiness
            {
                UsuarioLogado = UsuarioLogado
            };


            if (Entidade.ServicoID == (int)EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica)
            {
                var dataSolicitacao = Entidade.Situacoes.First(x => new[] { ESituacaoSolicitacao.AGUARDANDO_DOCUMENTAÇÃO, ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO, ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO }.Contains(x.SituacaoValorID)).DataCadastro;

                using (var transacao = new TransactionScope())
                {
                    if (Today.Year != dataSolicitacao.Year)
                    {
                        geraAnuidadeEmpresaApp.GerarDividaAnuidadeProporcional(Entidade.PessoaID, ETipoAnuidade.Proporcional_de_Interrupção, dataSolicitacao.Year, (EMes)dataSolicitacao.Month, UsuarioLogado);
                        if (!geraAnuidadeEmpresaApp.Entidade.EhValido)
                        {
                            AdicionarQuebrasDeRegra(geraAnuidadeEmpresaApp.Entidade.ObterMensagens());
                            return;
                        }

                        var totalDuodecimos = geraAnuidadeEmpresaApp.Entidade.AnuidadesEmpresaAtivas.Last().QuantidadeDuodecimo ?? 0;
                        AdicionarMensagem($"Foi gerada uma dívida de {ETipoAnuidade.Proporcional_de_Interrupção.Descricao()} para o exercício de {dataSolicitacao.Year} de {totalDuodecimos} duodécimo{(totalDuodecimos > 1 ? "s" : string.Empty)}, a mesma deve ser renegociada!", ETipoMensagem.INFORMATIVO);
                    }
                    else
                    {
                        geraAnuidadeEmpresaApp.GerarAnuidadeCancelamento(Entidade.PessoaID, dataSolicitacao.Year, (EMes)dataSolicitacao.Month, UsuarioLogado);
                        AdicionarMensagens(geraAnuidadeEmpresaApp.Entidade.ObterMensagens());
                    }

                    EhValido = geraAnuidadeEmpresaApp.Entidade.EhValido;
                    if (EhValido && geraAnuidadeEmpresaApp.Entidade.Saldo > 0)
                    {
                        EhValido = repository.InserirTitulo(Entidade, geraAnuidadeEmpresaApp.Entidade.TituloID);
                        if (!EhValido) AdicionarQuebraDeRegra("Não foi possível associar a anuidade a solicitação!");
                    }

                    if (!EhValido)
                    {
                        LimparMensagem(ETipoMensagem.SUCESSO);
                        transacao.Dispose();
                    }
                    else
                        transacao.Complete();
                }
            }
            else
            {
                tituloPessoaJuridicaBusiness.MontarTitulos(Entidade, false);

                if (!tituloPessoaJuridicaBusiness.EhValido)
                {
                    AdicionarMensagens(tituloPessoaJuridicaBusiness.ObterMensagens());
                    EhValido = false;
                    return;
                }

                Entidade.Titulos = tituloPessoaJuridicaBusiness.TitulosGerados;

                if (!tituloPessoaJuridicaBusiness.TitulosGerados.Any())
                {
                    AdicionarMensagem("Não existe boleto pendente de geração!", ETipoMensagem.AVISO);
                    return;
                }

                Entidade.InformarUsuarioEDataAtualizacao(UsuarioLogado.UsuarioID);                
                EhValido = repository.Atualizar(Entidade);

            }
            if (EhValido)
                AdicionarMensagem("Boleto da Solicitação gerado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possivel Gerar o Boleto da  solicitação!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void ExcluirResponsavelTecnico(int solicitacaoID, int solicitacaoPessoaJuridicaItemID)
        {
            if (solicitacaoPessoaJuridicaItemID == 0)
            {
                AdicionarQuebraDeRegra("Informe a solicitação!");
                return;
            }

            Entidade = Obter(solicitacaoID);

            using (var transacao = new TransactionScope())
            {
                var sps = Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.First(s => s.SolicitacaoPessoaJuridicaItemID == solicitacaoPessoaJuridicaItemID);
                var itens = Entidade.Itens.Where(i => i.SolicitacaoPessoaJuridicaItemID == sps.SolicitacaoPessoaJuridicaItemID).Select(i => i.SolicitacaoItemID).ToList();
                foreach (var item in itens)
                {
                    solicitacaoItemRepository.Remover(Entidade.Itens.First(i => i.SolicitacaoItemID == item));
                    foreach (var anexo in anexoBusiness.ObterAnexosSemArquivo(item, typeof(SolicitacaoItem).FullName))
                    {
                        anexoBusiness.UsuarioLogado = UsuarioLogado;
                        anexoBusiness.Entidade = anexo;
                        anexoBusiness.Cancelar();
                    }
                }
                Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.Remove(sps);
                solicitacaoPessoaJuridicaItemBusiness.Excluir(solicitacaoPessoaJuridicaItemID);

                if (repository.Atualizar(Entidade))
                {
                    AdicionarMensagem("Operação realizada com sucesso!", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                {
                    AdicionarMensagem("Não foi possivel gerar a solicitação!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                }
            }
        }

        public void ObterPorSolicitacaoItemID(int solicitacaoItemID)
        {
            Entidade = repository.Obter(_ => _.Itens.Any(x => x.SolicitacaoItemID == solicitacaoItemID));

            if (Entidade == null)
                AdicionarQuebraDeRegra("Solicitação não encontrada");
        }

        public void AdicionarItem(SolicitacaoItem item, string nomeBanco)
        {
            var now = Now;
            anexoBusiness.UsuarioLogado = UsuarioLogado;
            if (item.TipoAnexoValorID == 0 || item.Anexo?.Arquivo == null)
            {
                AdicionarQuebraDeRegra("Anexo não identificado");
                return;
            }

            item.Anexo.VerificaSeOAnexoNaoEhMaiorQueTamanhoMaximoPadrao();

            if (!item.Anexo.EhValido)
            {
                AdicionarQuebrasDeRegra(item.Anexo.ObterMensagens());
                return;
            }


            Entidade = Obter(item.SolicitacaoID);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Solicitação não encontrada!");
                return;
            }

            if (Entidade.Servico.AnexosAtivos.Any(x => x.TipoAnexoValorID == item.TipoAnexoValorID && !x.EhMultiplo))
            {
                foreach (var itemAnterior in Entidade.Itens.Where(x => x.TipoAnexoValorID == item.TipoAnexoValorID && x.SituacaoValorID == ESituacao.ATIVO && x.SolicitacaoPessoaJuridicaItemID == item.SolicitacaoPessoaJuridicaItemID))
                {
                    itemAnterior.Cancelar(UsuarioLogado.UsuarioID);
                    anexoBusiness.Cancelar(itemAnterior.SolicitacaoItemID, typeof(SolicitacaoItem).FullName);
                }
            }

            item.InformarSituacaoUsuarioDataCadastro(UsuarioLogado.UsuarioID);

            Entidade.Itens.Add(item);

            using (var transacao = new TransactionScope())
            {
                EhValido = repository.Atualizar(Entidade);
                if (EhValido)
                {
                    anexoBusiness.UsuarioLogado = UsuarioLogado;
                    item.Anexo.NomeTabela = typeof(SolicitacaoItem).FullName;
                    item.Anexo.ChavePrimariaTabela = item.SolicitacaoItemID;
                    anexoBusiness.Entidade = item.Anexo;
                    anexoBusiness.Inserir(nomeBanco);
                    if (!anexoBusiness.EhValido)
                    {
                        AdicionarMensagens(anexoBusiness.ObterMensagens());
                        EhValido = false;
                    }
                }

                if (EhValido)
                {
                    AdicionarMensagem("Arquivo salvo com sucesso!", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                {
                    AdicionarMensagem("Não foi possível salvar o arquivo!", ETipoMensagem.ERRO);
                    EhValido = false;
                    transacao.Dispose();
                }
            }
        }

        public void CancelarItem(SolicitacaoItem item)
        {
            anexoBusiness.UsuarioLogado = UsuarioLogado;
            if (item.TipoAnexoValorID == 0)
            {
                AdicionarQuebraDeRegra("Anexo não identificado");
                return;
            }

            ObterPorSolicitacaoItemID(item.SolicitacaoItemID);
            if (!EhValido) return;

            if (!Entidade.Itens.Any(si => si.TipoAnexoValorID == item.TipoAnexoValorID && si.SituacaoValorID == ESituacao.ATIVO && si.SolicitacaoItemID == item.SolicitacaoItemID))
                return;

            foreach (var itemAnterior in Entidade.Itens.Where(si => si.TipoAnexoValorID == item.TipoAnexoValorID && si.SituacaoValorID == ESituacao.ATIVO && si.SolicitacaoItemID == item.SolicitacaoItemID))
            {
                itemAnterior.SituacaoValorID = ESituacao.CANCELADO;
                itemAnterior.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
                itemAnterior.DataAtualizacao = Now;
                anexoBusiness.Cancelar(itemAnterior.SolicitacaoItemID, typeof(SolicitacaoItem).FullName);
            }

            EhValido = repository.Atualizar(Entidade);
            if (EhValido)
                AdicionarMensagem("Arquivo removido com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível remover o arquivo!", ETipoMensagem.ERRO);
        }

        public void ValidarAnexos(Solicitacao solicitacao)
        {
            foreach (var item in solicitacao.Servico.AnexosAtivos.Where(sa => !sa.Opcional && !sa.AnexoItem))
            {
                var pessoaJuridica = solicitacao.Pessoa as PessoaJuridica;
                if (pessoaJuridica.Matriz != null && pessoaJuridica.Matriz.EnderecosValidos.First().Municipio.UnidadeFederativaID == (int)EUF.MS && new[]
                    {
                        EServicoPessoaJuridica.Registro_de_Entidade_de_Classe,
                        EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino,
                        EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                        EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio,
                        EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial
                    }.Contains((EServicoPessoaJuridica)solicitacao.ServicoID)) continue;

                if (item.TipoAnexoValorID == ETipoAnexoServico.Certidão_Expedida_pelo_CREA_de_origem_dentro_da_validade
                    && solicitacao.Pessoa.EnderecosValidos.All(x => x.Municipio.UnidadeFederativaID == (int)EUF.MS)) continue;

                if (!solicitacao.Itens.Any(x => x.TipoAnexoValorID == item.TipoAnexoValorID && x.SituacaoValorID == ESituacao.ATIVO))
                    AdicionarQuebraDeRegra("Anexe: " + item.TipoAnexoValorID.ToString().FormatarNomeEnum() + "!");
            }

            // valida se teve alguma solicitacao item que nao subiu anexo
            if (solicitacao.ItensConferencia != null)
            {
                foreach (var item in solicitacao.ItensConferencia)
                {
                    var anexo = anexoBusiness.Obter(item.SolicitacaoItemID, typeof(SolicitacaoItem).FullName);
                    if (anexo == null)
                        AdicionarQuebraDeRegra($"Anexe/remova o item em branco do anexo tipo: {item.TipoAnexoValorID.ToString().FormatarNomeEnum()}!");
                }
            }
        }

        public void ValidarAnexosProfissional(int id)
        {
            ObterSolicitacaoPessoaJuridicaItem(id);
            Domain.Logic.Entities.Cadastro.PF.PessoaFisica pf = SolicitacaoProfissionalSistema.ResponsavelTecnico;
            var es = SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridica.Solicitacao.Pessoa as EmpresaSistema;

            foreach (var item in SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridica.Solicitacao.Servico.AnexosAtivos.Where(sa => !sa.Opcional && sa.AnexoItem))
            {
                if (new[]
                {
                    EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                    EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio,
                    EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                    EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial,
                    EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico
                }.Contains((EServicoPessoaJuridica)SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridica.Solicitacao.ServicoID))
                {
                    //Tarefa nº 42897
                    //if (SolicitacaoProfissionalSistema.VinculoEmpregaticioValorID == EVinculoEmpregaticio.SÓCIO)
                    //    continue;
                    //if (SolicitacaoProfissionalSistema.FormaContratacaoValorID.HasValue && !new[] { EFormaContratacao.CLT, EFormaContratacao.CONTRATO_DE_PRESTAÇÃO_DE_SERVIÇO }.Contains(SolicitacaoProfissionalSistema.FormaContratacaoValorID.Value))
                    //continue;

                    if (SolicitacaoProfissionalSistema.FormaContratacaoValorID == EFormaContratacao.ESTATUTÁRIO || es != null && es.TipoEmpresaSistemaValorID == ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO) continue;

                    //Tarefa nº 42897
                    if ((SolicitacaoProfissionalSistema.VinculoEmpregaticioValorID == EVinculoEmpregaticio.SÓCIO || SolicitacaoProfissionalSistema.FormaContratacaoValorID == EFormaContratacao.SÓCIO)
                        && item.TipoAnexoValorID != ETipoAnexoServico.ART_de_Cargo_e_Função_____devidamente_assinada_________) continue;
                }

                if (new[]
                {
                    EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços,
                    EServicoPessoaJuridica.Visto_para_Licitação
                }.Contains((EServicoPessoaJuridica)SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridica.Solicitacao.ServicoID)
                && item.TipoAnexoValorID == ETipoAnexoServico.Declaração_de_Residência_Profissional_em_Mato_Grosso_do_Sul)
                {
                    if (!SolicitacaoProfissionalSistema.ConstaComoResponsavelNaCertidao && !SolicitacaoProfissionalSistema.Anexos.Any(x => x.TipoAnexoValorID == item.TipoAnexoValorID && x.SituacaoValorID == ESituacao.ATIVO))
                        AdicionarQuebraDeRegra($"Anexe o(a) {item.TipoAnexoValorID.Descricao()} d{(pf.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {pf.Nome}!");

                    continue;
                }

                if (!SolicitacaoProfissionalSistema.Anexos.Any(x => x.SolicitacaoPessoaJuridicaItemID == id && x.TipoAnexoValorID == item.TipoAnexoValorID && x.SituacaoValorID == ESituacao.ATIVO))
                    AdicionarQuebraDeRegra($"Anexe: {item.TipoAnexoValorID.Descricao()} d{(pf.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {pf.Nome}!");
            }
        }

        /// <summary>
        /// Verifica se a solicitação está com a situação 'PENDENTE', 'DOCUMENTO NÃO CONFERE', para poder ser alterada
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public void PermiteAlteracaoSolicitacao(int id)
        {
            if (id == 0)
                return;

            if (UsuarioLogado == null)
            {
                EhValido = false;
                return;
            }

            Entidade = repository.Obter(s => s.SolicitacaoID == id);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Solicitação não encontrada!");
                return;
            }
            if (UsuarioLogado.GrupoAcessoID == (int)EGrupoAcesso.EXTERNO && Entidade.UsuarioCadastroID != UsuarioLogado.UsuarioID)
                AdicionarQuebraDeRegra($"Solicitação não pertence ao usuario {UsuarioLogado.Nome}!");
            else if (!new[] { ESituacaoSolicitacao.PENDENTE, ESituacaoSolicitacao.DOCUMENTO_NÃO_CONFERE }.Contains(Entidade.SituacaoValorID))
                AdicionarQuebraDeRegra($"A Solicitação não poder ser alterada pois a sua situação não se encontra mais {ESituacao.PENDENTE.Descricao()} ou {ESituacao.DOCUMENTO_NÃO_CONFERE.Descricao()}!");
        }

        public new bool ExisteRelatorio()
        {
            return repository.Existe(x => x.SolicitacaoID == EntidadeRelatorio.ID);
        }

        public EmissorDeRelatorio EmitirRelatorioEtiqueta()
        {
            var relatorio = new EmissorDeRelatorio();
            relatorio.AdicionarParametro("id", EntidadeRelatorio.ID.ToString());
            relatorio.Formato = EntidadeRelatorio.Formato;
            relatorio.Arquivo = UrlEtiquetaRelatorio;
            return relatorio;
        }

        public void ObterSolicitacaoPessoaJuridicaItem(int id)
        {
            SolicitacaoProfissionalSistema = solicitacaoPessoaJuridicaItemBusiness.Obter(id);
        }

        public void ValidarResponsavelTecnicos(Solicitacao solicitacao, IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApp, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {
            if (!solicitacao.DeveValidarResponsaveisTecnicos()) return;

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
                EstadoValidoResponsavelTecnicoParaInclusao(item, (EServicoPessoaJuridica)solicitacao.ServicoID, validaAnuidadeProfissionalApp, true, faixaPontuacaoEmpresaEspecialApp);
                ValidarAnexosProfissional(item.SolicitacaoPessoaJuridicaItemID);
            }
        }

        public int CalcularPontuacaoEmpresa(EGrauRisco grauRisco, int solicitacaoID, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {
            Entidade = Obter(solicitacaoID);
            var pontuacaoCalculadaEmpresa = faixaPontuacaoEmpresaEspecialApp.CalcularPontuacaoEmpresa(Entidade.SolicitacaoPessoaJuridica.NumeroEmpregados ?? 0, ((PessoaJuridica)Entidade.Pessoa).CapitalSocial ?? 0, grauRisco);
            if (pontuacaoCalculadaEmpresa.EhValido) return pontuacaoCalculadaEmpresa.Ponto;

            EhValido = false;
            AdicionarMensagens(pontuacaoCalculadaEmpresa.ObterMensagens());
            return 0;
        }

        private void ValidaPendenciaGalera(string cnpj)
        {
            var es = empresaSistemaBusiness.ObterPorNomeCnpj(cnpj).First();
            if (es != null)
                EhValido = !artGaleraBusiness.ExisteArtEmAbertoEmpresaContratada(cnpj, es.ProfissionaisQuadroTecnicoValidos.Select(x => x.ProfissionalSistema.CpfCnpj).ToList());
            else
                EhValido = !artGaleraBusiness.ExisteArtEmAbertoEmpresaContratada(cnpj);

            if (!EhValido)
                AdicionarQuebraDeRegra("Empresa possui ART não baixada no sistema legado!");

            //var galeraAutoInfracaoBusiness = new AutoInfracaoProcessoGaleraBusiness();

            //if (galeraAutoInfracaoBusiness.ExisteAINaoRegularizado(cnpj))
            //{
            //    AdicionarQuebraDeRegra("Empresa possui auto de infração em aberto no sistema legado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            //    EhValido = false;
            //}

            //if (galeraAutoInfracaoBusiness.ExisteProcessoNaoRegularizado(cnpj))
            //{
            //    AdicionarQuebraDeRegra("Empresa possui processo em aberto no sistema legado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            //    EhValido = false;
            //}

            if (EhValido) return;

            AdicionarQuebraDeRegra("Regularize seus débitos para prosseguir com a solicitação!");
        }
        private void ValidarDataLimiteArt(SolicitacaoPessoaJuridicaItem solicitacaoPessoaJuridicaItem, EServicoPessoaJuridica servicoPJ)
        {
            //TFS 3115
            if (!solicitacaoPessoaJuridicaItem.DeveInformarART(servicoPJ, solicitacaoPessoaJuridicaItem.SolicitacaoPessoaJuridica.Solicitacao.Pessoa as EmpresaSistema) && string.IsNullOrWhiteSpace(solicitacaoPessoaJuridicaItem.NumeroArt)) return;

            var dataLimite = Now;
            dataLimite = dataLimite.AddMonths(-6);
            var art = _artRepository.ObterPorNumero(solicitacaoPessoaJuridicaItem.NumeroArt);
            var cpf = solicitacaoPessoaJuridicaItem.ResponsavelTecnico?.Cpf ?? profissionalSistemaBusiness.Obter(solicitacaoPessoaJuridicaItem.ProfissionalSistemaID)?.Cpf;
            var artGalera = artGaleraBusiness.ObterPorNumero(solicitacaoPessoaJuridicaItem.NumeroArt, cpf);

            if (art == null && artGalera == null)
            {
                AdicionarQuebraDeRegra("ART não encontrada!");
                return;
            }

            if (art != null)
            {
                if (art.DataConclusao.Value < dataLimite && servicoPJ != EServicoPessoaJuridica.Regularização)
                {
                    AdicionarQuebraDeRegra($"A Data {art.DataConclusao.DateToStr()} da ART N° {art.Numero} é inferior á o período mínimo de 6 meses, informe uma ART com a Data maior ou igual á {dataLimite.ToShortDateString()}!");
                    return;
                }

                if (art.SituacaoValorID == ESituacaoART.ATIVA) return;

                AdicionarQuebraDeRegra($"Só é possível vincular ART's que estejam ativas e a ART {art.Numero} esta {art.SituacaoValorID.Descricao()}!");
                return;
            }

            if (artGalera.DataCadastro < dataLimite && servicoPJ != EServicoPessoaJuridica.Regularização)
            {
                AdicionarQuebraDeRegra($"A Data {artGalera.DataCadastro.DateToStr()} da ART N° {artGalera.NumeroArt} é inferior á o período mínimo de 6 meses, informe uma ART com a Data maior ou igual á {dataLimite.ToShortDateString()}!");
                return;
            }

            if (artGalera.SituacaoAtual == (byte)ESituacaoArtGalera.VÁLIDA) return;

            AdicionarQuebraDeRegra($"Só é possível vincular ART's que estejam ativas e a ART {artGalera.NumeroArt} esta {((ESituacaoArtGalera)artGalera.SituacaoAtual).Descricao()}!");
        }
        private void PreencherCampoArtResponsavelTecnico(EServicoPessoaJuridica servicoPJ)
        {
            if (SolicitacaoProfissionalSistema.Art != null || string.IsNullOrWhiteSpace(SolicitacaoProfissionalSistema.NumeroArt)) return;

            ////TFS 3115
            //if (!SolicitacaoProfissionalSistema.DeveInformarART(servicoPJ, SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridica.Solicitacao.Pessoa as EmpresaSistema) && ) return;

            var art = _artRepository.ObterPorNumero(SolicitacaoProfissionalSistema.NumeroArt);
            if (art != null)
                SolicitacaoProfissionalSistema.InformarART(art);
        }
        private void VincularResponsaveisSolicitacaoConversaoVistoParaRegistro(Solicitacao solicitacao)
        {
            var empresaSistema = empresaSistemaBusiness.Obter(solicitacao.PessoaID);
            var solicitacoesDeVistoInclusaoResponsavelTecnicoConfirmadas = repository.ObterSomente(x => x.SituacaoValorID == ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO
                && x.PessoaID == solicitacao.PessoaID
                && new[]
                {
                    EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços,
                    EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico
                }.Contains((EServicoPessoaJuridica)x.ServicoID));

            foreach (var solicitacaoConfirmada in solicitacoesDeVistoInclusaoResponsavelTecnicoConfirmadas)
            {
                foreach (var responsavel in solicitacaoConfirmada.SolicitacaoPessoaJuridica.ResponsaveisTecnicos)
                {
                    if (solicitacao.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.Any(rt => rt.ProfissionalSistemaID == responsavel.ProfissionalSistemaID)
                        || !empresaSistema.ProfissionaisQuadroTecnico.Any(pqt => pqt.SituacaoValorID == ESituacao.ATIVO && pqt.ProfissionalPessoaID == responsavel.ProfissionalSistemaID)) continue;

                    var solicitacaoPessoaJuridicaItem = new SolicitacaoPessoaJuridicaItem
                    {
                        ProfissionalSistemaID = responsavel.ProfissionalSistemaID,
                        ArtID = responsavel.ArtID,
                        NumeroArt = responsavel.NumeroArt,
                        CargaHorariaTrabalhoDiaria = responsavel.CargaHorariaTrabalhoDiaria,
                        CargoDesempenhoValorID = responsavel.CargoDesempenhoValorID,
                        ConstaComoResponsavelNaCertidao = responsavel.ConstaComoResponsavelNaCertidao,
                        FormaContratacaoValorID = responsavel.FormaContratacaoValorID,
                        ProlaboreRemuneracao = responsavel.ProlaboreRemuneracao,
                        RequerExcepcionalidade = responsavel.RequerExcepcionalidade,
                        TituloProfissionalID = responsavel.TituloProfissionalID,
                        VinculoEmpregaticioValorID = responsavel.VinculoEmpregaticioValorID
                    };
                    solicitacao.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.Add(solicitacaoPessoaJuridicaItem);
                }
            }
        }
        private void ValidarCancelamentoEmpresaSistema(EmpresaSistema empresaSistema)
        {
            ValidaPendenciaGalera(empresaSistema.CpfCnpj);
            if (artBusiness.ExistemArtsAtivasPorContratante(empresaSistema.CpfCnpj, empresaSistema.ProfissionaisQuadroTecnicoValidos.Select(x => x.ProfissionalSistema.CpfCnpj).ToList()))
                AdicionarQuebraDeRegra("Empresa não pode solicitar interrupção, pois possui ART's ativas no sistema!");

            if (!EhValido) return;

            if (empresaSistema.AnuidadeDoExercicioEstaPaga()) return;

            var anuidade = empresaSistema.AnuidadesEmpresaValidas.FirstOrDefault(x => x.Ano == Today.Year)?.Titulo;

            if (anuidade != null && anuidade.TotalParcelas > 1 && anuidade.ValorPagoSemDesconto > 0 && anuidade.Saldo > 0)
                AdicionarMensagem($"Existe parcelamento para a anuidade vigente e as seguintes parcelas já foram pagas: '{string.Join(",", anuidade.Movimentos.Select(m => m.Guia.NumeroParcela).Distinct().OrderBy(x => x))}'. Caso você prossiga com está solicitação o restante do parcelamento será cancelado e o valor do duodécimo será calculado e se o valor calculado for maior que o valor já pago será gerado um novo boleto com o valor devido referente ao duodécimo restante a pagar!", ETipoMensagem.AVISO);
        }
        private void EstadoValidoResponsavelTecnico(SolicitacaoPessoaJuridicaItem solicitacaoPessoaJuridicaItem, EServicoPessoaJuridica servicoPJ, IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApp, bool processo, bool ehSubstituicaoOuAlteracaoDoResponsavel, string numeroArt, bool vincularExcepcionalidade, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {
            EstadoValidoResponsavelTecnico(solicitacaoPessoaJuridicaItem, servicoPJ);
            if (!EhValido) return;

            if (!ehSubstituicaoOuAlteracaoDoResponsavel || solicitacaoPessoaJuridicaItem.NumeroArt != numeroArt)
                ValidarDataLimiteArt(solicitacaoPessoaJuridicaItem, servicoPJ);

            VerificaSeResponsavelTecnicoJaFoiAdicionado(solicitacaoPessoaJuridicaItem, processo);
            EstadoValidoResponsavelTecnicoAnuidadeExcepcionalidade(solicitacaoPessoaJuridicaItem, validaAnuidadeProfissionalApp, vincularExcepcionalidade, faixaPontuacaoEmpresaEspecialApp);
        }
        private void EstadoValidoResponsavelTecnicoParaInclusao(SolicitacaoPessoaJuridicaItem solicitacaoPessoaJuridicaItem, EServicoPessoaJuridica servicoPJ, IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApp, bool vincularExcepcionalidade, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {
            EstadoValidoResponsavelTecnico(solicitacaoPessoaJuridicaItem, servicoPJ);
            if (!EhValido) return;

            ValidarDataLimiteArt(solicitacaoPessoaJuridicaItem, servicoPJ);
            VerificaSeResponsavelTecnicoJaFoiAdicionado(solicitacaoPessoaJuridicaItem, false);
            EstadoValidoResponsavelTecnicoExcepcionalidade(solicitacaoPessoaJuridicaItem, vincularExcepcionalidade, faixaPontuacaoEmpresaEspecialApp);
            //EstadoValidoResponsavelTecnicoValidarAnuidadeProfissional(solicitacaoPessoaJuridicaItem.ProfissionalSistemaID, validaAnuidadeProfissionalApp, false);
        }
        private void EstadoValidoResponsavelTecnicoAnuidadeExcepcionalidade(SolicitacaoPessoaJuridicaItem solicitacaoPessoaJuridicaItem, IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApp, bool vincularExcepcionalidade, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {
            EstadoValidoResponsavelTecnicoExcepcionalidade(solicitacaoPessoaJuridicaItem, vincularExcepcionalidade, faixaPontuacaoEmpresaEspecialApp);
            if (!EhValido) return;

            //EstadoValidoResponsavelTecnicoValidarAnuidadeProfissional(solicitacaoPessoaJuridicaItem.ProfissionalSistemaID, validaAnuidadeProfissionalApp, true);
        }
        private void EstadoValidoResponsavelTecnicoExcepcionalidade(SolicitacaoPessoaJuridicaItem solicitacaoPessoaJuridicaItem, bool vincularExcepcionalidade, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {
            //if (solicitacaoPessoaJuridicaItem.RequerExcepcionalidade
            //    && solicitacaoPessoaJuridicaItem.VincularSolicitacaoExcepcionalidade
            //    && solicitacaoPessoaJuridicaItem.SolicitacaoExcepcionalidadeID.HasValue
            //    && solicitacaoBusiness.SolicitacaoExcepcionalidadeJaUtilizada(solicitacaoPessoaJuridicaItem.SolicitacaoPessoaJuridica.SolicitacaoID, solicitacaoPessoaJuridicaItem.SolicitacaoExcepcionalidadeID.Value))
            //    AdicionarQuebraDeRegra("Esta Solicitação de Excepcionalidade já foi utilizada!");
            //if (!EhValido) return;

            var profissionalSistemaBusiness = new ProfissionalSistemaBusiness();
            var profissionalSistema = solicitacaoPessoaJuridicaItem.ResponsavelTecnico ?? profissionalSistemaBusiness.Obter(solicitacaoPessoaJuridicaItem.ProfissionalSistemaID);

            var empresaSistemaEspecialBusiness = new EmpresaSistemaEspecialBusiness();
            if (empresaSistemaEspecialBusiness.DeveValidarPorSomaDePontos((EServicoPessoaJuridica)solicitacaoPessoaJuridicaItem.SolicitacaoPessoaJuridica.Solicitacao.ServicoID, profissionalSistema, solicitacaoPessoaJuridicaItem.SolicitacaoPessoaJuridica.Solicitacao.Pessoa as PessoaJuridica))
            {
                empresaSistemaEspecialBusiness.ValidarPorSomaDePontos(faixaPontuacaoEmpresaEspecialApp, profissionalSistema, solicitacaoPessoaJuridicaItem.SolicitacaoPessoaJuridica);
                if (empresaSistemaEspecialBusiness.EhValido) return;

                EhValido = false;
                AdicionarMensagens(empresaSistemaEspecialBusiness.ObterMensagens());
                return;
            }

            //solicitacaoPessoaJuridicaItem.RequerExcepcionalidade = profissionalSistemaBusiness.DeveRequererExcepcionalidade(profissionalSistema, solicitacaoPessoaJuridicaItem.SolicitacaoPessoaJuridica, solicitacaoPessoaJuridicaItem.CargaHorariaTrabalhoDiaria ?? 0, solicitacaoPessoaJuridicaItem.SolicitacaoExcepcionalidadeID);
            //if (!profissionalSistemaBusiness.EhValido)
            //{
            //    EhValido = false;
            //    AdicionarMensagens(profissionalSistemaBusiness.ObterMensagens());
            //    return;
            //}

            //if (!solicitacaoPessoaJuridicaItem.RequerExcepcionalidade || !vincularExcepcionalidade || solicitacaoPessoaJuridicaItem.SolicitacaoExcepcionalidadeID.HasValue) return;

            // AdicionarMensagens(profissionalSistemaBusiness.ObterMensagens());
        }
        private void VerificaSeResponsavelTecnicoJaFoiAdicionado(SolicitacaoPessoaJuridicaItem solicitacaoPessoaJuridicaItem, bool processo)
        {
            if (!processo
                && solicitacaoPessoaJuridicaItem.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.Any(p => p.ProfissionalSistemaID == solicitacaoPessoaJuridicaItem.ProfissionalSistemaID)
                && solicitacaoPessoaJuridicaItem.SolicitacaoPessoaJuridicaItemID == 0)
                AdicionarQuebraDeRegra("Profissional já adicionado!");
        }
        private void EstadoValidoResponsavelTecnico(SolicitacaoPessoaJuridicaItem solicitacaoPessoaJuridicaItem, EServicoPessoaJuridica servicoPJ)
        {
            var profissionalSistema = solicitacaoPessoaJuridicaItem.ResponsavelTecnico ?? profissionalSistemaBusiness.Obter(solicitacaoPessoaJuridicaItem.ProfissionalSistemaID);
            var tituloProfissional = solicitacaoPessoaJuridicaItem.TituloProfissional ?? (solicitacaoPessoaJuridicaItem.TituloProfissionalID > 0 ? tituloProfissionalBusiness.Obter(solicitacaoPessoaJuridicaItem.TituloProfissionalID.Value) : null);
            //TFS 3115
            //if (solicitacaoPessoaJuridicaItem.SolicitacaoPessoaJuridica.Solicitacao.Pessoa.PossuiRestricaoAtiva(ETipoRestricao.Impede_comprovar_o_pagamento_de_salário_minimo_profissional))
            //    solicitacaoPessoaJuridicaItem.EstadoValidoSemValidarProlaboreOuRemuneracaoComSalarioMinimo(servicoPJ,profissionalSistema, tituloProfissional);
            //else
            //    solicitacaoPessoaJuridicaItem.EstadoValido(servicoPJ,new SalarioMinimoBusiness().ObterSalarioMinimo(), profissionalSistema, tituloProfissional);
            solicitacaoPessoaJuridicaItem.EstadoValido(servicoPJ, new SalarioMinimoBusiness().ObterSalarioMinimo(), profissionalSistema, tituloProfissional);
            if (solicitacaoPessoaJuridicaItem.EhValido) return;

            EhValido = false;
            AdicionarMensagens(solicitacaoPessoaJuridicaItem.ObterMensagens());
        }
        //private void EstadoValidoResponsavelTecnicoValidarAnuidadeProfissional(int profissionalSistemaID, IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApp, bool adicionarQuebraRegra)
        //{
        //    var anuidade = validaAnuidadeProfissionalApp.Validar(profissionalSistemaID);
        //    if (anuidade.EhValido) return;

        //    if (adicionarQuebraRegra)
        //        EhValido = false;

        //    AdicionarMensagens(anuidade.ObterMensagens());
        //}
    }
}