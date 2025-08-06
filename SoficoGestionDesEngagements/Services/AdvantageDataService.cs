using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Advantage.Data.Provider;
using SoficoGestionDesEngagements.Models;

namespace SoficoGestionDesEngagements.Services
{
    public class AdvantageDataService : IDataService
    {
        private readonly DatabaseContext _context;

        public AdvantageDataService(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<List<Engagement>> GetAllEngagementsAsync()
        {
            return await Task.Run(() =>
            {
                var engagements = new List<Engagement>();
                using (var connection = _context.GetConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        SELECT * FROM Engagements 
                        ORDER BY ENG_NUMERO";

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            engagements.Add(MapReaderToEngagement(reader));
                        }
                    }
                }
                return engagements;
            });
        }

        public async Task<Engagement> GetEngagementAsync(string numero)
        {
            return await Task.Run(() =>
            {
                using (var connection = _context.GetConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT * FROM Engagements WHERE ENG_NUMERO = @numero";
                    command.Parameters.Add("@numero", numero);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapReaderToEngagement(reader);
                        }
                    }
                }
                return null;
            });
        }

        public async Task AddEngagementAsync(Engagement engagement)
        {
            await Task.Run(() =>
            {
                using (var connection = _context.GetConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        INSERT INTO Engagements (
                            ENG_NUMERO, ENG_TYPE, ENG_DATE, ENG_ORIGINE,
                            ENG_ADJID, ENG_ADJNOM, ENG_PRINCIPAL,
                            ENG_CHANTIER, ENG_SECTION, ENG_NATURE, ENG_COMPOSANTS,
                            ENG_DTMET, ENG_CSC, ENG_TOTHTVA, ENG_TOTTVA, ENG_TOTTTC,
                            ENG_CAUTION, ENG_CPTGEN, ENG_DEBUTEXEC, ENG_DELAIEXEC,
                            ENG_TYPEDELAIEXEC, ENG_STATUT, ENG_NOTES, IDACTIVITE,
                            ENG_LASTNUMFAC
                        ) VALUES (
                            @numero, @type, @date, @origine,
                            @adjId, @adjNom, @principal,
                            @chantier, @section, @nature, @composants,
                            @dtMet, @csc, @totalHTva, @totalTva, @totalTtc,
                            @caution, @cpteGen, @debutExec, @delaiExec,
                            @typeDelaiExec, @statut, @notes, @idActivite,
                            0
                        )";

                    AddEngagementParameters(command, engagement);
                    command.ExecuteNonQuery();

                    // Mise à jour de la table des indices
                    UpdateNextNumber(connection, engagement.Numero);
                }
            });
        }

        public async Task UpdateEngagementAsync(Engagement engagement)
        {
            await Task.Run(() =>
            {
                using (var connection = _context.GetConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        UPDATE Engagements SET
                            ENG_TYPE = @type,
                            ENG_DATE = @date,
                            ENG_ORIGINE = @origine,
                            ENG_ADJID = @adjId,
                            ENG_ADJNOM = @adjNom,
                            ENG_PRINCIPAL = @principal,
                            ENG_CHANTIER = @chantier,
                            ENG_SECTION = @section,
                            ENG_NATURE = @nature,
                            ENG_COMPOSANTS = @composants,
                            ENG_DTMET = @dtMet,
                            ENG_CSC = @csc,
                            ENG_TOTHTVA = @totalHTva,
                            ENG_TOTTVA = @totalTva,
                            ENG_TOTTTC = @totalTtc,
                            ENG_CAUTION = @caution,
                            ENG_CPTGEN = @cpteGen,
                            ENG_DEBUTEXEC = @debutExec,
                            ENG_DELAIEXEC = @delaiExec,
                            ENG_TYPEDELAIEXEC = @typeDelaiExec,
                            ENG_STATUT = @statut,
                            ENG_NOTES = @notes,
                            IDACTIVITE = @idActivite
                        WHERE ENG_NUMERO = @numero";

                    AddEngagementParameters(command, engagement);
                    command.ExecuteNonQuery();
                }
            });
        }

        public async Task DeleteEngagementAsync(string numero)
        {
            await Task.Run(() =>
            {
                using (var connection = _context.GetConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "DELETE FROM Engagements WHERE ENG_NUMERO = @numero";
                    command.Parameters.Add("@numero", numero);
                    command.ExecuteNonQuery();
                }
            });
        }

        public async Task<bool> HasFacturesAsync(string numeroEngagement)
        {
            return await Task.Run(() =>
            {
                using (var connection = _context.GetConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        SELECT COUNT(*) FROM Factures 
                        WHERE FAC_ENGAGEMENT = @numero";
                    command.Parameters.Add("@numero", numeroEngagement);

                    var count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            });
        }

        public async Task<List<string>> SearchFournisseursAsync(string searchTerm)
        {
            return await Task.Run(() =>
            {
                var results = new List<string>();
                using (var connection = _context.GetConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        SELECT CSUPNUM, CNAME1 FROM SUPPLIER 
                        WHERE CSUPNUM LIKE @search OR CNAME1 LIKE @search
                        ORDER BY CSUPNUM
                        LIMIT 20";
                    command.Parameters.Add("@search", $"%{searchTerm}%");

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            results.Add($"{reader["CSUPNUM"]} - {reader["CNAME1"]}");
                        }
                    }
                }
                return results;
            });
        }

        public async Task<Fournisseur> GetFournisseurAsync(string id)
        {
            return await Task.Run(() =>
            {
                using (var connection = _context.GetConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT * FROM SUPPLIER WHERE CSUPNUM = @id";
                    command.Parameters.Add("@id", id);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Fournisseur
                            {
                                Id = reader["CSUPNUM"].ToString(),
                                Nom = reader["CNAME1"].ToString()
                            };
                        }
                    }
                }
                return null;
            });
        }

        public int GetNextEngagementNumber(int year)
        {
            using (var connection = _context.GetConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
                    SELECT MAX(CAST(SUBSTRING(ENG_NUMERO, 5, 4) AS INTEGER)) 
                    FROM Engagements 
                    WHERE SUBSTRING(ENG_NUMERO, 1, 4) = @year";
                command.Parameters.Add("@year", year.ToString());

                var result = command.ExecuteScalar();
                return (result == DBNull.Value ? 0 : Convert.ToInt32(result)) + 1;
            }
        }

        private Engagement MapReaderToEngagement(IDataReader reader)
        {
            return new Engagement
            {
                Numero = reader["ENG_NUMERO"].ToString(),
                Annee = Convert.ToInt32(reader["ENG_NUMERO"].ToString().Substring(0, 4)),
                NumeroSequence = Convert.ToInt32(reader["ENG_NUMERO"].ToString().Substring(4, 4)),
                Indice = reader["ENG_NUMERO"].ToString().Length > 8 ? reader["ENG_NUMERO"].ToString().Substring(8, 1) : " ",
                Type = Convert.ToInt32(reader["ENG_TYPE"]),
                Date = Convert.ToDateTime(reader["ENG_DATE"]),
                Origine = Convert.ToInt32(reader["ENG_ORIGINE"]),
                AdjudicataireId = reader["ENG_ADJID"].ToString(),
                AdjudicataireNom = reader["ENG_ADJNOM"].ToString(),
                Principal = reader["ENG_PRINCIPAL"].ToString(),
                Chantier = reader["ENG_CHANTIER"].ToString(),
                Section = reader["ENG_SECTION"].ToString(),
                Nature = reader["ENG_NATURE"].ToString(),
                Composants = reader["ENG_COMPOSANTS"].ToString(),
                DtMet = reader["ENG_DTMET"].ToString(),
                Csc = reader["ENG_CSC"].ToString(),
                TotalHTva = Convert.ToDecimal(reader["ENG_TOTHTVA"]),
                TotalTva = Convert.ToDecimal(reader["ENG_TOTTVA"]),
                TotalTtc = Convert.ToDecimal(reader["ENG_TOTTTC"]),
                Caution = Convert.ToDecimal(reader["ENG_CAUTION"]),
                CompteGeneral = reader["ENG_CPTGEN"].ToString(),
                DateDebutExecution = reader["ENG_DEBUTEXEC"] == DBNull.Value ? null : (DateTime?)reader["ENG_DEBUTEXEC"],
                DelaiExecution = Convert.ToInt32(reader["ENG_DELAIEXEC"]),
                TypeDelaiExecution = reader["ENG_TYPEDELAIEXEC"].ToString(),
                Statut = Convert.ToInt32(reader["ENG_STATUT"]),
                Notes = reader["ENG_NOTES"].ToString(),
                IdActivite = Convert.ToInt32(reader["IDACTIVITE"])
            };
        }

        private void AddEngagementParameters(AdsCommand command, Engagement engagement)
        {
            command.Parameters.Add("@numero", engagement.Numero);
            command.Parameters.Add("@type", engagement.Type);
            command.Parameters.Add("@date", engagement.Date);
            command.Parameters.Add("@origine", engagement.Origine);
            command.Parameters.Add("@adjId", engagement.AdjudicataireId ?? "");
            command.Parameters.Add("@adjNom", engagement.AdjudicataireNom ?? "");
            command.Parameters.Add("@principal", engagement.Principal ?? "");
            command.Parameters.Add("@chantier", engagement.Chantier ?? "");
            command.Parameters.Add("@section", engagement.Section ?? "");
            command.Parameters.Add("@nature", engagement.Nature ?? "");
            command.Parameters.Add("@composants", engagement.Composants ?? "");
            command.Parameters.Add("@dtMet", engagement.DtMet ?? "");
            command.Parameters.Add("@csc", engagement.Csc ?? "");
            command.Parameters.Add("@totalHTva", engagement.TotalHTva);
            command.Parameters.Add("@totalTva", engagement.TotalTva);
            command.Parameters.Add("@totalTtc", engagement.TotalTtc);
            command.Parameters.Add("@caution", engagement.Caution);
            command.Parameters.Add("@cpteGen", engagement.CompteGeneral ?? "");
            command.Parameters.Add("@debutExec", engagement.DateDebutExecution ?? (object)DBNull.Value);
            command.Parameters.Add("@delaiExec", engagement.DelaiExecution);
            command.Parameters.Add("@typeDelaiExec", engagement.TypeDelaiExecution ?? "");
            command.Parameters.Add("@statut", engagement.Statut);
            command.Parameters.Add("@notes", engagement.Notes ?? "");
            command.Parameters.Add("@idActivite", engagement.IdActivite);
        }

        private void UpdateNextNumber(AdsConnection connection, string numero)
        {
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
                    UPDATE Indices 
                    SET VALEUR = @numero 
                    WHERE TYPE = 'ENG' AND VALEUR < @numero";
                command.Parameters.Add("@numero", numero);
                command.ExecuteNonQuery();
            }
        }
    }
}
