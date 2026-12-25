
using Dapper;
using InventoryManagement.Repositories.Entities;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Net.NetworkInformation;

namespace InventoryManagement.Repositories
{

    public interface ITransferRepository
    {
        int Create(Transfer transfer);

        Task<IList<Transfer>> GetTransfersAsync();

        Stock? VerifyStock(int codlocal, int codProd);
    }

    public class TransferRepository : BaseRepository, ITransferRepository
    {
        public TransferRepository(string connectionString) : base(connectionString)
        {

        }

        public int Create(Transfer transfer)
        {
            int result;

            using (var conn = new OracleConnection(connectionString))
            {
                var parameters = new DynamicParameters();

                parameters.Add("P_CODPROD", transfer.CodProd, DbType.Int32, ParameterDirection.Input);
                parameters.Add("P_CODLOCAL_ORIG", transfer.CodLocOrig, DbType.Int32, ParameterDirection.Input);
                parameters.Add("P_CODLOCAL_DEST", transfer.CodLocDest, DbType.Int32, ParameterDirection.Input);
                parameters.Add("P_QUANTIDADE", transfer.Quantity, DbType.Decimal, ParameterDirection.Input);
                parameters.Add("P_STATUS", transfer.Status, DbType.String, ParameterDirection.Input);
                parameters.Add("P_OBSERVACAO", transfer.Observation, DbType.String, ParameterDirection.Input);
                parameters.Add("P_CODUSU", transfer.CodUsu, DbType.Int32, ParameterDirection.Input);
                parameters.Add("P_DHMOV", transfer.DhMov, DbType.DateTime, ParameterDirection.Input);
                parameters.Add("P_DHCONCLUSAO", transfer.DhConclusion, DbType.DateTime, ParameterDirection.Input);
                parameters.Add("P_RESULT", dbType: DbType.Int32, direction: ParameterDirection.Output);

                conn.Execute(
                    sql: "STP_MOV_ESTOQUE",
                    param: parameters,
                    commandType: CommandType.StoredProcedure
                );
                result = parameters.Get<int>("P_RESULT");
            }
            return result;
        }

        public Stock? VerifyStock(int codlocal, int codProd)
        {
            Stock? stock = null;

            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();

                string query = @"SELECT CODPROD, CODLOCAL, QUANTIDADE, ESTMIN, ESTMAX, ATIVO
                                FROM ESTOQUE
                                WHERE CODPROD = :CODPROD AND CODLOCAL = :CODLOCAL";

                using (var cmd = new OracleCommand(query, conn))
                {
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter(":CODLOCAL", codlocal));
                    cmd.Parameters.Add(new OracleParameter(":CODPROD", codProd));

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            stock = new Stock
                            {
                                Codprod = Convert.ToInt32(reader["CODPROD"]),
                                Codlocal = Convert.ToInt32(reader["CODLOCAL"]),
                                Quantity = Convert.ToDecimal(reader["QUANTIDADE"]),
                                StockMin = Convert.ToDecimal(reader["ESTMIN"]),
                                StockMax = Convert.ToDecimal(reader["ESTMAX"]),
                                Active = reader["ATIVO"].ToString()
                            };
                        }
                    }
                }
            }
            return stock;
        }

        public async Task<IList<Transfer>> GetTransfersAsync()
        {
            using (var conn = new OracleConnection(connectionString))
            {
                await conn.OpenAsync();

                string query = @"SELECT 
                                    T.CODTRANSF, T.CODPROD, T.CODLOCAL_ORIG, T.CODLOCAL_DEST, 
                                    T.QUANTIDADE, T.STATUS, T.OBSERVACAO, T.CODUSU, T.DHMOV, T.DHCONCLUSAO,
                                    P.DESCRPROD, P.CODVOL, V.DESCRVOL,
                                    LO.DESCRLOCAL AS DESCRLOCAL_ORIG,
                                    LD.DESCRLOCAL AS DESCRLOCAL_DEST,
                                    U.NOMEUSU
                                FROM TRANSFERENCIAS T 
                                JOIN USUARIO U
                                    ON T.CODUSU = U.CODUSU
                                JOIN PRODUTO P
                                    ON P.CODPROD = T.CODPROD
                                JOIN VOLUME V 
                                    ON V.CODVOL = P.CODVOL
                                JOIN LOCAL LO
                                    ON LO.CODLOCAL = T.CODLOCAL_ORIG
                                JOIN LOCAL LD
                                    ON LD.CODLOCAL = T.CODLOCAL_DEST

                                ORDER BY T.DHMOV DESC
                                FETCH FIRST 100 ROWS ONLY";

                using (var cmd = new OracleCommand(query, conn))
                {
                    cmd.BindByName = true;
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        var transferList = new List<Transfer>();

                        while (await reader.ReadAsync())
                        {
                            var transfer = new Transfer
                            {
                                CodTransf = Convert.ToInt32(reader["CODTRANSF"]),
                                CodProd = Convert.ToInt32(reader["CODPROD"]),
                                CodLocOrig = Convert.ToInt32(reader["CODLOCAL_ORIG"]),
                                CodLocDest = Convert.ToInt32(reader["CODLOCAL_DEST"]),
                                Quantity = Convert.ToDecimal(reader["QUANTIDADE"]),
                                Status = Convert.ToString(reader["STATUS"])!.Trim(),
                                Observation = reader["OBSERVACAO"] != DBNull.Value ? Convert.ToString(reader["OBSERVACAO"]) : null,
                                CodUsu = Convert.ToInt32(reader["CODUSU"]),
                                DhMov = Convert.ToDateTime(reader["DHMOV"]),
                                DhConclusion = reader["DHCONCLUSAO"] != DBNull.Value ? Convert.ToDateTime(reader["DHCONCLUSAO"]) : (DateTime?)null,

                                Product = new Product
                                {
                                    CodProd = Convert.ToInt32(reader["CODPROD"]),
                                    Description = Convert.ToString(reader["DESCRPROD"])!.Trim(),
                                    Codvol = Convert.ToInt32(reader["CODVOL"]),
                                    Mark = string.Empty,
                                    Price = 0,
                                    Active = string.Empty,
                                    DhCad = DateTime.Now,

                                    Volume = new Volume
                                    {
                                        Codvol = Convert.ToInt32(reader["CODVOL"]),
                                        DescrVol = Convert.ToString(reader["DESCRVOL"])!.Trim()
                                    }
                                },

                                User = new User
                                {
                                    CodUsu = Convert.ToInt32(reader["CODUSU"]),
                                    UserName = Convert.ToString(reader["NOMEUSU"])!.Trim(),
                                    Email = string.Empty,
                                    Password = string.Empty,
                                    Active = string.Empty,
                                    Login = string.Empty,

                                    Role = new Role
                                    {
                                        CodRole = 0,
                                        Description = string.Empty

                                    }
                                },

                                OrigLocation = new Location
                                {
                                    CodLocal = Convert.ToInt32(reader["CODLOCAL_ORIG"]),
                                    Description = Convert.ToString(reader["DESCRLOCAL_ORIG"])!.Trim(),
                                    Active = string.Empty,
                                },

                                DestLocation = new Location
                                {
                                    CodLocal = Convert.ToInt32(reader["CODLOCAL_DEST"]),
                                    Description = Convert.ToString(reader["DESCRLOCAL_DEST"])!.Trim(),
                                    Active = string.Empty
                                }
                            };

                            transferList.Add(transfer);
                        }
                        return transferList;
                    }
                }
            }
        }


    }
}
