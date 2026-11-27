using Microsoft.EntityFrameworkCore;

namespace RRHH.API.Database
{
    public class RRHHDbContext : DbContext
    {
        public RRHHDbContext(DbContextOptions<RRHHDbContext> options) : base(options)
        {
        }
        public DbSet<Entities.EmployeeEntity> Employees { get; set; }
        public DbSet<Entities.FeedbackEntity> Feedbacks { get; set; }
        public DbSet<Entities.FeedbackTypeEntity> FeedbackTypes { get; set; }
    }
}