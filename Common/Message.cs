namespace Common;

public class Message : MessageResources
{
    public static string Required(string field) => string.Format(Validation_Required, field);
    public static string Duplicate(string field) => string.Format(Validation_Duplicate, field);
    public static string NotFound(string field) => string.Format(Validation_NotFound, field);
    public static string Invalid(string field) => string.Format(Response_Invalid, field);
    public static string Successful(string field) => string.Format(Response_Successful, field);
    public static string MaxLength(string field, int length) => string.Format(Validation_MaxLength, field, length);
}
