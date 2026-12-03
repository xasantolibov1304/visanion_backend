namespace Visanion.Modules.Users.Domain.Accounts;

using Visanion.Common.Domain;

public static class AccountErrors
{
    public static readonly Error CannotDeleteOwnAccount = Error.Conflict(
        "Account.CannotDeleteOwnAccount",
        en: "You cannot delete your own account from the admin panel.",
        uz: "Admin panelidan o'z hisobingizni o'chira olmaysiz.",
        ru: "Нельзя удалить собственный аккаунт из панели администратора.");

    public static readonly Error NotFound = Error.NotFound(
        "Account.NotFound",
        en: "The user was not found.",
        uz: "Foydalanuvchi topilmadi.",
        ru: "Пользователь не найден.");

    public static readonly Error EmailTaken = Error.Conflict(
        "Account.EmailTaken",
        en: "An account with this email already exists.",
        uz: "Bu email bilan hisob allaqachon mavjud.",
        ru: "Аккаунт с таким email уже существует.");

    public static readonly Error RegistrationFailed = Error.Problem(
        "Account.RegistrationFailed",
        en: "The account could not be created. Please check the data and try again.",
        uz: "Hisobni yaratib bo'lmadi. Ma'lumotlarni tekshirib, qayta urinib ko'ring.",
        ru: "Не удалось создать аккаунт. Проверьте данные и попробуйте снова.");

    public static readonly Error InvalidCredentials = Error.Problem(
        "Account.InvalidCredentials",
        en: "The email or password is incorrect.",
        uz: "Email yoki parol noto'g'ri.",
        ru: "Неверный email или пароль.");

    public static readonly Error LockedOut = Error.Problem(
        "Account.LockedOut",
        en: "Too many failed attempts. Please try again in a few minutes.",
        uz: "Juda ko'p noto'g'ri urinish bo'ldi. Bir necha daqiqadan keyin qayta urinib ko'ring.",
        ru: "Слишком много неудачных попыток. Повторите через несколько минут.");

    public static readonly Error EmailNotVerified = Error.Forbidden(
        "Account.EmailNotVerified",
        en: "Confirm your email address to sign in. We sent you a link when you registered.",
        uz: "Kirish uchun email manzilingizni tasdiqlang. Ro'yxatdan o'tganingizda sizga havola yuborganmiz.",
        ru: "Подтвердите адрес электронной почты, чтобы войти. Мы отправили вам ссылку при регистрации.");

    public static readonly Error IdentityUnavailable = Error.Failure(
        "Account.IdentityUnavailable",
        en: "Sign-in is temporarily unavailable. Please try again in a few minutes.",
        uz: "Tizimga kirish vaqtincha ishlamayapti. Bir necha daqiqadan keyin qayta urinib ko'ring.",
        ru: "Вход временно недоступен. Повторите попытку через несколько минут.");
}
