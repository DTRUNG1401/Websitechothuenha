using System.Text;

namespace RentHouseMVC.Helpers
{
    /// <summary>
    /// Chuẩn hóa số điện thoại để so sánh: bỏ khoảng trắng, dấu chấm, gạch; "+84" đổi thành "0".
    /// VD: "+84 901.234.567" và "0901234567" được coi là cùng một số.
    /// </summary>
    public static class PhoneHelper
    {
        public static string Normalize(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                return string.Empty;
            }

            var digits = new StringBuilder();
            foreach (char c in phone.Trim())
            {
                if (char.IsDigit(c) || (c == '+' && digits.Length == 0))
                {
                    digits.Append(c);
                }
            }

            string result = digits.ToString();
            if (result.StartsWith("+84"))
            {
                result = "0" + result.Substring(3);
            }
            else if (result.StartsWith("84") && result.Length == 11)
            {
                result = "0" + result.Substring(2);
            }
            return result;
        }

        public static bool AreEqual(string a, string b)
        {
            string x = Normalize(a);
            return x.Length > 0 && x == Normalize(b);
        }
    }
}
