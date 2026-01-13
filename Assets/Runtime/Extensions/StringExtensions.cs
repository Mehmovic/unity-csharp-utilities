static public class StringExtensions
{
    static public bool StringEquals(this string right, string left) {
        return string.Equals(right, left, System.StringComparison.InvariantCultureIgnoreCase);
    }

    static public int StringCompare(this string right, string left) {
        return string.Compare(right, left, System.StringComparison.InvariantCultureIgnoreCase);
    }

    static public bool StringContains(this string right, string value) {
        return right.Contains(value, System.StringComparison.InvariantCultureIgnoreCase);
    }

    static public bool StringContains(this string right, char value) {
        return right.Contains(value, System.StringComparison.InvariantCultureIgnoreCase);
    }
}
