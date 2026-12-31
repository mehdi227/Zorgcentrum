using ZorgcentrumSln.ApplicationServices.Dtos;
using ZorgcentrumSln.ApplicationServices.Factories;
using ZorgcentrumSln.Buildingblocks.Results;
using ZorgcentrumSln.Buildingblocks.ValueObjects;
using ZorgcentrumSln.Domain;
using ZorgcentrumSln.Domain.Afspraken;
using ZorgcentrumSln.Domain.DomainServices;
using ZorgcentrumSln.Domain.Interfaces;
using ZorgcentrumSln.Domain.Personen;

namespace ZorgcentrumSln.ApplicationServices.Services {
    public class AfspraakService {
        //dependancy injection met behulp van een interface
        private readonly IAfspraakRepository _afspraakRepo;
        private readonly IArtsRepository _artsRepo;
        private readonly IPatientRepository _patientRepo;
        private readonly IAfdelingRepository _afdelingRepo;
        private readonly AfspraakDomainService _afspraakDomainService;

        //constructor
        public AfspraakService(
            IAfspraakRepository afspraakRepo,
            IArtsRepository artsRepo,
            IPatientRepository patientRepo,
            AfspraakDomainService afspraakDomainService) {
            _afspraakRepo = afspraakRepo;
            _artsRepo = artsRepo;
            _patientRepo = patientRepo;
            _afspraakDomainService = afspraakDomainService;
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

            return Result<AfspraakDto>.Success(AfspraakDtoFactory.CreateAfspraakDto(afspraak));
        }

        //hier onder staat alle admin functionaliteit

        public Result DeleteAfspraak(AfspraakId id) {
            var getAfspraakByIdResult = GetAfspraakById(id);

            if (getAfspraakByIdResult.IsFailure) {
                return Result.Failure(Error.Create("Afspraak die u wilt verwijderen bestaat niet."));
            }

            _afspraakRepo.Delete(id);

            return Result.Success();
        }

        public Result<AfspraakDto> UpdateConsultatie(
            AfspraakId id,
            DateTime datumTijdStart,
            int duurMin,
            AfdelingId afdelingId,
            PatientId patientId,
            ArtsId artsId) {
            // 1. Controleer of de bestaande afspraak een Consultatie is
            Afspraak? bestaandAfspraak = _afspraakRepo.GetById(id);

            if (bestaandAfspraak is not Consultatie) {
                return Result<AfspraakDto>.Failure(
                    Error.Create("Consultatie niet gevonden."));
            }

            // 2. Maak de nieuwe Consultatie aan
            var nieuweConsultatieResult = Consultatie.Create(
                id,
                datumTijdStart,
                duurMin,
                afdelingId,
                patientId,
                artsId);

            if (nieuweConsultatieResult.IsFailure) {
                return Result<AfspraakDto>.Failure(
                    nieuweConsultatieResult.Errors);
            }

            Consultatie consultatie = nieuweConsultatieResult.Value!;

            // 3. Haal de afdeling op
            Afdeling? afdeling = _afdelingRepo.GetById(afdelingId);

            if (afdeling is null) {
                return Result<AfspraakDto>.Failure(
                    Error.Create("Afdeling niet gevonden."));
            }

            // 4. Controleer of arts en patiënt ingeschreven zijn
            var inschrijvingResult =
                afdeling.ValideerInschrijving(consultatie);

            if (inschrijvingResult.IsFailure) {
                return Result<AfspraakDto>.Failure(
                    inschrijvingResult.Errors);
            }

            // 5. Haal alle afspraken op behalve de bestaande afspraak
            var afspraken = _afspraakRepo.GetAll()
                .Where(a => a.Id != id)
                .ToList();

            // 6. Controleer globale afsprakenregels
            var globaleValidatie =
                _afspraakDomainService.ValideerGlobaleRegels(
                    consultatie,
                    afspraken);

            if (globaleValidatie.IsFailure) {
                return Result<AfspraakDto>.Failure(
                    globaleValidatie.Errors);
            }

            // 7. Update de afspraak
            _afspraakRepo.Update(consultatie);

            return Result<AfspraakDto>.Success(
                AfspraakDtoFactory.CreateAfspraakDto(consultatie));
        }


        public Result<AfspraakDto> UpdateOperatie(AfspraakId id, DateTime datumTijdStart, int duurMin, AfdelingId afdelingID, PatientId patientId, ArtsId artsId, string beschrijving) {
            Afspraak? bestaandafspraak = _afspraakRepo.GetById(id);

            if (bestaandafspraak is not Operatie) {
                return Result<AfspraakDto>.Failure(Error.Create("Operatie niet gevonden"));
            }

            Result<Operatie> result =
                Operatie.Create(id, datumTijdStart, duurMin, afdelingID, patientId, artsId, beschrijving);

            if (result.IsFailure) {
                return Result<AfspraakDto>.Failure(result.Errors);
            }

            _afspraakRepo.Update(result.Value!);

            return Result<AfspraakDto>.Success(
                AfspraakDtoFactory.CreateAfspraakDto(result.Value!));
        }
        public Result<AfspraakDto> UpdateControle(AfspraakId id, DateTime datumTijdStart, int duurMin, AfdelingId afdelingID, PatientId patientId, ArtsId artsId, AfspraakId referentieAfspraakID) {
            Afspraak? bestaandAfspraak = _afspraakRepo.GetById(id);

            if (bestaandAfspraak is not Controle) {
                return Result<AfspraakDto>.Failure(Error.Create("Controle niet gevonden"));
            }

            Result<Controle> result =
                Controle.Create(id, datumTijdStart, duurMin, afdelingID, patientId, artsId, referentieAfspraakID);

            if (result.IsFailure) {
                return Result<AfspraakDto>.Failure(result.Errors);
            }

            _afspraakRepo.Update(result.Value!);

            return Result<AfspraakDto>.Success(
                AfspraakDtoFactory.CreateAfspraakDto(result.Value!));
        }

        public Result<AfspraakDto> AddConsultatie(AfspraakId id, DateTime datumTijdStart, int duurMin, AfdelingId afdelingId, PatientId patientId, ArtsId artsId) {
            List<Error> errors = new();

            Result<Consultatie> createConsultatieResult =
                Consultatie.Create(id, datumTijdStart, duurMin, afdelingId, patientId, artsId);

            if (createConsultatieResult.IsFailure) {
                errors.AddRange(createConsultatieResult.Errors);
            }

            Afdeling? afdeling = _afdelingRepo.GetById(afdelingId);

            if (afdeling is null) {
                return Result<AfspraakDto>.Failure(Error.Create("Afdeling niet gevonden."));
            }

            Arts? arts = _artsRepo.GetById(artsId);
            Patient? patient = _patientRepo.GetById(patientId);
            Consultatie? consultatie = createConsultatieResult.Value;

            var inschrijvingResult = afdeling.ValideerInschrijving(consultatie!);

            if (inschrijvingResult.IsFailure) {
                errors.AddRange(inschrijvingResult.Errors);
            }

            var validAfspraakResult = _afspraakDomainService.ValideerGlobaleRegels(consultatie!, afdeling.Afspraken);

            if (validAfspraakResult.IsFailure) {
                errors.AddRange(validAfspraakResult.Errors);
            }

            if (errors.Any()) {
                return Result<AfspraakDto>.Failure(errors);
            }


            _afspraakRepo.Insert(createConsultatieResult.Value!);

            return Result<AfspraakDto>.Success(
                AfspraakDtoFactory.CreateAfspraakDto(createConsultatieResult.Value!));
        }

        public Result<AfspraakDto> AddOperatie(AfspraakId id, DateTime datumTijdStart, int duurMin, AfdelingId afdelingId, PatientId patientId, ArtsId artsId, string beschrijving) {
            List<Error> errors = new();
            Result<Operatie> createOperatieResult =
                Operatie.Create(id, datumTijdStart, duurMin, afdelingId, patientId, artsId, beschrijving);

            if (createOperatieResult.IsFailure) {
                return Result<AfspraakDto>.Failure(createOperatieResult.Errors);
            }

            Afdeling? afdeling = _afdelingRepo.GetById(afdelingId);

            if (afdeling is null) {
                return Result<AfspraakDto>.Failure(Error.Create("Afdeling niet gevonden"));
            }

            Arts? arts = _artsRepo.GetById(artsId);
            Patient? patient = _patientRepo.GetById(patientId);
            Operatie? operatie = createOperatieResult.Value;

            var inschrijvingResult = afdeling.ValideerInschrijving(operatie!);

            if (inschrijvingResult.IsFailure) {
                errors.AddRange(inschrijvingResult.Errors);
            }

            var globaleValidatie = _afspraakDomainService.ValideerGlobaleRegels(operatie, afdeling.Afspraken);

            if (globaleValidatie.IsFailure) {
                errors.AddRange(globaleValidatie.Errors);
            }

            if (errors.Any()) {
                return Result<AfspraakDto>.Failure(errors);
            }

            _afspraakRepo.Insert(createOperatieResult.Value!);

            return Result<AfspraakDto>.Success(
                AfspraakDtoFactory.CreateAfspraakDto(createOperatieResult.Value!));
        }

        public Result<AfspraakDto> AddControle(AfspraakId id, DateTime datumTijdStart, int duurMin, AfdelingId afdelingId, PatientId patientId, ArtsId artsId, AfspraakId referentieAfspraakID) {
            List<Error> errors = new();
            Result<Controle> createControleResult =
                Controle.Create(
                    id,
                    datumTijdStart,
                    duurMin,
                    afdelingId,
                    patientId,
                    artsId,
                    referentieAfspraakID);

            if (createControleResult.IsFailure) {
                errors.AddRange(createControleResult.Errors);
            }

            Afdeling? afdeling = _afdelingRepo.GetById(afdelingId);

            if (afdeling is null) {
                return Result<AfspraakDto>.Failure(Error.Create("afdeling niet gevonden."));
            }

            Arts? arts = _artsRepo.GetById(artsId);
            Patient? patient = _patientRepo.GetById(patientId);
            Controle? controle = createControleResult.Value;

            var inschrijvingResult = afdeling.ValideerInschrijving(controle!);

            if (inschrijvingResult.IsFailure) {
                errors.AddRange(inschrijvingResult.Errors);
            }

            var globaleValidatie = _afspraakDomainService.ValideerGlobaleRegels(controle, afdeling.Afspraken);

            if (globaleValidatie.IsFailure) {
                errors.AddRange(globaleValidatie.Errors);
            }

            if (errors.Any()) {
                return Result<AfspraakDto>.Failure(errors);
            }

            _afspraakRepo.Insert(createControleResult.Value!);

            return Result<AfspraakDto>.Success(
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

        public IReadOnlyCollection<AfspraakDto> GetAfsprakenByArts(ArtsId artsId) {
            IEnumerable<Afspraak> afsprakenByArts = _afspraakRepo.GetByArts(artsId);

            List<AfspraakDto> afspraakDtos = new();

            foreach (Afspraak a in afsprakenByArts) {
                afspraakDtos.Add(AfspraakDtoFactory.CreateAfspraakDto(a));
            }

            return afspraakDtos;
        }
        public IReadOnlyCollection<AfspraakDto> GetAfsprakenByPatient(PatientId patientId) {
            IEnumerable<Afspraak> afsprakenByPatient = _afspraakRepo.GetByPatient(patientId);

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
