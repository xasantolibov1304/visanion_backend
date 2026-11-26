namespace Visanion.Modules.Catalog.Application.OnboardingQuestions;

public static class OnboardingQuestionLimits
{
    public const int KeyMaxLength = 64;
    public const int TextMaxLength = 500;
    public const int MaxSortOrder = 10_000;
    public const string KeyPattern = "^[a-z][a-z0-9_]*$";
}
