using Chiniseapp.Domain.Enums;

namespace Chiniseapp.Domain.Rules;

/// <summary>
/// Role x status table, including EP-WF-007's Published-to-working CE correction
/// confirmed on 11 December 2026. Archive permissions retain their existing policy.
/// </summary>
public static class StatusTransitionRules
{
    /// <summary>
    /// Working destinations for CE; the latest workflow plan also permits returning
    /// from Published to any of these stages. Archive permissions remain separate.
    /// </summary>
    private static readonly EntryStatus[] EditorReachableStatuses =
    [
        EntryStatus.NewEntry,
        EntryStatus.ZhReview,
        EntryStatus.KaReview,
        EntryStatus.Ready,
    ];

    public static bool CanTransition(EditorRole role, EntryStatus from, EntryStatus to)
    {
        if (from == to)
        {
            return false;
        }

        return role switch
        {
            // Supervisor / Chief Editor / Deputy Chief Editor manage every status, including
            // publish, un-publish, and archive/problem-flag.
            EditorRole.SuperAdmin or EditorRole.ChiefEditor or EditorRole.DeputyChiefEditor => true,

            // EP-WF-007: CE may return a Published entry to a working stage,
            // but cannot choose Published or Archived as a destination.
            EditorRole.Editor =>
                (EditorReachableStatuses.Contains(from) || from == EntryStatus.Published) && EditorReachableStatuses.Contains(to),

            // KA Editor only works the ka_review boundary: forward to ready,
            // or back to zh_review.
            EditorRole.KaEditor =>
                from == EntryStatus.KaReview && (to == EntryStatus.ZhReview || to == EntryStatus.Ready),

            // Assistant Editor never changes status directly (their entries
            // are promoted by a supervisor, who becomes the actor for that
            // transition — main_author locking is a separate concern, see
            // EntryService.ChangeStatusAsync).
            EditorRole.AssistantEditor => false,

            _ => false,
        };
    }
}
