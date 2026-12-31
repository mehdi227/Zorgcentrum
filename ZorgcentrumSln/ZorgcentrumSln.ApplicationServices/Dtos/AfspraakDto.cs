using ZorgcentrumSln.Buildingblocks.ValueObjects;

namespace ZorgcentrumSln.ApplicationServices.Dtos;

public record AfspraakDto(AfspraakId id, DateTime datumTijdStart, int duurMin, AfdelingId afdelingId, PatientId patientId, ArtsId artsId);
public record ConsultatieDto(AfspraakId id, DateTime datumTijdStart, int duurMin, AfdelingId afdelingId, PatientId patientId, ArtsId artsId)
    : AfspraakDto(id, datumTijdStart, duurMin, afdelingId, patientId, artsId);
public record OperatieDto(AfspraakId id, DateTime datumTijdStart, int duurMin, AfdelingId afdelingId, PatientId patientId, ArtsId artsId, string beschrijving)
    : AfspraakDto(id, datumTijdStart, duurMin, afdelingId, patientId, artsId);
public record ControleDto(AfspraakId id, DateTime datumTijdStart, int duurMin, AfdelingId afdelingId, PatientId patientId, ArtsId artsId, AfspraakId referentieAfspraakId)
    : AfspraakDto(id, datumTijdStart, duurMin, afdelingId, patientId, artsId);
