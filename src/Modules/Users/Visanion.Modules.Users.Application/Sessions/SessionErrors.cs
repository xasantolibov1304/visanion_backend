namespace Visanion.Modules.Users.Application.Sessions;

using Visanion.Common.Domain;

public static class SessionErrors
{
    public static readonly Error Invalid = Error.Problem(
        "Session.Invalid",
        en: "Your session has ended. Please sign in again.",
        uz: "Sessiyangiz tugadi. Iltimos, qaytadan kiring.",
        ru: "Ваша сессия завершена. Пожалуйста, войдите снова.");
}
