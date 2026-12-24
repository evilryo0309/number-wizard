using Kit;
using UnityEngine;

namespace NumberWizard
{
    /// <summary>Connects the page, the fingers and the speaker to the rules, and the rules to the look.</summary>
    [RequireComponent(typeof(Camera), typeof(AudioListener))]
    public sealed class Game : MonoBehaviour
    {
        private const string MutedKey = "muted";

        [SerializeField] private DialFonts fonts;
        [SerializeField] private Shader paint;

        private readonly Taps<Choice> taps = new Taps<Choice>();
        private Stage stage;
        private Painter painter;
        private DialLook look;
        private Speaker speaker;
        /// <summary>Width and height in screen pixels, and how many of them are one pixel of the page.</summary>
        private Vector3 screen;
        private bool probed;

        private static Vector3 ScreenNow => new Vector3(Screen.width, Screen.height, WebPage.PixelRatio);
        private Field FieldNow => Field.Fit(screen.x / screen.z, screen.y / screen.z);
        private View View => View.Fit(screen.x, screen.y, stage.Layout.Field.Width, stage.Layout.Field.Height, screen.z);

        private void Awake()
        {
            screen = ScreenNow;
            var words = WebPage.Query("lang") == "en" ? Words.En : Words.Zh;
            stage = new Stage(FieldNow, words, WebPage.ReducedMotion)
            {
                Touch = WebPage.FingerFirst,
                Muted = PlayerPrefs.GetInt(MutedKey) == 1,
            };
            painter = new Painter(paint);
            look = new DialLook(painter, fonts);
            speaker = new Speaker(gameObject) { Muted = stage.Muted };
            foreach (var sound in new[] { Chimes.Tap, Chimes.Up, Chimes.Down, Chimes.Won, Chimes.Lost }) speaker.Prepare(sound);
            probed = WebPage.Query("probe") != null;
            WebPage.SleepWhenHidden();
        }

        private void OnDestroy() => painter.Dispose();

        private void Update()
        {
            FollowScreen();
            stage.Advance(Time.unscaledDeltaTime);
            var choice = ReadKeys() ?? ReadPointer();
            if (choice != null && stage.Choose(choice.Value)) speaker.Play(SoundOf(choice.Value));
            if (probed) WebPage.ShareState(stage.Describe(View));
        }

        private void OnPostRender() => painter.Paint(View, () => look.Draw(stage, taps.Down));

        private void FollowScreen()
        {
            var now = ScreenNow;
            if (now == screen) return;
            screen = now;
            stage.Resize(FieldNow);
        }

        private Choice? ReadKeys()
        {
            if (Input.GetKeyDown(KeyCode.M)) ToggleSound();
            if (Input.GetKeyDown(KeyCode.UpArrow)) return Choice.Higher;
            if (Input.GetKeyDown(KeyCode.DownArrow)) return Choice.Lower;
            var space = Input.GetKeyDown(KeyCode.Space) && stage.Step != Step.Asking;
            if (!space && !Input.GetKeyDown(KeyCode.Return)) return null;
            return stage.MainChoice;
        }

        private Choice? ReadPointer()
        {
            var pointer = Pointer.Read();
            View.ToField(pointer.At.x, pointer.At.y, out var x, out var y);
            if (pointer.Began)
            {
                stage.Touch = pointer.Touch;
                if (DialPen.MuteHolds(View, x, y)) ToggleSound();
            }
            return taps.Follow(pointer.Began, pointer.Held, x, y, stage.Buttons);
        }

        private Sound SoundOf(Choice choice)
        {
            if (stage.Step == Step.Found) return Chimes.Won;
            if (stage.Step == Step.Stuck) return Chimes.Lost;
            return choice == Choice.Higher ? Chimes.Up : choice == Choice.Lower ? Chimes.Down : Chimes.Tap;
        }

        private void ToggleSound()
        {
            stage.Muted = speaker.Muted = !speaker.Muted;
            PlayerPrefs.SetInt(MutedKey, stage.Muted ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}
