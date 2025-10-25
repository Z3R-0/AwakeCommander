using System;

namespace AwakeCommander.Services;
public interface IPowerToysAwakeService {
    /// <summary>
    /// Sets the system to stay awake for the specified duration by invoking the PowerToys.Awake CLI
    /// with the <c>--time-limit</c> argument.
    /// </summary>
    /// <param name="seconds">Duration in seconds. Must be a positive value.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="seconds"/> is less than or equal to zero.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the PowerToys.Awake executable cannot be located or when starting the PowerToys process fails.
    /// </exception>
    void SetAwakeTime(int seconds);

    /// <summary>
    /// Schedules the awake session to expire at 17:00 by invoking the PowerToys.Awake CLI
    /// with the <c>--expire-at=17:00:00</c> argument.
    /// </summary>
    /// <remarks>
    /// The implementation locates the PowerToys.Awake executable and starts it with the appropriate argument.
    /// Any failure to find or start the executable results in an exception as documented.
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the PowerToys.Awake executable cannot be located or when starting the PowerToys process fails.
    /// </exception>
    void ExpireAtEndOfDay();
}
