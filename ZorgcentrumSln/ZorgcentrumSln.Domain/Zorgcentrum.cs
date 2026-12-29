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
    private readonly List<Afdeling> _afdelingen = new();
    public IReadOnlyCollection<Afdeling> Afdelingen => _afdelingen.AsReadOnly();
    public Result VoegAfdelingToe(Afdeling afdeling) {
        List<Error> errors = new();

        if (_afdelingen.Contains(afdeling)) {
            errors.Add(Error.Create("Afdeling bestaat al."));
        }

        if (errors.Any()) {
            return Result.Failure(errors);
        }

        _afdelingen.Add(afdeling);

        return Result.Success();
    }
}
