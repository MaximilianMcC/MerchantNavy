using Raylib_cs;

class Test : Component
{
	private Localization localization;
	private float money = 0f;

	public override void Start()
	{
		localization = LocalizationManager.GetLocalizationFromLanguageCode("en");
		// Console.WriteLine(localization["location"]);
		// Console.WriteLine(localization["money"]);
		// Console.WriteLine(localization["documents.introduction"]);
		// Console.WriteLine(localization["Test"]);

		// TODO: Test dynamic things

		// Terminal.RunCommand("window");

		// for (int i = 101 - 1; i >= 0 ; i--)
		// {
		// 	Console.WriteLine(TextUtils.NumberToWords(i));
		// }

		RotaryDial.GenerateDialTextureTemplate("HI TEST 123");
		Assets.RenderTextures.DownloadAsFile("HI TEST 123", "./assets/cached/dial.png");
	}

	public override void Update()
	{
		if (Raylib.IsKeyPressed(KeyboardKey.Up) || Terminal.CommandRan("money"))
		{
			money += 10f;
			localization.SetDynamicString("money", money, true, 2);
		}

		if (Raylib.IsKeyPressed(KeyboardKey.D))
		{
			RotaryDial.GenerateDialTextureTemplate("HI TEST 123");
			Assets.RenderTextures.DownloadAsFile("HI TEST 123", "./assets/cached/dial.png");
		}
	}

	public override void DrawUi()
	{
		Raylib.DrawText(localization["moneyCount"], 10, 10, 30, Color.White);
	}
}