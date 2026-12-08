namespace ZorgcentrumSln.Buildingblocks.Exceptions;

public class InfrastructuurException : Exception {
    public InfrastructuurException() {
    }

    public InfrastructuurException(string? message) : base(message) {
    }

    public InfrastructuurException(string? message, Exception? innerException) : base(message, innerException) {
    }
}
