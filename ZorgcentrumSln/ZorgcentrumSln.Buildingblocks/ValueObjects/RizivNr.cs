using ZorgcentrumSln.Buildingblocks.Results;

namespace ZorgcentrumSln.Buildingblocks.ValueObjects;

public sealed record RizivNr {
    private RizivNr(string value) {
        Value = value;
    }

    public string Value { get; }
    public static Result<RizivNr> Create(string value) {

        return Result<RizivNr>.Success(new RizivNr(value));
    }

    public static Result IsChecksumValid() {
        throw new NotImplementedException();
    }
    public static Result IsStructuurValid() {
        throw new NotImplementedException();
    }
}
