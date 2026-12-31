using ZorgcentrumSln.Buildingblocks.Results;

using ZorgcentrumSln.Buildingblocks.ValueObjects;
using ZorgcentrumSln.Domain.Afspraken;

namespace ZorgcentrumSln.Domain;

public class Afdeling {
    public AfdelingId Id { get; }
    public string Naam { get; }
    public string Afkorting { get; }
    public string Specialiteit { get; }
    public ZorgcentrumId ZorgcentrumId { get; }

    private Afdeling(AfdelingId id, string naam, string afkorting, string specialiteit, ZorgcentrumId zorgcentrumId) {
        Id = id;
        Naam = naam;
        Afkorting = afkorting;
        Specialiteit = specialiteit;
        ZorgcentrumId = zorgcentrumId;
    }

    public static Result<Afdeling> Create(AfdelingId id, string naam, string afkorting, string specialiteit, ZorgcentrumId zorgcentrumId) {
        List<Error> errors = new();

        var createAfdelingIdResult = AfdelingId.Create(id.Value);
        if (createAfdelingIdResult.IsFailure) {
            errors.AddRange(createAfdelingIdResult.Errors);
        }

        if (string.IsNullOrWhiteSpace(naam)) {
            errors.Add(Error.Create("naam mag niet null of whitespace zijn."));
        }

        if (string.IsNullOrWhiteSpace(afkorting)) {
            errors.Add(Error.Create("code mag niet null of whitespace zijn."));
        }

        if (string.IsNullOrWhiteSpace(specialiteit)) {
            errors.Add(Error.Create("specialiteit mag niet null of whitespace zijn."));
        }

        var createZorgcentrumIdResult = ZorgcentrumId.Create(zorgcentrumId.Value);
        if (createZorgcentrumIdResult.IsFailure) {
            errors.AddRange(createZorgcentrumIdResult.Errors);
        }

        if (errors.Any()) {
            return Result<Afdeling>.Failure(errors);
        }

        return Result<Afdeling>.Success(new Afdeling(id, naam, afkorting, specialiteit, zorgcentrumId));
    }

    private readonly HashSet<PatientId> _patienten = new();
    public IReadOnlyCollection<PatientId> Patienten => _patienten.AsReadOnly();

    private readonly HashSet<ArtsId> _artsen = new();
    public IReadOnlyCollection<ArtsId> Artsen => _artsen.AsReadOnly();

    private readonly HashSet<Afspraak> _afspraken = new();
    public IReadOnlyCollection<Afspraak> Afspraken => _afspraken.AsReadOnly();

    public Result ValideerInschrijving(Afspraak afspraak) {
        List<Error> errors = new();

        if (!Artsen.Contains(afspraak.ArtsId)) {
            errors.Add(Error.Create(
                "De arts is niet ingeschreven op deze afdeling."));
        }

        if (!Patienten.Contains(afspraak.PatientId)) {
            errors.Add(Error.Create(
                "De patiënt is niet ingeschreven op deze afdeling."));
        }

        return errors.Any()
            ? Result.Failure(errors)
            : Result.Success();
    }

    public override bool Equals(object? obj) {
        return Equals(obj as Afdeling);
    }

    public bool Equals(Afdeling other) {
        return other is not null &&
            this.Id == other.Id;
    }

    public override int GetHashCode() {
        return Id.GetHashCode();
    }
}
