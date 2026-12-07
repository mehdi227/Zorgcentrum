using System.Reflection.Metadata.Ecma335;
using ZorgcentrumSln.ApplicationServicesProject.Dtos;
using ZorgcentrumSln.ApplicationServicesProject.Factories;
using ZorgcentrumSln.Buildingblocks.Results;
using ZorgcentrumSln.Buildingblocks.ValueObjects;
using ZorgcentrumSln.Domain.Afspraken;
using ZorgcentrumSln.Domain.Interfaces;

namespace ZorgcentrumSln.ApplicationServicesProject.Services {
    public class AfspraakService {
        //dependancy injection + interface
        private IAfspraakRepository _afspraakRepo;
        //constructor
        public AfspraakService(IAfspraakRepository afspraakRepo) {
            _afspraakRepo = afspraakRepo;
        }
        public IReadOnlyCollection<AfspraakDto> GetAllAfspraken() {
            IEnumerable<Afspraak> afspraken = _afspraakRepo.GetAll();

            List<AfspraakDto> afspraakDtos = new();

            foreach (Afspraak a in afspraken) {
                afspraakDtos.Add(AfspraakDtoFactory.CreateAfspraakDto(a));
            }

            return afspraakDtos;
        }

        public Result<AfspraakDto> GetAfspraakById(AfspraakId id) {
            Afspraak? afspraak = _afspraakRepo.GetById(id);

            if (afspraak == null) {
                return Result<AfspraakDto>.Failure(Error.Create("Afspraak werd niet terug gevonden."));
            }

            return Result<AfspraakDto>.Succes(AfspraakDtoFactory.CreateAfspraakDto(afspraak));
        }

        //hier onder staat alle admin functionaliteit

        public Result DeleteAfspraak(AfspraakId id) {
            if (!_afspraakRepo.Delete(id)) {
                return Result.Failure(Error.Create("Afspraak id werd niet terug gevonden."));
            }

            return Result.Succes();
        }

        public Result<AfspraakDto> UpdateConsultatie(
            AfspraakId id,
            DateTime datumTijdStart,
            int duurMin,
            AfdelingId afdelingID,
            RijksRegisterNr patientRRN,
            RizivNr artsRizivNr) {
            Afspraak? bestaandAfspraak = _afspraakRepo.GetById(id);

            if (bestaandAfspraak is not Consultatie) {
                return Result<AfspraakDto>.Failure(
                    Error.Create("Consultatie niet gevonden"));
            }

            Result<Consultatie> result =
                Consultatie.Create(
                    id,
                    datumTijdStart,
                    duurMin,
                    afdelingID,
                    patientRRN,
                    artsRizivNr);

            if (result.IsFailure) {
                return Result<AfspraakDto>.Failure(result.Errors);
            }

            _afspraakRepo.Update(result.Value!);

            return Result<AfspraakDto>.Succes(
                AfspraakDtoFactory.CreateAfspraakDto(result.Value!));
        }
        public Result<AfspraakDto> UpdateOperatie(
            AfspraakId id,
            DateTime datumTijdStart,
            int duurMin,
            AfdelingId afdelingID,
            RijksRegisterNr patientRRN,
            RizivNr artsRizivNr,
            string beschrijving) {
            Afspraak? bestaandafspraak = _afspraakRepo.GetById(id);

            if (bestaandafspraak is not Operatie) {
                return Result<AfspraakDto>.Failure(
                    Error.Create("Operatie niet gevonden"));
            }

            Result<Operatie> result =
                Operatie.Create(
                    id,
                    datumTijdStart,
                    duurMin,
                    afdelingID,
                    patientRRN,
                    artsRizivNr,
                    beschrijving);

            if (result.IsFailure) {
                return Result<AfspraakDto>.Failure(result.Errors);
            }

            _afspraakRepo.Update(result.Value!);

            return Result<AfspraakDto>.Succes(
                AfspraakDtoFactory.CreateAfspraakDto(result.Value!));
        }
        public Result<AfspraakDto> UpdateControle(
            AfspraakId id,
            DateTime datumTijdStart,
            int duurMin,
            AfdelingId afdelingID,
            RijksRegisterNr patientRRN,
            RizivNr artsRizivNr,
            AfspraakId referentieAfspraakID
            ) {
            Afspraak? bestaandAfspraak = _afspraakRepo.GetById(id);

            if (bestaandAfspraak is not Controle) {
                return Result<AfspraakDto>.Failure(
                    Error.Create("Controle niet gevonden"));
            }

            Result<Controle> result =
                Controle.Create(
                    id,
                    datumTijdStart,
                    duurMin,
                    afdelingID,
                    patientRRN,
                    artsRizivNr,
                    referentieAfspraakID);

            if (result.IsFailure) {
                return Result<AfspraakDto>.Failure(result.Errors);
            }

            _afspraakRepo.Update(result.Value!);

            return Result<AfspraakDto>.Succes(
                AfspraakDtoFactory.CreateAfspraakDto(result.Value!));
        }

        public Result<AfspraakDto> AddConsultatie(
            AfspraakId id,
            DateTime datumTijdStart,
            int duurMin,
            AfdelingId afdelingID,
            RijksRegisterNr patientRRN,
            RizivNr artsRizivNr) {
            Result<Consultatie> createConsultatieResult = 
                Consultatie.Create(
                    id,
                    datumTijdStart,
                    duurMin,
                    afdelingID,
                    patientRRN,
                    artsRizivNr);

            if (createConsultatieResult.IsFailure) {
                return Result<AfspraakDto>.Failure(createConsultatieResult.Errors);
            }

            _afspraakRepo.Insert(createConsultatieResult.Value!);

            return Result<AfspraakDto>.Succes(
                AfspraakDtoFactory.CreateAfspraakDto(createConsultatieResult.Value!));
        }

        public Result<AfspraakDto> AddOperatie(
            AfspraakId id,
            DateTime datumTijdStart,
            int duurMin,
            AfdelingId afdelingID,
            RijksRegisterNr patientRRN,
            RizivNr artsRizivNr,
            string beschrijving) {
            Result<Operatie> createOperatieResult =
                Operatie.Create(
                    id,
                    datumTijdStart,
                    duurMin,
                    afdelingID,
                    patientRRN,
                    artsRizivNr,
                    beschrijving);

            if (createOperatieResult.IsFailure) {
                return Result<AfspraakDto>.Failure(createOperatieResult.Errors);
            }

            _afspraakRepo.Insert(createOperatieResult.Value!);

            return Result<AfspraakDto>.Succes(
                AfspraakDtoFactory.CreateAfspraakDto(createOperatieResult.Value!));
        }

        public Result<AfspraakDto> AddControle(
            AfspraakId id,
            DateTime datumTijdStart,
            int duurMin,
            AfdelingId afdelingID,
            RijksRegisterNr patientRRN,
            RizivNr artsRizivNr,
            AfspraakId referentieAfspraakID) {
            Result<Controle> createControleResult =
                Controle.Create(
                    id,
                    datumTijdStart,
                    duurMin,
                    afdelingID,
                    patientRRN,
                    artsRizivNr,
                    referentieAfspraakID);

            if (createControleResult.IsFailure) {
                return Result<AfspraakDto>.Failure(createControleResult.Errors);
            }

            _afspraakRepo.Insert(createControleResult.Value!);

            return Result<AfspraakDto>.Succes(
                AfspraakDtoFactory.CreateAfspraakDto(createControleResult.Value!));
        }

        //hier onder staat alle filter functionaliteit

        public IReadOnlyCollection<AfspraakDto> GetAfsprakenByAfdeling(AfdelingId id) {
            IEnumerable<Afspraak> afsprakenByDepartment = _afspraakRepo.GetByDepartment(id);

            List<AfspraakDto> afspraakDtos = new();

            foreach (Afspraak a in afsprakenByDepartment) {
                afspraakDtos.Add(AfspraakDtoFactory.CreateAfspraakDto(a));
            }

            return afspraakDtos;
        }

        public IReadOnlyCollection<AfspraakDto> GetAfsprakenByArts(RizivNr rizivNr) {
            IEnumerable<Afspraak> afsprakenByArts = _afspraakRepo.GetByArts(rizivNr);

            List<AfspraakDto> afspraakDtos = new();

            foreach (Afspraak a in afsprakenByArts) {
                afspraakDtos.Add(AfspraakDtoFactory.CreateAfspraakDto(a));
            }

            return afspraakDtos;
        }
        public IReadOnlyCollection<AfspraakDto> GetAfsprakenByPatient(RijksRegisterNr rrn) {
            IEnumerable<Afspraak> afsprakenByPatient = _afspraakRepo.GetByPatient(rrn);

            List<AfspraakDto> afspraakDtos = new();

            foreach (Afspraak a in afsprakenByPatient) {
                afspraakDtos.Add(AfspraakDtoFactory.CreateAfspraakDto(a));
            }

            return afspraakDtos;
        }
        public IReadOnlyCollection<AfspraakDto> GetAfsprakenToday() {
            IEnumerable<Afspraak> afsprakenToday = _afspraakRepo.GetToday();

            List<AfspraakDto> afspraakDtos = new();

            foreach (Afspraak a in afsprakenToday) {
                afspraakDtos.Add(AfspraakDtoFactory.CreateAfspraakDto(a));
            }

            return afspraakDtos;
        }
        public IReadOnlyCollection<AfspraakDto> GetAfsprakenInFuture() {
            IEnumerable<Afspraak> afsprakenInFuture = _afspraakRepo.GetInFuture();

            List<AfspraakDto> afspraakDtos = new();

            foreach (Afspraak a in afsprakenInFuture) {
                afspraakDtos.Add(AfspraakDtoFactory.CreateAfspraakDto(a));
            }

            return afspraakDtos;
        }
        public IReadOnlyCollection<AfspraakDto> GetAfsprakenInPast() {
            IEnumerable<Afspraak> afsprakenInPast = _afspraakRepo.GetInPast();

            List<AfspraakDto> afspraakDtos = new();

            foreach (Afspraak a in afsprakenInPast) {
                afspraakDtos.Add(AfspraakDtoFactory.CreateAfspraakDto(a));
            }

            return afspraakDtos;
        }
        public IReadOnlyCollection<AfspraakDto> GetAfsprakenBetweenDates(DateOnly startDatum, DateOnly eindDatum) {
            IEnumerable<Afspraak> afsprakenBetweenDates = _afspraakRepo.GetBetweenDates(startDatum, eindDatum);

            List<AfspraakDto> afspraakDtos = new();

            foreach (Afspraak a in afsprakenBetweenDates) {
                afspraakDtos.Add(AfspraakDtoFactory.CreateAfspraakDto(a));
            }

            return afspraakDtos;
        }
        
    }
}
