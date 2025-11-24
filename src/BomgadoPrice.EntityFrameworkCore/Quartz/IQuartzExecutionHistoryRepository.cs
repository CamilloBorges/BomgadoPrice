using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace BomgadoPrice.Quartz
{
    public interface IQuartzExecutionHistoryRepository : IBasicRepository<QuartzExecutionHistory, Guid>
    {
        Task<QuartzExecutionHistory?> FindByFireInstanceIdAsync(string fireInstanceId, CancellationToken cancellationToken = default);

        Task<List<QuartzExecutionHistory>> GetLastOfEveryJobAsync(string schedulerName, int limitPerJob, CancellationToken cancellationToken = default);

        Task<List<QuartzExecutionHistory>> GetLastOfEveryTriggerAsync(
            string schedulerName,
            int limitPerTrigger,
            int skipPerTrigger = 0,
            CancellationToken cancellationToken = default);

        Task<List<QuartzExecutionHistory>> GetLastAsync(string schedulerName, int limit, CancellationToken cancellationToken = default);

        Task PurgeAsync(CancellationToken cancellationToken = default);
    }
}
