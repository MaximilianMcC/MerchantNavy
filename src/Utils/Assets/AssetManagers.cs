using Raylib_cs;

class TextureAssetManager : LoadedAsset<Texture2D>
{
	protected override string DefaultAssetPath => "./assets/texture/";

	protected override Texture2D LoadAsset(string path) => Raylib.LoadTexture(path);
	protected override void UnloadAsset(Texture2D asset) => Raylib.UnloadTexture(asset);

	protected override bool Download(string key, string outputPath)
	{
		Image image = Raylib.LoadImageFromTexture(assets[key]);
		bool success = Raylib.ExportImage(image, outputPath);
		Raylib.UnloadImage(image);
		return success;
	}
}

class RenderTextureAssetManager : DynamicAsset<RenderTexture2D>
{
	protected override string DefaultAssetPath => "./assets/texture/";

	/*
	This can either be used by doing
	var x = Assets.RenderTextures.Create("hi", 100);
	or
	var x = Assets.RenderTextures.Load(Raylib.LoadRenderTexture(100, 100));
	*/

	public RenderTexture2D Create(string key, float size) => Create(key, size, size);
	public RenderTexture2D Create(string key, float width, float height)
	{
		RenderTexture2D renderTexture = Raylib.LoadRenderTexture((int)width, (int)height);
		return Load(key, renderTexture);
	}

	public Texture2D GetTexture(string key) => this[key].Texture;

	protected override void UnloadAsset(RenderTexture2D asset) => Raylib.UnloadRenderTexture(asset);

	protected override bool Download(string key, string outputPath)
	{
		Image image = Raylib.LoadImageFromTexture(GetTexture(key));
		Raylib.ImageFlipVertical(ref image);
		bool success = Raylib.ExportImage(image, outputPath);
		Raylib.UnloadImage(image);
		return success;
	}
}

class SoundAssetManager : LoadedAsset<Sound>
{
	protected override string DefaultAssetPath => "./assets/sound/";

	protected override Sound LoadAsset(string path) => Raylib.LoadSound(path);
	protected override void UnloadAsset(Sound asset) => Raylib.UnloadSound(asset);
}

class FontAssetManager : LoadedAsset<Font>
{
	protected override string DefaultAssetPath => "./assets/font/";

	protected override Font LoadAsset(string path) => Raylib.LoadFont(path);
	protected override void UnloadAsset(Font asset) => Raylib.UnloadFont(asset);
}