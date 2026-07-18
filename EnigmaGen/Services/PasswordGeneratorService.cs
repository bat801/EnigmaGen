using System.Security.Cryptography;
using System.Text;
using EnigmaGen.Models;

namespace EnigmaGen.Services
{
    public class PasswordGeneratorService
    {
        private const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
        private const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string Digits = "0123456789";
        private const string Special = "!@#$%^&*()_+-=[]{}|;:,.<>?";
        private const string Similar = "1lI0O";
        private const string Ambiguous = "{}[]()/\\'\"`~,;:.<>";

        private readonly RandomNumberGenerator _rng = RandomNumberGenerator.Create();

        public (string password, double entropy) GeneratePassword(PasswordOptions options)
        {
            var charSet = BuildCharacterSet(options);
            if (string.IsNullOrEmpty(charSet))
                return (string.Empty, 0);

            var password = GenerateSecure(charSet, options.Length);
            var entropy = CalculateEntropy(password, charSet.Length);

            return (password, entropy);
        }

        private string BuildCharacterSet(PasswordOptions options)
        {
            var charSet = new StringBuilder();

            if (options.UseLowercase) charSet.Append(Lowercase);
            if (options.UseUppercase) charSet.Append(Uppercase);
            if (options.UseDigits) charSet.Append(Digits);
            if (options.UseSpecial) charSet.Append(Special);

            if (options.ExcludeSimilar)
            {
                var result = new string(charSet.ToString().Where(c => !Similar.Contains(c)).ToArray());
                return result;
            }

            if (options.ExcludeAmbiguous)
            {
                var result = new string(charSet.ToString().Where(c => !Ambiguous.Contains(c)).ToArray());
                return result;
            }

            return charSet.ToString();
        }

        private string GenerateSecure(string charSet, int length)
        {
            var bytes = new byte[length * 4];
            _rng.GetBytes(bytes);

            var result = new StringBuilder(length);
            for (int i = 0; i < length; i++)
            {
                var value = BitConverter.ToUInt32(bytes, i * 4);
                result.Append(charSet[(int)(value % (uint)charSet.Length)]);
            }

            return result.ToString();
        }

        public double CalculateEntropy(string password, int charSetSize)
        {
            if (string.IsNullOrEmpty(password)) return 0;
            return password.Length * Math.Log2(charSetSize);
        }

        public PasswordStrength GetStrength(double entropy)
        {
            return entropy switch
            {
                < 40 => PasswordStrength.Weak,
                < 60 => PasswordStrength.Medium,
                < 80 => PasswordStrength.Strong,
                _ => PasswordStrength.VeryStrong
            };
        }
    }
}