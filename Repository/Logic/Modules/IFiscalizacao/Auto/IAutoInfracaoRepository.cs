namespace Repository.Logic.Modules.IFiscalizacao.Auto
{
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Domain.Logic.Interfaces.Repository.Architecture;
    using System.Collections.Generic;

    public interface IAutoInfracaoRepository : IBaseRepositorio<AutoInfracao>
    {
        bool InserirAuto(AutoInfracao entidade);
        bool ExisteAutoGeradoQueNaoPodeDuplicar(string cpfCnpj, IrregularidadeAtividadeResponsavelFichaVisita irregularidadeAtividadeResponsavelFichaVisita);
        bool ExisteAutoGeradoNoExercicio(string cpfCnpj, EIrregularidadeFiscalizada irregularidade);
        bool ExisteAutoGeradoPorEndereco(string cpfCnpj, IrregularidadeAtividadeResponsavelFichaVisita irregularidade, EnderecoFiscalizacao endereco);
        bool ExisteAutoGeradoParaCedulaPropriedadeRural(string cpfCnpj, IrregularidadeAtividadeResponsavelFichaVisita irregularidade);
        bool AtualizarAuto(AutoInfracao entidade, List<int> areas);
    }
}