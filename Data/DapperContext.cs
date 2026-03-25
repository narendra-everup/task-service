using Microsoft.Data.SqlClient;
using System.Data;

namespace TaskService.Data;

public class DapperContext
{
    private readonly string _ConnectionString;

    public DapperContext(IConfiguration Configuration)
    {
        _ConnectionString = Configuration.GetConnectionString("TaskDb")!;
    }

    public IDbConnection CreateConnection() => new SqlConnection(_ConnectionString);
}
