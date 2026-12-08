using ZorgcentrumSln.Buildingblocks.Results;

namespace ZorgcentrumSln.Buildingblocks.Exceptions;

public class DataIntegriteitException : Exception {
    private IReadOnlyCollection<Error> Errors { get; }

    public DataIntegriteitException(string? message, IReadOnlyCollection<Error> errors) : base(message) {
        Errors = errors;
    }

}
