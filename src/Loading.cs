using Godot;
using System;
using System.Threading.Tasks;

namespace FarmStory.src
{
    public partial class Loading : Control
    {
        private Label _label => GetNode<Label>("Label");
        private ProgressBar _progressBar;

        public override void _Ready()
        {
            _progressBar = GetNode<ProgressBar>("ProgressBar");

            _ = LoadNextSceneAsync();
        }

        private async Task LoadNextSceneAsync()
        {
            _progressBar.Value = 0;

            string nextScene = GameManager.Instance.NextScenePath;

            if (string.IsNullOrEmpty(nextScene))
            {
                GD.PrintErr("NextScenePath 未设置");
                await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                GetTree().ChangeSceneToFile("res://scenes/MainMenu.tscn");
                return;
            }

            // 异步请求
            ResourceLoader.LoadThreadedRequest(nextScene);
            var progressArray = new Godot.Collections.Array();
            1
            while (true)
            {
                var status = ResourceLoader.LoadThreadedGetStatus(nextScene, progressArray);
                float progress = 0f;
                if (progressArray.Count > 0)
                    progress = (float)progressArray[0];

                _progressBar.Value = progress * 100;
                _label.Text = $"加载中... {Mathf.RoundToInt(progress * 100)}%";
                if (status == ResourceLoader.ThreadLoadStatus.Loaded)
                    break;

                await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            }

            using var scene = ResourceLoader.LoadThreadedGet(nextScene) as PackedScene;
            if (scene != null)
            {
                GetTree().ChangeSceneToPacked(scene);
            }
            else
            {
                GD.PrintErr("场景加载失败: " + nextScene);
                GetTree().ChangeSceneToFile("res://scenes/MainMenu.tscn");
            }
        }
    }
}