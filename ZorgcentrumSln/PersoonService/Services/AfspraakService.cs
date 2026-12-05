using ZorgcentrumSln.ApplicationServicesProject.Dtos;
using ZorgcentrumSln.ApplicationServicesProject.Factories;
using ZorgcentrumSln.BL.Afspraken;
using ZorgcentrumSln.BL.Interfaces;
using ZorgcentrumSln.Buildingblocks.Results;
using ZorgcentrumSln.Buildingblocks.ValueObjects;

namespace ZorgcentrumSln.ApplicationServicesProject.Services {
    public class AfspraakService {
        //dependancy injection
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

        public Result DeleteAfspraak(AfspraakId id) {
            if (!_afspraakRepo.Delete(id)) {
                return Result.Failure(Error.Create("Afspraak id werd niet terug gevonden."));
            }

            return Result.Succes();
        }

        public Result UpdateAfspraak(Afspraak afspraak) {
            if (!_afspraakRepo.Update(afspraak)) {
                return Result.Failure(Error.Create("Afspraak kon niet worden aangepast."));
            }

            return Result.Succes();
        }

        public Result<AfspraakDto> InsertAfspraak(Afspraak newAfspraak) {
            bool result = _afspraakRepo.Insert(newAfspraak);

            if (!result) {
                return Result<AfspraakDto>.Failure(Error.Create("De insert kon niet worden uitgevoerd"));
            }

            return Result<AfspraakDto>.Succes(AfspraakDtoFactory.CreateAfspraakDto(newAfspraak));
        }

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
    }
}
