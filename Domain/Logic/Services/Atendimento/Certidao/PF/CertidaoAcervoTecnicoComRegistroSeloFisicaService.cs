namespace Domain.Logic.Services.Atendimento.Certidao.PF
{
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento.Certidao.PF;
    using Domain.Logic.Entities.Autenticacao;
    public partial class CertidaoPessoaFisicaService
    {

        public CertidaoPessoaFisica InformarIntervaloSelos(CertidaoPessoaFisica certidaoPessoaFisica, UsuarioLogado usuarioLogado)
        {
            certidaoPessoaFisica.EstadoValidoInformarIntervaloDeSelos(repository.ObterMaiorIntervaloDeSeloPorTipo(ETipoSelo.Físico));
            if (!certidaoPessoaFisica.EhValido) return certidaoPessoaFisica;

            var certidaoPessoaFisicaDB = ObterParaInformarIntervaloSelos(certidaoPessoaFisica.CertidaoPessoaFisicaID, usuarioLogado);
            if (!certidaoPessoaFisicaDB.EhValido) return certidaoPessoaFisicaDB;

            certidaoPessoaFisicaDB.InformarIntervaloDeSelos(certidaoPessoaFisica.SeloInicial.Value, certidaoPessoaFisica.SeloFinal.Value, ETipoSelo.Físico, usuarioLogado.UsuarioID);

            if (!certidaoPessoaFisicaDB.EhValido) return certidaoPessoaFisicaDB;


            if (repository.Atualizar(certidaoPessoaFisicaDB))
                certidaoPessoaFisicaDB.AdicionarMensagemDeSucesso("Intervalo de selos informado com sucesso!");
            else
                certidaoPessoaFisicaDB.AdicionarQuebraDeRegra("Erro ao informar o intervalo de selos!");

            return certidaoPessoaFisicaDB;
        }
    }
}
