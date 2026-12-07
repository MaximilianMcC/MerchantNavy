using System.Numerics;
using Raylib_cs;

class Envelope : Component
{	
	private PickUpable dragStatus;

	public override void Start()
	{
		dragStatus = GetComponent<PickUpable>();
	}

	public override void Update()
	{
		// Check for if we're selected/being dragged and press E
		if (!(dragStatus.CurrentlyBeingDragged && Raylib.IsKeyPressed(KeyboardKey.E))) return;

		// Play the opening sound effect
		Raylib.PlaySound(Assets.Sounds["paper1"]);

		// Get our centre position so we can spawn the paper there too
		Vector2 spawnPosition = Transform.Position;

		// Spawn a letter
		GameObject paper = new GameObject("paper")
			.AddComponent(new PickUpable(), out PickUpable paperDragging)
			.AddComponent(new TextureRenderer("paper1"))
			.AddComponent(new Hitbox())
			.AddComponent(new Paper());
		paper.Transform.Position = spawnPosition;
		dragStatus.TransferTo(paperDragging);
		SceneManager.Add(paper);

		// Remove ourself (since we've been opened)
		GameObject.Delete();
	}
}