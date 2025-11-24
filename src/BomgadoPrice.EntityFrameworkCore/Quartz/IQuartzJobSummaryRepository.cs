using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace BomgadoPrice.Quartz
{
    public interface IQuartzJobSummaryRepository : IBasicRepository<QuartzJobSummary, Guid>
    {
        Task<QuartzJobSummary?> FindBySchedulerNameAsync(string schedulerName, CancellationToken cancellationToken = default);

        Task<int> GetTotalJobsExecutedAsync(string schedulerName, CancellationToken cancellationToken = default);

        Task<int> GetTotalJobsFailedAsync(string schedulerName, CancellationToken cancellationToken = default);

        Task IncrementTotalJobsExecutedAsync(string schedulerName, CancellationToken cancellationToken = default);

        Task IncrementTotalJobsFailedAsync(string schedulerName, CancellationToken cancellationToken = default);
    }
}
