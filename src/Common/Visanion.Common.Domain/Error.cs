namespace Visanion.Common.Domain;

public record Error(string Code, LocalizedMessage Message, ErrorType Type)
{
    public static readonly Error None = new(string.Empty, LocalizedMessage.Empty, ErrorType.Failure);

    public static readonly Error NullValue = Failure(
        "General.NullValue",
        en: "A required value was not provided.",
        uz: "Majburiy qiymat berilmagan.",
        ru: "Обязательное значение не передано.");

    public static readonly Error Unexpected = Failure(
        "General.Unexpected",
        en: "Something went wrong on our side. Please try again in a moment.",
        uz: "Bizning tomonda nimadir noto'g'ri ketdi. Birozdan keyin qayta urinib ko'ring.",
        ru: "У нас что-то пошло не так. Пожалуйста, повторите попытку чуть позже.");

    public static readonly Error BadRequest = Problem(
        "General.BadRequest",
        en: "The request could not be read. Please check the data and try again.",
        uz: "So'rovni o'qib bo'lmadi. Ma'lumotlarni tekshirib, qayta urinib ko'ring.",
        ru: "Не удалось прочитать запрос. Проверьте данные и попробуйте снова.");

    public static readonly Error DuplicateKey = Conflict(
        "Conflict.DuplicateKey",
        en: "This record already exists.",
        uz: "Bu yozuv allaqachon mavjud.",
        ru: "Такая запись уже существует.");

    public static Error Failure(string code, string en, string uz, string ru) =>
        new(code, new LocalizedMessage(en, uz, ru), ErrorType.Failure);

    public static Error Problem(string code, string en, string uz, string ru) =>
        new(code, new LocalizedMessage(en, uz, ru), ErrorType.Problem);

    public static Error NotFound(string code, string en, string uz, string ru) =>
        new(code, new LocalizedMessage(en, uz, ru), ErrorType.NotFound);

    public static Error Conflict(string code, string en, string uz, string ru) =>
        new(code, new LocalizedMessage(en, uz, ru), ErrorType.Conflict);

    public static Error Forbidden(string code, string en, string uz, string ru) =>
        new(code, new LocalizedMessage(en, uz, ru), ErrorType.Forbidden);
}
