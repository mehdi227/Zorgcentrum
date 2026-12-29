using System.Globalization;
using ZorgcentrumSln.Buildingblocks.Results;
using ZorgcentrumSln.Buildingblocks.ValueObjects;

namespace ZorgcentrumSln.Domain.Personen;

public abstract class Persoon {
    public RijksRegisterNr Rrn { get; }
    public DateOnly Birthdate { get; init; }

    public string Naam { get; }

    public string Voornaam { get; }

    protected Persoon(RijksRegisterNr rrn, string naam, string voornaam, DateOnly birthdate) {
        Rrn = rrn;
        Naam = naam;
        Voornaam = voornaam;
        Birthdate = birthdate;
    }

    public static Result RrnBirthdateCorrelatieValid(string rrn, DateOnly birthdate) {
        string date = DateOnly.ParseExact(birthdate.ToString(), "yy-MM-dd", CultureInfo.InvariantCulture).ToString();
        string rrnDate = rrn[..6];
        if (date == rrnDate) {
            return Result.Success();
        } else return Result.Failure(new Error("RijksregisterNummer komt niet overeen met de geboortedatum"));
    }

    protected static Result<(RijksRegisterNr Rrn, String Naam, String Voornaam, DateOnly birthdate)> GetValidationErrors(
        RijksRegisterNr rrn, string naam, string voornaam, DateOnly birthdate) {
        List<Error> errors = new();

        var createRijksRegisterNummer = RijksRegisterNr.Create(rrn.Value);

        if (createRijksRegisterNummer.IsFailure) {
            errors.AddRange(createRijksRegisterNummer.Errors);
        }


        if (string.IsNullOrWhiteSpace(naam)) {
            errors.Add(Error.Create("Naam mag niet leeg zijn"));
        }

        if (string.IsNullOrWhiteSpace(voornaam)) {
            errors.Add(Error.Create("Voornaam mag niet leeg zijn"));
        }

        if (birthdate > DateOnly.FromDateTime(DateTime.Today)) {
            errors.Add(Error.Create("Geboortedatum mag niet in de toekomst liggen"));
        }

        //controleer of rijksregister en geboortedatum juiste correlatie hebben
        var rrnValid = Persoon.RrnBirthdateCorrelatieValid(rrn.Value, birthdate);
        if (rrnValid.IsFailure) {
            errors.AddRange(rrnValid.Errors);
        }

        //als de error lijst niet leeg is dan return Result met errors
        if (errors.Any()) {
            return Result<(RijksRegisterNr Rrn, String Naam, String Voornaam, DateOnly Birthdate)>.Failure(errors);
        }
        //alles is goed verlopen er zijn geen errors dus return Result met Object

        return Result<(RijksRegisterNr Rrn, String Naam, String Voornaam, DateOnly Birthdate)>.Success((rrn, naam, voornaam, birthdate));
    }
}
