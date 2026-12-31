using ZorgcentrumSln.Buildingblocks.Results;
using ZorgcentrumSln.Buildingblocks.ValueObjects;

namespace ZorgcentrumSln.Domain;

public class Zorgcentrum {
    public static Result<Zorgcentrum> Create(ZorgcentrumId id) {
        List<Error> errors = new();

        var createZorgcentrumIdResult = ZorgcentrumId.Create(id.Value);

        if (createZorgcentrumIdResult.IsFailure) {
            errors.AddRange(createZorgcentrumIdResult.Errors);
        }

        if (errors.Any()) {
            return Result<Zorgcentrum>.Failure(errors);
        }

        return Result<Zorgcentrum>.Success(new Zorgcentrum(id));
    }
    private Zorgcentrum(ZorgcentrumId id) {
        Id = id;
    }
    public ZorgcentrumId Id { get; }
    private readonly List<AfdelingId> _afdelingen = new();
    public IReadOnlyCollection<AfdelingId> Afdelingen => _afdelingen.AsReadOnly();
    public bool BestaatAfdeling(AfdelingId afdelingId) {
        if (_afdelingen.Contains(afdelingId)) {
            return true;
        }
        return false;
    }
}
