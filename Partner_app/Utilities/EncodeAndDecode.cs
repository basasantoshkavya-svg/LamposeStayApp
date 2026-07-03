using System.Text;

namespace Partner_app.Utilities
{
    public class EncodeAndDecode
    {
        public static string EncodeTo64(string toEncode)
        {
            var toEncodeAsBytes = Encoding.ASCII.GetBytes(toEncode);
            var returnValue = System.Convert.ToBase64String(toEncodeAsBytes);
            return returnValue;
        }
        public static string DecodeFrom64(string encodeData)
        {
            var encodeDataAsBytes = System.Convert.FromBase64String(encodeData);
            var returnValue = Encoding.ASCII.GetString(encodeDataAsBytes);
            return returnValue;
        }

    }
}
