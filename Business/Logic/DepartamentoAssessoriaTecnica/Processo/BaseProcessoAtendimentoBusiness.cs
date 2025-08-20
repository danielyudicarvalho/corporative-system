using Business.Logic.Administracao;

namespace Business.Logic.DepartamentoAssessoriaTecnica.Processo
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System.Linq;

    public abstract class BaseProcessoAtendimentoBusiness : BaseBusiness<Processo>
    {
        public void CriarVotoProcesso(Processo processo)
        {
            if (processo is ProcessoPessoaFisica processoPessoaFisica)
            {
                switch ((EServicoPF)processoPessoaFisica.Solicitacao.ServicoID)
                {
                    case EServicoPF.Registro_de_Atestado:
                    case EServicoPF.Baixa_de_ART:
                    case EServicoPF.Baixa_de_ART_com_Registro_de_Atestado:
                    case EServicoPF.Cancelamento_de_ART:
                    case EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago:
                    case EServicoPF.Registro_de_ART_a_Posteriori:
                        foreach (var area in processoPessoaFisica.AreasResponsaveisAtivas)
                        {
                            foreach (var art in processoPessoaFisica.ArtsValidas)
                            {
                                if (processoPessoaFisica.VotacoesProcessoValidas.Any(vp => vp.AreaResponsavelProcessoID == area.AreaResponsavelProcessoID && vp.ArtID == art.ArtID && vp.NumeroArt == art.NumeroArt)) continue;

                                processoPessoaFisica.AdicionarVotacao(new VotacaoProcesso(area, art), UsuarioLogado.UsuarioID);
                            }
                        }
                        break;
                    case EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo:
                    case EServicoPF.Desconto_Portador_de_Doença_Grave_:
                    case EServicoPF.Desconto_por_Tempo_de_Registro_no_Sistema_Confea__Crea______35_anos_Masculino_e_30_anos_Feminino______:
                    case EServicoPF.Inclusão_de_Novo_Título:
                    case EServicoPF.Interrupção_de_Registro:
                    case EServicoPF.Prorrogação_da_Validade_de_Registro_Provisório:
                    case EServicoPF.Reabilitação_do_Registro_Definitivo_____validade_________:
                    case EServicoPF.Registro:
                    case EServicoPF.Registro_Definitivo__________Diplomados_no_exterior:
                    case EServicoPF.Revisão_de_Atribuição:
                        foreach (var area in processoPessoaFisica.AreasResponsaveisAtivas)
                        {
                            if (processoPessoaFisica.VotacoesProcessoValidas.Any(vp => vp.AreaResponsavelProcessoID == area.AreaResponsavelProcessoID && vp.TituloProfissionalID == area.TituloProfissionalID)) continue;

                            processoPessoaFisica.AdicionarVotacao(new VotacaoProcesso(area), UsuarioLogado.UsuarioID);
                        }
                        break;
                    case EServicoPF.Exclusão_de_Responsabilidade_Técnica:
                        foreach (var area in processoPessoaFisica.AreasResponsaveisAtivas)
                        {
                            foreach (var processoPFExclusaoResponsabilidade in processoPessoaFisica.ResponsabilidadesTecnicasExclusaoAtivas)
                            {
                                if (processoPessoaFisica.VotacoesProcessoValidas.Any(vp => vp.AreaResponsavelProcessoID == area.AreaResponsavelProcessoID && vp.EmpresaSistemaID == processoPFExclusaoResponsabilidade.EmpresaSistemaID && vp.NumeroArt == processoPFExclusaoResponsabilidade.NumeroArt)) continue;

                                processoPessoaFisica.AdicionarVotacao(new VotacaoProcesso(area, processoPFExclusaoResponsabilidade), UsuarioLogado.UsuarioID);
                            }
                        }
                        break;
                }
            }
            else
            {
                var processoPessoaJuridica = (ProcessoPessoaJuridica)processo;
                switch ((EServicoPessoaJuridica)processo.Solicitacao.ServicoID)
                {
                    case EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços:
                    case EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico:
                    case EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico:
                    case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica:
                    case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial:
                    case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio:
                    case EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica:
                    case EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial:
                    case EServicoPessoaJuridica.Registro_de_Entidade_de_Classe:
                    case EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino:
                        var areaBusiness = new AreaBusiness();
                        foreach (var area in processoPessoaJuridica.AreasResponsaveisAtivas)
                        {
                            foreach (var rt in processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridicaValidos)
                            {
                                //Profissional não pode ser relato pela respectiva câmara
                                if (rt.TituloProfissional != null && !areaBusiness.ModalidadeCursoEhDaArea(rt.TituloProfissional.ModalidadeCursoValorID, area.AreaID)) continue;

                                if (processoPessoaJuridica.VotacoesProcessoValidas.Any(vp => vp.AreaResponsavelProcessoID == area.AreaResponsavelProcessoID && vp.ProfissionalID == rt.ProfissionalSistemaID && vp.TituloProfissionalID == rt.TituloProfissionalID)) continue;

                                processo.AdicionarVotacao(new VotacaoProcesso(area, rt), UsuarioLogado.UsuarioID);
                            }
                        }
                        break;
                    case EServicoPessoaJuridica.Alteração_Contratual:
                    case EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica:
                        foreach (var area in processoPessoaJuridica.AreasResponsaveisAtivas)
                        {
                            if (processoPessoaJuridica.VotacoesProcessoValidas.Any(vp => vp.AreaResponsavelProcessoID == area.AreaResponsavelProcessoID && vp.EmpresaSistemaID == processoPessoaJuridica.Solicitacao.Pessoa.PessoaID)) continue;

                            processo.AdicionarVotacao(new VotacaoProcesso(area, processoPessoaJuridica.Solicitacao.Pessoa.PessoaID), UsuarioLogado.UsuarioID);
                        }
                        break;
                }
            }
        }
    }
}