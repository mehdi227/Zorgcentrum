using ZorgcentrumSln.Buildingblocks.ValueObjects;

namespace ZorgcentrumSln.ApplicationServices.Dtos;

public record PatientDto(PatientId id, RijksRegisterNr rrn, DateOnly birthdate, string naam, string voornaam);
