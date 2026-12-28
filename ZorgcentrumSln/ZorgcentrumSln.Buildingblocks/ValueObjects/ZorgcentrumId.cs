using ZorgcentrumSln.Buildingblocks.Results;
namespace ZorgcentrumSln.Buildingblocks.ValueObjects {
    public sealed record ZorgcentrumId {
        public Guid Value;

        private ZorgcentrumId(Guid id) {
            Value = id;
        }

        public static Result<ZorgcentrumId> Create(Guid id) {
            if (id == Guid.Empty) {
                return Result<ZorgcentrumId>.Failure(Error.Create("Het zorgcentrum ID mag niet leeg zijn."));
            }

            return Result<ZorgcentrumId>.Success(new ZorgcentrumId(id));
        }
        public static ZorgcentrumId CreateUnique() => new(Guid.NewGuid());
    }
}
