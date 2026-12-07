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
	private float automaticRotationSpeed = 180f;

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