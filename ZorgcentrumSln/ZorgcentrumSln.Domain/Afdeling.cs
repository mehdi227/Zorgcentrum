using ZorgcentrumSln.Buildingblocks.Results;

using ZorgcentrumSln.Buildingblocks.ValueObjects;
using ZorgcentrumSln.Domain.Afspraken;

namespace ZorgcentrumSln.Domain;

public class Afdeling {
    public AfdelingId Id { get; }
    public string Naam { get; }
    public string Code { get; }
    public string Specialiteit { get; }
    public ZorgcentrumId ZorgcentrumId { get; }

    public Afdeling(AfdelingId id, string naam, string code, string specialiteit, ZorgcentrumId zorgcentrumId) {
        Id = id;
        Naam = naam;
        Code = code;
        Specialiteit = specialiteit;
        ZorgcentrumId = zorgcentrumId;
    }

    public static Result<Afdeling> Create(AfdelingId id, string naam, string code, string specialiteit, ZorgcentrumId zorgcentrumId) {
        List<Error> errors = new();

        var createAfdelingIdResult = AfdelingId.Create(id.Value);
        if (createAfdelingIdResult.IsFailure) {
            errors.AddRange(createAfdelingIdResult.Errors);
        }

        if (string.IsNullOrWhiteSpace(naam)) {
            errors.Add(Error.Create("naam mag niet null of whitespace zijn."));
        }

        if (string.IsNullOrWhiteSpace(code)) {
            errors.Add(Error.Create("code mag niet null of whitespace zijn."));
        }

        if (string.IsNullOrWhiteSpace(specialiteit)) {
            errors.Add(Error.Create("specialiteit mag niet null of whitespace zijn."));
        }

        var createZorgcentrumIdResult = ZorgcentrumId.Create(id.Value);
        if (createZorgcentrumIdResult.IsFailure) {
            errors.AddRange(createZorgcentrumIdResult.Errors);
        }

        if (errors.Any()) {
            return Result<Afdeling>.Failure(errors);
        }

        return Result<Afdeling>.Succes(new Afdeling(id, naam, code, specialiteit, zorgcentrumId));
    }

    private readonly HashSet<RijksRegisterNr> _ingeschrevenPatienten = new();
    public IReadOnlyCollection<RijksRegisterNr> IngeschrevenPatienten => _ingeschrevenPatienten.AsReadOnly();

    public Result RegistreerPatient(RijksRegisterNr rrn) {
        if (IngeschrevenPatienten.Contains(rrn)) {
            return Result.Failure(Error.Create("Patient is al ingeschreven."));
        }
        _ingeschrevenPatienten.Add(rrn);
        return Result.Succes();
    }

    private readonly HashSet<RizivNr> _ingeschrevenArtsen = new();
    public IReadOnlyCollection<RizivNr> IngeschrevenArtsen => _ingeschrevenArtsen.AsReadOnly();

    public Result RegistreerArts(RizivNr rizivNr) {
        if (IngeschrevenArtsen.Contains(rizivNr)) {
            return Result.Failure(Error.Create("Arts is al ingeschreven."));
        }
        _ingeschrevenArtsen.Add(rizivNr);
        return Result.Succes();
    }

    private readonly HashSet<Afspraak> _afspraken = new();
    public IReadOnlyCollection<Afspraak> Afspraken => _afspraken.AsReadOnly();

    public Result VoegAfspraakToe(Afspraak afspraak) {
        List<Error> errors = new();

        //controle is arts ingeschreven op de afdeling
        if (!IngeschrevenArtsen.Contains(afspraak.ArtsRizivNr)) {
            errors.Add(new Error("De arts verbonden met deze afspraak is niet ingeschreven op deze afdeling."));
        }
        //controle is patient ingeschreven op de afdeling
        if (!IngeschrevenPatienten.Contains(afspraak.PatientRrn)) {
            errors.Add(new Error("De patient verbonden met deze afspraak is niet ingeschreven op deze afdeling."));
        }
        //controle of de arts al een afspraak heeft op dat moment
        bool artsHeeftOverlap = Afspraken.Any(a =>
        a.ArtsRizivNr == afspraak.ArtsRizivNr &&
        Overlapt(a, afspraak));

        if (artsHeeftOverlap) {
            errors.Add(Error.Create("De arts heeft al een afspraak die overlapt in tijd."));
        }

        //controle of de patient al een afspraak heeft op dat moment
        bool patientHeeftOverlap = Afspraken.Any(a =>
            a.PatientRrn == afspraak.PatientRrn &&
            Overlapt(a, afspraak));

        if (patientHeeftOverlap) {
            errors.Add(Error.Create("De patient heeft al een afspraak die overlapt in tijd."));
        }

        //controle of patient al een afspraak had bij dezelfde arts op dezelfde dag
        bool patientHeeftAfspraakBijArts = Afspraken.Any(a =>
            a.PatientRrn == afspraak.PatientRrn &&
            a.ArtsRizivNr == afspraak.ArtsRizivNr &&
            a.DatumTijdStart.Date == afspraak.DatumTijdStart.Date);

        if (patientHeeftAfspraakBijArts) {
            errors.Add(Error.Create("Een patiënt mag maar één afspraak hebben bij dezelfde arts op dezelfde dag."));
        }

        if (errors.Any()) {
            return Result.Failure(errors);
        }

        _afspraken.Add(afspraak);

        return Result.Succes();
    }
    private bool Overlapt(Afspraak afspraakA, Afspraak afspraakB) {
        DateTime eindeA = afspraakA.DatumTijdStart.AddMinutes(afspraakA.DuurMin);
        DateTime eindeB = afspraakB.DatumTijdStart.AddMinutes(afspraakB.DuurMin);

        return afspraakA.DatumTijdStart < eindeB &&
               afspraakB.DatumTijdStart < eindeA;
    }

    public override bool Equals(object? obj) {
        return Equals(obj as Afdeling);
    }

    public bool Equals(Afdeling other) {
        return other is not null &&
            this.Id == other.Id;
    }

    public override int GetHashCode() {
        throw new NotImplementedException();
    }
}
