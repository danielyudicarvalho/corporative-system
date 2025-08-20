namespace Domain.Logic.Interfaces.Repository.Modules.Reuniao.Votacao
{
    using Architecture;
    using ConstantTypes;
    using Entities.Reuniao.Votacao;
    using System;
    using System.Collections.Generic;

    public interface IReuniaoRepository : IBaseRepositorio<Reuniao>
    {
        Reuniao ObterPorCodigo(Guid codigo);
        IList<Reuniao> ObterEmAndamentoParaUsuarioID(int usuarioID);
        bool ExisteReuniaoNaoCanceladaNaoEncerrada(EFinalidadeReuniao finalidadeValorID, int? areaID);
        bool ExisteDecisaoMaiorQueONumeroParaOExercicio(int numero, int exercicio, EFinalidadeReuniao finalidadeValorID, int? areaID);
    }
}