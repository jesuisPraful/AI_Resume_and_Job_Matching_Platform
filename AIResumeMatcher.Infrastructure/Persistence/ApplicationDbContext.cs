using AIResumeMatcher.Domain.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIResumeMatcher.Infrastructure.Persistence
{
    public class ApplicationDbContext
    {
        public DbSet<Resume> Resumes { get; set; }
        public DbSet<JobDescription> JobDescriptions { get; set; }
        public DbSet<MatchResult> MatchResults { get; set; }

        //public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        //    : base(options) { }

    }
}
