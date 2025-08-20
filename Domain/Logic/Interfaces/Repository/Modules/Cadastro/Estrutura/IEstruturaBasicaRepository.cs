namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro.Estrutura
{
    using Architecture;
    using Entities.Administracao;
    using Entities.Cadastro.Estrutura;
    using System.Collections.Generic;

    public interface IEstruturaBasicaRepository : IBaseRepositorio<EstruturaBasica>
    {
        bool ExisteAtivoPorCalendarioEArea(int calendarioID, int areaID);
        List<PessoaArea> ObterPessoasAreasParaConvocacao(int areaID);
    }
}