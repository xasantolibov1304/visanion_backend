namespace Visanion.Modules.Users.Domain.UserOnboardings;

using Visanion.Common.Domain;

public static class UserOnboardingErrors
{
    public static readonly Error VisaTypeNotFound = Error.NotFound(
        "UserOnboarding.VisaTypeNotFound",
        en: "Choose a visa from the list.",
        uz: "Ro'yxatdan vizani tanlang.",
        ru: "Выберите визу из списка.");

    public static readonly Error InterviewBookingRequired = Error.Problem(
        "UserOnboarding.InterviewBookingRequired",
        en: "Tell us whether you have booked your interview.",
        uz: "Suhbatga yozilganmisiz, ayting.",
        ru: "Укажите, записались ли вы на собеседование.");

    public static readonly Error InterviewDateRequired = Error.Problem(
        "UserOnboarding.InterviewDateRequired",
        en: "Choose the date of your interview.",
        uz: "Suhbat sanasini tanlang.",
        ru: "Выберите дату собеседования.");

    public static readonly Error InterviewDateInPast = Error.Problem(
        "UserOnboarding.InterviewDateInPast",
        en: "The interview date has already passed. Choose today or a later date.",
        uz: "Suhbat sanasi o'tib ketgan. Bugungi yoki keyingi sanani tanlang.",
        ru: "Дата собеседования уже прошла. Выберите сегодняшнюю или более позднюю дату.");

    public static readonly Error RefusalCountRequired = Error.Problem(
        "UserOnboarding.RefusalCountRequired",
        en: "Tell us how many times your visa was refused.",
        uz: "Viza necha marta rad etilganini ko'rsating.",
        ru: "Укажите, сколько раз вам отказывали в визе.");

    public static readonly Error LastRefusalDateRequired = Error.Problem(
        "UserOnboarding.LastRefusalDateRequired",
        en: "Tell us when your visa was last refused.",
        uz: "Viza oxirgi marta qachon rad etilganini ko'rsating.",
        ru: "Укажите, когда вам в последний раз отказали в визе.");

    public static readonly Error LastRefusalDateInFuture = Error.Problem(
        "UserOnboarding.LastRefusalDateInFuture",
        en: "The date of the last refusal cannot be in the future.",
        uz: "Oxirgi rad etilgan sana kelajakda bo'lishi mumkin emas.",
        ru: "Дата последнего отказа не может быть в будущем.");

    public static readonly Error TooManyConcerns = Error.Problem(
        "UserOnboarding.TooManyConcerns",
        en: "Choose up to two things that worry you most.",
        uz: "Sizni eng ko'p xavotirga soladigan ko'pi bilan ikkita narsani tanlang.",
        ru: "Выберите не больше двух пунктов, которые беспокоят вас больше всего.");
}
