using ZorgcentrumSln.Buildingblocks.Results;
using ZorgcentrumSln.Buildingblocks.ValueObjects;

namespace ZorgcentrumSln.Domain.Personen;

public class Patient : Persoon {
    public PatientId Id { get; }

    private Patient(PatientId id, RijksRegisterNr rrn, string naam, string voornaam, DateOnly birthdate)
        : base(rrn, naam, voornaam, birthdate) {
        Id = id;
    }

    public static Result<Patient> Create(PatientId id, RijksRegisterNr rrn, string naam, string voornaam, DateOnly birthdate) {
        List<Error> errors = new();

        var createPatientIdResult = PatientId.Create(id.Value);

        if (createPatientIdResult.IsFailure) {
            errors.AddRange(createPatientIdResult.Errors);
        }

        //vraag aan de persoon klasse of er fouten zijn voor de gemeenschappelijke properties
        var createCommonsResult = Persoon.GetValidationErrors(rrn, naam, voornaam, birthdate);

        if (createCommonsResult.IsFailure) {
            errors.AddRange(createCommonsResult.Errors);
        }
        //als er fouten zijn kan er geen Patient aangemaakt worden.
        if (errors.Any()) {
            //geef lijst van fouten terug
            return Result<Patient>.Failure(errors);
        }

        return Result<Patient>.Success(new Patient(id, rrn, naam, voornaam, birthdate));
    }
}
