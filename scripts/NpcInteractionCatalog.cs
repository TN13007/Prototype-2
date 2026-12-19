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
                    "Bạn chào {npc}. Họ vui vẻ đáp lại và sẵn sàng trò chuyện."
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
                    "Bạn nhờ {npc} giúp đỡ. Họ tạm gác việc riêng để hỗ trợ bạn."
                )
            });

    public static IReadOnlyList<NpcInteractionDefinition> Interactions => _interactions;
}
