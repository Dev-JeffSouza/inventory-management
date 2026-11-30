
using InventoryManagement.Repositories.Entities;
using Oracle.ManagedDataAccess.Client;

namespace InventoryManagement.Repositories
{
    public interface IPartnerRepository
    {
        int? Insert(Partner partner);

        IList<Partner>? List();
    }

    public class PartnerRepository : BaseRepository, IPartnerRepository
    {
        public PartnerRepository(string connectionString) : base(connectionString)
        {

        }

        public int? Insert(Partner partner)
        {
            int? affectedRows = null;

            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();

                string query = @"INSERT INTO PARCEIRO (NOMEPARC, RAZAOSOCIAL, TIPPESSOA, TELEFONE, CPF_CNPJ, ATIVO, DHCAD, DHALTER)
                                VALUES (:NAMEPARC,:RAZAOSOCIAL,:TYPEPERSON,:PHONE,:CPFCNPJ,:ACTIVE,:DHCAD,:DHALTER)";

                using (var cmd = new OracleCommand(query, conn))
                {
                    cmd.BindByName = true;

                    cmd.Parameters.Add(new OracleParameter(":NAMEPARC", partner.NameParc));
                    cmd.Parameters.Add(new OracleParameter(":RAZAOSOCIAL", (object?)partner.RazaoSocial ?? DBNull.Value));
                    cmd.Parameters.Add(new OracleParameter(":TYPEPERSON", partner.TypePerson));
                    cmd.Parameters.Add(new OracleParameter(":PHONE", (object?)partner.Phone ?? DBNull.Value));
                    cmd.Parameters.Add(new OracleParameter(":CPFCNPJ", (object?)partner.CpfCnpj ?? DBNull.Value));
                    cmd.Parameters.Add(new OracleParameter(":ACTIVE", partner.Active));
                    cmd.Parameters.Add(new OracleParameter(":DHCAD", partner.DhCad));
                    cmd.Parameters.Add(new OracleParameter(":DHALTER", (object?)partner.Dhalter ?? DBNull.Value));

                    affectedRows = cmd.ExecuteNonQuery();
                }
            }
            return affectedRows;
        }

        public IList<Partner>? List()
        {
            var listPartners = new List<Partner>();

            using(var conn = new OracleConnection(connectionString))
            {
                conn.Open(); 

                string query = @"SELECT CODPARC,NOMEPARC,RAZAOSOCIAL,DECODE(TIPPESSOA,'F','Física','J','Jurídica') AS TIPPESSOA,
                                    TELEFONE,CPF_CNPJ,DECODE(ATIVO,'S','Sim','N','Não') AS ATIVO,DHCAD,DHALTER
                                FROM PARCEIRO
                                ORDER BY CODPARC ASC
                                FETCH FIRST 100 ROWS ONLY";
    
                using(var cmd = new OracleCommand(query, conn))
                {
                   using(var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var partner = new Partner
                            {
                                CodParc = Convert.ToInt32(reader["CODPARC"]),
                                NameParc = reader["NOMEPARC"].ToString()!,
                                RazaoSocial = reader["RAZAOSOCIAL"] != DBNull.Value ? reader["RAZAOSOCIAL"].ToString() : null,
                                TypePerson = reader["TIPPESSOA"].ToString(),
                                Phone = reader["TELEFONE"] != DBNull.Value ? reader["TELEFONE"].ToString() : null,
                                CpfCnpj = reader["CPF_CNPJ"] != DBNull.Value ? reader["CPF_CNPJ"].ToString() : null,
                                Active = reader["ATIVO"].ToString()!,
                                DhCad = Convert.ToDateTime(reader["DHCAD"]),
                                Dhalter = reader["DHALTER"] != DBNull.Value ? Convert.ToDateTime(reader["DHALTER"]) : null
                            };
                            listPartners.Add(partner);
                        }
                    }
                }
            }
            return listPartners;
        }
    }
}
