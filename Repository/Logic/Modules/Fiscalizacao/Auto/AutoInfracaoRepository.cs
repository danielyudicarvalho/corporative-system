namespace Repository.Logic.Modules.Fiscalizacao.Auto
{
    using Architecture;
    using Commons.Log;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Repository.Logic.Modules.IFiscalizacao.Auto;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class AutoInfracaoRepository : RepositorioGenerico<AutoInfracao, FiscalizacaoContext>, IAutoInfracaoRepository
    {

        
        private ESituacaoAutoInfracao[] ObterSituacoesQuePermitemGerarAuto()
        {
            return new[] { ESituacaoAutoInfracao.ARQUIVADO, ESituacaoAutoInfracao.REGULARIZADO, ESituacaoAutoInfracao.PROCESSO_GERADO };
        }

        private ESituacaoProcessoAutoInfracao[] ObterSituacoesQuePodemGerarAutoProcessoAI()
        {
            return new[] { ESituacaoProcessoAutoInfracao.ARQUIVADO, ESituacaoProcessoAutoInfracao.DÍVIDA_ATIVA,
                           ESituacaoProcessoAutoInfracao.PRESCRITO, ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA,
                           ESituacaoProcessoAutoInfracao.REGULARIZADO, ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA,
                           ESituacaoProcessoAutoInfracao.NULIDADE, ESituacaoProcessoAutoInfracao.MULTA_QUITADA };

        }

        public bool InserirAuto(AutoInfracao entidade)
        {
            try
            {
                if (entidade.AreasModalidade.Any())
                {
                    var areas = entidade.AreasModalidade;
                    entidade.AreasModalidade = new List<Area>();
                    foreach (var area in areas)
                        entidade.AreasModalidade.Add(context.Area.First(x => x.AreaID == area.AreaID));
                }

                dbSet.Add(entidade);

                return SalvarAlteracoes();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return false;
            }
        }

        public bool ExisteAutoGeradoQueNaoPodeDuplicar(string cpfCnpj, IrregularidadeAtividadeResponsavelFichaVisita irregularidadeAtividadeResponsavelFichaVisita)
        {
            var situacoesQuePodemGerarAuto = ObterSituacoesQuePermitemGerarAuto();
            var situacoesQuePodemGerarAutoProcessoAI = ObterSituacoesQuePodemGerarAutoProcessoAI();

            var atividadeFiscalizadaID = irregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.AtividadeFiscalizadaID;

            return Existe(x => x.IrregularidadeAtividadeResponsavelFichaVisita.IrregularidadeFiscalizadaID == irregularidadeAtividadeResponsavelFichaVisita.IrregularidadeFiscalizadaID
                && x.CpfCnpj == cpfCnpj
                && (!situacoesQuePodemGerarAuto.Contains(x.SituacaoValorID)
                            || x.SituacaoValorID == ESituacaoAutoInfracao.PROCESSO_GERADO 
                                    && x.ProcessosAI.Any(p => !situacoesQuePodemGerarAutoProcessoAI.Contains(p.SituacaoValorID))));
        }

        public bool ExisteAutoGeradoNoExercicio(string cpfCnpj, EIrregularidadeFiscalizada irregularidade)
        {
            var situacoesQuePodemGerarAuto = ObterSituacoesQuePermitemGerarAuto();
            var situacoesQuePodemGerarAutoProcessoAI = ObterSituacoesQuePodemGerarAutoProcessoAI();

            return Existe(x => irregularidade == (EIrregularidadeFiscalizada)x.IrregularidadeAtividadeResponsavelFichaVisita.IrregularidadeFiscalizadaID
                && x.CpfCnpj == cpfCnpj
                && x.DataCadastro.Year == Today.Year
                && (!situacoesQuePodemGerarAuto.Contains(x.SituacaoValorID)
                            || x.SituacaoValorID == ESituacaoAutoInfracao.PROCESSO_GERADO 
                                    && x.ProcessosAI.Any(p => !situacoesQuePodemGerarAutoProcessoAI.Contains(p.SituacaoValorID))));
        }

        public bool ExisteAutoGeradoPorEndereco(string cpfCnpj, IrregularidadeAtividadeResponsavelFichaVisita irregularidade, EnderecoFiscalizacao endereco)
        {
            var situacoesQuePodemGerarAuto = ObterSituacoesQuePermitemGerarAuto();
            var situacoesQuePodemGerarAutoProcessoAI = ObterSituacoesQuePodemGerarAutoProcessoAI();

            return Existe(x =>  
                                x.IrregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.CpfCnpjContratante == irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.CpfCnpjContratante 
                                && x.IrregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.CpfCnpjProprietario == irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.CpfCnpjProprietario 
                                && x.IrregularidadeAtividadeResponsavelFichaVisita.IrregularidadeFiscalizadaID == irregularidade.IrregularidadeFiscalizadaID
                                && x.IrregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.AtividadeFiscalizadaID == irregularidade.AtividadeResponsavelFichaVisita.AtividadeFiscalizadaID
                                && x.IrregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.FaseExecucaoFiscalizacaoID == irregularidade.AtividadeResponsavelFichaVisita.FaseExecucaoFiscalizacaoID
                                && x.CpfCnpj == cpfCnpj

                                && (!situacoesQuePodemGerarAuto.Contains(x.SituacaoValorID)
                                        || x.SituacaoValorID == ESituacaoAutoInfracao.PROCESSO_GERADO 
                                                && x.ProcessosAI.Any(p => !situacoesQuePodemGerarAutoProcessoAI.Contains(p.SituacaoValorID)))

                                && x.EnderecoObra.Cep == endereco.Cep
                                    && x.EnderecoObra.Logradouro == endereco.Logradouro
                                    && x.EnderecoObra.Numero == endereco.Numero
                                    && x.EnderecoObra.Bairro == endereco.Bairro
                                    && x.EnderecoObra.Complemento == endereco.Complemento
                                    && x.EnderecoObra.MunicipioID == endereco.MunicipioID);
        }

        public bool ExisteAutoGeradoParaCedulaPropriedadeRural(string cpfCnpj, IrregularidadeAtividadeResponsavelFichaVisita irregularidade)
        {
            var situacoesQuePodemGerarAuto = ObterSituacoesQuePermitemGerarAuto();
            var situacoesQuePodemGerarAutoProcessoAI = ObterSituacoesQuePodemGerarAutoProcessoAI();

            return Existe(x =>
                                 x.IrregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.CartorioNumeroCedulaRural == irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.CartorioNumeroCedulaRural
                                && x.IrregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.CpfCnpjContratante == irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.CpfCnpjContratante
                                && x.IrregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.CpfCnpjProprietario == irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.CpfCnpjProprietario
                                && x.IrregularidadeAtividadeResponsavelFichaVisita.IrregularidadeFiscalizadaID == irregularidade.IrregularidadeFiscalizadaID
                                && x.IrregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.AtividadeFiscalizadaID == irregularidade.AtividadeResponsavelFichaVisita.AtividadeFiscalizadaID
                                && x.IrregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.FaseExecucaoFiscalizacaoID == irregularidade.AtividadeResponsavelFichaVisita.FaseExecucaoFiscalizacaoID

                                && x.CpfCnpj == cpfCnpj
                                
                                && (!situacoesQuePodemGerarAuto.Contains(x.SituacaoValorID)
                                        || x.SituacaoValorID == ESituacaoAutoInfracao.PROCESSO_GERADO 
                                                && x.ProcessosAI.Any(p => !situacoesQuePodemGerarAutoProcessoAI.Contains(p.SituacaoValorID)))

                                && 
                                 (string.IsNullOrEmpty(irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.EnderecoPropriedadeRural)
                                                                  ||
                                    x.IrregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.EnderecoPropriedadeRural 
                                 == irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.EnderecoPropriedadeRural)
                                
                                  && (!irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.EnderecosObraServico.Any()
                                 
                                    ||
                                      irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.EnderecosObraServico.Any(endereco =>  x.EnderecoObra.Cep == endereco.Cep
                                                                                                                                                 && x.EnderecoObra.Logradouro == endereco.Logradouro
                                                                                                                                                 && x.EnderecoObra.Numero == endereco.Numero
                                                                                                                                                 && x.EnderecoObra.Bairro == endereco.Bairro
                                                                                                                                                 && x.EnderecoObra.Complemento == endereco.Complemento
                                                                                                                                                 && x.EnderecoObra.MunicipioID == endereco.MunicipioID)
                                 )
                
                
                );
        }

        public bool AtualizarAuto(AutoInfracao entidade, List<int> areas)
        {
            try
            {
                entidade.AreasModalidade.Clear();

                foreach (var area in areas)
                    entidade.AreasModalidade.Add(context.Area.First(x => x.AreaID == area));

                return SalvarAlteracoes();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return false;
            }
        }
    }
}