namespace GreenGateRace1.Servisi
{
    public interface IEmailServis
    {
        Task PosaljiAsync(string primalacEmail, string primalacIme,
                          string naslov, string htmlSadrzaj,
                          byte[]? prilog = null, string? nazivPriloga = null);
    }
}
