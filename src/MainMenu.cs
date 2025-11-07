using Godot;

namespace FarmStory.src
{
    public partial class MainMenu : Node2D
    {
        public override void _Ready()
        {
            GD.Print("Main Menu is ready.");

        }

        public void OnPlayTextureButtonPressed()
        {
            GD.Print("Play button pressed. Starting the game...");
            GameManager.Instance.NextScenePath = "res://scenes/GameMain.tscn";
            GetTree().ChangeSceneToFile("res://scenes/Loading.tscn");   
        }
    }
}