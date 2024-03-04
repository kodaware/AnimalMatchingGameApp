namespace AnimalMatchingGame
{
    public partial class MainPage : ContentPage
    {
        Button? _lastClicked;
        bool _findingMatch = false;
        int _matchesFound;
        int _tenthsOfSecondsElapsed = 0;

        public MainPage()
        {
            InitializeComponent();
            AnimalButtons.IsVisible = false;

            List<string> animalEmoji = new List<string>()
            {
                "🐶", "🐶", 
                "🐱", "🐱", 
                "🐭", "🐭", 
                "🐹", "🐹", 
                "🐰", "🐰", 
                "🐻", "🐻", 
                "🐼", "🐼", 
                "🐨", "🐨"
            }; 

            foreach (var button in AnimalButtons.Children.OfType<Button>())
            {
                int index = Random.Shared.Next(animalEmoji.Count);  // pick random number between 0 and animalEmoji.Count
                string nextEmoji = animalEmoji[index];              // get the emoji at the index
                button.Text = nextEmoji;                            // set the button text to the emoji
                animalEmoji.RemoveAt(index);                        // remove the emoji from the list
            }
        }

        private bool TimerTick()
        {
            if (!this.IsLoaded) return false;
            _tenthsOfSecondsElapsed++;
            TimeElapsed.Text = (_tenthsOfSecondsElapsed / 10F).ToString("Time Elapsed: 0.0s");
            if (PlayAgainButton.IsVisible)
            {
                _tenthsOfSecondsElapsed = 0;
                return false;
            }
            return true;
        }

        private void PlayAgainButton_Clicked(object sender, EventArgs e)
        {
            AnimalButtons.IsVisible = true;
            PlayAgainButton.IsVisible = false;

            // start game timer
            Dispatcher.StartTimer(TimeSpan.FromSeconds(.1), TimerTick);
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            if (sender is Button buttonClicked)
            {
                if (!string.IsNullOrEmpty(buttonClicked.Text) && (_findingMatch == false))
                {
                    buttonClicked.BackgroundColor = Colors.Red;
                    _lastClicked = buttonClicked;
                    _findingMatch = true;
                }
                else
                {
                    if ((buttonClicked != _lastClicked) &&  (buttonClicked.Text == _lastClicked.Text) && buttonClicked.Text != "")
                    {
                        _matchesFound++;
                        _lastClicked.Text = "";
                        buttonClicked.Text = "";
                    }
                    _lastClicked.BackgroundColor = Colors.LightBlue;
                    buttonClicked.BackgroundColor = Colors.LightBlue;
                    _findingMatch = false;
                }
            }

            if (_matchesFound == 8)
            {
                _matchesFound = 0;
                AnimalButtons.IsVisible = false;
                PlayAgainButton.IsVisible = true;
            }
        }
    }

}
