using ZorgcentrumSln.Buildingblocks.Results;
using ZorgcentrumSln.Buildingblocks.ValueObjects;

namespace ZorgcentrumSln.Domain.Personen;

public class Arts : Persoon {
    public ArtsId Id { get; }

    public string Specialisatie { get; }

    public RizivNr RizivNr { get; }

    private Arts(ArtsId id, RijksRegisterNr rrn, string naam, string voornaam, DateOnly birthdate, string specialisatie, RizivNr rizivNr)
        : base(rrn, naam, voornaam, birthdate) {
        Id = id;
        Specialisatie = specialisatie;
        RizivNr = rizivNr;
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

        if (string.IsNullOrWhiteSpace(specialisatie)) {
            errors.Add(Error.Create("Een arts moet exact 1 specialisatie hebben."));
        }

        var createRizivNrResult = RizivNr.Create(rizivNr.Value);

        if (createRizivNrResult.IsFailure) {
            errors.AddRange(createRizivNrResult.Errors);
        }

        if (errors.Any()) {
            return Result<Arts>.Failure(errors);
        }
        return Result<Arts>.Success(new Arts(id, rrn, naam, voornaam, birthdate, specialisatie, rizivNr));
    }
}
