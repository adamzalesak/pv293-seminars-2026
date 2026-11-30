using System.Text.Json;
using Kofi.Common.Services;
using Wolverine;

namespace Kofi.Common.Middleware;

// Every command that went through is recorded with its input. The host
// applies it to messages whose name ends in Command.
public static class AuditMiddleware
{
    public static void After(Envelope envelope, IAuditService audit)
    {
        var command = envelope.Message!;
        audit.Record(command.GetType().Name, JsonSerializer.Serialize(command, command.GetType()));
    }
}
