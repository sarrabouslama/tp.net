using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using AspCoreFirstApp2526.Models;
using System.Text.Json;

namespace AspCoreFirstApp2526.Interceptors
{
    public class AuditInterceptor : SaveChangesInterceptor
    {
        public override InterceptionResult<int> SavingChanges(
            DbContextEventData eventData,
            InterceptionResult<int> result)
        {
            if (eventData.Context is null)
                return result;

            var auditLogs = new List<AuditLog>();
            
            foreach (var entry in eventData.Context.ChangeTracker.Entries())
            {
                if (entry.Entity is AuditLog)
                    continue;
                    
                var auditLog = new AuditLog
                {
                    TableName = entry.Entity.GetType().Name,
                    EntityKey = entry.Properties
                        .FirstOrDefault(p => p.Metadata.IsPrimaryKey())?
                        .CurrentValue?.ToString(),
                    Date = DateTime.UtcNow
                };
                
                switch (entry.State)
                {
                    case EntityState.Added:
                        auditLog.Action = "Added";
                        auditLog.Changes = JsonSerializer.Serialize(entry.CurrentValues.ToObject());
                        break;
                        
                    case EntityState.Modified:
                        auditLog.Action = "Modified";
                        var changes = new Dictionary<string, object>();
                        foreach (var prop in entry.Properties)
                        {
                            if (prop.IsModified)
                            {
                                changes[prop.Metadata.Name] = new
                                {
                                    Old = prop.OriginalValue,
                                    New = prop.CurrentValue
                                };
                            }
                        }
                        auditLog.Changes = JsonSerializer.Serialize(changes);
                        break;
                        
                    case EntityState.Deleted:
                        auditLog.Action = "Deleted";
                        auditLog.Changes = JsonSerializer.Serialize(entry.OriginalValues.ToObject());
                        break;
                }
                
                if (!string.IsNullOrEmpty(auditLog.Action))
                {
                    auditLogs.Add(auditLog);
                }
            }
            
            if (auditLogs.Any())
            {
                eventData.Context.Set<AuditLog>().AddRange(auditLogs);
            }
            
            return result;
        }
    }
}