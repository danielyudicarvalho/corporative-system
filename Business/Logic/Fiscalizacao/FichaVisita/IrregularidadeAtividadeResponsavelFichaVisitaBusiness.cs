namespace Business.Logic.Fiscalizacao.FichaVisita
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Repository.Logic.Modules.Fiscalizacao.FichaVisita;
    using Repository.Logic.Modules.IFiscalizacao.FichaVisita;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class IrregularidadeAtividadeResponsavelFichaVisitaBusiness : BaseBusiness<IrregularidadeAtividadeResponsavelFichaVisita>
    {
        private readonly IIrregularidadeAtividadeResponsavelFichaVisitaRepository repository;

        private IrregularidadeFiscalizadaBusiness _irregularidadeFiscalizadaBusiness;
        protected IrregularidadeFiscalizadaBusiness irregularidadeFiscalizadaBusiness => _irregularidadeFiscalizadaBusiness ?? (_irregularidadeFiscalizadaBusiness = new IrregularidadeFiscalizadaBusiness());

        public IrregularidadeAtividadeResponsavelFichaVisitaBusiness()
        {
            repository = new IrregularidadeAtividadeResponsavelFichaVisitaRepository();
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

        public void Remover(int id)
        {
            Entidade = Obter(id);

            if (Entidade == null)
            {
                AdicionarMensagem("Irregularidade Atividade Responsável não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            EhValido = repository.Remover(Entidade);

            if (EhValido)
                AdicionarMensagem("Irregularidade Atividade Responsável removida com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível remover a Irregularidade Atividade Responsável!", ETipoMensagem.ERRO);

        }

        public IrregularidadeAtividadeResponsavelFichaVisita Obter(int id)
        {
            return repository.Obter(x => x.IrregularidadeAtividadeID == id);
        }

        public IQueryable<IrregularidadeAtividadeResponsavelFichaVisita> ObterTodasQuePodemGerarComunicadoPorFichaDeVisita(int fichaVisitaID)
        {
            return repository.ObterTodasQuePodemGerarComunicadoPorFichaDeVisita(fichaVisitaID);
        }

        public IQueryable<IrregularidadeAtividadeResponsavelFichaVisita> ObterTodasQuePodemGerarAutoInfracaoPorFichaDeVisita(int fichaVisitaID)
        {
            return repository.ObterTodasQuePodemGerarAutoInfracaoPorFichaDeVisita(fichaVisitaID);
        }

        public void ConfiguraIrregularidadesAutomaticasResponsavelSistema(ref ResponsavelFichaVisita responsavel, DateTime dataOperacao)
        {
            //////////////////////////////////////////////////////////////
            // VERIFICA E CARREGA AS IRREGULARIDADES PARA O RESPONSAVEL //
            //////////////////////////////////////////////////////////////
            if (responsavel.EhDoSistema)
            {
                List<int> irregularidades = null;
                if (responsavel.Pessoa is ProfissionalSistema)
                {
                    //Removida pela tarefa 42996
                    //irregularidades = ObterIrregularidadesProfissionalSistema(responsavel);
                }
                else if (responsavel.Pessoa is EmpresaSistema)
                    irregularidades = ObterIrregularidadesEmpresaSistema(responsavel);

                MontarIrregularidades(ref responsavel, irregularidades, dataOperacao);
            }
        }

        public void NaoDeveGerarComunicadoOuAuto(IrregularidadeAtividadeResponsavelFichaVisita irregularidade)
        {
            irregularidade.DeveGerarComunicado = false;
            irregularidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            irregularidade.DataAtualizacao = Now;
            EhValido = repository.Atualizar(irregularidade);

            if (EhValido)
                AdicionarMensagem("Irregularidade atualizada para não gerar comunicado/auto de infração!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível atualizar a irregularidade para não gerar comunicado/auto de infração!", ETipoMensagem.ERRO);
        }

        public void MontarIrregularidades(ref ResponsavelFichaVisita responsavel, List<int> irregularidades, DateTime dataOperacao)
        {
            // não tem irregularidade para ser lançado
            if (irregularidades == null || !irregularidades.Any()) return;

            foreach (var irregularidadesFiscalizadaID in irregularidades)
            {
                // verifica se já nao existe
                if (!responsavel.Atividades.Any(a => a.IrregularidadesFiscalizadas.Any(i => i.IrregularidadeFiscalizadaID == irregularidadesFiscalizadaID)))
                {
                    var irregularidadeFiscalizada = irregularidadeFiscalizadaBusiness.Obter(irregularidadesFiscalizadaID);
                    var atividadeResponsavelFichaVisita = new AtividadeResponsavelFichaVisita
                    {
                        UsuarioCadastroID = UsuarioLogado.UsuarioID,
                        DataCadastro = dataOperacao,
                        IrregularidadesFiscalizadas = new List<IrregularidadeAtividadeResponsavelFichaVisita>
                        {
                            new IrregularidadeAtividadeResponsavelFichaVisita
                            {
                                DeveGerarComunicado = true,
                                IrregularidadeFiscalizada = irregularidadeFiscalizada
                            }
                        }
                    };

                    if (irregularidadeFiscalizada.IrregularidadeFiscalizadaID == (int)EIrregularidadeFiscalizada.ANUIDADES_EM_ATRASO)
                    {
                        atividadeResponsavelFichaVisita.AtividadeFiscalizada = irregularidadeFiscalizada.AtividadeFiscalizada;
                        atividadeResponsavelFichaVisita.AtividadeFiscalizadaID = irregularidadeFiscalizada.AtividadeFiscalizadaID;
                        atividadeResponsavelFichaVisita.FaseExecucaoFiscalizacao = irregularidadeFiscalizada.FaseExecucaoFiscalizacao;
                        atividadeResponsavelFichaVisita.FaseExecucaoFiscalizacaoID = irregularidadeFiscalizada.FaseExecucaoFiscalizacaoID;
                        atividadeResponsavelFichaVisita.TipoExecucaoValorID = ETipoExecucao.Serviço;
                        atividadeResponsavelFichaVisita.AreasModalidade.Add(repository.ObterAreaPlenario());
                    }
                    responsavel.Atividades.Add(atividadeResponsavelFichaVisita);

                    var msg = $"Foi vinculada uma irregularidade ao responsável {responsavel.ResponsavelDescricao}. Irregularidade: {irregularidadeFiscalizada.Nome}";
                    AdicionarMensagem(msg, ETipoMensagem.INFORMATIVO);
                }
            }
        }

        public IrregularidadeAtividadeResponsavelFichaVisita Montar(int irregularidadeFiscalizadaID)
        {
            var irregularidadeAtividade = new IrregularidadeAtividadeResponsavelFichaVisita
            {
                DeveGerarComunicado = true,
                IrregularidadeFiscalizadaID = irregularidadeFiscalizadaID
            };

            return irregularidadeAtividade;
        }

        private List<int> ObterIrregularidadesProfissionalSistema(ResponsavelFichaVisita responsavel)
        {
            ///////////////////////////////////////////////
            // LISTA AS IRREGULARIDADES E LANÇA NO FINAL //
            ///////////////////////////////////////////////
            var irregularidadesParaLancar = new List<int>();

            var profissionalSistema = (ProfissionalSistema)responsavel.Pessoa;
            if (profissionalSistema.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO)
            {
                //////////////
                // ANUIDADE //
                //////////////

                profissionalSistema.EstaEmDiaComAnuidade();

                if (!profissionalSistema.EhValido)
                    irregularidadesParaLancar.Add((int)EIrregularidadeFiscalizada.ANUIDADES_EM_ATRASO); // nao lança de cancelada e anuidade em atraso ao mesmo tempo
            }
            else
            {
                //////////////////////
                // SITUACAO INATIVA //
                //////////////////////
                if (profissionalSistema.MotivoSituacaoValorID.HasValue)
                {
                    switch (profissionalSistema.MotivoSituacaoValorID.Value)
                    {
                        case EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO:
                        case EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO:
                            irregularidadesParaLancar.Add((int)EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO___PROFISSIONAL_COM_REGISTRO_SUSPENSO);
                            break;
                        case EMotivoSituacaoProfissionalSistema.INDEFERIMENTO:
                        case EMotivoSituacaoProfissionalSistema.FALECIMENTO:
                        default:
                            AdicionarMensagem($"Atenção! Profissional {responsavel.ResponsavelDescricao} está INATIVO! Não foi inserida uma irregularidade automaticamente! Motivo de inativação do profissional: {profissionalSistema.MotivoSituacaoValorID.Descricao()}", ETipoMensagem.INFORMATIVO);
                            break;
                    }
                }
                else
                    AdicionarMensagem($"Atenção! Responsável {responsavel.ResponsavelDescricao} está INATIVO! Não foi adicionado uma irregularidade automaticamente, pois o CADASTRO desse profissional não possui um MOTIVO DE INATIVAÇÃO!", ETipoMensagem.INFORMATIVO);
            }

            return irregularidadesParaLancar;
        }
        private List<int> ObterIrregularidadesEmpresaSistema(ResponsavelFichaVisita responsavel)
        {
            ///////////////////////////////////////////////
            // LISTA AS IRREGULARIDADES E LANÇA NO FINAL //
            ///////////////////////////////////////////////
            var irregularidadesParaLancar = new List<int>();

            if (!responsavel.EhDoSistema) return irregularidadesParaLancar;

            if (!(responsavel.Pessoa is EmpresaSistema)) return irregularidadesParaLancar;

            var emprsaSistema = (EmpresaSistema)responsavel.Pessoa;
            if (emprsaSistema.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.ATIVA)
            {
                //////////////
                // ANUIDADE //
                //////////////

                //Removida pela tarefa 42996
                //var anuidadeEmpresa = new AnuidadeEmpresa();

                //anuidadeEmpresa.EstaEmDiaComAnuidade(emprsaSistema);
                //if (!anuidadeEmpresa.EhValido)
                //    irregularidadesParaLancar.Add((int)EIrregularidadeFiscalizada.ANUIDADES_EM_ATRASO); // nao lança de cancelada e anuidade em atraso ao mesmo tempo
            }
            else
            {
                //////////////////////
                // SITUACAO INATIVA //
                //////////////////////
                if (emprsaSistema.MotivoSituacaoValorID.HasValue)
                {
                    if (emprsaSistema.MotivoSituacaoValorID == EMotivoSituacaoEmpresaSistema.CANCELAMENTO_DE_REGISTRO)
                        irregularidadesParaLancar.Add((int)EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO___PESSOA_JURÍDICA_COM_REGISTRO_CANCELADO);
                }
                else
                    AdicionarMensagem($"Atenção! Responsável {responsavel.ResponsavelDescricao} está INATIVO! Não foi adicionado uma irregularidade automaticamente, pois o CADASTRO dessa empresa não possui um MOTIVO DE INATIVAÇÃO!", ETipoMensagem.INFORMATIVO);
            }

            return irregularidadesParaLancar;
        }
    }
}