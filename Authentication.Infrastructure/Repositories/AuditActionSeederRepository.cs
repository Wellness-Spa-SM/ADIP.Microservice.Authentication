using Authentication.Common.Constants.Enums;
using Authentication.Domain.Models.Entities.CodesTable;
using Authentication.Infrastructure.Contexts;
using Authentication.Infrastructure.Helpers;
using TM.Common.Utils;

namespace Authentication.Infrastructure.Repositories
{
    public class AuditActionSeederRepository(AuthenticationDbContext dbContext) :
        Seeder<AuthenticationDbContext, AuditAction, string>
        (data, dbContext, x => x.Code)
    {
        private static IList<AuditAction> data =
        [
            AuditEventHelper.ToAuditAction(AuditActionType.Access, "Access", Guid.Parse("992d8068-6959-4d6e-b6df-c058f240d57f")),
            AuditEventHelper.ToAuditAction(AuditActionType.Create, "Create", Guid.Parse("8e4b52af-2082-43ba-b288-968d32e26449")),
            AuditEventHelper.ToAuditAction(AuditActionType.Read, "Read", Guid.Parse("c3711ef5-1702-478c-9eaa-f78dd84eb8dd")),
            AuditEventHelper.ToAuditAction(AuditActionType.Update, "Update", Guid.Parse("f069819d-0e8b-441c-986b-59b3659aed6b")),
            AuditEventHelper.ToAuditAction(AuditActionType.Delete, "Delete", Guid.Parse("185a8845-c1fb-4cb0-8f82-8348e67b7918")),
            AuditEventHelper.ToAuditAction(AuditActionType.Unknown, "Unknown", Guid.Parse("7bf8ffba-0080-45d3-88f8-74f7cb2564fb"))
        ];
    }
}
