namespace Data.Logic.Modules.Cadastro.PessoaJuridica.EmpresaSistema
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica.EmpresaSistema;

    public class FaixaPontuacaoEmpresaEspecialRepository : BaseRepositorio<FaixaPontuacaoEmpresaEspecial, ECreaContext>, IFaixaPontuacaoEmpresaEspecialRepository
    {
        public FaixaPontuacaoEmpresaEspecial ObterAtivoPor(ETipoFaixaPontuacaoEmpresaEspecial tipoPontuacaoValorID, decimal intervalo)
        {
            return ObterUltimo(x => x.SituacaoValorID == ESituacaoFaixaPontuacaoEmpresaEspecial.ATIVA
                && x.TipoPontuacaoValorID == tipoPontuacaoValorID
                && x.Inicio.HasValue
                && x.Inicio <= intervalo
                && (!x.Fim.HasValue || x.Fim >= intervalo));
        }

        public FaixaPontuacaoEmpresaEspecial ObterAtivoPorGrauRisco(EGrauRisco grauRisco)
        {
            return ObterUltimo(x => x.SituacaoValorID == ESituacaoFaixaPontuacaoEmpresaEspecial.ATIVA 
                && x.TipoPontuacaoValorID == ETipoFaixaPontuacaoEmpresaEspecial.Grau_de_Risco 
                && x.NivelPontuacaoValorID == grauRisco);
        }
    }
}