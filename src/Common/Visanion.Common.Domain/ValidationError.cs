namespace Visanion.Common.Domain;

public sealed record ValidationError(IReadOnlyList<FieldError> Errors)
    : Error(
        ValidationCode,
        new LocalizedMessage(
            "Some fields are filled in incorrectly. Please check them and try again.",
            "Ba'zi maydonlar noto'g'ri to'ldirilgan. Ularni tekshirib, qayta urinib ko'ring.",
            "Некоторые поля заполнены неверно. Проверьте их и попробуйте снова."),
        ErrorType.Validation)
{
    public const string ValidationCode = "General.Validation";
}
