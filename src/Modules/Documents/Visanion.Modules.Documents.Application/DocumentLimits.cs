namespace Visanion.Modules.Documents.Application;

public static class DocumentLimits
{
    public const int FileMaxBytes = 10 * 1024 * 1024;
    public const int FileNameMaxLength = 200;
    public const int ContentTypeMaxLength = 64;
    public const int StorageKeyMaxLength = 128;
    public const int CountryCodeLength = 2;
    public const int VisaTypeCodeMaxLength = 16;
    public const int KindMaxLength = 64;
    public const int LanguageMaxLength = 8;
    public const int FailureCodeMaxLength = 64;
    public const int FieldValueMaxLength = 500;
    public const int SummaryMaxLength = 4000;
    public const int FindingTitleMaxLength = 200;
    public const int FindingDetailMaxLength = 2000;
    public const int MaxFindings = 30;
}
