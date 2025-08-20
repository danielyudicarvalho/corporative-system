namespace Domain.Logic.Interfaces.Service.Modules.Cadastro.Estrutura
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Estrutura;
    using Architecture;
    public interface IEstruturaBasicaService : IBaseService<EstruturaBasica>
    {
        EstruturaBasica Inserir(EstruturaBasica estrutura, UsuarioLogado usuarioLogado);
        EstruturaBasica Cancelar(int estruturaBasicaID, UsuarioLogado usuarioLogado);
        EstruturaBasica InserirIntegrante(int estruturaBasicaID,int pessoaFisicaID, int cargoID,string numeroDecisao, UsuarioLogado usuarioLogado);
        EstruturaBasica InserirIntegranteSuplente(int estruturaBasicaID, int pessoaFisicaID, int estruturaBasicaPessoaID, string numeroDecisao, UsuarioLogado usuarioLogado);
        EstruturaBasica FinalizarIntegrante(int estruturaBasicaID, int pessoaAreaID, UsuarioLogado usuarioLogado);
    }
}
