using Microsoft.EntityFrameworkCore;
using CourseEnquiryApp.Models;

namespace CourseEnquiryApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Enquiry> Enquiries { get; set; }
    }
}