using System;
using System.Security.Cryptography;
using System.Web;
using System.Web.Security;

namespace MantapBasesWebForm
{
    /// <summary>
    /// Password hashing (same format as ASP.NET Core Identity, so the accounts already in the
    /// MantapBases database keep working) and Forms Authentication helpers.
    /// </summary>
    public static class Auth
    {
        // ---------------------------------------------------------------
        // Password hashing  (Identity "V3": 0x01 | prf | iterations | saltLength | salt | subkey)
        // ---------------------------------------------------------------
        private const int Iterations = 100000;
        private const int SaltSize = 16;
        private const int SubkeySize = 32;

        public static string HashPassword(string password)
        {
            var salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);

            byte[] subkey = Derive(password, salt, Iterations, 2, SubkeySize);

            var output = new byte[13 + salt.Length + subkey.Length];
            output[0] = 0x01;
            WriteUInt32(output, 1, 2);               // 2 = HMAC-SHA512
            WriteUInt32(output, 5, Iterations);
            WriteUInt32(output, 9, SaltSize);
            Buffer.BlockCopy(salt, 0, output, 13, salt.Length);
            Buffer.BlockCopy(subkey, 0, output, 13 + salt.Length, subkey.Length);
            return Convert.ToBase64String(output);
        }

        public static bool VerifyPassword(string hashedPassword, string password)
        {
            if (string.IsNullOrEmpty(hashedPassword) || password == null) return false;

            byte[] data;
            try { data = Convert.FromBase64String(hashedPassword); }
            catch (FormatException) { return false; }

            if (data.Length == 0) return false;

            try
            {
                if (data[0] == 0x01)
                {
                    if (data.Length < 13) return false;
                    int prf = (int)ReadUInt32(data, 1);
                    int iterations = (int)ReadUInt32(data, 5);
                    int saltLength = (int)ReadUInt32(data, 9);
                    if (saltLength < 16 || data.Length - 13 - saltLength < 16) return false;

                    var salt = new byte[saltLength];
                    Buffer.BlockCopy(data, 13, salt, 0, saltLength);

                    int subkeyLength = data.Length - 13 - saltLength;
                    var expected = new byte[subkeyLength];
                    Buffer.BlockCopy(data, 13 + saltLength, expected, 0, subkeyLength);

                    byte[] actual = Derive(password, salt, iterations, prf, subkeyLength);
                    return ConstantTimeEquals(expected, actual);
                }

                if (data[0] == 0x00)
                {
                    // Version 2: HMAC-SHA1, 1000 iterations, 16 byte salt, 32 byte subkey
                    if (data.Length != 1 + 16 + 32) return false;
                    var salt = new byte[16];
                    Buffer.BlockCopy(data, 1, salt, 0, 16);
                    var expected = new byte[32];
                    Buffer.BlockCopy(data, 17, expected, 0, 32);

                    byte[] actual = Derive(password, salt, 1000, 0, 32);
                    return ConstantTimeEquals(expected, actual);
                }
            }
            catch (CryptographicException) { return false; }
            catch (ArgumentException) { return false; }

            return false;
        }

        private static byte[] Derive(string password, byte[] salt, int iterations, int prf, int length)
        {
            HashAlgorithmName algorithm;
            switch (prf)
            {
                case 0: algorithm = HashAlgorithmName.SHA1; break;
                case 1: algorithm = HashAlgorithmName.SHA256; break;
                case 2: algorithm = HashAlgorithmName.SHA512; break;
                default: throw new CryptographicException("Unknown password hash algorithm.");
            }
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, algorithm))
            {
                return pbkdf2.GetBytes(length);
            }
        }

        private static bool ConstantTimeEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }

        private static void WriteUInt32(byte[] buffer, int offset, int value)
        {
            buffer[offset] = (byte)(value >> 24);
            buffer[offset + 1] = (byte)(value >> 16);
            buffer[offset + 2] = (byte)(value >> 8);
            buffer[offset + 3] = (byte)value;
        }

        private static uint ReadUInt32(byte[] buffer, int offset)
        {
            return ((uint)buffer[offset] << 24) | ((uint)buffer[offset + 1] << 16)
                 | ((uint)buffer[offset + 2] << 8) | buffer[offset + 3];
        }

        // ---------------------------------------------------------------
        // Forms Authentication (the ticket carries "userId|role")
        // ---------------------------------------------------------------
        public static string DisplayNameOf(AppUser user)
        {
            return string.IsNullOrWhiteSpace(user.FullName) ? user.Username : user.FullName;
        }

        public static void SignIn(AppUser user, bool persistent, int sessionMinutes)
        {
            DateTime now = DateTime.Now;
            DateTime expires = persistent ? now.AddDays(14) : now.AddMinutes(sessionMinutes);
            WriteTicket(user, persistent, now, expires);
        }

        /// <summary>Re-issues the ticket (for example after the name changes) and keeps the same expiry.</summary>
        public static void Reissue(AppUser user)
        {
            var identity = HttpContext.Current.User.Identity as FormsIdentity;
            bool persistent = identity != null && identity.Ticket.IsPersistent;
            DateTime expires = identity != null ? identity.Ticket.Expiration : DateTime.Now.AddHours(2);
            WriteTicket(user, persistent, DateTime.Now, expires);
        }

        private static void WriteTicket(AppUser user, bool persistent, DateTime issued, DateTime expires)
        {
            string role = string.IsNullOrEmpty(user.Role) ? "pupil" : user.Role;
            var ticket = new FormsAuthenticationTicket(
                2, DisplayNameOf(user), issued, expires, persistent,
                user.Id + "|" + role, FormsAuthentication.FormsCookiePath);

            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket))
            {
                HttpOnly = true,
                Path = FormsAuthentication.FormsCookiePath,
                Secure = HttpContext.Current.Request.IsSecureConnection
            };
            if (persistent) cookie.Expires = expires;
            HttpContext.Current.Response.Cookies.Add(cookie);
        }

        public static void SignOut()
        {
            FormsAuthentication.SignOut();
            var ctx = HttpContext.Current;
            if (ctx.Session != null) ctx.Session.Abandon();
        }

        public static bool IsSignedIn
        {
            get { return HttpContext.Current.User != null && HttpContext.Current.User.Identity.IsAuthenticated; }
        }

        public static bool IsAdmin
        {
            get { return IsSignedIn && HttpContext.Current.User.IsInRole("admin"); }
        }

        public static string CurrentName
        {
            get { return IsSignedIn ? HttpContext.Current.User.Identity.Name : ""; }
        }

        /// <summary>The id of the signed-in user, or 0 when nobody is signed in.</summary>
        public static int CurrentUserId
        {
            get
            {
                var identity = HttpContext.Current.User == null ? null : HttpContext.Current.User.Identity as FormsIdentity;
                if (identity == null) return 0;
                string[] parts = (identity.Ticket.UserData ?? "").Split('|');
                int id;
                return int.TryParse(parts[0], out id) ? id : 0;
            }
        }
    }
}
