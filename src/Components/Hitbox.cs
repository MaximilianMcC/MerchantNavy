using System.Numerics;
using Raylib_cs;

class Hitbox : Component
{
	// TODO: Do this some way else
	private Vector2 size = new Vector2(100f);
	public Vector2 Size => size * Transform.WorldScale;

	public Rectangle Rectangle => new Rectangle(Transform.WorldPosition, Size);
	public Vector2 CenterPosition => Transform.WorldPosition + (Size / 2f);

	public bool BeingHoveringOver => PointInside(Raylib.GetMousePosition());

	public bool PointInside(Vector2 point) => Raylib.CheckCollisionPointRec(point, Rectangle);

	public Hitbox() { }
	public Hitbox(Vector2 initialSize) => size = initialSize;

	public static bool ShouldDrawDebug = true;

	public override void Start()
	{
		// if we have a texture renderer on us then use that size
		// TODO: Remove this or add a toggle or something idk
		if (GameObject.TryGetComponent(out TextureRenderer texture))
		{
			size = texture.Size;
		}
	}

	private Color blue = new Color(0, 0, 255, 128);

	public override void DrawDebug()
	{
		if (ShouldDrawDebug == false) return;

		// Draw the hitbox
		Raylib.DrawRectangleRec(Rectangle, blue);

		// Draw the 'origin'
		Graphics.DrawCircle(Transform.WorldPosition, 5f, Color.White);

		// Draw crosses to the centre
		Raylib.DrawLineEx(
			Transform.WorldPosition + (new Vector2(0, 0) * Size),
			Transform.WorldPosition + (new Vector2(1, 1) * Size),
			2f, Color.DarkPurple
		);
		Raylib.DrawLineEx(
			Transform.WorldPosition + (new Vector2(1, 0) * Size),
			Transform.WorldPosition + (new Vector2(0, 1) * Size),
			2f, Color.DarkPurple
		);
		Graphics.DrawCircle(CenterPosition, 5f, Color.DarkPurple);
	}
}