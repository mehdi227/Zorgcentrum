using ZorgcentrumSln.ApplicationServices.Dtos;
using ZorgcentrumSln.Domain.Afspraken;

namespace ZorgcentrumSln.ApplicationServices.Factories {
    internal class AfspraakDtoFactory {
        public static AfspraakDto CreateAfspraakDto(Afspraak a) {
            return a switch {
                Consultatie consultatie => new ConsultatieDto(
                    consultatie.Id,
                    consultatie.DatumTijdStart,
                    consultatie.DuurMin,
                    consultatie.AfdelingId,
                    consultatie.PatientRrn,
                    consultatie.ArtsRizivNr),

                Operatie operatie => new OperatieDto(
                    operatie.Id,
                    operatie.DatumTijdStart,
                    operatie.DuurMin,
                    operatie.AfdelingId,
                    operatie.PatientRrn,
                    operatie.ArtsRizivNr,
                    operatie.Beschrijving),

                Controle controle => new ControleDto(
                    controle.Id,
                    controle.DatumTijdStart,
                    controle.DuurMin,
                    controle.AfdelingId,
                    controle.PatientRrn,
                    controle.ArtsRizivNr,
                    controle.ReferentieAfspraakID)

            };
        }
    }
}
