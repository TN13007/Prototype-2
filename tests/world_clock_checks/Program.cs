using System;

internal static class Program
{
    private static int Main()
    {
        try
        {
            TestInitialTime();
            TestMinuteAndHourAdvance();
            TestDayRollover();
            TestZeroAdvance();
            TestTimeChangedNotification();
            TestZeroAdvanceDoesNotNotify();
            TestInvalidInitialHour();
            TestNegativeInitialHour();
            TestInvalidInitialMinute();
            TestNegativeInitialMinute();
            TestNegativeAdvance();
            TestOverflowDoesNotChangeTimeOrNotify();
            TestPlayerStateRejectsInvalidInitialValues();
            TestPlayerStateRejectsInvalidOutcomeWithoutPartialMutation();
            TestActionAvailability();
            TestTrainingActionChangesPlayerAndTime();
            TestTimeChangedSeesUpdatedPlayerState();
            TestRestActionChangesFatigueAndTime();
            TestUnknownActionDoesNotChangeStateOrTime();
            TestUnavailableActionDoesNotChangeStateOrTime();
            TestClockOverflowRejectsActionWithoutChangingPlayer();
            TestSeparateActionCallsEachApplyOnce();
            TestNpcInteractionAvailabilityDependsOnContext();
            TestNpcGreetingUsesProfileDataAndContext();
            TestAskForHelpChangesNpcStateAndCannotBeRepeatedWhileBusy();
            TestUnknownNpcInteractionDoesNotChangeState();
            TestNpcKnowledgeRequiresAnExplicitSource();
            TestNpcMemoryIsSelectiveAndRequiresKnowledge();
            TestSocialStateRejectsDuplicateEventIds();

            Console.WriteLine("All deterministic checks passed.");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception);
            return 1;
        }
    }

    private static void TestInitialTime()
    {
        WorldClock clock = new(8, 30);

        AssertEqual(510L, clock.TotalMinutes, "Initial total minutes");
        AssertEqual(1L, clock.DayNumber, "Initial day");
        AssertEqual(8, clock.Hour, "Initial hour");
        AssertEqual(30, clock.Minute, "Initial minute");
    }

    private static void TestMinuteAndHourAdvance()
    {
        WorldClock clock = new(8, 50);
        clock.AdvanceMinutes(25);

        AssertEqual(555L, clock.TotalMinutes, "Total minutes after normal advance");
        AssertEqual(1L, clock.DayNumber, "Day after normal advance");
        AssertEqual(9, clock.Hour, "Hour after normal advance");
        AssertEqual(15, clock.Minute, "Minute after normal advance");
    }

    private static void TestDayRollover()
    {
        WorldClock clock = new(23, 50);
        clock.AdvanceMinutes(20);

        AssertEqual(2L, clock.DayNumber, "Day after midnight");
        AssertEqual(0, clock.Hour, "Hour after midnight");
        AssertEqual(10, clock.Minute, "Minute after midnight");

        clock.AdvanceMinutes(2 * 24 * 60);
        AssertEqual(4L, clock.DayNumber, "Day after multiple full days");
    }

    private static void TestZeroAdvance()
    {
        WorldClock clock = new(12, 0);
        clock.AdvanceMinutes(0);

        AssertEqual(1L, clock.DayNumber, "Day after zero advance");
        AssertEqual(12, clock.Hour, "Hour after zero advance");
        AssertEqual(0, clock.Minute, "Minute after zero advance");
    }

    private static void TestTimeChangedNotification()
    {
        WorldClock clock = new(8, 0);
        int notificationCount = 0;
        long previousTotalMinutes = -1;
        long currentTotalMinutes = -1;

        clock.TimeChanged += (previous, current) =>
        {
            notificationCount++;
            previousTotalMinutes = previous;
            currentTotalMinutes = current;
        };

        clock.AdvanceMinutes(5 * 60);

        AssertEqual(1, notificationCount, "Notification count after multi-hour advance");
        AssertEqual(480L, previousTotalMinutes, "Previous total minutes in notification");
        AssertEqual(780L, currentTotalMinutes, "Current total minutes in notification");
        AssertEqual(13, clock.Hour, "Clock hour after notification");
    }

    private static void TestZeroAdvanceDoesNotNotify()
    {
        WorldClock clock = new(8, 0);
        int notificationCount = 0;
        clock.TimeChanged += (_, _) => notificationCount++;

        clock.AdvanceMinutes(0);

        AssertEqual(0, notificationCount, "Notification count after zero advance");
    }

    private static void TestInvalidInitialHour()
    {
        AssertThrows<ArgumentOutOfRangeException>(
            () => _ = new WorldClock(24, 0),
            "An initial hour of 24 must be rejected."
        );
    }

    private static void TestNegativeInitialHour()
    {
        AssertThrows<ArgumentOutOfRangeException>(
            () => _ = new WorldClock(-1, 0),
            "A negative initial hour must be rejected."
        );
    }

    private static void TestInvalidInitialMinute()
    {
        AssertThrows<ArgumentOutOfRangeException>(
            () => _ = new WorldClock(0, 60),
            "An initial minute of 60 must be rejected."
        );
    }

    private static void TestNegativeInitialMinute()
    {
        AssertThrows<ArgumentOutOfRangeException>(
            () => _ = new WorldClock(0, -1),
            "A negative initial minute must be rejected."
        );
    }

    private static void TestNegativeAdvance()
    {
        WorldClock clock = new(10, 0);

        AssertThrows<ArgumentOutOfRangeException>(
            () => clock.AdvanceMinutes(-1),
            "A negative time advance must be rejected."
        );
        AssertEqual(600L, clock.TotalMinutes, "Time after rejected negative advance");
    }

    private static void TestOverflowDoesNotChangeTimeOrNotify()
    {
        WorldClock clock = new(0, 0);
        int notificationCount = 0;
        clock.TimeChanged += (_, _) => notificationCount++;

        clock.AdvanceMinutes(long.MaxValue);

        AssertThrows<OverflowException>(
            () => clock.AdvanceMinutes(1),
            "Time overflow must be rejected."
        );

        AssertEqual(long.MaxValue, clock.TotalMinutes, "Time after rejected overflow");
        AssertEqual(1, notificationCount, "Notification count after rejected overflow");
    }

    private static void TestPlayerStateRejectsInvalidInitialValues()
    {
        AssertThrows<ArgumentOutOfRangeException>(
            () => _ = new PlayerState(-1, 20),
            "Negative training must be rejected."
        );
        AssertThrows<ArgumentOutOfRangeException>(
            () => _ = new PlayerState(0, PlayerState.MaximumFatigue + 1),
            "Fatigue above the maximum must be rejected."
        );
    }

    private static void TestPlayerStateRejectsInvalidOutcomeWithoutPartialMutation()
    {
        PlayerState player = new(3, 20);

        AssertEqual(
            false,
            player.CanApplyOutcome(1, -30),
            "An outcome that would make fatigue negative must be rejected."
        );

        AssertThrows<InvalidOperationException>(
            () => player.ApplyOutcome(1, -30),
            "Applying an invalid outcome must fail."
        );

        AssertEqual(3, player.Training, "Training after rejected player outcome");
        AssertEqual(20, player.Fatigue, "Fatigue after rejected player outcome");
    }

    private static void TestActionAvailability()
    {
        WorldClock clock = new(7, 0);
        PlayerState player = new();
        PlayerActionService actions = new(player, clock);

        PlayerActionDefinition[] available = actions.GetAvailableActions();

        AssertEqual(2, available.Length, "Initial available action count");
        AssertEqual("train", available[0].Id, "First available action");
        AssertEqual("rest", available[1].Id, "Second available action");

        PlayerState exhaustedPlayer = new(0, PlayerState.MaximumFatigue);
        PlayerActionService exhaustedActions = new(exhaustedPlayer, new WorldClock(7, 0));
        PlayerActionDefinition[] exhaustedAvailable = exhaustedActions.GetAvailableActions();

        AssertEqual(1, exhaustedAvailable.Length, "Available actions at maximum fatigue");
        AssertEqual("rest", exhaustedAvailable[0].Id, "Only action at maximum fatigue");

        PlayerState restedPlayer = new(0, 0);
        PlayerActionService restedActions = new(restedPlayer, new WorldClock(7, 0));
        PlayerActionDefinition[] restedAvailable = restedActions.GetAvailableActions();

        AssertEqual(1, restedAvailable.Length, "Available actions at zero fatigue");
        AssertEqual("train", restedAvailable[0].Id, "Only action at zero fatigue");
    }

    private static void TestTrainingActionChangesPlayerAndTime()
    {
        WorldClock clock = new(7, 0);
        PlayerState player = new();
        PlayerActionService actions = new(player, clock);

        PlayerActionResult result = actions.TryExecute("train");

        AssertEqual(true, result.Succeeded, "Training action result");
        AssertEqual(60L, result.TimeCostMinutes, "Training action time cost");
        AssertEqual(1, player.Training, "Training after training action");
        AssertEqual(40, player.Fatigue, "Fatigue after training action");
        AssertEqual(8, clock.Hour, "Hour after training action");
        AssertEqual(0, clock.Minute, "Minute after training action");
    }

    private static void TestTimeChangedSeesUpdatedPlayerState()
    {
        WorldClock clock = new(7, 0);
        PlayerState player = new();
        int observedTraining = -1;
        int observedFatigue = -1;
        clock.TimeChanged += (_, _) =>
        {
            observedTraining = player.Training;
            observedFatigue = player.Fatigue;
        };
        PlayerActionService actions = new(player, clock);

        PlayerActionResult result = actions.TryExecute("train");

        AssertEqual(true, result.Succeeded, "Training action with time observer");
        AssertEqual(1, observedTraining, "Training visible to time-change observers");
        AssertEqual(40, observedFatigue, "Fatigue visible to time-change observers");
    }

    private static void TestRestActionChangesFatigueAndTime()
    {
        WorldClock clock = new(7, 0);
        PlayerState player = new(2, 40);
        PlayerActionService actions = new(player, clock);

        PlayerActionResult result = actions.TryExecute("rest");

        AssertEqual(true, result.Succeeded, "Rest action result");
        AssertEqual(60L, result.TimeCostMinutes, "Rest action time cost");
        AssertEqual(2, player.Training, "Training after rest");
        AssertEqual(20, player.Fatigue, "Fatigue after rest");
        AssertEqual(8, clock.Hour, "Hour after rest");
        AssertEqual(0, clock.Minute, "Minute after rest");
    }

    private static void TestUnknownActionDoesNotChangeStateOrTime()
    {
        WorldClock clock = new(7, 0);
        PlayerState player = new();
        PlayerActionService actions = new(player, clock);

        PlayerActionResult result = actions.TryExecute("unknown");

        AssertEqual(false, result.Succeeded, "Unknown action result");
        AssertEqual(0L, result.TimeCostMinutes, "Unknown action time cost");
        AssertEqual(0, player.Training, "Training after unknown action");
        AssertEqual(20, player.Fatigue, "Fatigue after unknown action");
        AssertEqual(420L, clock.TotalMinutes, "Time after unknown action");
    }

    private static void TestUnavailableActionDoesNotChangeStateOrTime()
    {
        WorldClock clock = new(7, 0);
        PlayerState player = new(4, PlayerState.MaximumFatigue);
        PlayerActionService actions = new(player, clock);

        PlayerActionResult result = actions.TryExecute("train");

        AssertEqual(false, result.Succeeded, "Unavailable action result");
        AssertEqual(0L, result.TimeCostMinutes, "Unavailable action time cost");
        AssertEqual(4, player.Training, "Training after unavailable action");
        AssertEqual(PlayerState.MaximumFatigue, player.Fatigue, "Fatigue after unavailable action");
        AssertEqual(420L, clock.TotalMinutes, "Time after unavailable action");

        PlayerState restedPlayer = new(4, 0);
        PlayerActionService restedActions = new(restedPlayer, clock);
        PlayerActionResult restResult = restedActions.TryExecute("rest");

        AssertEqual(false, restResult.Succeeded, "Rest action at zero fatigue");
        AssertEqual(420L, clock.TotalMinutes, "Time after unavailable rest action");
    }

    private static void TestClockOverflowRejectsActionWithoutChangingPlayer()
    {
        WorldClock clock = new(0, 0);
        clock.AdvanceMinutes(long.MaxValue);
        PlayerState player = new();
        PlayerActionService actions = new(player, clock);

        PlayerActionResult result = actions.TryExecute("train");

        AssertEqual(false, result.Succeeded, "Action result when clock overflows");
        AssertEqual(0, player.Training, "Training after clock overflow");
        AssertEqual(20, player.Fatigue, "Fatigue after clock overflow");
        AssertEqual(long.MaxValue, clock.TotalMinutes, "Time after rejected action overflow");
    }

    private static void TestSeparateActionCallsEachApplyOnce()
    {
        WorldClock clock = new(7, 0);
        PlayerState player = new();
        PlayerActionService actions = new(player, clock);

        PlayerActionResult first = actions.TryExecute("train");
        PlayerActionResult second = actions.TryExecute("train");

        AssertEqual(true, first.Succeeded, "First training action");
        AssertEqual(true, second.Succeeded, "Second training action");
        AssertEqual(2, player.Training, "Training after two separate requests");
        AssertEqual(60, player.Fatigue, "Fatigue after two separate requests");
        AssertEqual(540L, clock.TotalMinutes, "Time after two separate requests");
    }

    private static void TestNpcInteractionAvailabilityDependsOnContext()
    {
        NpcProfile npc = new("sample_npc", "NPC thử nghiệm");
        NpcInteractionService interactions = CreateNpcInteractionService(npc);
        NpcInteractionDefinition[] freeInteractions = interactions.GetAvailableInteractions(new NpcState());

        AssertEqual(3, freeInteractions.Length, "Available interactions while NPC is free");
        AssertEqual("greet", freeInteractions[0].Id, "First free NPC interaction");
        AssertEqual("talk", freeInteractions[1].Id, "Second free NPC interaction");
        AssertEqual("ask_for_help", freeInteractions[2].Id, "Third free NPC interaction");

        NpcInteractionDefinition[] busyInteractions =
            interactions.GetAvailableInteractions(new NpcState(isBusy: true));

        AssertEqual(1, busyInteractions.Length, "Available interactions while NPC is busy");
        AssertEqual("greet", busyInteractions[0].Id, "Only busy NPC interaction");
    }

    private static void TestNpcGreetingUsesProfileDataAndContext()
    {
        NpcProfile npc = new("sample_npc", "Người gác cổng");
        NpcInteractionService interactions = CreateNpcInteractionService(npc);

        NpcInteractionResult freeGreeting =
            interactions.TryExecute(npc, new NpcState(), "greet");
        NpcInteractionResult busyGreeting =
            interactions.TryExecute(npc, new NpcState(isBusy: true), "greet");

        AssertEqual(true, freeGreeting.Succeeded, "Greeting a free NPC");
        AssertEqual(true, busyGreeting.Succeeded, "Greeting a busy NPC");
        AssertEqual(true, freeGreeting.Message.Contains(npc.DisplayName), "Greeting uses profile display name");
        AssertEqual(true, busyGreeting.Message.Contains(npc.DisplayName), "Busy greeting uses profile display name");
        AssertEqual(false, freeGreeting.Message == busyGreeting.Message, "Greeting response differs by context");
    }

    private static void TestAskForHelpChangesNpcStateAndCannotBeRepeatedWhileBusy()
    {
        NpcProfile npc = new("sample_npc", "NPC thử nghiệm");
        NpcState state = new();
        RelationshipState relationship = new("player", npc.Id);
        NpcKnowledge knowledge = new(npc.Id);
        NpcMemory memory = new(npc.Id);
        NpcInteractionService interactions = new("player", relationship, knowledge, memory);

        NpcInteractionResult first = interactions.TryExecute(npc, state, "ask_for_help");

        AssertEqual(true, first.Succeeded, "First help request");
        AssertEqual(true, state.IsBusy, "NPC becomes busy after accepting help request");
        AssertEqual(1, relationship.Facts.Count, "Relationship fact after accepted promise");
        AssertEqual(SocialEventType.HelpPromiseMade, relationship.Facts[0].EventType, "Recorded relationship fact type");
        AssertEqual(1, knowledge.Records.Count, "NPC knowledge after accepted promise");
        AssertEqual(1, memory.Memories.Count, "NPC memory after accepted promise");

        SocialEvent promise = memory.Memories[0];
        AssertEqual(npc.Id, promise.ActorId, "NPC is the promise actor");
        AssertEqual("player", promise.TargetId, "Player is the promise target");
        AssertEqual(true, knowledge.TryGetRecord(promise.Id, out KnowledgeRecord? record), "NPC knows its own promise");
        AssertEqual(KnowledgeSource.DirectExperience, record!.Source, "Promise knowledge source");

        NpcInteractionResult greeting = interactions.TryExecute(npc, state, "greet");
        AssertEqual(true, greeting.Succeeded, "Greeting after accepted promise");
        AssertEqual(true, greeting.Message.Contains("đã hứa"), "Greeting reflects remembered promise");

        NpcInteractionResult repeated = interactions.TryExecute(npc, state, "ask_for_help");
        AssertEqual(false, repeated.Succeeded, "Repeated help request while NPC is busy");
        AssertEqual(true, state.IsBusy, "NPC remains busy after rejected repeated request");
        AssertEqual(1, relationship.Facts.Count, "Rejected repeated request adds no relationship fact");
        AssertEqual(1, knowledge.Records.Count, "Rejected repeated request adds no knowledge record");
        AssertEqual(1, memory.Memories.Count, "Rejected repeated request adds no memory");
    }

    private static void TestUnknownNpcInteractionDoesNotChangeState()
    {
        NpcProfile npc = new("sample_npc", "NPC thử nghiệm");
        NpcState state = new();
        NpcInteractionService interactions = CreateNpcInteractionService(npc);

        NpcInteractionResult result = interactions.TryExecute(npc, state, "unknown");

        AssertEqual(false, result.Succeeded, "Unknown NPC interaction result");
        AssertEqual(false, state.IsBusy, "NPC state after unknown interaction");
    }

    private static NpcInteractionService CreateNpcInteractionService(NpcProfile npc)
    {
        return new NpcInteractionService(
            "player",
            new RelationshipState("player", npc.Id),
            new NpcKnowledge(npc.Id),
            new NpcMemory(npc.Id)
        );
    }

    private static void TestNpcKnowledgeRequiresAnExplicitSource()
    {
        SocialEvent promise = new("promise-1", SocialEventType.HelpPromiseMade, "npc_a", "player");

        NpcKnowledge uninformedNpc = new("npc_b");
        AssertEqual(false, uninformedNpc.Knows(promise.Id), "An existing event is not automatically known");
        AssertEqual(false, uninformedNpc.TryLearnFromDirectExperience(promise), "A non-participant cannot claim direct experience");
        AssertEqual(false, uninformedNpc.Knows(promise.Id), "An unwitnessed event remains unknown");

        NpcKnowledge participant = new("npc_a");
        AssertEqual(true, participant.TryLearnFromDirectExperience(promise), "A participant learns through direct experience");
        AssertEqual(true, participant.TryGetRecord(promise.Id, out KnowledgeRecord? directRecord), "Direct knowledge record exists");
        AssertEqual(KnowledgeSource.DirectExperience, directRecord!.Source, "Direct experience source");

        NpcKnowledge witness = new("npc_b");
        AssertEqual(true, witness.TryLearnFromWitnessing(promise), "Caller can explicitly report a witnessed event");
        AssertEqual(true, witness.TryGetRecord(promise.Id, out KnowledgeRecord? witnessRecord), "Witnessed knowledge record exists");
        AssertEqual(KnowledgeSource.Witnessed, witnessRecord!.Source, "Witnessed source");

        NpcKnowledge listener = new("npc_c");
        AssertEqual(true, listener.TryLearnFromBeingTold(promise, "npc_a"), "Caller can explicitly report being told");
        AssertEqual(true, listener.TryGetRecord(promise.Id, out KnowledgeRecord? toldRecord), "Told knowledge record exists");
        AssertEqual(KnowledgeSource.Told, toldRecord!.Source, "Told source");
        AssertEqual("npc_a", toldRecord.SourceCharacterId, "Identity of the teller");
        AssertEqual(false, listener.TryLearnFromBeingTold(promise, "npc_c"), "An NPC cannot tell itself");
    }

    private static void TestNpcMemoryIsSelectiveAndRequiresKnowledge()
    {
        SocialEvent promise = new("promise-2", SocialEventType.HelpPromiseMade, "npc_a", "player");
        SocialEvent conversation = new("conversation-1", SocialEventType.ConversationStarted, "npc_a", "player");
        NpcKnowledge knowledge = new("npc_a");
        NpcMemory memory = new("npc_a");

        AssertEqual(false, memory.TryRemember(promise, knowledge), "Unknown events cannot become memories");
        AssertEqual(true, knowledge.TryLearnFromDirectExperience(promise), "NPC learns the promise");
        AssertEqual(true, knowledge.TryLearnFromDirectExperience(conversation), "NPC learns the conversation");
        SocialEvent alteredPromise = new("promise-2", SocialEventType.HelpPromiseMade, "npc_a", "another_player");
        AssertEqual(false, memory.TryRemember(alteredPromise, knowledge), "A matching event id cannot disguise different event data");
        AssertEqual(true, memory.TryRemember(promise, knowledge), "Selected promise becomes a memory");
        AssertEqual(false, memory.TryRemember(conversation, knowledge), "Ordinary conversation is not selected for memory");
        AssertEqual(1, memory.Memories.Count, "Only the selected event is remembered");
        AssertEqual(true, memory.RemembersPromiseMadeTo("player"), "Memory can be queried by its promise target");

        NpcKnowledge witnessKnowledge = new("npc_b");
        NpcMemory witnessMemory = new("npc_b");
        AssertEqual(true, witnessKnowledge.TryLearnFromWitnessing(promise), "Witness learns the promise");
        AssertEqual(true, witnessMemory.TryRemember(promise, witnessKnowledge), "Witness can remember a known promise");
        AssertEqual(1, witnessMemory.Memories.Count, "Witness retains the selected promise");
    }

    private static void TestSocialStateRejectsDuplicateEventIds()
    {
        SocialEvent promise = new("promise-duplicate", SocialEventType.HelpPromiseMade, "npc_a", "player");
        RelationshipState relationship = new("npc_a", "player");
        NpcKnowledge knowledge = new("npc_a");
        NpcMemory memory = new("npc_a");

        AssertEqual(true, relationship.TryRecordFact(promise), "First relationship fact");
        AssertEqual(false, relationship.TryRecordFact(promise), "Duplicate relationship fact");
        AssertEqual(1, relationship.Facts.Count, "Relationship fact count after duplicate");

        AssertEqual(true, knowledge.TryLearnFromDirectExperience(promise), "First knowledge record");
        AssertEqual(false, knowledge.TryLearnFromBeingTold(promise, "npc_b"), "Duplicate knowledge from another source");
        AssertEqual(1, knowledge.Records.Count, "Knowledge count after duplicate");

        AssertEqual(true, memory.TryRemember(promise, knowledge), "First memory");
        AssertEqual(false, memory.TryRemember(promise, knowledge), "Duplicate memory");
        AssertEqual(1, memory.Memories.Count, "Memory count after duplicate");
    }

    private static void AssertThrows<TException>(Action action, string failureMessage)
        where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }

        throw new InvalidOperationException(failureMessage);
    }

    private static void AssertEqual<T>(T expected, T actual, string description)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new InvalidOperationException(
                $"{description}: expected {expected}, got {actual}."
            );
        }
    }
}
