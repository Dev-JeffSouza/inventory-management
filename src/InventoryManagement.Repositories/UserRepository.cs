using InventoryManagement.Repositories.Entities;
using Oracle.ManagedDataAccess.Client;

namespace InventoryManagement.Repositories
{
    public interface IUserRepository
    {
        int Insert(User user);

        int Update(User user);

        int Delete(int codUsu);

        IList<User>? List();

        User? GetByLogin(string Login);

        User? GetById(int codUsu);
    }


    public class UserRepository : BaseRepository, IUserRepository
    {
        public UserRepository(string connectionString) : base(connectionString)
        {
            //Construtor para inicialização da connectionString
        }

        public int Insert(User user)
        {
            int affectedRows;

            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO USUARIO (NOMEUSU, EMAIL, SENHA, ATIVO, LOGIN, CODPAPEL)
                                 VALUES (:NOMEUSU, :EMAIL, :SENHA, :ATIVO, :LOGIN, :CODPAPEL)";
                using (var cmd = new OracleCommand(query, conn))
                {
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter(":NOMEUSU", user.UserName));
                    cmd.Parameters.Add(new OracleParameter(":EMAIL", user.Email));
                    cmd.Parameters.Add(new OracleParameter(":SENHA", user.Password));
                    cmd.Parameters.Add(new OracleParameter(":ATIVO", user.Active));
                    cmd.Parameters.Add(new OracleParameter(":LOGIN", user.Login));
                    cmd.Parameters.Add(new OracleParameter(":CODPAPEL", user.Role.CodRole));

                    affectedRows = cmd.ExecuteNonQuery();
                }
            }
            return affectedRows;
        }

        public int Update(User user)
        {
            int affectedRows;

            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE USUARIO
                                 SET NOMEUSU = :NOMEUSU,
                                     EMAIL = :EMAIL,
                                     SENHA = NVL(:SENHA, SENHA),
                                     ATIVO = :ATIVO,
                                     LOGIN = :LOGIN,
                                     CODPAPEL = :CODPAPEL
                                 WHERE CODUSU = :CODUSU";
                using (var cmd = new OracleCommand(query, conn))
                {
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter(":NOMEUSU", user.UserName));
                    cmd.Parameters.Add(new OracleParameter(":EMAIL", user.Email));
                    cmd.Parameters.Add(new OracleParameter(":SENHA", (object?)user.Password ?? DBNull.Value));
                    cmd.Parameters.Add(new OracleParameter(":ATIVO", user.Active));
                    cmd.Parameters.Add(new OracleParameter(":LOGIN", user.Login));
                    cmd.Parameters.Add(new OracleParameter(":CODPAPEL", user.Role.CodRole));
                    cmd.Parameters.Add(new OracleParameter(":CODUSU", user.CodUsu));
                    affectedRows = cmd.ExecuteNonQuery();
                }
            }
            return affectedRows;
        }

        public int Delete(int codUsu)
        {
            int affectedRows;

            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"DELETE FROM USUARIO WHERE CODUSU = :CODUSU";
                using (var cmd = new OracleCommand(query, conn))
                {
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter(":CODUSU", codUsu));
                    affectedRows = cmd.ExecuteNonQuery();
                }
            }
            return affectedRows;
        }

        public User? GetByLogin(string Login)
        {
            User? user = null;

            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT US.CODUSU, US.NOMEUSU, US.EMAIL, US.SENHA, US.ATIVO, US.LOGIN, PA.CODPAPEL, PA.DESCRICAO
                                 FROM USUARIO US
                                 JOIN PAPEL PA ON US.CODPAPEL = PA.CODPAPEL
                                 WHERE UPPER(RTRIM(US.LOGIN)) = UPPER(RTRIM(:LOGIN))";

                using (var cmd = new OracleCommand(query, conn))
                {
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter(":LOGIN", Login.Trim()));


                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            user = new User
                            {
                                CodUsu = Convert.ToInt32(reader["CODUSU"]),
                                UserName = reader["NOMEUSU"].ToString()!,
                                Email = reader["EMAIL"].ToString()!,
                                Password = reader["SENHA"].ToString()!,
                                Active = reader["ATIVO"].ToString()!,
                                Login = reader["LOGIN"].ToString()!,

                                Role = new Role
                                {
                                    CodRole = Convert.ToInt32(reader["CODPAPEL"]),
                                    Description = reader["DESCRICAO"].ToString()!
                                }
                            };
                        }
                    }
                }
            }
            return user;
        }

        public IList<User>? List()
        {
            var users = new List<User>();

            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT US.CODUSU, US.NOMEUSU, US.EMAIL, DECODE(US.ATIVO,'S','Sim','N','Não') AS ATIVO, US.LOGIN, PA.CODPAPEL, PA.DESCRICAO
                                 FROM USUARIO US
                                 JOIN PAPEL PA ON US.CODPAPEL = PA.CODPAPEL
                                 ORDER BY US.CODUSU ASC         
                                 FETCH FIRST 100 ROWS ONLY";

                using (var cmd = new OracleCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var user = new User
                            {
                                CodUsu = Convert.ToInt32(reader["CODUSU"]),
                                UserName = reader["NOMEUSU"].ToString()!,
                                Email = reader["EMAIL"].ToString()!,
                                Password = string.Empty,
                                Active = reader["ATIVO"].ToString()!,
                                Login = reader["LOGIN"].ToString()!,
                                Role = new Role
                                {
                                    CodRole = Convert.ToInt32(reader["CODPAPEL"]),
                                    Description = reader["DESCRICAO"].ToString()!
                                }
                            };
                            users.Add(user);
                        }
                    }
                }
            }
            return users;
        }

        public User? GetById(int codUsu)
        {
            User? user = null;

            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT US.CODUSU, US.NOMEUSU, US.EMAIL, US.SENHA, US.ATIVO, US.LOGIN, PA.CODPAPEL, PA.DESCRICAO
                                 FROM USUARIO US
                                 JOIN PAPEL PA ON US.CODPAPEL = PA.CODPAPEL
                                 WHERE US.CODUSU = :CODUSU";
                using (var cmd = new OracleCommand(query, conn))
                {
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter(":CODUSU", codUsu));

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            user = new User
                            {
                                CodUsu = Convert.ToInt32(reader["CODUSU"]),
                                UserName = reader["NOMEUSU"].ToString()!,
                                Email = reader["EMAIL"].ToString()!,
                                Password = reader["SENHA"].ToString()!,
                                Active = reader["ATIVO"].ToString()!,
                                Login = reader["LOGIN"].ToString()!,
                                Role = new Role
                                {
                                    CodRole = Convert.ToInt32(reader["CODPAPEL"]),
                                    Description = reader["DESCRICAO"].ToString()!
                                }
                            };
                        }
                    }
                }
            }
            return user;
        }
    }
}
