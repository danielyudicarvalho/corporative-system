namespace Application.Logic.Art
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using global::AutoMapper;
    using Interfaces.Modules.Art;
    using ViewModel.Art;
    using ViewModel.Art.Multipla;

    public class ContratanteArtApplication : BaseApplication<ContratanteArt>, IContratanteArtApplication
    {
        private readonly IContratanteArtRepository _repository;

        public ContratanteArtApplication(IContratanteArtRepository repository)
        {
            _repository = repository;
        }

        public ContratanteArtViewModel ObterContratantePorArt(int artID)
        {
            return Mapper.Map<ContratanteArtViewModel>(_repository.ObterPorArtID(artID));
        }

        public bool ExisteContratantePorProfissional(string cpfCnpj, UsuarioLogado usuarioLogado)
        {
            cpfCnpj = cpfCnpj.RemoveMascara();
            return _repository.Existe(x => x.Art.ProfissionalID == usuarioLogado.PessoaID && x.CpfCnpjContratante == cpfCnpj);
        }

        public ContratanteArtMultiplaViewModel ObterUltimoContratantePorProfissional(string cpfCnpj, UsuarioLogado usuarioLogado)
        {
            cpfCnpj = cpfCnpj.RemoveMascara();
            return Mapper.Map<ContratanteArtMultiplaViewModel>(_repository.ObterUltimo(x => x.CpfCnpjContratante == cpfCnpj && x.Art.ProfissionalID == usuarioLogado.PessoaID));
        }

        public ContratanteArtViewModel ObterUltimoContratante(string cpfCnpj, UsuarioLogado usuarioLogado)
        {
            cpfCnpj = cpfCnpj.RemoveMascara();
            return Mapper.Map<ContratanteArtViewModel>(_repository.ObterUltimo(x => x.CpfCnpjContratante == cpfCnpj && x.Art.ProfissionalID == usuarioLogado.PessoaID));
        }
    }
}