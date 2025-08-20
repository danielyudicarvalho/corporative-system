namespace Domain.Logic.Interfaces.Repository.Modules.Autenticacao
{
    using System;
    using Architecture;
    using ConstantTypes.Administracao;
    using Entities.Autenticacao;
    using System.Collections.Generic;
    using System.Linq;
    public interface IUsuarioRepository : IBaseRepositorio<Usuario>
    {
        IQueryable<Usuario> ObterUsuariosPorIds(List<int> ids);
        IQueryable<Usuario> ObterUsuariosLotadosNaArea(int areaID);
        IQueryable<Usuario> ObterUsuariosLotadosNaAreaPorCargo(EArea area, ECargo cargo);
        IQueryable<Usuario> ObterUsuariosLotadosNaAreaPorCargo(int areaID, ECargo cargo);
        IQueryable<Usuario> ObterUsuariosLotadosNaAreaOuNaAreaPaiPorCargo(int areaID, ECargo cargo);
        IQueryable<Usuario> ObterUsuariosLotadosNaAreaOuNaAreaPaiPorCargoID(int areaID, int cargoID);
        IEnumerable<Usuario> ObterUsuariosAtivosPorNomeCpfEmail(string nomeCpfEmail);
        IQueryable<Usuario> ObtemUsuariosAtivosPorNome(string nome);
        IQueryable<Usuario> ObterUsuariosLotadosEmAreasAtivas();
        IQueryable<Usuario> ObterUsuariosColaboradoresAtivos();
        IQueryable<Usuario> ObterUsuariosAtivosDaEmpresaGrupoAcesso(int pessoaJuridicaID);
        IQueryable<Usuario> ObterUsuariosComDocumentoPendenteDeAssinaturaNoProcessoAI();
        IQueryable<Usuario> ObterUsuariosQueClassificaramTarefa();
        IQueryable<Usuario> ObterUsuariosQueAnotaramTarefa();
        Usuario ObterUsuarioPresidenteAtivo();
        Usuario ObterUsuarioPorPessoaID(int pessoaID);
        Usuario ObterPorCpf(string cpf);
        Usuario ObterPorCodigoDaSolicitacaoRedefinicaoDeSenha(Guid codigo);
        bool ExisteUsuarioPorPessoaID(int pessoaID);
        bool ExisteUsuarioNoGrupoAcesso(int pessoaJuridicaID);
        bool ExisteUsuarioComEmailInformado(string email);
        IEnumerable<Usuario> ObterUsuariosLotadosEmAreasAtivasPorNomeCpfEmail(string nomeCpfEmail);
        Usuario ObterUsuarioPorEmail(string email);
        List<Usuario> ObterUsuariosAssinadoresDeOficiosProcessoAI();
        List<Usuario> ObterUsuariosAssinadoresDeDecisoesProcessoAI();
        List<Usuario> ObterUsuariosAssinadoresDeInstrucoesTecnicasProcessoAI();
        IQueryable<Usuario> ObterUsuariosQueCadastraramDocumentoDoProcessoAdmQueEstaoNoControleDePostagem();
        IQueryable<Usuario> ObterParaGerarRelatorioPostagemPorArea(int areaCadastroID);
    }
}