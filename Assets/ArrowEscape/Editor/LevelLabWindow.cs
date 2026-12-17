using System;
using System.IO;
using ArrowEscape.Core;
using ArrowEscape.Game;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace ArrowEscape.Editor
{
    /// <summary>Generates a level from a seed, shows its solution and scores, then exports it or plays it.</summary>
    public sealed class LevelLabWindow : EditorWindow
    {
        [SerializeField] private string _levelJson = "";

        private LongField _seed;
        private EnumField _difficulty;
        private HelpBox _message;
        private Label _report;
        private Label _badge;
        private ProgressBar _structure;
        private ProgressBar _pressure;
        private SliderInt _step;
        private Label _stepText;
        private VisualElement _results;
        private BoardPreview _preview;
        private Level _level;
        private Solution _solution;

        [MenuItem("Tools/Arrow Escape/Level Lab")]
        public static void Open()
        {
            LevelLabWindow window = GetWindow<LevelLabWindow>("Level Lab");
            window.minSize = new Vector2(640, 480);
        }

        private void CreateGUI()
        {
            rootVisualElement.style.flexDirection = FlexDirection.Row;
            var panel = new ScrollView { style = { width = 270, flexShrink = 0, paddingLeft = 10, paddingRight = 10, paddingTop = 10 } };
            _preview = new BoardPreview();
            rootVisualElement.Add(panel);
            rootVisualElement.Add(_preview);

            _seed = new LongField("Seed") { value = 1 };
            _difficulty = new EnumField("Target difficulty", DifficultyLabel.Normal);
            panel.Add(_seed);
            panel.Add(_difficulty);
            panel.Add(Row(MakeButton("Generate", Generate), MakeButton("Random Seed", GenerateRandom)));
            panel.Add(MakeButton("Open JSON...", OpenJson));
            _message = new HelpBox("", HelpBoxMessageType.Error);
            panel.Add(_message);

            _results = new VisualElement { style = { marginTop = 12 } };
            panel.Add(_results);
            _badge = new Label { style = { unityFontStyleAndWeight = FontStyle.Bold, fontSize = 15, marginBottom = 4 } };
            _structure = new ProgressBar { highValue = 100 };
            _pressure = new ProgressBar { highValue = 100 };
            _report = new Label { style = { marginTop = 6, marginBottom = 12, whiteSpace = WhiteSpace.Normal } };
            _step = new SliderInt("Solution Step") { showInputField = true };
            _step.RegisterValueChangedCallback(change => ShowStep(change.newValue));
            _stepText = new Label { style = { marginBottom = 12, whiteSpace = WhiteSpace.Normal } };
            _results.Add(_badge);
            _results.Add(_structure);
            _results.Add(_pressure);
            _results.Add(_report);
            _results.Add(_step);
            _results.Add(_stepText);
            _results.Add(MakeButton("Export JSON...", ExportJson));
            _results.Add(MakeButton("Play This Level", Play));

            // The level survives a script reload, which rebuilds the window.
            if (_levelJson.Length > 0)
            {
                Show(LevelJson.Read(_levelJson));
            }
            else
            {
                Generate();
            }
        }

        private void Generate()
        {
            _seed.value = Math.Max(0, Math.Min(uint.MaxValue, _seed.value));
            try
            {
                var target = (DifficultyLabel)_difficulty.value;
                Show(LevelGenerator.Generate(GeneratorConfig.For((uint)_seed.value, target)).Level);
            }
            catch (GenerationFailedException error)
            {
                ShowError(error.Message);
            }
        }

        private void GenerateRandom()
        {
            _seed.value = UnityEngine.Random.Range(1, int.MaxValue);
            Generate();
        }

        private void OpenJson()
        {
            string path = EditorUtility.OpenFilePanel("Open level", "Assets/ArrowEscape/Resources/Campaign", "json");
            if (path.Length == 0)
            {
                return;
            }
            try
            {
                Show(LevelJson.Read(File.ReadAllText(path)));
            }
            catch (LevelFormatException error)
            {
                ShowError(error.Message);
            }
        }

        private void ExportJson()
        {
            string path = EditorUtility.SaveFilePanel("Export level", "", "level-" + _level.Seed, "json");
            if (path.Length == 0)
            {
                return;
            }
            File.WriteAllText(path, LevelJson.Write(_level));
            AssetDatabase.Refresh();
        }

        private void Play()
        {
            try
            {
                LevelLabPlayMode.Play(_level);
            }
            catch (InvalidOperationException error)
            {
                ShowError(error.Message);
            }
        }

        private void Show(Level level)
        {
            Solution solution = LevelSolver.Solve(level);
            if (!solution.IsSolvable)
            {
                ShowError("This level has no solution. Stuck arrows: " + string.Join(", ", solution.Stuck));
                return;
            }
            _level = level;
            _solution = solution;
            _levelJson = LevelJson.Write(level);
            _message.style.display = DisplayStyle.None;
            _results.style.display = DisplayStyle.Flex;

            DifficultyReport report = DifficultyAnalyzer.Analyze(level, solution);
            _badge.text = ObjectNames.NicifyVariableName(report.Label.ToString());
            _structure.value = report.StructuralScore;
            _structure.title = "Structural score " + report.StructuralScore;
            _pressure.value = report.TimePressure;
            _pressure.title = "Time pressure " + report.TimePressure;
            _report.text = level.Id + ", " + level.Width + " x " + level.Height + " cells\n"
                + report.ArrowCount + " arrows, blocking depth " + report.Depth + "\n"
                + "Openness " + report.OpennessPermille / 10 + "%, bends " + report.BendPermille / 10 + "%\n"
                + level.TimeLimitSeconds + " s, " + report.MsPerStep / 1000f + " s per step";

            _step.highValue = solution.Steps.Count;
            _step.SetValueWithoutNotify(0);
            ShowStep(0);
        }

        /// <summary>Step k shows the board after k releases, with the next arrow highlighted.</summary>
        private void ShowStep(int step)
        {
            var board = new Board(_level);
            for (int i = 0; i < step; i++)
            {
                board.Release(_solution.Steps[i]);
            }
            bool done = step == _solution.Steps.Count;
            int next = done ? GameSession.NoArrow : _solution.Steps[step];
            _stepText.text = done ? "Board cleared." : "Next: arrow " + next + ", exits " + _level.Arrows[next].Exit + ".";
            _preview.Show(board, next);
        }

        private void ShowError(string text)
        {
            _message.text = text;
            _message.style.display = DisplayStyle.Flex;
            _results.style.display = _level == null ? DisplayStyle.None : DisplayStyle.Flex;
        }

        private static Button MakeButton(string text, Action action) =>
            new Button(action) { text = text, style = { flexGrow = 1, height = 24 } };

        private static VisualElement Row(params VisualElement[] children)
        {
            var row = new VisualElement { style = { flexDirection = FlexDirection.Row } };
            foreach (VisualElement child in children)
            {
                row.Add(child);
            }
            return row;
        }
    }
}
