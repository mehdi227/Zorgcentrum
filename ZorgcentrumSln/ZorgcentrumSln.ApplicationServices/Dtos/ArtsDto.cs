using ZorgcentrumSln.Buildingblocks.ValueObjects;

namespace ZorgcentrumSln.ApplicationServices.Dtos;

public record ArtsDto(ArtsId id, RijksRegisterNr rrn, DateOnly birthdate, string naam, string voornaam, string specialisatie, RizivNr rizivNr);
