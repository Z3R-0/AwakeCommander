using AwakeCommander.Services;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using System;

namespace AwakeCommander.Commands;

/// <summary>
/// Represents a command to manage the PowerToys Awake tool, allowing the system to stay awake for a specified duration.
/// </summary>
/// <remarks>This command can be invoked with either a direct time input or a string command. If a time is
/// provided, it launches PowerToys Awake with the specified duration. If the input is "eod", the time 
/// to stay awake is parsed to 17:00</remarks>
/// <param name="input">String based input for custom specific times of day</param>
/// <param name="time">Time in seconds for PC to stay awake</param>
public sealed partial class AwakeHoursCommand(string? input = null, int? time = null) : InvokableCommand {
    public override string Name => "Awake";
    public override string Id => "AwakeHoursCommand";

    // As far as I can find, DI does not work in Command Palette extensions, so we instantiate the service directly.
    private readonly PowerToysAwakeService _powerToysAwakeService = new();
    private readonly string? _input = input;
    private readonly int? _time = time;

    public override ICommandResult Invoke() {
        try {
            switch (_input) {
                // XOR pattern matching to determine which parameter is provided
                // All input other than "eod" is considered invalid for _input
                case "eod" when _time is null:
                    _powerToysAwakeService.ExpireAtEndOfDay();
                    return CommandResult.Dismiss();
                case null when _time is not null:
                    _powerToysAwakeService.SetAwakeTime(_time.Value);
                    return CommandResult.Dismiss();
                default:
                    return CommandResult.ShowToast(new ToastArgs() { Message = "Invalid input format. Use a time in seconds or 'eod'", Result = CommandResult.KeepOpen() });
            }
        } catch (Exception ex) {
            return CommandResult.ShowToast(new ToastArgs() { Message = ex.Message, Result = CommandResult.KeepOpen() });
        }
    }
}
