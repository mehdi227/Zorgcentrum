using ZorgcentrumSln.Buildingblocks.Results;

namespace ZorgcentrumSln.Buildingblocks.ValueObjects {
    public sealed record PatientId {
        public Guid Value;

        private PatientId(Guid id) {
            Value = id;
        }

        public static Result<PatientId> Create(Guid id) {
            if (id == Guid.Empty) {
                return Result<PatientId>.Failure(Error.Create("Het persoon ID mag niet leeg zijn."));
            }

            return Result<PatientId>.Success(new PatientId(id));
        }

        public static PatientId CreateUnique() => new(Guid.NewGuid());
    }
}
