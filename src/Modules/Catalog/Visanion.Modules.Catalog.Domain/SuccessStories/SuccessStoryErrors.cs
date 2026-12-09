namespace Visanion.Modules.Catalog.Domain.SuccessStories;

using Visanion.Common.Domain;

public static class SuccessStoryErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "SuccessStory.NotFound",
        en: "The story was not found.",
        uz: "Hikoya topilmadi.",
        ru: "История не найдена.");

    public static readonly Error ConsentMissing = Error.Problem(
        "SuccessStory.ConsentMissing",
        en: "Publish a story only after the applicant has agreed to share it. Confirm their consent first.",
        uz: "Hikoyani faqat arizachi uni ulashishga rozi bo'lgandan keyin e'lon qiling. Avval uning roziligini tasdiqlang.",
        ru: "Публикуйте историю только с согласия заявителя. Сначала подтвердите его согласие.");

    public static readonly Error TranslationIncomplete = Error.Problem(
        "SuccessStory.TranslationIncomplete",
        en: "Fill in the city, title and story for every language you add.",
        uz: "Qo'shgan har bir til uchun shahar, sarlavha va hikoya matnini to'ldiring.",
        ru: "Для каждого добавленного языка заполните город, заголовок и текст истории.");

    public static readonly Error ImageEmpty = Error.Problem(
        "SuccessStory.ImageEmpty",
        en: "The image is empty. Choose the file again.",
        uz: "Rasm bo'sh. Faylni qaytadan tanlang.",
        ru: "Изображение пустое. Выберите файл ещё раз.");

    public static readonly Error ImageTooLarge = Error.Problem(
        "SuccessStory.ImageTooLarge",
        en: "The image is too large. Upload an image of up to 5 MB.",
        uz: "Rasm juda katta. Hajmi 5 MB gacha bo'lgan rasm yuklang.",
        ru: "Изображение слишком большое. Загрузите файл размером до 5 МБ.");

    public static readonly Error ImageTypeUnsupported = Error.Problem(
        "SuccessStory.ImageTypeUnsupported",
        en: "This image type is not supported. Upload a JPEG, PNG or WebP file.",
        uz: "Bu rasm turi qo'llab-quvvatlanmaydi. JPEG, PNG yoki WebP fayl yuklang.",
        ru: "Этот тип изображения не поддерживается. Загрузите файл JPEG, PNG или WebP.");
}
