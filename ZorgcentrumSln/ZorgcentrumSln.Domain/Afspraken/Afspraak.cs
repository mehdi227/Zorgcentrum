using ZorgcentrumSln.Buildingblocks.Results;
using ZorgcentrumSln.Buildingblocks.ValueObjects;

namespace ZorgcentrumSln.Domain.Afspraken;

public abstract class Afspraak {
    public AfspraakId Id { get; }

    public DateTime DatumTijdStart { get; }

    public int DuurMin { get; }

    public RijksRegisterNr PatientRrn { get; }

    public RizivNr ArtsRizivNr { get; }

    public AfdelingId AfdelingId { get; }

    protected Afspraak(AfspraakId id, DateTime datumTijdStart, int duurMin, AfdelingId afdelingId, RijksRegisterNr patientRrn, RizivNr artsRizivNr) {
        Id = id;
        DatumTijdStart = datumTijdStart;
        DuurMin = duurMin;
        AfdelingId = afdelingId;
        PatientRrn = patientRrn;
        ArtsRizivNr = artsRizivNr;
    }

    public static Result<(AfspraakId AfspraakID, DateTime DatumTijdStart, int DuurMin, RijksRegisterNr PatientRrn, RizivNr ArtsRizivNr, AfdelingId AfdelingID)> GetValidationErrors(
        AfspraakId afspraakId, DateTime datumTijdStart, int duurMin, RijksRegisterNr patientRrn, RizivNr artsRizivNr, AfdelingId afdelingId) {

        List<Error> errors = new();

        var createAfspraakId = AfspraakId.Create(afspraakId.Value);
        if (createAfspraakId.IsFailure) {
            errors.AddRange(createAfspraakId.Errors);
        }

        if (datumTijdStart > DateTime.Now) {
            errors.Add(Error.Create("start van afspraak mag niet in de toekomst liggen"));
        }

        if (duurMin < 0) {
            errors.Add(Error.Create("duur van afspraak mag niet negatief zijn"));
        }

        var createPatientId = RijksRegisterNr.Create(patientRrn.Value);
        if (createPatientId.IsFailure) {
            errors.AddRange(createPatientId.Errors);
        }

        var createArtsId = RizivNr.Create(artsRizivNr.Value);
        if (createArtsId.IsFailure) {
            errors.AddRange(createArtsId.Errors);
        }

        var createAfdelingId = AfdelingId.Create(afdelingId.Value);
        if (createAfdelingId.IsFailure) {
            errors.AddRange(createAfdelingId.Errors);
        }

        if (errors.Any()) {
            return Result<(AfspraakId AfspraakID, DateTime DatumTijdStart, int DuurMin, RijksRegisterNr PatientRrn, RizivNr ArtsRizivNr, AfdelingId AfdelingID)>.Failure(errors);
        }
        return Result<(AfspraakId AfspraakID, DateTime DatumTijdStart, int DuurMin, RijksRegisterNr PatientRrn, RizivNr ArtsRizivNr, AfdelingId AfdelingID)>.Succes((afspraakId, datumTijdStart, duurMin, patientRrn, artsRizivNr, afdelingId));
    }

    public override bool Equals(object? obj) {
        return Equals(obj as Afspraak);
    }

    public bool Equals(Afspraak? other) {
        return other is not null &&
            this.Id == other.Id; //vergelijk op basis van de identiteit
    }
}
