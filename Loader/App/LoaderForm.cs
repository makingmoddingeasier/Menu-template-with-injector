using FMenuTemplate.Initialization;

namespace FMenuLoader;

internal sealed class InjectorForm : Form
{
    private readonly ComboBox targets = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox payload = new();
    private readonly Label status = new(), detail = new();
    private readonly Button inject = new DarkButton(), unload = new DarkButton();
    private readonly List<Control> inputs = new();
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 1000 };
    private readonly CancellationTokenSource lifetime = new();
    private bool busy;
    private int blockedPid;
    internal InjectorForm()
    {
        Text = "F Injector"; ClientSize = new Size(620, 374);
        FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false; ShowIcon = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(22, 22, 24); ForeColor = Color.Gainsboro; Font = new Font("Segoe UI", 10);
        AddLabel("F Injector", 24, 19, 572, 34, 20, true);
        AddLabel("Load F into the running game. Nothing is installed in its folder.", 25, 59, 570, 25, 10);
        AddLabel("Running game", 25, 99, 570, 22, 9);
        targets.SetBounds(25, 126, 470, 27); targets.BackColor = Color.FromArgb(35, 35, 38); targets.ForeColor = Color.WhiteSmoke; Controls.Add(targets);
        var refresh = Button("Refresh", 506, 124, 89, 31); refresh.Click += (_, _) => RefreshTargets();
        AddLabel("F.dll", 25, 167, 570, 22, 9);
        payload.SetBounds(25, 193, 470, 27); payload.Text = Path.Combine(AppContext.BaseDirectory, "Payload", "F.dll");
        payload.BackColor = Color.FromArgb(35, 35, 38); payload.ForeColor = Color.WhiteSmoke; payload.BorderStyle = BorderStyle.FixedSingle; Controls.Add(payload);
        var browse = Button("Browse", 506, 191, 89, 31);
        browse.Click += (_, _) => { using var dialog = new OpenFileDialog { Filter = "F menu DLL|F.dll", FileName = payload.Text }; if (dialog.ShowDialog(this) == DialogResult.OK) payload.Text = dialog.FileName; RefreshStatus(); };
        inputs.AddRange(new Control[] { targets, payload, browse, refresh });
        status.SetBounds(25, 239, 570, 24); status.Font = new Font(Font, FontStyle.Bold); Controls.Add(status);
        detail.SetBounds(25, 271, 570, 41); detail.ForeColor = Color.Silver; Controls.Add(detail);
        Setup(inject, "Inject F", 25, 326, 279, 34); Setup(unload, "Unload", 316, 326, 279, 34);
        inject.Click += async (_, _) => await Run(false);
        unload.Click += async (_, _) => await Run(true);
        targets.SelectedIndexChanged += (_, _) => RefreshStatus();
        timer.Tick += (_, _) => RefreshTargets(); timer.Start(); RefreshTargets();
    }
    private void AddLabel(string text, int x, int y, int width, int height, int size, bool bold = false)
        => Controls.Add(new Label { Text = text, Bounds = new Rectangle(x, y, width, height), Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular) });
    private Button Button(string text, int x, int y, int width, int height) { var button = new DarkButton(); Setup(button, text, x, y, width, height); return button; }
    private void Setup(Button button, string text, int x, int y, int width, int height)
    {
        button.Text = text; button.SetBounds(x, y, width, height); button.ForeColor = Color.Gainsboro;
        button.FlatStyle = FlatStyle.Flat; Controls.Add(button);
    }
    private void RefreshTargets()
    {
        if (busy || IsDisposed) return;
        int selected = (targets.SelectedItem as GameTarget)?.Pid ?? 0;
        var available = LoaderActions.Targets();
        if (available.Count != targets.Items.Count || available.Any(item => !targets.Items.Cast<GameTarget>().Any(old => old.Pid == item.Pid && old.Started == item.Started)))
        {
            targets.Items.Clear(); targets.Items.AddRange(available.ToArray());
            if (available.Count > 0) targets.SelectedIndex = Math.Max(0, available.FindIndex(item => item.Pid == selected));
        }
        RefreshStatus();
    }
    private void RefreshStatus()
    {
        if (busy || IsDisposed) return;
        var target = targets.SelectedItem as GameTarget;
        var state = target == null ? null : LoaderActions.Status(target);
        bool loaded = state?.State == "Loaded";
        bool blocked = target != null && target.Pid == blockedPid;
        status.Text = target == null ? "Start Gorilla Tag, then refresh" : blocked ? "Restart the game before retrying" : loaded ? "F is loaded" : state?.State == "Error" ? "F reported an error" : "Game ready";
        detail.Text = blocked ? "The previous action timed out; its outcome was not confirmed." : loaded || state?.State == "Error" ? state!.Message : "Uses Mono and BepInEx already running in the game. No bridge or installer is used.";
        status.ForeColor = loaded ? Color.FromArgb(128, 219, 171) : Color.Gainsboro;
        inject.Enabled = target != null && !blocked && File.Exists(payload.Text);
        inject.Text = loaded ? "Reload F" : "Inject F";
        unload.Enabled = target != null && !blocked && loaded;
    }
    private async Task Run(bool unloading)
    {
        if (targets.SelectedItem is not GameTarget target) return;
        try
        {
            if (!LoaderActions.IsF(payload.Text)) throw new IOException("Select the new F.dll that includes the RuntimeEntry entry point.");
            var bytes = File.ReadAllBytes(payload.Text);
            bool reload = !unloading && LoaderActions.Status(target)?.State == "Loaded";
            busy = true; inject.Enabled = unload.Enabled = false;
            foreach (var input in inputs) input.Enabled = false;
            status.Text = unloading ? "Unloading F..." : reload ? "Reloading F..." : "Injecting F...";
            if (unloading || reload)
            {
                long started = DateTime.UtcNow.Ticks;
                await Task.Run(() => LoaderActions.Invoke(target, bytes, "Unload"));
                await LoaderActions.WaitFor(target, "Unloaded", started, lifetime.Token);
            }
            if (!unloading)
            {
                long started = DateTime.UtcNow.Ticks;
                await Task.Run(() => LoaderActions.Invoke(target, bytes, "Load"));
                await LoaderActions.WaitFor(target, "Loaded", started, lifetime.Token);
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception exception)
        {
            if (exception is TimeoutException) blockedPid = target.Pid;
            if (!IsDisposed) MessageBox.Show(this, exception.GetBaseException().Message, "F Injector", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            busy = false;
            if (!IsDisposed) { foreach (var input in inputs) input.Enabled = true; RefreshTargets(); }
        }
    }
    protected override void OnFormClosed(FormClosedEventArgs e) { lifetime.Cancel(); timer.Dispose(); lifetime.Dispose(); base.OnFormClosed(e); }
}