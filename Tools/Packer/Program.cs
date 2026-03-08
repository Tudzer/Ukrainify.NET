using System.IO.Compression;

if (args.Length == 0)
{
  var executableName = Path.GetFileNameWithoutExtension(Environment.ProcessPath);
  Console.WriteLine($"Usage: {executableName}.exe [--inplace] <file1> <file2> ...");
  Console.WriteLine("  --inplace  Compress files in place instead of creating .packed files");
  return;
}

bool inPlace = Array.Exists(args, arg => arg == "--inplace");

foreach (string arg in args)
{
  if (arg.StartsWith("--")) continue;
  if (File.Exists(arg))
    CompressFile(arg, inPlace);
}

static void CompressFile(string path, bool inPlace)
{
  var packedPath = inPlace ? path : path + ".packed";
  var tempPath = path + ".tmp";
  using (var source = File.OpenRead(path))
  using (var destination = File.Create(tempPath))
  using (var output = new DeflateStream(destination, CompressionMode.Compress))
    source.CopyTo(output);

  File.Move(tempPath, packedPath, overwrite: true);
  if (!inPlace)
    File.Delete(path);
}