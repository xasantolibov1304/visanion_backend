namespace Visanion.Modules.Users.Domain.Users;

using Visanion.Common.Domain;

public static class UserErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "User.NotFound",
        en: "Your profile was not found. Please complete your profile first.",
        uz: "Profilingiz topilmadi. Avval profilingizni to'ldiring.",
        ru: "Ваш профиль не найден. Сначала заполните профиль.");

    public static readonly Error AlreadyRegistered = Error.Conflict(
        "User.AlreadyRegistered",
        en: "Your profile has already been created.",
        uz: "Profilingiz allaqachon yaratilgan.",
        ru: "Ваш профиль уже создан.");
}
