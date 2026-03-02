using System;

namespace Models.Settings
{
    public static class KDIDGenerator
    {
        public static long GenerateRandom10Digit()
        {
            var random = new Random();
            long timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(); // 13-digit
            int randomPart = random.Next(100, 999); // 3-digit

            // Use last 7 digits of timestamp + 3-digit random
            string combined = string.Concat(timestamp.ToString().AsSpan(6), randomPart.ToString());
            return long.Parse(combined); // 10-digit
        }
    }
}