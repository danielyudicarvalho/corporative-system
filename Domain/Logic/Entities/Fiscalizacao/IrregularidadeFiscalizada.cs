namespace Domain.Logic.Entities.Fiscalizacao
{
    using Cadastro;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Fiscalizacao;
    using Entities.Cadastro;
    using Entities.Cadastro.PJ.Empresa;
    using FichaVisita;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class IrregularidadeFiscalizada
    {
        public int IrregularidadeFiscalizadaID { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public int InfracaoID { get; set; }
        public int PenalidadeID { get; set; }
        public int? AtividadeFiscalizadaID { get; set; }
        public int? FaseExecucaoFiscalizacaoID { get; set; }
        public ESituacaoIrregularidadeFiscalizada SituacaoValorID { get; set; }
        public ETipoPessoa? TipoPessoaValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? MensagemPadraoID { get; set; }

        public virtual Penalidade Penalidade { get; set; }
        public virtual Infracao Infracao { get; set; }
        public virtual AtividadeFiscalizada AtividadeFiscalizada { get; set; }
        public virtual FaseExecucaoFiscalizacao FaseExecucaoFiscalizacao { get; set; }
        public virtual MensagemPadrao MensagemPadrao { get; set; }

        public virtual ICollection<IrregularidadeAtividadeResponsavelFichaVisita> IrregularidadesFiscalizadas { get; set; } = new List<IrregularidadeAtividadeResponsavelFichaVisita>();


        public string InfracaoPenalidade => $"{Infracao?.Nome} / {Penalidade?.Nome}";
        public bool PodeGerarAutoInfracao => SituacaoValorID == ESituacaoIrregularidadeFiscalizada.ATIVO  && !TiposQueNaoGeramAutoDeInfracao().Contains((EIrregularidadeFiscalizada)IrregularidadeFiscalizadaID);

        public static EIrregularidadeFiscalizada[] TiposQueNaoGeramAutoDeInfracao()
        {
            return new[] { EIrregularidadeFiscalizada.ANUIDADES_EM_ATRASO };
        }

        public void FormatarMensagemPadrao(AtividadeResponsavelFichaVisita atividade)
        {
            if (MensagemPadrao == null) return;

            var parametros = new List<string>();

            var enderecoObraServico = atividade.ResponsavelFichaVisita.FichaVisita.EhPropriedadeRural ?? false ?
                                      $"{atividade.ResponsavelFichaVisita.FichaVisita.NomePropriedadeRural ?? string.Empty} {atividade.ResponsavelFichaVisita.FichaVisita.EnderecoPropriedadeRural ?? string.Empty} {atividade.ResponsavelFichaVisita.FichaVisita.MunicipioPropriedadeRural?.Nome ?? String.Empty} {atividade.ResponsavelFichaVisita.FichaVisita.MunicipioPropriedadeRural?.UnidadeFederativa.UF ?? String.Empty}" :
                                      string.Join(", ", atividade.ResponsavelFichaVisita.FichaVisita.EnderecosObraServico.Select(e => e.ToString()));

            switch ((EIrregularidadeFiscalizada)IrregularidadeFiscalizadaID)
            {
                case EIrregularidadeFiscalizada.ANUIDADES_EM_ATRASO:
                case EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO__PROFISSIONAL_SEM_REGISTRO_NO_CREA:
                case EIrregularidadeFiscalizada.FALTA_DE_PLACA:
                    parametros.Add(atividade.ResponsavelFichaVisita.Nome);
                    parametros.Add(atividade.FaseExecucaoFiscalizacao?.Descricao);
                    parametros.Add(atividade.AtividadeFiscalizada?.Descricao);
                    parametros.Add(enderecoObraServico);
                    break;
                case EIrregularidadeFiscalizada.AUSÊNCIA_DE_ART:
                    parametros.Add(atividade.FaseExecucaoFiscalizacao?.Descricao);
                    parametros.Add(atividade.AtividadeFiscalizada?.Descricao);
                    parametros.Add(atividade.ResponsavelFichaVisita.FichaVisita.NomeProprietario);
                    parametros.Add(enderecoObraServico);
                    break;
                case EIrregularidadeFiscalizada.AUSÊNCIA_DE_VISTO_DE_REGISTRO_______DE_PROFISSIONAL_OU_DE_PESSOA_JURÍDICA:
                    parametros.Add(atividade.ResponsavelFichaVisita.Nome);
                    parametros.Add(atividade.ResponsavelFichaVisita.FichaVisita.NomeProprietario);
                    parametros.Add(atividade.FaseExecucaoFiscalizacao?.Descricao);
                    parametros.Add(atividade.AtividadeFiscalizada?.Descricao);
                    parametros.Add(enderecoObraServico);
                    break;
                case EIrregularidadeFiscalizada.AUSÊNCIA_DO_TÍTULO_PROFISSIONAL________TRABALHO_TÉCNICO_EXECUTADO_POR_PROFISSIONAL:
                case EIrregularidadeFiscalizada.AUSÊNCIA_DO_TÍTULO_PROFISSIONAL___TRABALHO_EXECUTADO_PELO_CORPO_TÉCNICO_DE_PESSOA_JURÍDICA:
                case EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO___PESSOA_JURÍDICA_COM_REGISTRO_CANCELADO:
                case EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO___PROFISSIONAL_COM_REGISTRO_CANCELADO:
                case EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO___PROFISSIONAL_COM_REGISTRO_SUSPENSO:
                case EIrregularidadeFiscalizada.MODIFICAÇÃO_DE_PLANO_OU_PROJETO_SEM_O_CONSENTIMENTO_DO_AUTOR:
                case EIrregularidadeFiscalizada.UTILIZAÇÃO_DE_PLANO_OU_PROJETO_SEM_O_CONSENTIMENTO_DO_AUTOR:
                    parametros.Add(atividade.ResponsavelFichaVisita.Nome);
                    parametros.Add(atividade.FaseExecucaoFiscalizacao?.Descricao);
                    parametros.Add(atividade.AtividadeFiscalizada?.Descricao);
                    parametros.Add(enderecoObraServico);
                    parametros.Add(atividade.ResponsavelFichaVisita.FichaVisita.NomeProprietario);
                    break;
                case EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO________ACOBERTAMENTO:
                case EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO________EXORBITÂNCIA_DE_ATRIBUIÇÃO:
                    break;
                case EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO__LEIGOS:
                case EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO____________AUSÊNCIA_DE_PROFISSIONAL_HABILITADO________PESSOA_JURÍDICA_SEM_OBJETIVO_PERTINENTE_ÀS_ATIVIDADES_SUJEITAS_À_FISCALIZAÇÃO:
                    parametros.Add(atividade.ResponsavelFichaVisita.Nome);
                    parametros.Add(atividade.ModalidadeValorID.Descricao());
                    parametros.Add(atividade.FaseExecucaoFiscalizacao?.Descricao);
                    parametros.Add(atividade.AtividadeFiscalizada?.Descricao);
                    parametros.Add(enderecoObraServico);
                    break;
                case EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO____________PESSOA_JURÍDICA_NÃO_ENQUADRADA_NO_ART_59_DA_LEI_Nº_5194_______DE_1966_______MAS_QUE_POSSUI_ALGUMA_SEÇÃO_LIGADA_AO_EXERCÍCIO_PROFISSIONAL_DA_ENGENHARIA_OU_DA_AGRONOMIA:
                case EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO____________PESSOA_JURÍDICA_SEM_OBJETIVO_SOCIAL_RELACIONADOS_ÀS_ATIVIDADES_PRIVATIVAS_DE_PROFISSIONAIS_FISCALIZADOS_PELO_SISTEMA_CONFEA__CREA:
                case EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO____________PESSOA_JURÍDICA_SEM_REGISTRO_NO_CREA_____COM_OBJETIVO_SOCIAL_RELACIONADO_ÀS_ATIVIDADES_PRIVATIVAS_DE_PROFISSIONAIS_FISCALIZADOS_PELO_SISTEMA_CONFEA__CREA_________:
                    parametros.Add(atividade.FaseExecucaoFiscalizacao?.Descricao);
                    parametros.Add(atividade.AtividadeFiscalizada?.Descricao);
                    parametros.Add(enderecoObraServico);
                    parametros.Add(atividade.ResponsavelFichaVisita.FichaVisita.NomeProprietario);
                    break;
                case EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL____________AUSÊNCIA_DE_PROFISSIONAL_HABILITADO________PESSOA_JURÍDICA_REGISTRADA_NO_CREA_______COM_OBJETIVO_PERTINENTE_ÀS_ATIVIDADES_SUJEITAS_À_FISCALIZAÇÃO:
                    parametros.Add(atividade.ResponsavelFichaVisita.Nome);
                    parametros.Add((atividade.ResponsavelFichaVisita.Pessoa as EmpresaSistema)?.NumeroRegistro);
                    break;
                case EIrregularidadeFiscalizada.IMPEDIR_ATIVIDADES_DO_CREA_____NEGATIVA_DE_INFORMAÇÕES______C___EXCEÇÃO_DE_EMPRESAS_PRIVADAS_____PRIMEIRA_INCIDÊNCIA_________:
                case EIrregularidadeFiscalizada.IMPEDIR_ATIVIDADES_DO_CREA_____NEGATIVA_DE_INFORMAÇÕES______C___EXCEÇÃO_DE_EMPRESAS_PRIVADAS_____REINCIDÊNCIA_________:
                    parametros.Add(atividade.FaseExecucaoFiscalizacao?.Descricao);
                    parametros.Add(atividade.AtividadeFiscalizada?.Descricao);
                    parametros.Add(enderecoObraServico);
                    break;
                case EIrregularidadeFiscalizada.RAZÃO_SOCIAL_INDEVIDA:
                case EIrregularidadeFiscalizada.USO_INDEVIDO_DE_TÍTULO_PROFISSIONAL:
                    parametros.Add(atividade.ResponsavelFichaVisita.Nome);
                    break;
                case EIrregularidadeFiscalizada.PF________SUBMETER_ESTUDOS_______PLANTAS_______PROJETOS_______LAUDOS_E_OUTROS_TRABALHOS_DE_ENGENHARIA_E_DE_AGRONOMIA_______ELABORADOS_POR_LEIGOS_OU_PROFISSIONAIS_NÃO_HABILITADOS_______À_CONSIDERAÇÃO_DE_AUTORIDADES_COMPETENTES:
                case EIrregularidadeFiscalizada.PJ________SUBMETER_ESTUDOS_______PLANTAS_______PROJETOS_______LAUDOS_E_OUTROS_TRABALHOS_DE_ENGENHARIA_E_DE_AGRONOMIA_______ELABORADOS_POR_LEIGOS_OU_PROFISSIONAIS_NÃO_HABILITADOS_______À_CONSIDERAÇÃO_DE_AUTORIDADES_COMPETENTES:
                    parametros.Add(atividade.ResponsavelFichaVisita.Nome);
                    parametros.Add(atividade.FaseExecucaoFiscalizacao?.Descricao);
                    parametros.Add(atividade.AtividadeFiscalizada?.Descricao);
                    break;
            }

            MensagemPadrao.FormatarMensagem(parametros.Select(parametro => $"<b>{parametro}</b>").ToArray());
        }
    }
}