using System.Numerics;
using Raylib_cs;

class Draggable : Component
{
	private Hitbox hitbox;

	public override void Start()
	{
		hitbox = GameObject.GetComponent<Hitbox>();
	}

	public bool CanBeDragged { get; set; } = true;

	public bool CurrentlyBeingDragged { get; private set; } = false;
	public bool WasJustBeingDragged { get; private set; } = false;

	public bool JustStartedDragging { get; private set; } = false;
	public bool JustEndedDragging { get; private set; } = false;

	public Vector2 AnchorPoint { get; set; }
	public Vector2 DirectionFromAnchor => Vector2.Normalize(Raylib.GetMousePosition() - AnchorPoint);
	public float DistanceFromAnchor => Vector2.Distance(Raylib.GetMousePosition(), AnchorPoint);

	// TODO: Add keyboard support
	public MouseButton Button { get; set; } = MouseButton.Left;

	public override void Update()
	{
		if (JustEndedDragging) WasJustBeingDragged = true;

		// Reset the frame bools
		// TODO: Make an actual frame bool class
		JustStartedDragging = false;
		JustEndedDragging = false;
		WasJustBeingDragged = false;

		if (CanBeDragged == false) return;

		// Check for if we're stopping a drag
		if (CurrentlyBeingDragged && Raylib.IsMouseButtonReleased(Button))
		{
			CurrentlyBeingDragged = false;
			JustEndedDragging = true;

			AnchorPoint = Vector2.Zero;
			return;
		}

		// Check for if we're starting a new drag
		if (Raylib.IsMouseButtonPressed(Button) && hitbox.BeingHoveringOver)
		{
			CurrentlyBeingDragged = true;
			JustStartedDragging = true;

			AnchorPoint = Raylib.GetMousePosition();
			return;
		}
	}

	public override void DrawDebug()
	{
		if (CurrentlyBeingDragged)
		{
			Graphics.DrawCircle(AnchorPoint, 10f, Color.Red);
			Raylib.DrawLineEx(AnchorPoint, Raylib.GetMousePosition(), 2f, Color.Yellow);
		}
	}
}