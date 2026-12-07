using Raylib_cs;

static class Assets
{
	public static readonly RenderTextureAssetManager RenderTextures = new RenderTextureAssetManager();
	public static readonly TextureAssetManager Textures = new TextureAssetManager();
	public static readonly SoundAssetManager Sounds = new SoundAssetManager();
	public static readonly FontAssetManager Fonts = new FontAssetManager();
	
	public static Localization Texts => LocalizationManager.CurrentLocalization;

	public static void AutomaticallyLoadEverythingFromDirectory()
	{
		Textures.Load("test", "D:/test.png");

		Textures.AutomaticallyLoadEverythingFromDirectory();
		Sounds.AutomaticallyLoadEverythingFromDirectory();
		Fonts.AutomaticallyLoadEverythingFromDirectory();
	}

	public static void UnloadEverything()
	{
		RenderTextures.UnloadAll();
		Textures.UnloadAll();
		Sounds.UnloadAll();
		Fonts.UnloadAll();
	}

	public static void PrintAllLoadedAssets()
	{
		RenderTextures.PrintAllAssets();
		Textures.PrintAllAssets();
		Sounds.PrintAllAssets();
		Fonts.PrintAllAssets();
	}
}

// TODO: Merge the embedded asset manager stuff in here
abstract class CommonAsset<T>
{
	protected string AssetName => typeof(T).Name;

	protected Dictionary<string, T> assets = [];
	protected Dictionary<string, string> keyToPath = [];
	public virtual T this[string key] => assets[key];

	protected abstract string DefaultAssetPath { get; }

	public bool IsLoaded(string key) => assets.ContainsKey(key);

	public void PrintAllAssets()
	{
		if (assets.Count == 0)
		{
			Console.WriteLine("There are 0 " + AssetName + "s loaded.");
			return;
		}

		if (assets.Count == 1) Console.WriteLine("There is 1 " + AssetName + " loaded:");
		else Console.WriteLine($"There are {assets.Count} {AssetName}s loaded:");
		foreach (string key in assets.Keys) Console.WriteLine($"- {key}\t\t({keyToPath[key]})");
	}

	protected virtual bool Download(string key, string outputPath)
	{
		throw new NotImplementedException("downloading hasn't been added for this specific asset yet");
	}

	public void DownloadAsFile(string key, string outputPath)
	{
		// Check for if there's already something in the output path
		bool shouldOverwrite = File.Exists(outputPath);
		
		bool success = Download(key, outputPath);
		if (success)
		{
			if (shouldOverwrite) Console.WriteLine($"Overwrote {AssetName} at " + outputPath);
			else Console.WriteLine($"Saved {AssetName} to " + outputPath);
		}
		else Console.WriteLine($"Failed to save {AssetName} file at " + outputPath + "!");
	}

	protected abstract void UnloadAsset(T asset);
	public void Unload(string key)
	{
		UnloadAsset(assets[key]);
		assets.Remove(key);
		keyToPath.Remove(key);
	}

	public void UnloadAll()
	{
		foreach (string key in assets.Keys) Unload(key);
	}
}

abstract class LoadedAsset<T> : CommonAsset<T>
{
	public T Load(string key, string path)
	{
		if (IsLoaded(key) == false)
		{
			assets[key] = LoadAsset(path);
			keyToPath[key] = path;
		}
		return assets[key];
	}

	protected abstract T LoadAsset(string path);
	public T Load(string key, T asset)
	{
		if (IsLoaded(key) == false)
		{
			assets[key] = asset;
			keyToPath[key] = "DYNAMICALLY GENERATED";
		}
		return assets[key];
	}

	public void AutomaticallyLoadEverythingFromDirectory()
	{
		string[] assetPaths = Directory.GetFiles(DefaultAssetPath);
		foreach (string path in assetPaths)
		{
			string key = Path.GetFileNameWithoutExtension(path);
			Load(key, path);
		}

		PrintAllAssets();
	}
}

abstract class DynamicAsset<T> : CommonAsset<T>
{
	public T Load(string key, T asset)
	{
		if (IsLoaded(key) == false)
		{
			assets[key] = asset;
			keyToPath[key] = "DYNAMIC";
		}
		return assets[key];
	}
}