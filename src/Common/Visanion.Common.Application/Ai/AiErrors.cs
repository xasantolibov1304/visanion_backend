namespace Visanion.Common.Application.Ai;

using Visanion.Common.Domain;

public static class AiErrors
{
    public static readonly Error NotConfigured = Error.Failure(
        "Ai.NotConfigured",
        en: "The AI service is not configured.",
        uz: "AI xizmati sozlanmagan.",
        ru: "Сервис ИИ не настроен.");

    public static readonly Error ProviderUnavailable = Error.Failure(
        "Ai.ProviderUnavailable",
        en: "The AI service did not respond. Please try again in a moment.",
        uz: "AI xizmati javob bermadi. Birozdan keyin qayta urinib ko'ring.",
        ru: "Сервис ИИ не ответил. Пожалуйста, повторите попытку чуть позже.");

    public static readonly Error EmptyReply = Error.Failure(
        "Ai.EmptyReply",
        en: "The AI service returned an empty answer. Please try again.",
        uz: "AI xizmati bo'sh javob qaytardi. Qayta urinib ko'ring.",
        ru: "Сервис ИИ вернул пустой ответ. Попробуйте ещё раз.");
}
