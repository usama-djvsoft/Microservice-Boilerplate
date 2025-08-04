using System;
using System.ComponentModel;
using UserMgmtService.Shared.Attributes;

namespace UserMgmtService.Shared.Enums;

public enum GeneralStatusEnum
{
    [Name("Active"), Description("The record is active and in use.")]
    ACTIVE,
    [Name("Inactive"), Description("The record is inactive and not in use.")]
    INACTIVE,

    [Name("Pending"), Description("The record is pending approval.")]
    PENDING,

    [Name("Deleted"), Description("The record is marked for deletion.")]
    DELETED

}
