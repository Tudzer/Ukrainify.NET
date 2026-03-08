using BsDiff;

// Wire up Ctrl+C to cancel all in-flight work gracefully,
// preventing partially-written patch files from being left on disk.
using var appCts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
  e.Cancel = true; // don't terminate the process immediately
  appCts.Cancel();
  Console.WriteLine("\nCancelling...");
};

var dir = Directory.GetCurrentDirectory();
var originalDir = Path.Combine(dir, "original");
if (!Directory.Exists(originalDir))
{
  Console.WriteLine("Directory 'original' not found.");
  if (Environment.UserInteractive) Console.ReadKey();
  return;
}

var files = Directory.GetFiles(originalDir)
    .Select(x => (Original: x, ExpectedChangedPath: Path.Combine(dir, Path.GetFileName(x))))
    .ToList();

if (files.Count == 0)
{
  Console.WriteLine("No files found in 'original' folder.");
  if (Environment.UserInteractive) Console.ReadKey();
  return;
}

var patchDir = Path.Combine(dir, "patch");
Directory.CreateDirectory(patchDir);

Console.CursorVisible = false;
var startRow = Console.GetCursorPosition().Top;
var lockObj = new object();

// Limit concurrent file reads + patch operations to avoid exhausting memory
// or file handles when processing many large files simultaneously.
var semaphore = new SemaphoreSlim(Environment.ProcessorCount);

// NOTE: If the console window is shorter than the file count, scrolling will
// occur and cursor positions will become misaligned. This is a known limitation
// of cursor-based console UIs.
var tasks = files
    .Select((file, index) => CreateFilePatchAsync(file, patchDir, startRow + index, lockObj, semaphore, appCts.Token))
    .ToList();

await Task.WhenAll(tasks);

Console.SetCursorPosition(0, startRow + files.Count);
Console.CursorVisible = true;

if (appCts.IsCancellationRequested)
  Console.WriteLine("Operation cancelled. Some patches may be incomplete.");
else
  Console.WriteLine("Done.");

if (Environment.UserInteractive) Console.ReadKey();

// Renamed from CreateFilePatch to CreateFilePatchAsync to follow the async naming convention.
static async Task CreateFilePatchAsync(
    (string Original, string ExpectedChangedPath) file,
    string patchDir,
    int row,
    object lockObj,
    SemaphoreSlim semaphore,
    CancellationToken cancellationToken)
{
  if (!File.Exists(file.ExpectedChangedPath))
  {
    lock (lockObj)
    {
      Console.SetCursorPosition(0, row);
      Console.WriteLine($"Changed file '{file.ExpectedChangedPath}' not found, skipping...");
    }
    return;
  }

  var fileName = Path.GetFileName(file.ExpectedChangedPath);
  var statusLine = $"Creating patch for {fileName}... ";
  lock (lockObj)
  {
    Console.SetCursorPosition(0, row);
    Console.Write(statusLine);
  }

  // Throttle: wait for a semaphore slot before reading files or creating patches,
  // so we don't open all files and allocate all byte arrays at once.
  await semaphore.WaitAsync(cancellationToken);
  try
  {
    var original = await File.ReadAllBytesAsync(file.Original, cancellationToken);
    var changed = await File.ReadAllBytesAsync(file.ExpectedChangedPath, cancellationToken);

    // Use File.Create (not OpenWrite) to truncate any pre-existing file,
    // preventing stale bytes from corrupting the patch if it shrinks.
    var patchFileName = fileName + ".patch";
    var patchPath = Path.Combine(patchDir, patchFileName);
    using var patch = File.Create(patchPath);

    using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
    var timer = RunTimeUpdaterAsync(cts.Token, lockObj, statusLine.Length, row);

    // BinaryPatch.Create is synchronous; run it on a thread pool thread so it
    // doesn't block the calling thread and allows true parallel execution.
    await Task.Run(() => BinaryPatch.Create(original, changed, patch), cancellationToken);

    // Flush explicitly before signalling the timer, so the file is fully
    // written before the "Completed" status appears.
    await patch.FlushAsync(cancellationToken);

    cts.Cancel();
    await timer;

    // If the app was cancelled mid-patch, delete the incomplete output file
    // so stale/partial patches are not left on disk.
    if (cancellationToken.IsCancellationRequested)
    {
      patch.Close();
      File.Delete(patchPath);
    }
  }
  catch (OperationCanceledException)
  {
    lock (lockObj)
    {
      Console.SetCursorPosition(0, row);
      Console.WriteLine($"Cancelled: '{fileName}'");
    }
  }
  catch (Exception ex)
  {
    lock (lockObj)
    {
      Console.SetCursorPosition(0, row);
      Console.WriteLine($"Error processing '{fileName}': {ex.Message}");
    }
  }
  finally
  {
    semaphore.Release();
  }
}

// Renamed from StartTimeUpdater to RunTimeUpdaterAsync: the method IS the updater,
// not a launcher, and it follows standard async naming convention.
static async Task RunTimeUpdaterAsync(CancellationToken token, object lockObj, int left, int top)
{
  int seconds = 0;
  try
  {
    while (!token.IsCancellationRequested)
    {
      lock (lockObj)
      {
        Console.SetCursorPosition(left, top);
        Console.Write($"[{seconds}s]");
      }
      // Increment after the delay so the displayed count reflects elapsed seconds.
      await Task.Delay(1000, token);
      seconds++;
    }
  }
  catch (TaskCanceledException) { }

  lock (lockObj)
  {
    Console.SetCursorPosition(left, top);
    Console.Write($"Completed in {seconds}s!");
  }
}