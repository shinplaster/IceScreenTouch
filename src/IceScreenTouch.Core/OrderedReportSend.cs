// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

namespace IceScreenTouch.Core;

/// <summary>What happened when one report of an ordered send was to be started.</summary>
/// <param name="Kind">Whether it was started.</param>
/// <param name="Earlier">With <see cref="OrderedStepKind.Busy"/>: ends when the earlier notification does.</param>
/// <param name="Delivered">With <see cref="OrderedStepKind.Started"/>: ends when the report was delivered (true) or lost (false).</param>
public readonly record struct OrderedStep(OrderedStepKind Kind, Task? Earlier = null, Task<bool>? Delivered = null)
{
    /// <summary>An earlier notification is still on its way: try again when it has ended.</summary>
    public static OrderedStep Busy(Task earlier) => new(OrderedStepKind.Busy, Earlier: earlier);

    /// <summary>The report is on its way.</summary>
    public static OrderedStep Started(Task<bool> delivered) => new(OrderedStepKind.Started, Delivered: delivered);

    /// <summary>The device that gets the reports is not there (any more).</summary>
    public static OrderedStep Gone { get; } = new(OrderedStepKind.Gone);
}

/// <summary>The outcomes of <see cref="OrderedStep"/>.</summary>
public enum OrderedStepKind
{
    /// <summary>Nobody to send to.</summary>
    Gone,

    /// <summary>Not started yet.</summary>
    Busy,

    /// <summary>Started.</summary>
    Started,
}

/// <summary>How an ordered send ended.</summary>
public enum OrderedSendResult
{
    /// <summary>Every report was delivered.</summary>
    Sent,

    /// <summary>Nobody was there from the start: nothing was sent.</summary>
    NoReceiver,

    /// <summary>The device went away on the way.</summary>
    ReceiverGone,

    /// <summary>A report took longer than <see cref="OrderedReportSend.ReportTimeout"/>.</summary>
    TooSlow,

    /// <summary>A report was lost.</summary>
    Lost,
}

/// <summary>
/// Sends reports that belong together strictly one after the other: each starts only when the one before it was
/// delivered. The usual path drops reports for a busy device and sends it the latest one later, which would turn a
/// dead key and its letter into the letter alone. Free of Bluetooth calls so the order and the waits can be tested.
/// </summary>
public static class OrderedReportSend
{
    /// <summary>The longest one report may take, with the wait for the notification before it.</summary>
    public static readonly TimeSpan ReportTimeout = TimeSpan.FromMilliseconds(500);

    /// <summary>The pause between two reports.</summary>
    public static readonly TimeSpan Gap = TimeSpan.FromMilliseconds(15);

    /// <summary>
    /// Sends <paramref name="reports"/> in order. Stops at the first one that is not delivered; the caller then releases
    /// the keys. Cancelling throws <see cref="OperationCanceledException"/> before the next report.
    /// </summary>
    /// <param name="reports">The reports.</param>
    /// <param name="start">Starts one report, or says why it cannot. Not called again before its task has ended.</param>
    /// <param name="time">The clock; <see cref="TimeProvider.System"/> when null.</param>
    /// <param name="cancellationToken">Stops the send.</param>
    public static async Task<OrderedSendResult> RunAsync(
        IReadOnlyList<KeyboardReport> reports,
        Func<KeyboardReport, CancellationToken, ValueTask<OrderedStep>> start,
        TimeProvider? time = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(reports);
        ArgumentNullException.ThrowIfNull(start);
        time ??= TimeProvider.System;
        for (var i = 0; i < reports.Count; i++)
        {
            if (i > 0)
            {
                await Task.Delay(Gap, time, cancellationToken).ConfigureAwait(false);
            }

            var began = time.GetTimestamp();
            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var step = await start(reports[i], cancellationToken).ConfigureAwait(false);
                if (step.Kind == OrderedStepKind.Gone)
                {
                    return i == 0 ? OrderedSendResult.NoReceiver : OrderedSendResult.ReceiverGone;
                }

                var left = ReportTimeout - time.GetElapsedTime(began);
                var pending = step.Kind == OrderedStepKind.Busy ? step.Earlier! : step.Delivered!;
                if (!pending.IsCompleted && left > TimeSpan.Zero)
                {
                    // Ends with the task, the time or the token; which one is looked at below (and it leaves no timer behind).
                    await pending.WaitAsync(left, time, cancellationToken).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
                }

                cancellationToken.ThrowIfCancellationRequested();
                if (!pending.IsCompleted)
                {
                    return OrderedSendResult.TooSlow;
                }

                if (step.Kind == OrderedStepKind.Started)
                {
                    if (!await step.Delivered!.ConfigureAwait(false))
                    {
                        return OrderedSendResult.Lost;
                    }

                    break;
                }

                if (time.GetElapsedTime(began) >= ReportTimeout)
                {
                    return OrderedSendResult.TooSlow; // an earlier notification that ends and starts again for ever
                }
            }
        }

        return OrderedSendResult.Sent;
    }
}
