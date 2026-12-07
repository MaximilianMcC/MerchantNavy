using System.Numerics;
using Raylib_cs;

class RotaryDial : Component
{
	public Telephone Telephone => GetComponent<Telephone>();
	public Hitbox Hitbox => GetComponent<Hitbox>();
	public Draggable Dragger => GetComponent<Draggable>();

	public string Number { get; private set; }
	public float Rotation { get; private set; } = 0f;

	//? this comes from that one website (circle2.png)
	private float degreesPerNumber = 13.33f * 2;
	private float selectedNumber;

	// public float RotationSensitivity = 0.5f;
	public float RotationSensitivity = 1f;
	private float automaticRotationSpeed = 200f;

	private float lastMouseDegrees;

	public override void Update()
	{
		// Let us move the thingy
		ManuallyRotate();

		// 'spring' back
		AutomaticallyRotate(0f);
	}

	private void ManuallyRotate()
	{
		if (Dragger.JustStartedDragging)
		{
			lastMouseDegrees = GetDegreesAroundCircle(Dragger.AnchorPoint);
		}

		if (Dragger.CurrentlyBeingDragged)
		{
			// Rotate x degrees around the circle
			float currentDegrees = GetDegreesAroundCircle(Raylib.GetMousePosition());
			float difference = MathF.IEEERemainder(currentDegrees - lastMouseDegrees, 360f);
			Rotation -= difference * RotationSensitivity;

			lastMouseDegrees = currentDegrees;
		}

		// Figure out which number we've inputted
		if (Dragger.JustEndedDragging)
		{
			// Invalid input (didn't go far enough)
			// TODO: Get this number dynamically
			if (Rotation < 93) return;

			const float submitRotation = 330;
			Number += GetCurrentNumber(submitRotation).ToString();
		}

		// Don't let us go negative (clockwise rotation only)
		if (Rotation < 0) Rotation = 0f;

		// Also don't let us go beyond the like end thingy
		if (Rotation > 330f) Rotation = 330f;
	}

	// TODO: Make this speed up and not constant speed? (check if they do that)
	private void AutomaticallyRotate(float targetDegrees)
	{
		// Only move if we're not being touched
		if (Dragger.CurrentlyBeingDragged) return;

		// Don't bother if we're already there
		if (Rotation == targetDegrees) return;

		float movement = automaticRotationSpeed * Raylib.GetFrameTime();
		Rotation -= movement;
		if (Rotation < targetDegrees) Rotation = targetDegrees;
	}

	private float GetDegreesAroundCircle(Vector2 position)
	{
		Vector2 direction = position - Hitbox.CenterPosition;
		return (MathF.Atan2(direction.X, direction.Y) * Raylib.RAD2DEG) % 360;
	}

	private float GetCurrentNumber(float onDegrees)
	{
		// Loop over all numbers
		//? 1 and 10 is a hack (fix the maths please)
		for (int i = 1; i <= 10; i++)
		{
			// Get the range at which the number appears
			float min = i * degreesPerNumber - 45 + Rotation;
			float max = min + degreesPerNumber;

			// Check for if the submission
			// thingy is within that range
			//? `- 1` is a hack (fix the maths please)
			if (onDegrees >= min && onDegrees <= max) return i - 1;
		}
		
		// this shouldn't ever be called
		return -1f;
	}

	public static void GenerateDialTextureTemplate(string textureKeyName, int size = 512)
	{
		// Make the render texture to draw to
		RenderTexture2D renderTexture = Assets.RenderTextures.Create(textureKeyName, size);

		float radius = size / 2f;
		Vector2 center = new Vector2(size / 2f);

		// TODO: Make a RotarySettings struct with this info
		bool nzStyle = true;
		float degreesPerNumber = 24f;
		// float numberSize = radius * 0.10f; //? 10%
		float numberSize = 35f;
		float bottomNumbersPadding = 10f;
		bool showNumbers = true;

		Raylib.BeginTextureMode(renderTexture);
		Raylib.ClearBackground(Color.Blank);
		{
			// Back face thingy
			Graphics.DrawCircle(center, radius, Color.White);

			// Loop over every number
			for (int i = 0; i <= 9; i++)
			{
				float degrees = i * -degreesPerNumber;
				float radians = degrees * Raylib.DEG2RAD;

				Vector2 direction = new Vector2(
					MathF.Sin(radians),
					MathF.Cos(radians)
				);

				// Draw a little tick from the centre as to where it should be
				Raylib.DrawLineV(
					center,
					center + direction * radius,
					Color.Black
				);

				// Draw circles showing what will be visible when the spiny thing is over them
				{
					// Background to get rid of the line thing
					Graphics.DrawCircle(
						center + direction * (radius - numberSize - bottomNumbersPadding),
						numberSize,
						Color.White
					);	

					// Outline
					Graphics.DrawCircleOutline(
						center + direction * (radius - numberSize - bottomNumbersPadding),
						numberSize,
						Color.Black
					);	
				}

				// Draw numbers
				if (showNumbers)
				{
					int number = 0;
					if (nzStyle)
					{
						// zero to nine
						number = i;
					}
					else
					{
						// zero then nine to one
						if (i != 0) number = 10 - i;
					}

					Graphics.DrawText(number.ToString(),
						center + direction * (radius - numberSize - bottomNumbersPadding) - numberSize * new Vector2(0.2f, 0.5f),
						numberSize,
						Color.Black
					);
				}
				else
				{
					// Little centred circle instead
					Graphics.DrawCircle(
						center + direction * (radius - numberSize - bottomNumbersPadding),
						5f,
						Color.Black
					);
				}
			}
		}
		Raylib.EndTextureMode();
	}

	public override void Draw()
	{
		// Graphics.DrawTexture(Assets.Textures["circle2"], Hitbox.CenterPosition + Hitbox.Size / 2f, Hitbox.Size, Rotation);
		// Graphics.DrawTexture(Assets.Textures["circle-top"], Hitbox.CenterPosition - Hitbox.Size / 2f, Hitbox.Size);

		Graphics.DrawTexture(Assets.Textures["circle2"], Hitbox.CenterPosition + Hitbox.Size / 2f, Hitbox.Size, Rotation);
		// Graphics.DrawTexture(Assets.Textures["circle-top"], Hitbox.CenterPosition - Hitbox.Size / 2f, Hitbox.Size);
		Graphics.DrawTexture(Assets.Textures["circle-top-top"], Hitbox.CenterPosition - Hitbox.Size / 2f, Hitbox.Size);
	}

	public override void DrawDebug()
	{
		Graphics.DrawText($"{Rotation:f0}", Transform.WorldPosition + new Vector2(-60));
		Graphics.DrawText($"No: {Number}", Transform.WorldPosition + new Vector2(0, 300));
	}
}