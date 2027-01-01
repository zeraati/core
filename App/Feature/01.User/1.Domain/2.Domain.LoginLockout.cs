namespace App.Domain;

public partial class User
{
    public bool LoginLocked() => LockoutEnd > DateTimeOffset.UtcNow;

    public void LoginFailed()
    {
        if (LoginLocked()) return;

        var now = DateTimeOffset.UtcNow;

        // reset
        var shouldReset = LastFailedLoginAt <= now.AddHours(-24);
        if (shouldReset) ResetLoginFailures();

        FailedLoginAttempts++;
        LastFailedLoginAt = now;
        SetLockoutEnd();
    }

    public void ResetLoginFailures()
    {
        FailedLoginAttempts = 0;
        LastFailedLoginAt = null;
        LockoutEnd = null;
    }

    private void SetLockoutEnd()
    {
        var loginAt = LastFailedLoginAt!.Value;
        if (FailedLoginAttempts == 5) LockoutEnd = loginAt.AddSeconds(30);
        else if (FailedLoginAttempts == 6) LockoutEnd = loginAt.AddMinutes(1);
        else if (FailedLoginAttempts == 7) LockoutEnd = loginAt.AddMinutes(2);
        else if (FailedLoginAttempts == 8) LockoutEnd = loginAt.AddMinutes(5);
        else if (FailedLoginAttempts == 9) LockoutEnd = loginAt.AddMinutes(15);
        else if (FailedLoginAttempts >= 10) LockoutEnd = loginAt.AddMinutes(30);
    }
}
