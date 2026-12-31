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
                    consultatie.PatientId,
                    consultatie.ArtsId),

                Operatie operatie => new OperatieDto(
                    operatie.Id,
                    operatie.DatumTijdStart,
                    operatie.DuurMin,
                    operatie.AfdelingId,
                    operatie.PatientId,
                    operatie.ArtsId,
                    operatie.Beschrijving),

                Controle controle => new ControleDto(
                    controle.Id,
                    controle.DatumTijdStart,
                    controle.DuurMin,
                    controle.AfdelingId,
                    controle.PatientId,
                    controle.ArtsId,
                    controle.ReferentieAfspraakID)

            };
        }
    }
}
