using ZorgcentrumSln.Buildingblocks.Results;

namespace ZorgcentrumSln.Buildingblocks.ValueObjects;

public sealed record ArtsId {
    public Guid Value;

    private ArtsId(Guid id) {
        Value = id;
    }

    public static Result<ArtsId> Create(Guid id) {
        if (id == Guid.Empty) {
            return Result<ArtsId>.Failure(Error.Create("Het persoon ID mag niet leeg zijn."));
        }

        return Result<ArtsId>.Success(new ArtsId(id));
    }

    public static ArtsId CreateUnique() => new(Guid.NewGuid());
}
