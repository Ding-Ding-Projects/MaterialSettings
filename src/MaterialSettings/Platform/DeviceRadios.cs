using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Windows.Devices.Radios;

namespace MaterialSettings.Platform;

public sealed record RadioInfo(string Kind, string Name, bool? Enabled);

public static class DeviceRadios
{
    private static readonly SemaphoreSlim WriteLock = new(1, 1);
    private const int VerificationAttempts = 10;
    private static readonly TimeSpan VerificationInterval = TimeSpan.FromMilliseconds(150);

    public static async Task<IReadOnlyList<RadioInfo>> ReadAsync()
    {
        EnsureNativeArchitecture();
        IReadOnlyList<Radio> radios = await Radio.GetRadiosAsync();
        var result = new List<RadioInfo>(radios.Count);
        foreach (Radio radio in radios)
        {
            string? kind = radio.Kind switch
            {
                RadioKind.WiFi => "WiFi",
                RadioKind.Bluetooth => "Bluetooth",
                _ => null
            };

            if (kind is null)
                continue;

            bool? enabled = radio.State switch
            {
                RadioState.On => true,
                RadioState.Off => false,
                _ => null
            };
            result.Add(new RadioInfo(kind, radio.Name, enabled));
        }

        return result.AsReadOnly();
    }

    /// <summary>
    /// Run from an explicit user action on the foreground UI thread, where Windows can prompt for consent.
    /// </summary>
    public static async Task<bool> SetAsync(string kind, bool enabled)
    {
        RadioKind radioKind = kind switch
        {
            "WiFi" => RadioKind.WiFi,
            "Bluetooth" => RadioKind.Bluetooth,
            _ => throw new ArgumentException("Expected WiFi or Bluetooth.", nameof(kind))
        };

        if (RuntimeInformation.ProcessArchitecture != RuntimeInformation.OSArchitecture)
            return false;

        await WriteLock.WaitAsync();
        try
        {
            Radio? radio = await FindSingleRadioAsync(radioKind);
            if (radio is null || radio.State is not (RadioState.On or RadioState.Off))
                return false;

            RadioState target = enabled ? RadioState.On : RadioState.Off;
            if (radio.State == target)
                return true;

            if (await Radio.RequestAccessAsync() != RadioAccessStatus.Allowed)
                return false;

            // Verify that the kind did not become ambiguous while consent was pending.
            // Write to the previously selected object so hardware replacement cannot redirect the write.
            string name = radio.Name;
            Radio? current = await FindSingleRadioAsync(radioKind);
            if (current is null || current.Name != name || radio.State is not (RadioState.On or RadioState.Off))
                return false;

            if (radio.State != target && await radio.SetStateAsync(target) != RadioAccessStatus.Allowed)
                return false;

            for (int attempt = 0; attempt <= VerificationAttempts; attempt++)
            {
                if (radio.State == target)
                {
                    current = await FindSingleRadioAsync(radioKind);
                    return current is not null && current.Name == name && current.State == target;
                }
                if (radio.State is RadioState.Disabled or RadioState.Unknown)
                    return false;

                if (attempt < VerificationAttempts)
                    await Task.Delay(VerificationInterval);
            }

            return false;
        }
        catch (Exception exception) when (exception is COMException or UnauthorizedAccessException or NotSupportedException)
        {
            return false;
        }
        finally
        {
            WriteLock.Release();
        }
    }

    private static async Task<Radio?> FindSingleRadioAsync(RadioKind kind)
    {
        Radio? result = null;
        foreach (Radio radio in await Radio.GetRadiosAsync())
        {
            if (radio.Kind != kind)
                continue;

            if (result is not null)
                return null;

            result = radio;
        }

        return result;
    }

    private static void EnsureNativeArchitecture()
    {
        if (RuntimeInformation.ProcessArchitecture != RuntimeInformation.OSArchitecture)
            throw new NotSupportedException("Radio enumeration requires a build matching the operating system architecture.");
    }
}
