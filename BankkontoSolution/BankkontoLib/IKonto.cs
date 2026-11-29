namespace BankkontoLib
{
    public interface IKonto
    {
        int KontoNummer { get; }
        decimal Guthaben { get; }
        void ZahleEin(decimal betrag);
        void Beziehe(decimal betrag);
        void Transferiere(Bankkonto konto, decimal betrag);
        void SchreibeZinsGut(int anzahlTage);
        void SchliesseKontAb();
        void BerechneTageszins();
    }
}
