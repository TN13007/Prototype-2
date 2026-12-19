using System.Collections.Generic;

/// <summary>
/// Contains the small set of NPC interactions supported by the current vertical slice.
/// </summary>
public static class NpcInteractionCatalog
{
    private static readonly IReadOnlyList<NpcInteractionDefinition> _interactions =
        System.Array.AsReadOnly(
            new[]
            {
                new NpcInteractionDefinition(
                    "greet",
                    "Chào hỏi",
                    true,
                    false,
                    "Bạn chào {npc}, nhưng họ đang bận nên chỉ đáp lại ngắn gọn.",
                    "Bạn chào {npc}. Họ vui vẻ đáp lại và sẵn sàng trò chuyện.",
                    "Bạn chào {npc}. Họ đáp lại và nhắc rằng mình đã hứa sẽ giúp bạn."
                ),
                new NpcInteractionDefinition(
                    "talk",
                    "Trò chuyện",
                    false,
                    false,
                    "Bạn chưa thể trò chuyện vì {npc} đang bận.",
                    "Bạn trò chuyện với {npc} một lúc. Họ chú ý lắng nghe."
                ),
                new NpcInteractionDefinition(
                    "ask_for_help",
                    "Nhờ giúp đỡ",
                    false,
                    true,
                    "Bạn chưa thể nhờ {npc} giúp vì họ đang bận.",
                    "Bạn nhờ {npc} giúp đỡ. Họ hứa sẽ giúp bạn khi có thể.",
                    CreatesEventType: SocialEventType.HelpPromiseMade
                )
            });

    public static IReadOnlyList<NpcInteractionDefinition> Interactions => _interactions;
}
