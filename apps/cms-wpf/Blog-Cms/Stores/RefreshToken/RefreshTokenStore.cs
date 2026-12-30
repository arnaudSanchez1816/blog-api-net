namespace BlogCms.Stores.Tags.RefreshToken
{
    using System.IO;
    using System.Security.Cryptography;
    using System.Text;
    using System.Text.Json;
    using Microsoft.Extensions.Logging;

    public class RefreshTokenStore : IRefreshTokenStore
    {
        private readonly ILogger<RefreshTokenStore> _logger;

        private static readonly string SESSION_FILE_PATH = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BlogCms/session.dat");

        public RefreshTokenStore(ILogger<RefreshTokenStore> logger)
        {
            _logger = logger;
        }

        public RefreshTokenData? Load()
        {
            if (File.Exists(SESSION_FILE_PATH) == false)
            {
                return null;
            }

            try
            {
                byte[] protectedData = File.ReadAllBytes(SESSION_FILE_PATH);
                byte[] dataBytes = ProtectedData.Unprotect(protectedData, DataProtectionScope.CurrentUser, null);
                return JsonSerializer.Deserialize<RefreshTokenData>(dataBytes);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Failed to read saved refresh token");
                Clear();
                return null;
            }
        }

        public bool Save(RefreshTokenData tokenData)
        {
            try
            {
                byte[] data = JsonSerializer.SerializeToUtf8Bytes(tokenData);
                byte[] protectedData = ProtectedData.Protect(data,
                    null,
                    DataProtectionScope.CurrentUser);

                Directory.CreateDirectory(Path.GetDirectoryName(SESSION_FILE_PATH)!);
                File.WriteAllBytes(SESSION_FILE_PATH, protectedData);
                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Failed to save refresh token.");
                return false;
            }
        }

        public void Clear()
        {
            try
            {
                if (File.Exists(SESSION_FILE_PATH))
                {
                    File.Delete(SESSION_FILE_PATH);
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Failed to delete stored refresh token.");
            }
        }
    }
}