namespace Visanion.Modules.Users.Domain.Users;

using Visanion.Common.Domain;

public static class UserErrors
{
    public static readonly Error ProfileRequired = Error.Conflict(
        "User.ProfileRequired",
        en: "This user has not created a profile yet, so their role cannot be changed.",
        uz: "Bu foydalanuvchi hali profil yaratmagan, shuning uchun uning rolini o'zgartirib bo'lmaydi.",
        ru: "Этот пользователь ещё не создал профиль, поэтому его роль нельзя изменить.");

    public static readonly Error CannotChangeOwnRole = Error.Conflict(
        "User.CannotChangeOwnRole",
        en: "You cannot change your own role. Ask another admin to do it.",
        uz: "O'z rolingizni o'zgartira olmaysiz. Buni boshqa admin qilishi kerak.",
        ru: "Нельзя изменить собственную роль. Попросите об этом другого администратора.");

    public static readonly Error RoleUnknown = Error.Problem(
        "User.RoleUnknown",
        en: "The role must be either user or admin.",
        uz: "Rol user yoki admin bo'lishi kerak.",
        ru: "Роль должна быть user или admin.");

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
