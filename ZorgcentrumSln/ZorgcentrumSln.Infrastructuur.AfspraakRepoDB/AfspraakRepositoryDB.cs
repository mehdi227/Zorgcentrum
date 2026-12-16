using ZorgcentrumSln.Buildingblocks.ValueObjects;
using ZorgcentrumSln.Domain.Afspraken;
using ZorgcentrumSln.Domain.Interfaces;
using ZorgcentrumSln.Buildingblocks.Exceptions;
using Microsoft.Data.SqlClient;
using ZorgcentrumSln.Buildingblocks.Results;

namespace ZorgcentrumSln.Infrastructuur.AfspraakRepoDB;

public class AfspraakRepositoryDB : IAfspraakRepository {
    private string _connectionString;

    public AfspraakRepositoryDB(string connectionString) {
        _connectionString = connectionString;
    }

    public IEnumerable<Afspraak> GetAll() {
        List<Afspraak> afspraken = new();

        try {
            using SqlConnection connection = new(_connectionString);

            const string sql = @"
                SELECT  a.ID,
                    a.AfspraakType,
                    a.Datum,
                    a.Tijd,
                    a.Duur,
                    a.ArtsID,
                    a.PatientID,
                    a.AfdelingID,
                    p.Rijks_Register_Nummer AS RijksRegisterNummerPatient,
                    ar.Riziv_Nummer AS RizivNummerArts,
                    co.ReferentieAfspraakID,
                    o.Beschrijving
                FROM Afspraken a
                INNER JOIN Patienten p
                    ON a.PatientID = p.PatientID
                INNER JOIN Artsen ar
                    ON a.ArtsID = ar.ArtsID
                LEFT JOIN Controles co
                    ON a.ID = co.AfspraakID
                LEFT JOIN Operaties o
                    ON a.ID = o.AfspraakID";

            //INNER JOIN Patienten om rrn van patient te krijgen met p.Rijks_Register_Nummer AS RijksRegisterNummerPatient
            //INNER JOIN Artsen om rizivNr van arts te krijgen met ar.Riziv_Nummer AS RizivNummerArts
            //LEFT JOIN Controles om referentieafspraakID te krijgen met co.ReferentieAfspraakID
            //LEFT JOIN Operaties om beschrijving te krijgen met o.Beschrijving

            using SqlCommand command = new(sql, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read()) {
                afspraken.Add(MapAfspraak(reader));
            }

            return afspraken;
        } catch (Exception ex) {
            throw new InfrastructuurException(
                "Fout by ophalen van afspraken",
                ex);
        }
    }

    public Afspraak? GetById(AfspraakId id) {
        try {
            using SqlConnection connection = new(_connectionString);

            const string sql = @"
                SELECT  a.ID,
                        a.AfspraakType,
                        a.Datum,
                        a.Tijd,
                        a.Duur,
                        a.ArtsID,
                        a.PatientID,
                        a.AfdelingID
                FROM Afspraken a
                WHERE a.ID = @ID";

            using SqlCommand command = new(sql, connection);

            command.Parameters.AddWithValue("@ID", id.Value);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            if (!reader.Read())
                return null;

            return MapAfspraak(reader);
        } catch (Exception ex) {
            throw new InfrastructuurException("Fout bij ophalen van afspraak", ex);
        }
    }

    public void Insert(Afspraak afspraak) {
        if (afspraak is null) {
            throw new ArgumentNullException(nameof(afspraak));
        }

        try {
            using SqlConnection connection = new(_connectionString);

            connection.Open();

            using SqlTransaction transaction = connection.BeginTransaction();
            try {
                InsertBasisAfspraak(afspraak, connection, transaction);

                switch (afspraak) {
                    case Consultatie consultatie:
                        InsertConsultatie(consultatie, connection, transaction);
                        break;
                    case Controle controle:
                        InsertControle(controle, connection, transaction);
                        break;
                    case Operatie operatie:
                        InsertOperatie(operatie, connection, transaction);
                        break;
                }

                transaction.Commit();
            } catch {
                transaction.Rollback();
                throw;
            }
        } catch (Exception ex) {
            throw new InfrastructuurException("Fout bij toevoegen van afspraak", ex);
        }
    }

    public bool Update(Afspraak afspraak) {
        throw new NotImplementedException();
    }

    public bool Delete(AfspraakId id) {
        throw new NotImplementedException();
    }

    private static Afspraak MapAfspraak(SqlDataReader reader) {
        //GetAfspraakType
        string type = reader.GetString(
            reader.GetOrdinal("AfspraakType"));
        //GetAfspraakId
        Guid afspraakGuid = reader.GetGuid(reader.GetOrdinal("AfspraakID"));

        var createAfspraakIdResult = AfspraakId.Create(afspraakGuid);

        if (createAfspraakIdResult.IsFailure) {
            throw new DataIntegriteitException("Fout op een AfspraakId", createAfspraakIdResult.Errors);
        }

        AfspraakId afspraakId = createAfspraakIdResult.Value!;

        //GetDatumTijdStart
        DateOnly datum = DateOnly.FromDateTime(
            reader.GetDateTime(reader.GetOrdinal("Datum")));

        TimeOnly tijd = TimeOnly.FromTimeSpan(
            reader.GetTimeSpan(reader.GetOrdinal("Tijd")));

        DateTime datumTijdStart = datum.ToDateTime(tijd);
        //GetDuurMin
        int duurMin =
            Convert.ToInt32(reader["Duur"]);

        //GetAfdelingId
        Guid afdelingGuid =
            reader.GetGuid(reader.GetOrdinal("AfdelingID"));

        var createAfdelingIdResult = AfdelingId.Create(afdelingGuid);

        if (createAfdelingIdResult.IsFailure) {
            throw new DataIntegriteitException("Fout op een AfdelingId", createAfdelingIdResult.Errors);
        }

        AfdelingId afdelingId = createAfdelingIdResult.Value!;
        //GetPatientRrn
        string rijksRegisterNummerPatientAsString =
            reader.GetString(reader.GetOrdinal("RijksRegisterNummerPatient"));

        var createRijksRegisterNrPatient = RijksRegisterNr.Create(rijksRegisterNummerPatientAsString);

        if (createRijksRegisterNrPatient.IsFailure) {
            throw new DataIntegriteitException("Fout op een patient rijksregisternummer", createRijksRegisterNrPatient.Errors);
        }

        RijksRegisterNr patientRrn = createRijksRegisterNrPatient.Value!;

        //GetArtsRizivNr
        string ArtsRizivNrAsString =
            reader.GetString(reader.GetOrdinal("RizivNummerArts"));

        var createArtsRizivNrResult = RizivNr.Create(ArtsRizivNrAsString);

        if (createArtsRizivNrResult.IsFailure) {
            throw new DataIntegriteitException("Fout op een arts rizivNr", createArtsRizivNrResult.Errors);
        }

        RizivNr artsRizivNr = createArtsRizivNrResult.Value!;
        //GetOperatieBeschrijving
        string beschrijving = reader.GetString(reader.GetOrdinal("Beschrijving"));

        //GetControleAfspraakReferentie
        Guid referentieAfspraakGuid = reader.GetGuid(reader.GetOrdinal("ReferentieAfspraakID"));

        var createReferentieAfspraakIdResult = AfspraakId.Create(referentieAfspraakGuid);

        if (createReferentieAfspraakIdResult.IsFailure) {
            throw new DataIntegriteitException("Fout op referentieAfspraakID", createReferentieAfspraakIdResult.Errors);
        }

        AfspraakId referentieAfspraakId = createReferentieAfspraakIdResult.Value!;

        switch (type) {
            case "Consultatie":
                var createConsultatieResult = Consultatie.Create(
                    afspraakId,
                    datumTijdStart,
                    duurMin,
                    afdelingId,
                    patientRrn,
                    artsRizivNr);

                if (createConsultatieResult.IsFailure) {
                    throw new DataIntegriteitException("Fout op aanmaken Consultatie", createConsultatieResult.Errors);
                }

                return createConsultatieResult.Value!;

            case "Operatie":
                var createOperatieResult = Operatie.Create(
                    afspraakId,
                    datumTijdStart,
                    duurMin,
                    afdelingId,
                    patientRrn,
                    artsRizivNr,
                    beschrijving);

                if (createOperatieResult.IsFailure) {
                    throw new DataIntegriteitException("Fout op aanmaken Operatie", createOperatieResult.Errors);
                }

                return createOperatieResult.Value!;

            case "Controle":
                var createControleResult = Controle.Create(
                    afspraakId,
                    datumTijdStart,
                    duurMin,
                    afdelingId,
                    patientRrn,
                    artsRizivNr,
                    referentieAfspraakId);

                if (createControleResult.IsFailure) {
                    throw new DataIntegriteitException("Fout op aanmaken Controle", createControleResult.Errors);
                }

                return createControleResult.Value!;

            default: throw new NotImplementedException("Ongekend type afspraak uit de database");
        }
    }

    private static void InsertBasisAfspraak(
        Afspraak afspraak,
        SqlConnection connection,
        SqlTransaction transaction) {

    }

    private static void InsertControle(
        Controle controle,
        SqlConnection connection,
        SqlTransaction transaction) {

    }
    private static void InsertOperatie(
        Operatie operatie,
        SqlConnection connection,
        SqlTransaction transaction) {

    }

    private static void InsertConsultatie(
        Consultatie consultatie,
        SqlConnection connection,
        SqlTransaction transaction) {

    }

    private static void UpdateBasisAfspraak(
        Afspraak afspraak,
        SqlConnection connection,
        SqlTransaction transaction) {

    }
    private static void UpdateControle(
        Controle controle,
        SqlConnection connection,
        SqlTransaction transaction) {

    }
    private static void UpdateOperatie(
        Operatie operatie,
        SqlConnection connection,
        SqlTransaction transaction) {

    }
    private static void UpdateConsultatie(
        Consultatie consultatie,
        SqlConnection connection,
        SqlTransaction transaction) {

    }

    private static void DeleteBasisTabel(
        AfspraakId id,
        SqlConnection connection,
        SqlTransaction transaction) {

    }

    private static void DeleteSubTabellen(
        AfspraakId id,
        SqlConnection connection,
        SqlTransaction transaction) {

    }

    public IEnumerable<Afspraak> GetBetweenDates(DateOnly startDatum, DateOnly eindDatum) {
        throw new NotImplementedException();
    }

    public IEnumerable<Afspraak> GetByArts(RizivNr rizivNr) {
        throw new NotImplementedException();
    }

    public IEnumerable<Afspraak> GetByDepartment(AfdelingId id) {
        throw new NotImplementedException();
    }



    public IEnumerable<Afspraak> GetByPatient(RijksRegisterNr rrn) {
        throw new NotImplementedException();
    }

    public IEnumerable<Afspraak> GetInFuture() {
        throw new NotImplementedException();
    }

    public IEnumerable<Afspraak> GetInPast() {
        throw new NotImplementedException();
    }

    public IEnumerable<Afspraak> GetToday() {
        throw new NotImplementedException();
    }
}
