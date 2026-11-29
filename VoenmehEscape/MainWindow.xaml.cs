using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using VoenmehEscape.Bonuses;
using VoenmehEscape.Core;
using VoenmehEscape.Managers;

namespace VoenmehEscape
{
    public partial class MainWindow : Window
    {
        private GameEngine engine;
        private GameInputManager inputManager;
        private DateTime lastFrameTime;
        private GameState lastState = GameState.Menu;

        public MainWindow()
        {
            InitializeComponent();
            LoadMenuBackground();  
            CompositionTarget.Rendering += GameLoop;
            lastFrameTime = DateTime.Now;
            inputManager = new GameInputManager();
            engine = new GameEngine(GameCanvas);
            engine.Input = inputManager;
            ShowScreen("MainMenu");
        }

        private void LoadMenuBackground()
        {
            string path = System.IO.Path.Combine(
                System.IO.Directory.GetCurrentDirectory(),
                "Assets", "Sprites", "UI", "menu_bg.png");
            if (System.IO.File.Exists(path))
            {
                try
                {
                    var bmp = new System.Windows.Media.Imaging.BitmapImage();
                    bmp.BeginInit();
                    bmp.UriSource = new System.Uri(path, System.UriKind.Absolute);
                    bmp.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                    bmp.EndInit();
                    bmp.Freeze();
                    MenuBg.Source = bmp;
                }
                catch { /* fallback: тёмный фон */ }
            }
        }

        private void GameLoop(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            float deltaTime = (float)(now - lastFrameTime).TotalSeconds;
            lastFrameTime = now;
            if (deltaTime > 0.05f) deltaTime = 0.05f;

            if (engine.CurrentState != lastState)
            {
                HandleStateChange(engine.CurrentState);
                lastState = engine.CurrentState;
            }

            if (engine.CurrentState == GameState.Playing)
            {
                engine.Update(deltaTime);
                engine.Draw();
                UpdateHUD();
            }

            inputManager.ClearTriggers();
        }

        private void HandleStateChange(GameState state)
        {
            switch (state)
            {
                case GameState.Playing: ShowScreen("GameCanvas"); break;
                case GameState.Paused: PauseMenu.Visibility = Visibility.Visible; break;
                case GameState.GameOver:
                    GameOverScoreText.Text = "Очки: " + engine.Player.Score;
                    ShowScreen("GameOverMenu"); break;
                case GameState.Victory:
                    VictoryScoreText.Text = engine.Player.PagesCollected >= 10
                        ? "КУРСОВАЯ СДАНА! Бонус +5000\nОчки: " + engine.Player.Score
                        : "Очки: " + engine.Player.Score;
                    ShowScreen("VictoryMenu"); break;
            }
        }

        private void ShowScreen(string name)
        {
            MainMenu.Visibility = Visibility.Collapsed;
            PauseMenu.Visibility = Visibility.Collapsed;
            GameOverMenu.Visibility = Visibility.Collapsed;
            VictoryMenu.Visibility = Visibility.Collapsed;
            RecordsMenu.Visibility = Visibility.Collapsed;
            HelpMenu.Visibility = Visibility.Collapsed;
            AboutMenu.Visibility = Visibility.Collapsed;
            HUDPanel.Visibility = Visibility.Collapsed;
            GameCanvas.Visibility = Visibility.Collapsed;

            switch (name)
            {
                case "MainMenu": MainMenu.Visibility = Visibility.Visible; break;
                case "GameCanvas": GameCanvas.Visibility = Visibility.Visible; HUDPanel.Visibility = Visibility.Visible; break;
                case "GameOverMenu": GameCanvas.Visibility = Visibility.Visible; HUDPanel.Visibility = Visibility.Visible; GameOverMenu.Visibility = Visibility.Visible; break;
                case "VictoryMenu": GameCanvas.Visibility = Visibility.Visible; HUDPanel.Visibility = Visibility.Visible; VictoryMenu.Visibility = Visibility.Visible; break;
                case "RecordsMenu": RecordsMenu.Visibility = Visibility.Visible; break;
                case "HelpMenu": HelpMenu.Visibility = Visibility.Visible; break;
                case "AboutMenu": AboutMenu.Visibility = Visibility.Visible; break;
            }
        }

        private void UpdateHUD()
        {
            if (engine.Player == null) return;
            var p = engine.Player;
            HpText.Text = "HP: " + new string('♥', p.HP);
            AmmoText.Text = "Патроны: " + p.CurrentAmmo;
            ScoreText.Text = "Очки: " + p.Score;
            PagesText.Text = "Страницы: " + p.PagesCollected + "/10";
            LevelText.Text = "Уровень: " + engine.CurrentLevelNumber + "/3";
            EffectsText.Text = GetEffectsString();
            if (engine.IsInfiniteMode)
                DistanceText.Text = "Дистанция: " + (int)engine.InfiniteDistance + " м";
            else
                DistanceText.Text = "";
        }

        private string GetEffectsString()
        {
            if (engine.Player == null) return "";
            var p = engine.Player;
            string s = "";
            if (p.HasEffect(BonusType.Coffee)) s += "☕ ";
            if (p.HasEffect(BonusType.Energy)) s += "⚡ ";
            if (p.HasEffect(BonusType.Shield)) s += "🛡 ";
            return s.Trim();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            inputManager.SetKeyPressed(e.Key, true);
            if (e.Key == Key.Escape && engine.CurrentState == GameState.Playing)
            {
                engine.Pause();
                PauseMenu.Visibility = Visibility.Visible;
            }
            else if (e.Key == Key.Escape && engine.CurrentState == GameState.Paused)
            {
                engine.Resume();
                PauseMenu.Visibility = Visibility.Collapsed;
            }
        }

        private void Window_KeyUp(object sender, KeyEventArgs e) => inputManager.SetKeyPressed(e.Key, false);
        private void Window_MouseDown(object sender, MouseButtonEventArgs e) => inputManager.SetMousePressed(true);
        private void Window_MouseUp(object sender, MouseButtonEventArgs e) => inputManager.SetMousePressed(false);

        private void NewGame_Click(object sender, RoutedEventArgs e)
        {
            engine.StartNewGame();
            lastState = GameState.Playing;
            ShowScreen("GameCanvas");
        }

        private void Resume_Click(object sender, RoutedEventArgs e)
        {
            engine.Resume();
            PauseMenu.Visibility = Visibility.Collapsed;
        }

        private void Restart_Click(object sender, RoutedEventArgs e) => NewGame_Click(sender, e);

        private void MainMenu_Click(object sender, RoutedEventArgs e)
        {
            engine.GoToMainMenu();
            lastState = GameState.Menu;
            ShowScreen("MainMenu");
        }

        private void SaveRecord_Click(object sender, RoutedEventArgs e)
        {
            string name = (sender == null) ? "Александр" :
                (VictoryMenu.Visibility == Visibility.Visible ? VictoryNameInput.Text : NameInput.Text);
            if (string.IsNullOrWhiteSpace(name)) name = "Александр";
            engine.SaveRecord(name);
            MainMenu_Click(sender, e);
        }
        private void Infinite_Click(object sender, RoutedEventArgs e)
        {
            engine.StartInfiniteMode();
            lastState = GameState.Playing;
            ShowScreen("GameCanvas");
        }



        private void Records_Click(object sender, RoutedEventArgs e)
        {
            RecordsList.Children.Clear();
            var top = engine.GetTopRecords();
            if (top.Count == 0)
                RecordsList.Children.Add(new TextBlock
                {
                    Text = "Пока нет рекордов",
                    Foreground = System.Windows.Media.Brushes.Gray,
                    FontSize = 18,
                    FontFamily = new FontFamily("Courier New")
                });
            for (int i = 0; i < top.Count; i++)
                RecordsList.Children.Add(new TextBlock
                {
                    Text = (i + 1) + ".  " + top[i].PlayerName + "  —  " + top[i].Score + "  (ур. " + top[i].Level + ")",
                    Foreground = System.Windows.Media.Brushes.White,
                    FontSize = 20,
                    FontFamily = new FontFamily("Courier New"),
                    Margin = new Thickness(0, 4, 0, 4)
                });
            ShowScreen("RecordsMenu");
        }
        private void Mute_Click(object sender, RoutedEventArgs e)
        {
            Managers.AudioManager.ToggleMute();
            MuteButton.Content = Managers.AudioManager.Muted ? "Звук: ВЫКЛ" : "Звук: ВКЛ";
        }
        private void Help_Click(object sender, RoutedEventArgs e) => ShowScreen("HelpMenu");
        private void About_Click(object sender, RoutedEventArgs e) => ShowScreen("AboutMenu");
        private void Exit_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();
    }
}