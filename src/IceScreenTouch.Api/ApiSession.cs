// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using IceScreenTouch.Core;

namespace IceScreenTouch.Api;

/// <summary>
/// The long-lived lease of a WebSocket session (opened by <see cref="ApiController.TryOpenSessionAsync"/>): while
/// it is open the controller refuses every other operation with <c>busy</c>, and the input lease is held, so the
/// user's own mouse and keys are held back. The owner sends the fingers and keys itself; when
/// <see cref="Interrupted"/> fires (the user took over, <see cref="ApiController.CancelCurrent"/>, the connection
/// went away) it must lift every finger and release every key, tell the client, and dispose the session. It must
/// also lift and release everything BEFORE disposing, because disposing gives the input back to the bridge.
/// </summary>
public sealed class ApiSession : IAsyncDisposable
{
    private readonly ApiController _controller;
    private readonly ApiController.Handle _handle;
    private readonly IInputLease _lease;
    private readonly CancellationTokenRegistration _connectionRegistration;
    private readonly CancellationTokenRegistration _userRegistration;
    private readonly long _started;
    private int _disposed;

    internal ApiSession(ApiController controller, ApiController.Handle handle, IInputLease lease, HidKeyboardLayout keyboardLayout, long started, CancellationToken connection, TimeSpan? timeLimit = null)
    {
        KeyboardLayout = keyboardLayout;
        TimeLimit = timeLimit;
        _controller = controller;
        _handle = handle;
        _lease = lease;
        _started = started;

        // The token is the handle's own (cached, so reading it after the disposal is safe); the connection and the user's
        // input only queue its cancellation, so the owner's code never runs on the thread of the mouse hook or the socket.
        Interrupted = handle.Token;
        _connectionRegistration = handle.CancelOn(connection);
        _userRegistration = handle.CancelOn(lease.UserInput);
    }

    /// <summary>
    /// The device's keyboard layout when the session was opened. The same for the whole session, so that the name that pressed
    /// a key also releases it.
    /// </summary>
    internal HidKeyboardLayout KeyboardLayout { get; }

    /// <summary>How long the session may stay open (the trial quota), or null without a limit. The owner ends it when the time is up.</summary>
    public TimeSpan? TimeLimit { get; }

    /// <summary>
    /// Cancelled (from a thread-pool thread) when the session must stop: the user took over, the operation was
    /// cancelled, or the connection ended. Safe to read after <see cref="DisposeAsync"/>.
    /// </summary>
    public CancellationToken Interrupted { get; }

    /// <summary>
    /// Why <see cref="Interrupted"/> fired: <c>user_interrupted</c> (the user wins) or <c>cancelled</c>; null while
    /// it has not fired.
    /// </summary>
    public ApiError? InterruptionError =>
        Interrupted.IsCancellationRequested ? ApiController.InterruptionError(_lease) : null;

    /// <summary>
    /// True from the moment the user's input (or the end of the mirroring session) cancelled the lease, or the session was
    /// cancelled, without waiting for the queued cancellation of <see cref="Interrupted"/>: an owner checks it before every send
    /// that puts a finger or key down.
    /// </summary>
    public bool IsInterrupted => Interrupted.IsCancellationRequested || _lease.UserInput.IsCancellationRequested;

    /// <summary>The reason behind <see cref="IsInterrupted"/> (same mapping as <see cref="InterruptionError"/>), or null.</summary>
    internal ApiError? CurrentInterruption => IsInterrupted ? ApiController.InterruptionError(_lease) : null;

    /// <summary>The user's input token of the lease (cancelled by the user or the end of the mirroring session).</summary>
    internal CancellationToken UserInput => _lease.UserInput;

    /// <summary>
    /// Ties a message's <c>space</c> and <c>ref</c> to the current picture and rotation. Failures:
    /// <c>invalid_request</c> (bad space or ref) and <c>no_picture</c> (screen and pixel need one).
    /// </summary>
    public ApiResult<CoordinateFrame> ResolveFrame(string? space, PixelRef? reference)
    {
        var spec = CoordinateSpec.Parse(space, reference);
        return spec.IsSuccess ? spec.Value!.Bind(_controller.Snapshot()) : ApiResult.Fail<CoordinateFrame>(spec.Error!);
    }

    /// <summary>The state of the application now (picture, subscription, keyboard): checked per message.</summary>
    internal ApiHostSnapshot Snapshot() => _controller.Snapshot();

    /// <summary>The sinks the owner sends to.</summary>
    internal IApiHost Host => _controller.Host;

    /// <summary>Ends the session: gives the input back to the bridge and lets other operations in.</summary>
    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        _connectionRegistration.Dispose();
        _userRegistration.Dispose();
        try
        {
            await _lease.DisposeAsync().ConfigureAwait(false);
        }
        finally
        {
            // The gate opens even when giving the input back fails.
            _controller.Release(_handle);
            _controller.LogResult("session", "closed", _started);
        }
    }
}
