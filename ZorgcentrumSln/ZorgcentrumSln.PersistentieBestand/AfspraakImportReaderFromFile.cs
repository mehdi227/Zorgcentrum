using ZorgcentrumSln.ApplicationServicesProject.Dtos;
using ZorgcentrumSln.Buildingblocks.Results;

namespace ZorgcentrumSln.PersistentieBestand {
    public class AfspraakImportReaderFromFile {
        public IReadOnlyCollection<ImportedAfspraakDto> Read(string filename) {
            try {
                var linenumber = 0;

                List<AfspraakImportFromFileDto> result = new();

                foreach (var line in File.ReadLines(filename)) {
                    linenumber++;

                    Result<ImportedAfspraakDto> mapAfspraakDtoResult =; 
                }
            } catch (Exception ex) {

            }
        }
    }
}
