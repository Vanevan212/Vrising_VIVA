using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Progenitor.Install;
/// <summary>Prefetch state for the Install filter row and <c>widget_read</c>.</summary>
internal enum ReadmePrefetchState
{
    Idle = 0,
    Running = 1,
    Done = 2,
    Cancelled = 3,
}

/// <summary>
/// Bounded README prefetch: one request in flight, at least <see cref = "MinSpacing"/> between
/// requests, cancellable, with <c>n/m</c> progress. TSTRAFFIC1: the Install pane starts it from
/// each list build for the rows on screen only (<c>InstallModsPane.ResumePrefetch</c>, at most
/// <c>InstallModsPane.MaxReadmePrefetchPerBuild</c> keys) — never for the whole index (LIST2 did
/// that, and every Install build swept the index). Any other README is fetched when its drawer
/// opens. Results are delivered through the supplied marshaler so the pane touches its state on
/// the main thread only. Nothing here is per-frame; the fetch it calls owns the disk cache.
/// </summary>
internal sealed class ReadmePrefetchScheduler
{
    public static readonly TimeSpan MinSpacing;
    private readonly Func<string, CancellationToken, Task<ListingDocumentSet>> _fetch;
    private readonly ICatalogClock _clock;
    private readonly Action<Action> _post;
    private readonly object _gate;
    private CancellationTokenSource? _cts;
    private int _generation;
    private int _done;
    private int _total;
    private ReadmePrefetchState _state;
    public ReadmePrefetchScheduler(Func<string, CancellationToken, Task<ListingDocumentSet>> fetch, ICatalogClock? clock = null, Action<Action>? post = null)
    {
    }

    public ReadmePrefetchState State
    {
        get
        {
            return default !;
        }
    }

    public bool Running => default !;

    public int Done
    {
        get
        {
            return default !;
        }
    }

    public int Total
    {
        get
        {
            return default !;
        }
    }

    /// <summary><c>n/m</c>: requests completed over requests asked for.</summary>
    public string Progress
    {
        get
        {
            return default !;
        }
    }

    public static string StateName(ReadmePrefetchState state)
    {
        return default !;
    }

    public object ToWidget()
    {
        return default !;
    }

    /// <summary>
    /// Start a run over <paramref name = "keys"/>. A run already in progress is canceled
    /// first. <paramref name = "onResult"/> and <paramref name = "onFinished"/> run through the
    /// marshaler, in order, one per key; a result that lands after <see cref = "Cancel"/>
    /// is dropped. Returns false (and stays idle) for an empty set.
    /// </summary>
    public bool Start(IReadOnlyList<string> keys, Action<string, ListingDocumentSet> onResult, Action? onFinished = null)
    {
        return default !;
    }

    /// <summary>Stop after the request in flight; its result is discarded. Idempotent.</summary>
    public void Cancel()
    {
    }

    private Task RunAsync(List<string> keys, int generation, CancellationTokenSource cts, Action<string, ListingDocumentSet> onResult, Action? onFinished)
    {
        return default !;
    }

    private bool IsCurrent(int generation)
    {
        return default !;
    }
}
