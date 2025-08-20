namespace Data.Logic.Modules.Art
{
    using Architecture;
    using Commons.Log;
    using Commons.Util;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using LinqKit;
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using System.Linq.Expressions;
    using static System.DateTime;

    public class ArtRepository : BaseRepositorio<Art, ECreaContext>, IArtRepository
    {
        public Art ObterPorNumero(string numero)
        {
            numero = numero.RemoveMascara();
            return Obter(x => x.Numero == numero);
        }

        public Art ObterArtSubstituta(int artID)
        {
            return Obter(a => a.ArtSubstituidaID == artID && !a.Excluido && a.SituacaoValorID != ESituacaoART.INDEFERIDO);
        }

        public bool ExistePorNumeroECpf(string numero, string cpf)
        {
            cpf = cpf.RemoveMascara();
            numero = numero.RemoveMascara();

            return Existe(x => x.Numero == numero && x.Profissional.CpfCnpj == cpf);
        }

        public bool ExisteArtSubstituidaLegado(string numeroArt, int profissionalID)
        {
            return Existe(x => x.NumeroArtSubstituida == numeroArt && x.ProfissionalID == profissionalID && x.SituacaoValorID != ESituacaoART.INDEFERIDO && !x.Excluido);
        }

        public Art ObterPorNumeroECpf(string numero, string cpf)
        {
            cpf = cpf.RemoveMascara();
            numero = numero.RemoveMascara();

            return Obter(x => x.Numero == numero && x.Profissional.CpfCnpj == cpf);
        }

        public IQueryable<Art> ObterArtsParaEnvioRepositorioNacionalPorTipoEQuantidadeMaximaDeRegistros(ETipoArt tipoArt, int quantidadeDeRegistros, DateTime? dataInicial, DateTime? dataFinal, string numeroArt)
        {
            var situacoes = new[]
            {
                ESituacaoART.ATIVA,
                ESituacaoART.BAIXADA,
                ESituacaoART.CANCELADA,
                ESituacaoART.NULA
            };

            Expression<Func<Art, bool>> predicado = c => true;
            predicado = predicado.And(x => situacoes.Contains(x.SituacaoValorID) && x.TipoArtValorID == tipoArt && x.DataConclusao.HasValue && !x.DataTransmissao.HasValue);

            if (string.IsNullOrWhiteSpace(numeroArt))
            {
                if (dataInicial.HasValue && dataFinal.HasValue)
                    predicado = predicado.And(x => DbFunctions.TruncateTime(x.DataAtualizacao).Value >= dataInicial && DbFunctions.TruncateTime(x.DataAtualizacao).Value <= dataFinal
                        || DbFunctions.TruncateTime(x.DataBaixa).Value >= dataInicial && DbFunctions.TruncateTime(x.DataBaixa).Value <= dataFinal
                        || DbFunctions.TruncateTime(x.DataCancelamento).Value >= dataInicial && DbFunctions.TruncateTime(x.DataCancelamento).Value <= dataFinal);
                else
                {
                    var data = Today.AddDays(-2);
                    predicado = predicado.And(x => DbFunctions.TruncateTime(x.DataAtualizacao).Value == data || DbFunctions.TruncateTime(x.DataBaixa).Value == data || DbFunctions.TruncateTime(x.DataCancelamento).Value == data);
                }
            }
            else
                predicado = predicado.And(x => x.Numero == numeroArt);

            return ObterSomenteComPredicado(predicado).Take(quantidadeDeRegistros);
        }

        public IQueryable<Art> ObterArtsParaEnvioDoGerenciamentoRepositorioNacionalPorNumeroOuQuantidadeMaximaDeRegistros(int quantidadeDeRegistros, string numeroArt)
        {
            quantidadeDeRegistros = string.IsNullOrEmpty(numeroArt) ? quantidadeDeRegistros : 1;
            Expression<Func<Art, bool>> predicado = c => true;
            predicado = predicado.And(x => x.DataTransmissao.HasValue && ((!x.DataTransmissaoBaixa.HasValue && x.SituacaoValorID == ESituacaoART.BAIXADA)
                    || (!x.DataTransmissaoAnulacao.HasValue && x.SituacaoValorID == ESituacaoART.NULA)
                    || (!x.DataTransmissaoCancelamento.HasValue && x.SituacaoValorID == ESituacaoART.CANCELADA)));

            if (!string.IsNullOrWhiteSpace(numeroArt))
                predicado = predicado.And(x => x.Numero == numeroArt);

            return ObterSomenteComPredicado(predicado).Take(quantidadeDeRegistros);
        }

        public IQueryable<Art> ObterBaixadasPorProfssional(int profissionalSistemaID)
        {
            return ObterSomente(x => x.ProfissionalID == profissionalSistemaID && x.SituacaoValorID == ESituacaoART.BAIXADA);
        }

        public IQueryable<Art> ObterArtsComPagamentoQueNaoExecutouRotina()
        {
            return ObterSomente(x => x.TituloFinanceiro.Guias.Any(g => g.SituacaoValorID == ESituacaoGuia.ATIVO && new[] { ESituacaoBoleto.BAIXADO_AUTOMÁTICO, ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE }.Contains(g.Boleto.SituacaoValorID) && g.Boleto.ExecutouRotinaAposBaixa == false));
        }

        public List<Art> ObterPaginacaoComSql(string sql, string ordenacao, int inicioPesquisa, int quantidadeRegistros)
        {
            try
            {
                return context.Art.SqlQuery(PaginacaoSqlQuery(sql, ordenacao, inicioPesquisa, quantidadeRegistros)).ToList();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return new List<Art>();
            }
        }

        public List<Art> ObterTodasCargoFuncaoPagas(string cpfCnpjContratante, string cpfProfissional, string param)
        {
            Expression<Func<Art, bool>> pesquisa = c => true;
            pesquisa = pesquisa.And(a => a.TipoArtValorID == ETipoArt.CARGO__FUNÇÃO && a.SituacaoValorID == ESituacaoART.ATIVA && (a.TituloFinanceiroID == null || a.TituloFinanceiro.Saldo <= 0));

            cpfCnpjContratante = cpfCnpjContratante.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(cpfCnpjContratante))
                pesquisa = pesquisa.And(a => a.Contratantes.Any(c => c.CpfCnpjContratante == cpfCnpjContratante));

            cpfProfissional = cpfProfissional.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(cpfProfissional))
                pesquisa = pesquisa.And(a => a.Profissional.CpfCnpj == cpfProfissional || a.CpfProfissional == cpfProfissional);

            return ObterSomenteComPredicado(pesquisa).ToList();
        }

        public List<int> ObterArtsComSaldoRaZeradoOuComSaldoVencido()
        {
            return ObterSomente(a => a.SituacaoValorID == ESituacaoART.ATIVA && a.QtdMaximaRA.HasValue && (a.SaldoRA == 0 || a.DataValidadeSaldoRA < Today)).Select(a => a.ArtID).ToList();
        }

        public IQueryable<Art> ObterValidasPorNumeroOuNomeOuCpfProfissional(string parametro)
        {
            var situacoesValidas = new[] { ESituacaoART.ATIVA, ESituacaoART.BAIXADA };

            return ObterSomente(x => !x.Excluido
                                     && (x.Numero.StartsWith(parametro) || x.Profissional.CpfCnpj.StartsWith(parametro) || x.Profissional.Nome.ToLower().Contains(parametro.ToLower()))
                                     && situacoesValidas.Contains(x.SituacaoValorID));
        }

        public bool AtualizarComExclusao(Art art)
        {
            foreach (var contratante in new List<ContratanteArt>(art.Contratantes.Where(x => x.DeveExcluir())))
            {
                foreach (var quantidade in new List<ArtQuantidadeAtividadeContratante>(contratante.QuantidadeAtividades))
                {
                    context.ArtQuantidadeAtividadeContratante.Remove(context.ArtQuantidadeAtividadeContratante.First(x => x.ContratanteArtID == quantidade.ContratanteArtID && x.AtividadeTecnicaArtID == quantidade.AtividadeTecnicaArtID));
                }

                context.ContratanteArt.Remove(context.ContratanteArt.First(x => x.ContratanteArtID == contratante.ContratanteArtID));
            }

            foreach (var titulo in new List<TituloProfissionalArt>(art.Titulos.Where(x => x.Excluir)))
            {
                context.TituloProfissionalArt.Remove(context.TituloProfissionalArt.First(x => x.TituloProfissionalArtID == titulo.TituloProfissionalArtID));
            }

            foreach (var atividadeTecnica in new List<AtividadeTecnicaArt>(art.AtividadesTecnicas.Where(x => x.Excluir)))
            {
                foreach (var quantidade in new List<ArtQuantidadeAtividadeContratante>(atividadeTecnica.QuantidadeContratantes))
                {
                    context.ArtQuantidadeAtividadeContratante.Remove(context.ArtQuantidadeAtividadeContratante.First(x => x.ContratanteArtID == quantidade.ContratanteArtID && x.AtividadeTecnicaArtID == quantidade.AtividadeTecnicaArtID));
                }

                context.AtividadeTecnicaArt.Remove(context.AtividadeTecnicaArt.First(x => x.AtividadeTecnicaArtID == atividadeTecnica.AtividadeTecnicaArtID));
            }

            foreach (var contratante in art.Contratantes.Where(c => c.QuantidadeAtividades.Any(qtd => qtd.DeveExcluir())))
            {
                foreach (var quantidade in new List<ArtQuantidadeAtividadeContratante>(contratante.QuantidadeAtividades.Where(qtd => qtd.DeveExcluir())))
                {
                    context.ArtQuantidadeAtividadeContratante.Remove(context.ArtQuantidadeAtividadeContratante.First(x => x.ContratanteArtID == quantidade.ContratanteArtID && x.AtividadeTecnicaArtID == quantidade.AtividadeTecnicaArtID));
                }
            }

            if (art.TipoArtValorID == ETipoArt.OBRA_SERVIÇO && art.Contratantes.Any(c => c.ObraServicoArt != null))
            {
                var obraServico = art.Contratantes.First().ObraServicoArt;

                foreach (var endereco in new List<EnderecoArt>(obraServico.Enderecos.Where(x => x.DeveExcluir())))
                {
                    var enderecoExcluir = context.EnderecoArt.First(x => x.EnderecoArtID == endereco.EnderecoArtID);

                    if (enderecoExcluir.CoordenadaGeografica != null)
                        context.CoordenadaGeografica.Remove(enderecoExcluir.CoordenadaGeografica);

                    context.EnderecoArt.Remove(enderecoExcluir);
                }
            }

            return Atualizar(art);
        }

        public List<Art> ObterArtsParaGerarJsonSincronizaoMobile(int quantidadeDeRegistros, int tipoArtValorID)
        {
            try
            {
                return context.Art.SqlQuery(PaginacaoSqlQuery($@"SELECT art.ArtID,
                art.TipoArtValorID,
                art.Numero,
                art.ArtComplementarID,
                art.ArtSubstituidaID,
                art.ArtVinculadaID,
                art.NumeroArtVinculada,
                art.TipoVinculoParticipacaoTecnicaValorID,
                art.TipoParticipacaoTecnicaValorID,
                art.EmpresaContratadaID,
                art.ProfissionalID,
                art.Observacao,
                art.EntidadeClasseID,
                art.Lei9307,
                art.Decreto5296,
                art.PossuiContratosSubEmpreitada,
                TituloFinanceiroID = art.TituloID,
                art.DataConclusao,
                art.DataCadastro,
                art.DataAtualizacao,
                art.SituacaoValorID,
                art.DataBaixa,
                art.DataCancelamento,
                art.EhAposteriori,
                art.NumeroArtSubstituida,
                art.UsuarioAprovouDeferiuSubID,
                art.Excluido,
                art.DataExclusao,
                art.MotivoIndeferimentoSubstituicao,
                art.ValorPrimeiraSubstituicaoLegado,
                art.MotivoCancelamentoValorID,
                art.UsuarioCancelamentoID,
                art.FaixaContrato,
                art.FaixaCriterioCobrancaID,
                art.NumeroSubstituicoes,
                art.FaixaPagamento,
                art.DataTransmissao,
                art.DataTransmissaoAnulacao,
                art.DataTransmissaoBaixa,
                art.DataTransmissaoCancelamento,
                art.UsuarioAtualizacaoID,
                art.CpfProfissional,
                art.RnpProfissional,
                art.NomeProfissional,
                art.NumeroRegistroProfissional,
                art.NumeroVistoProfissional,
                art.CnpjEmpresaContratada,
                art.NomeEmpresaContratada,
                art.RazaoSocialEmpresaContratada,
                art.NumeroRegistroEmpresaContratada,
                art.NumeroVistoEmpresaContratada,
                art.CnpjEntidadeClasse,
                art.NomeEntidadeClasse,
                art.RazaoSocialEntidadeClasse,
                art.PassoAtual,
                art.PassoAtualDescricao, 
                art.MaiorPasso, 
                art.MaiorPassoDescricao,
                art.SubstituicaoDoSistemaLegado,
                art.QtdMaximaRA,
                art.SaldoRA,
                art.DataValidadeSaldoRA,
                art.DataBaixaSaldoRA,
                art.UsuarioBaixaSaldoRAID 
FROM dbo.Art art
	LEFT JOIN eCreaJsonPRD.dbo.ArtJsonSincronizacaoMobile artjson ON artjson.ArtID = art.ArtID AND artjson.SituacaoValorID = 21
WHERE art.SituacaoValorID = 21 AND art.TipoArtValorID = {tipoArtValorID} AND (artjson.ArtID IS NULL OR art.DataAtualizacao > artjson.DataAtualizacao) ", "art.ArtID DESC", 0, quantidadeDeRegistros)).ToList();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return new List<Art>();
            }
        }
    }
}