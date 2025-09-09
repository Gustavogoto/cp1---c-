using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace RM550241_Checkpoint.Data
{
    public class RM550241_ContextFactory : IDesignTimeDbContextFactory<RM550241_Context>
    {
        public RM550241_Context CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<RM550241_Context>();
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Checkpoint;Integrated Security=True;");
            return new RM550241_Context(optionsBuilder.Options);
        }
    }
}