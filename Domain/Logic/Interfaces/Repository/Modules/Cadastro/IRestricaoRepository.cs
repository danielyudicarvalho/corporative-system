namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro
{
    using Architecture;
    using ConstantTypes.Cadastro;
    using Entities.Cadastro;
    using System;
    using System.Collections.Generic;

    public interface IRestricaoRepository : IBaseRepositorio<Restricao>
    {
        bool TemRestricao(ETipoRestricao tipoRestricao, string cpfCnpj);
        bool TemRestricao(ETipoRestricao tipoRestricao, int pessoaID, List<int> titulos = null);
        Restricao ObterAtiva(ETipoRestricao tipoRestricao, int pessoaID);
        Restricao ObterAtiva(ETipoRestricao tipoRestricao, List<int> titulos);
        Restricao ObterRestricaoInterrompePrazoProcessualFinalizada(DateTime data);
    }
}