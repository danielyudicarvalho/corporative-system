namespace Data.Logic.Modules.SistemaLegado.Art
{
    using Architecture;
    using Commons.Util;
    using Context;
    using Domain.Logic.ConstantTypes.Galera;
    using Domain.Logic.Entities.Galera;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Art;
    using LinqKit;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;

    public class ArtSistemaLegadoRepository : BaseRepositorio<ArtSistemaLegado, SistemaLegadoContext>, IArtSistemaLegadoRepository
    {
        public bool ExistePorNumeroECpf(string numero, string cpf)
        {
            cpf = cpf.RemoveMascara();
            numero = numero.RemoveMascara();

            return Existe(x => x.NumeroArt == numero && x.Profissional.CPF == cpf);
        }

        public bool ArtJaFoiSubstituida(string numero, string cpf)
        {
            cpf = cpf.RemoveMascara();

            return Existe(x => x.NumeroArtVinculada == numero && x.Observacao.Contains(numero) && x.Profissional.CPF == cpf && x.SituacaoAtual == (byte)ESituacaoArtGalera.VÁLIDA);
        }

        public ArtSistemaLegado ObterPorID(int artID)
        {
            return Obter(x => x.ArtID == artID);
        }

        public ArtSistemaLegado ObterPorNumeroECpf(string numero, string cpf)
        {
            cpf = cpf.RemoveMascara();
            numero = numero.RemoveMascara();

            return Obter(x => x.NumeroArt == numero && x.Profissional.CPF == cpf);
        }

        public ArtSistemaLegado ObterBaixadaPorNumeroECpfESistema(string numero, string cpf, string sistema)
        {
            cpf = cpf.RemoveMascara();
            numero = numero.RemoveMascara();

            return Obter(x => x.NumeroArt == numero && x.Profissional.CPF == cpf && x.Sistema == sistema && x.SituacaoAtual == (byte)ESituacaoArtGalera.BAIXADA);
        }

        public ArtSistemaLegado ObterBaixadaPorNumeroECpf(string numero, string cpf)
        {
            cpf = cpf.RemoveMascara();
            numero = numero.RemoveMascara();

            return Obter(x => x.NumeroArt == numero && x.Profissional.CPF == cpf && x.SituacaoAtual == (byte)ESituacaoArtGalera.BAIXADA);
        }

        public List<ArtSistemaLegado> ObterTodosCargoFuncao(string cpfCnpjContratante = null, string cpfCnpjProfissional = null, string numero = null)
        {
            Expression<Func<ArtSistemaLegado, bool>> pesquisa = c => true;
            pesquisa = pesquisa.And(a => (a.TipoArt == ETipoArtGalera.CARGO_FUNÇÃO || a.TipoArt == ETipoArtGalera.SERVIÇO) && a.SituacaoAtual == (byte)ESituacaoArtGalera.VÁLIDA);

            if (!string.IsNullOrEmpty(cpfCnpjContratante))
                pesquisa = pesquisa.And(a => a.CpfCnpjContratante == cpfCnpjContratante);

            if (!string.IsNullOrEmpty(numero))
                pesquisa = pesquisa.And(a => a.NumeroArt.Contains(numero.ToLower()));

            if (!string.IsNullOrEmpty(cpfCnpjProfissional))
                pesquisa = pesquisa.And(a => a.Profissional != null && a.Profissional.CPF == cpfCnpjProfissional);

            return ObterSomenteComPredicado(pesquisa).ToList();
        }

        public IQueryable<ArtSistemaLegado> ObterArtsPorSituacaoECpfDoProfissional(ESituacaoArtGalera situacao, string cpf)
        {
            cpf = cpf.RemoveMascara();

            return ObterSomente(a => a.SituacaoAtual == (byte)situacao && a.Profissional.CPF == cpf);
        }

        public ArtSistemaLegado ObterPorCodigoVerificacao(string codigoVerificacao)
        {
            return ObterUltimo(x => x.CodigoVerificacao == codigoVerificacao);
        }
    }
}