using ZorgcentrumSln.Buildingblocks.Results;
using ZorgcentrumSln.Buildingblocks.ValueObjects;

namespace ZorgcentrumSln.Domain.Personen;

public class Arts : Persoon {

    private string _specialisatie;
    public string Specialisatie {
        get { return _specialisatie; }
        init { _specialisatie = value; }
    }

    private RizivNr _rizivNr;
    public RizivNr RizivNr {
        get { return _rizivNr; }
        init { _rizivNr = value; }
    }

    private Arts(ArtsId id, RijksRegisterNr rrn, string naam, string voornaam, DateOnly birthdate, string specialisatie, RizivNr rizivNr)
        : base(rrn, naam, voornaam, birthdate) {
        _specialisatie = specialisatie;
        _rizivNr = rizivNr;
    }

    public static Result<Arts> Create(ArtsId id, RijksRegisterNr rrn, string naam, string voornaam, DateOnly birthdate, string specialisatie, RizivNr rizivNr) {
        List<Error> errors = new();

        var createArtsIdResult = ArtsId.Create(id.Value);

        if (createArtsIdResult.IsFailure) {
            errors.AddRange(createArtsIdResult.Errors);
        }

        //vraag aan de persoon klasse of er fouten zijn voor de gemeenschappelijke properties
        var artsResult = Persoon.GetValidationErrors(rrn, naam, voornaam, birthdate);

        if (artsResult.IsFailure) {
            errors.AddRange(artsResult.Errors);
        }

        var createRizivNrResult = RizivNr.Create(rizivNr.Value);

        if (createRizivNrResult.IsFailure) {
            errors.AddRange(createRizivNrResult.Errors);
        }

        if (errors.Any()) {
            return Result<Arts>.Failure(errors);
        }
        return Result<Arts>.Succes(new Arts(id, rrn, naam, voornaam, birthdate, specialisatie, rizivNr));
    }
}
