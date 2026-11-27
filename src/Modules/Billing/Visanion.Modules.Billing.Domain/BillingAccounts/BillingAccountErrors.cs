namespace Visanion.Modules.Billing.Domain.BillingAccounts;

using Visanion.Common.Domain;

public static class BillingAccountErrors
{
    public static readonly Error UserNotFound = Error.NotFound(
        "BillingAccount.UserNotFound",
        en: "There is no user with this id.",
        uz: "Bunday identifikatorli foydalanuvchi yo'q.",
        ru: "Пользователя с таким идентификатором нет.");
}
