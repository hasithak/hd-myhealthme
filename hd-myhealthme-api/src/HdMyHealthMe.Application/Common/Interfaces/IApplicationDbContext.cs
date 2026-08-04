using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HdMyHealthMe.Domain.Entities;

namespace HdMyHealthMe.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Patient> Patients { get; }
    DbSet<LabReport> LabReports { get; }
    DbSet<LabTestResult> LabTestResults { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
