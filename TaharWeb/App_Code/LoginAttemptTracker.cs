

/// <summary>
/// Summary description for LoginAttemptTracker
/// </summary>
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.Timers;
 

// Michael 07/2025 : New class to count login attempts without Session
// because when deleting the cookies the sessionid that sent to the client via cookies disappears so the attacker can try login many times 
// what is called brut force
// To prevent brute-force login attacks independent of cookies or sessions,
// we can use a *static thread-safe dictionary* as a temporary in-memory cache to track login attempts by username.
// updated version : not blocked, just needs captcha

public static class LoginAttemptTracker
{
    private static Dictionary<string, AttemptInfo> _loginAttempts = new Dictionary<string, AttemptInfo>();
    private static int MAX_ATTEMPTS = 3;
    private static object _lock = new object();
    private static readonly TimeSpan RESET_TIME = TimeSpan.FromMinutes(10);

    private class AttemptInfo
    {
        public int Count { get; set; }
        public DateTime FirstAttemptTime { get; set; }
    }

    static LoginAttemptTracker()
    {
        try
        {
            MAX_ATTEMPTS = Convert.ToInt32(ConfigurationManager.AppSettings["BadLoginsCountLimit"]);
        }
        catch (Exception)
        {

            
        }

        //Timer cleanupTimer = new Timer(600000); // 10 minutes
        //cleanupTimer.Elapsed += delegate { CleanupOldEntries(); };
        //cleanupTimer.Start();
    }

    public static void RegisterFailure(string username)
    {
        lock (_lock)
        {
            if (!_loginAttempts.ContainsKey(username))
            {
                _loginAttempts[username] = new AttemptInfo { Count = 1, FirstAttemptTime = DateTime.Now };
            }
            else
            {
                _loginAttempts[username].Count++;
            }
        }
    }
    public static void ResetAttempts(string username)
    {
        lock (_lock)
        {
            if (_loginAttempts.ContainsKey(username))
                _loginAttempts.Remove(username);
        }
    }

    public static bool NeedsCaptcha(string username)
    {
        lock (_lock)
        {
            return _loginAttempts.ContainsKey(username) && _loginAttempts[username].Count > MAX_ATTEMPTS; // >=
        }
    }

    //public static bool IsBlocked(string username)
    //{
    //    AttemptInfo info;
    //    if (_loginAttempts.TryGetValue(username, out info))
    //    {
    //        if (info.Count >= MAX_ATTEMPTS && DateTime.UtcNow - info.FirstAttemptTime < RESET_TIME)
    //            return true;

    //        if (DateTime.UtcNow - info.FirstAttemptTime >= RESET_TIME)
    //        {
    //             AttemptInfo removed;
    //            _loginAttempts.TryRemove(username, out removed);
    //        }
    //    }
    //    return false;
    //}

    public static int getAttemptsInfo(string username)
    {
        AttemptInfo info;
        if (_loginAttempts.TryGetValue(username, out info))
        {
            return info.Count;
        }
        else
            return 0;
    }
    //public static void RegisterFailure(string username)
    //{
    //    _loginAttempts.AddOrUpdate(
    //        username,
    //        new AttemptInfo { Count = 1, FirstAttemptTime = DateTime.UtcNow },
    //        delegate (string key, AttemptInfo existing)
    //        {
    //            if (DateTime.UtcNow - existing.FirstAttemptTime > RESET_TIME)
    //                return new AttemptInfo { Count = 1, FirstAttemptTime = DateTime.UtcNow };

    //            existing.Count++;
    //            return existing;
    //        });
    //}

    //public static void ResetAttempts(string username)
    //{
    //    AttemptInfo removed;
    //    _loginAttempts.TryRemove(username, out removed);
    //}

    //private static void CleanupOldEntries()
    //{
    //    foreach (var entry in _loginAttempts)
    //    {
    //        if (DateTime.UtcNow - entry.Value.FirstAttemptTime > RESET_TIME)
    //        {
    //            AttemptInfo removed;
    //            _loginAttempts.TryRemove(entry.Key, out removed);
    //        }
    //    }
    //}
}

