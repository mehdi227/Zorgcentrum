using ZorgcentrumSln.Buildingblocks.Results;
using ZorgcentrumSln.Buildingblocks.ValueObjects;

namespace ZorgcentrumSln.ApplicationServicesProject.Dtos {
    public record ImportedAfspraakDto(Guid id, DateTime datumTijdStart, int duurMin, AfdelingId afdelingId, RijksRegisterNr patientRrn, RizivNr artsRizivNr);
    public record ImportedConsultatieDto(Guid id, DateTime datumTijdStart, int duurMin, AfdelingId afdelingId, RijksRegisterNr patientRrn, RizivNr artsRizivNr) 
        : ImportedAfspraakDto(id, datumTijdStart, duurMin, afdelingId, patientRrn, artsRizivNr);
    public record ImportedOperatieDto(Guid id, DateTime datumTijdStart, int duurMin, AfdelingId afdelingId, RijksRegisterNr patientRrn, RizivNr artsRizivNr, string beschrijving) 
        : ImportedAfspraakDto(id, datumTijdStart, duurMin, afdelingId, patientRrn, artsRizivNr);
    public record ImportedControleDto(Guid id, DateTime datumTijdStart, int duurMin, AfdelingId afdelingId, RijksRegisterNr patientRrn, RizivNr artsRizivNr, AfspraakId referentieAfspraak)
        : ImportedAfspraakDto(id, datumTijdStart, duurMin, afdelingId, patientRrn, artsRizivNr);
    public record AfspraakImportFromFileDto(int linenumber, string rawText, Result<ImportedAfspraakDto> afspraakDtoResult);
}
