using BomgadoPrice.Quartz;
using Quartz.Plugins.RecentHistory;
using System;

namespace BomgadoPrice.Quartz
{
    public static class QuartzExecutionHistoryExtensions
    {
        public static QuartzExecutionHistory ToEntity(this ExecutionHistoryEntry entry, QuartzExecutionHistory entity)
        {
            entity.SchedulerInstanceId = entry.SchedulerInstanceId;
            entity.SchedulerName = entry.SchedulerName;
            entity.Job = entry.Job;
            entity.Trigger = entry.Trigger;
            entity.ScheduledFireTimeUtc = entry.ScheduledFireTimeUtc?.UtcDateTime;
            entity.ActualFireTimeUtc = entry.ActualFireTimeUtc.UtcDateTime;
            entity.Recovering = entry.Recovering;
            entity.Vetoed = entry.Vetoed;
            entity.FinishedTimeUtc = entry.FinishedTimeUtc?.UtcDateTime;
            entity.ExceptionMessage = entry.ExceptionMessage;
            return entity;
        }

        public static ExecutionHistoryEntry ToEntry(this QuartzExecutionHistory entity)
        {
            return new ExecutionHistoryEntry()
            {
                FireInstanceId = entity.FireInstanceId,
                SchedulerInstanceId = entity.SchedulerInstanceId,
                SchedulerName = entity.SchedulerName,
                Job = entity.Job,
                Trigger = entity.Trigger,
                ScheduledFireTimeUtc = entity.ScheduledFireTimeUtc.HasValue ? new DateTimeOffset(entity.ScheduledFireTimeUtc.Value, TimeSpan.Zero) : (DateTimeOffset?)null,
                ActualFireTimeUtc = new DateTimeOffset(entity.ActualFireTimeUtc, TimeSpan.Zero),
                Recovering = entity.Recovering,
                Vetoed = entity.Vetoed,
                FinishedTimeUtc = entity.FinishedTimeUtc.HasValue ? new DateTimeOffset(entity.FinishedTimeUtc.Value, TimeSpan.Zero) : (DateTimeOffset?)null,
                ExceptionMessage = entity.ExceptionMessage,
            };
        }
    }
}