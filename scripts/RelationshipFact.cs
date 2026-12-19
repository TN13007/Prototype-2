public sealed record RelationshipFact(
    string EventId,
    SocialEventType EventType,
    string ActorId,
    string TargetId
);
