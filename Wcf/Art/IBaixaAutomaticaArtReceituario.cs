namespace Wcf.Art
{
    using System.ServiceModel;

    [ServiceContract]
    public interface IBaixaAutomaticaArtReceituario
    {
        [OperationContract]
        void BaixarART(int artID, string chaveAcesso);
    }
}