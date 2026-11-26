namespace Visanion.Modules.Catalog.Domain.PromptVersions;

using Visanion.Common.Domain;

public static class PromptVersionErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "PromptVersion.NotFound",
        en: "The prompt version was not found.",
        uz: "Prompt versiyasi topilmadi.",
        ru: "Версия промпта не найдена.");

    public static readonly Error ActiveNotFound = Error.NotFound(
        "PromptVersion.ActiveNotFound",
        en: "This visa type has no active prompt yet.",
        uz: "Bu viza turi uchun hali faol prompt yo'q.",
        ru: "Для этого типа визы ещё нет активного промпта.");

    public static readonly Error NotDraft = Error.Conflict(
        "PromptVersion.NotDraft",
        en: "Only a draft can be edited. Create a new version to change an activated prompt.",
        uz: "Faqat qoralamani tahrirlash mumkin. Faollashtirilgan promptni o'zgartirish uchun yangi versiya yarating.",
        ru: "Редактировать можно только черновик. Чтобы изменить активированный промпт, создайте новую версию.");

    public static readonly Error AlreadyActive = Error.Conflict(
        "PromptVersion.AlreadyActive",
        en: "This prompt version is already active.",
        uz: "Bu prompt versiyasi allaqachon faol.",
        ru: "Эта версия промпта уже активна.");
}
