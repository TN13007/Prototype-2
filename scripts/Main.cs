using System;
using Godot;

/// <summary>
/// Presents player actions and context-appropriate interactions for the selected NPC.
/// </summary>
public partial class Main : Control
{
    private WorldClock? _worldClock;
    private PlayerState? _playerState;
    private PlayerActionService? _actionService;
    private VBoxContainer? _actionList;
    private NpcProfile? _selectedNpc;
    private NpcState? _selectedNpcState;
    private NpcInteractionService? _npcInteractionService;
    private HBoxContainer? _npcInteractionList;
    private Label? _npcNameLabel;
    private Label? _npcStatusLabel;
    private Button? _npcStateToggleButton;

    public override void _Ready()
    {
        _worldClock = new WorldClock(7, 0);
        _playerState = new PlayerState();
        _actionService = new PlayerActionService(_playerState, _worldClock);
        _actionList = GetNode<VBoxContainer>("%ActionList");

        NpcProfile selectedNpc = new("sample_npc", "NPC mẫu");
        _selectedNpc = selectedNpc;
        _selectedNpcState = new NpcState();

        RelationshipState relationshipState = new("player", selectedNpc.Id);
        NpcKnowledge npcKnowledge = new(selectedNpc.Id);
        NpcMemory npcMemory = new(selectedNpc.Id);
        _npcInteractionService = new NpcInteractionService(
            "player",
            relationshipState,
            npcKnowledge,
            npcMemory
        );
        _npcInteractionList = GetNode<HBoxContainer>("%NpcInteractionList");
        _npcNameLabel = GetNode<Label>("%NpcNameLabel");
        _npcStatusLabel = GetNode<Label>("%NpcStatusLabel");
        _npcStateToggleButton = GetNode<Button>("%NpcStateToggleButton");
        _npcStateToggleButton.Pressed += OnNpcStateTogglePressed;

        UpdateView("Bạn vừa thức dậy. Hôm nay bạn có thể tự chọn việc mình muốn làm.");
    }

    private void OnActionPressed(string actionId)
    {
        PlayerActionService actionService = _actionService
            ?? throw new InvalidOperationException("PlayerActionService has not been initialized.");

        PlayerActionResult result = actionService.TryExecute(actionId);
        UpdateView(result.Message);
    }

    private void OnNpcInteractionPressed(string interactionId)
    {
        NpcProfile npc = _selectedNpc
            ?? throw new InvalidOperationException("The selected NPC has not been initialized.");
        NpcState state = _selectedNpcState
            ?? throw new InvalidOperationException("The selected NPC state has not been initialized.");
        NpcInteractionService interactionService = _npcInteractionService
            ?? throw new InvalidOperationException("NpcInteractionService has not been initialized.");

        NpcInteractionResult result = interactionService.TryExecute(npc, state, interactionId);
        UpdateView(result.Message);
    }

    private void OnNpcStateTogglePressed()
    {
        NpcState state = _selectedNpcState
            ?? throw new InvalidOperationException("The selected NPC state has not been initialized.");

        state.SetBusy(!state.IsBusy);
        UpdateView("Bạn đã đổi trạng thái NPC mẫu để kiểm thử các tương tác theo ngữ cảnh.");
    }

    private void UpdateView(string storyText)
    {
        WorldClock clock = _worldClock
            ?? throw new InvalidOperationException("WorldClock has not been initialized.");
        PlayerState playerState = _playerState
            ?? throw new InvalidOperationException("PlayerState has not been initialized.");
        PlayerActionService actionService = _actionService
            ?? throw new InvalidOperationException("PlayerActionService has not been initialized.");
        VBoxContainer actionList = _actionList
            ?? throw new InvalidOperationException("ActionList has not been initialized.");

        GetNode<Label>("%DayLabel").Text = $"Ngày {clock.DayNumber}";
        GetNode<Label>("%TimeLabel").Text = $"{clock.Hour:00}:{clock.Minute:00}";
        GetNode<Label>("%TrainingLabel").Text = $"Luyện tập: {playerState.Training}";
        GetNode<Label>("%FatigueLabel").Text =
            $"Mệt mỏi: {playerState.Fatigue}/{PlayerState.MaximumFatigue}";
        GetNode<RichTextLabel>("%StoryText").Text = storyText;

        ClearChildren(actionList);
        foreach (PlayerActionDefinition action in actionService.GetAvailableActions())
        {
            Button button = new()
            {
                Text = $"{action.Label} · {action.DurationMinutes} phút"
            };
            button.Pressed += () => OnActionPressed(action.Id);
            actionList.AddChild(button);
        }

        UpdateNpcView();
    }

    private void UpdateNpcView()
    {
        NpcProfile npc = _selectedNpc
            ?? throw new InvalidOperationException("The selected NPC has not been initialized.");
        NpcState state = _selectedNpcState
            ?? throw new InvalidOperationException("The selected NPC state has not been initialized.");
        NpcInteractionService interactionService = _npcInteractionService
            ?? throw new InvalidOperationException("NpcInteractionService has not been initialized.");
        HBoxContainer interactionList = _npcInteractionList
            ?? throw new InvalidOperationException("NpcInteractionList has not been initialized.");
        Label npcNameLabel = _npcNameLabel
            ?? throw new InvalidOperationException("NpcNameLabel has not been initialized.");
        Label npcStatusLabel = _npcStatusLabel
            ?? throw new InvalidOperationException("NpcStatusLabel has not been initialized.");
        Button stateToggleButton = _npcStateToggleButton
            ?? throw new InvalidOperationException("NpcStateToggleButton has not been initialized.");

        npcNameLabel.Text = $"{npc.DisplayName} (đang chọn)";
        npcStatusLabel.Text = state.IsBusy ? "Trạng thái: Đang bận" : "Trạng thái: Rảnh";
        stateToggleButton.Text = state.IsBusy
            ? "Chuyển sang Free (test)"
            : "Chuyển sang Busy (test)";

        ClearChildren(interactionList);
        foreach (NpcInteractionDefinition interaction in interactionService.GetAvailableInteractions(state))
        {
            Button button = new()
            {
                Text = interaction.Label
            };
            button.Pressed += () => OnNpcInteractionPressed(interaction.Id);
            interactionList.AddChild(button);
        }
    }

    private static void ClearChildren(Node parent)
    {
        foreach (Node child in parent.GetChildren())
        {
            parent.RemoveChild(child);
            child.QueueFree();
        }
    }
}
