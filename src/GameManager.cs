using Godot;

namespace FarmStory.src
{
    public partial class GameManager : Node
    {
        public static GameManager Instance { get; private set; }

        public string NextScenePath { get; set; }

        public override void _EnterTree()
        {
            Instance = this;
        }

        public override void _ExitTree()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}