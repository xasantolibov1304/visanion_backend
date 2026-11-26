namespace Visanion.Modules.Catalog.Domain.OnboardingQuestions;

using Visanion.Common.Domain;

public static class OnboardingQuestionErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "OnboardingQuestion.NotFound",
        en: "The onboarding question was not found.",
        uz: "Onboarding savoli topilmadi.",
        ru: "Вопрос анкеты не найден.");

    public static readonly Error KeyTaken = Error.Conflict(
        "OnboardingQuestion.KeyTaken",
        en: "This visa type already has an onboarding question with this key.",
        uz: "Bu viza turida shu kalitli onboarding savoli allaqachon bor.",
        ru: "У этого типа визы уже есть вопрос анкеты с таким ключом.");

    public static readonly Error KeyInvalid = Error.Problem(
        "OnboardingQuestion.KeyInvalid",
        en: "Use lower-case Latin letters, digits and underscores for the key, starting with a letter (for example university_name).",
        uz: "Kalit uchun kichik lotin harflari, raqamlar va pastki chiziqdan foydalaning, u harf bilan boshlansin (masalan, university_name).",
        ru: "Используйте в ключе строчные латинские буквы, цифры и подчёркивания, начиная с буквы (например, university_name).");
}
